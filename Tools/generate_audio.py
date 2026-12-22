#!/usr/bin/env python3
"""
Floppy Bird - procedural audio generator
========================================
Synthesises every sound effect and the looping background music track with
numpy only, so the project ships with no third-party audio.

Usage:
    python3 Tools/generate_audio.py

Requires: numpy  (pip install numpy)
Output:   Assets/Audio/*.wav  (44.1 kHz, 16-bit mono PCM)
"""

import os
import wave

import numpy as np

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), ".."))
SR = 44100


# ---------------------------------------------------------------------------
# IO + DSP helpers
# ---------------------------------------------------------------------------
def out_path(rel):
    path = os.path.join(ROOT, rel)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    return path


def write_wav(rel, signal, peak=0.85):
    signal = np.asarray(signal, dtype=np.float64)
    signal = signal - np.mean(signal)
    top = np.max(np.abs(signal))
    if top > 0:
        signal = signal / top * peak
    pcm = np.clip(signal, -1.0, 1.0)
    pcm = (pcm * 32767.0).astype("<i2")
    with wave.open(out_path(rel), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes(pcm.tobytes())
    print(f"  wrote {rel:32s} {len(signal) / SR:5.2f}s")


def samples(seconds):
    return int(round(seconds * SR))


def times(n):
    return np.arange(n, dtype=np.float64) / SR


def midi_hz(m):
    return 440.0 * (2.0 ** ((m - 69) / 12.0))


def _fft_filter(x, gain_fn):
    """Zero-phase magnitude filtering via FFT (zero padded so edges never wrap)."""
    n = len(x)
    pad = 2048
    xp = np.concatenate([np.zeros(pad), x, np.zeros(pad)])
    spec = np.fft.rfft(xp)
    freqs = np.fft.rfftfreq(len(xp), 1.0 / SR)
    spec *= gain_fn(freqs)
    return np.fft.irfft(spec, n=len(xp))[pad:pad + n]


def lowpass(x, fc, order=2):
    return _fft_filter(x, lambda f: 1.0 / np.sqrt(1.0 + (f / fc) ** (2 * order)))


def highpass(x, fc, order=2):
    return _fft_filter(x, lambda f: 1.0 / np.sqrt(1.0 + (fc / np.maximum(f, 1e-6)) ** (2 * order)))


def bandpass(x, lo, hi, order=2):
    return lowpass(highpass(x, lo, order), hi, order)


def sine(freq, n, phase=0.0):
    return np.sin(2.0 * np.pi * freq * times(n) + phase)


def triangle(freq, n):
    """Band-limited triangle wave (sum of odd harmonics)."""
    tt = times(n)
    out = np.zeros(n)
    for k in range(8):
        h = 2 * k + 1
        out += ((-1) ** k) * np.sin(2.0 * np.pi * freq * h * tt) / (h * h)
    return out * (8.0 / np.pi ** 2)


def square_soft(freq, n):
    """Band-limited square wave, low-passed for a rounder chiptune tone."""
    tt = times(n)
    out = np.zeros(n)
    for k in range(6):
        h = 2 * k + 1
        out += np.sin(2.0 * np.pi * freq * h * tt) / h
    return out * (4.0 / np.pi) * 0.7


def attack_decay(n, attack=0.005, tau=0.1):
    tt = times(n)
    env = np.exp(-tt / tau)
    a = min(samples(attack), n)
    if a > 0:
        env[:a] *= np.linspace(0.0, 1.0, a)
    return env


def fade_edges(x, fade_in=0.002, fade_out=0.01):
    x = x.copy()
    a, b = samples(fade_in), samples(fade_out)
    if a > 0:
        x[:a] *= np.linspace(0.0, 1.0, a)
    if b > 0:
        x[-b:] *= np.linspace(1.0, 0.0, b)
    return x


def chirp(frequencies):
    """Oscillator whose frequency follows the given array (one value per sample)."""
    phase = 2.0 * np.pi * np.cumsum(frequencies) / SR
    return np.sin(phase)


# ---------------------------------------------------------------------------
# Sound effects
# ---------------------------------------------------------------------------
def make_wing():
    rng = np.random.default_rng(1)
    n = samples(0.17)
    tt = times(n)
    noise = rng.standard_normal(n)
    whoosh = bandpass(noise, 350.0, 2400.0) * attack_decay(n, 0.008, 0.048)
    # two quick air puffs make the flap feel like a wing beat
    pulse = np.exp(-((tt - 0.03) / 0.022) ** 2) + 0.6 * np.exp(-((tt - 0.085) / 0.03) ** 2)
    whoosh *= 0.4 + 0.9 * pulse
    glide = 620.0 * (320.0 / 620.0) ** np.clip(tt / 0.11, 0, 1)
    chirp_sig = chirp(glide) * attack_decay(n, 0.004, 0.05) * 0.5
    signal = fade_edges(whoosh + chirp_sig, 0.002, 0.02)
    write_wav("Assets/Audio/wing.wav", signal, peak=0.7)


def bell_note(freq, n, tau, amp=1.0):
    tt = times(n)
    sig = np.sin(2 * np.pi * freq * tt) + 0.32 * np.sin(2 * np.pi * 2 * freq * tt) + 0.10 * np.sin(2 * np.pi * 3 * freq * tt)
    env = np.exp(-tt / tau)
    a = samples(0.003)
    env[:a] *= np.linspace(0, 1, a)
    return sig * env * amp


def make_point():
    n = samples(0.36)
    sig = np.zeros(n)
    first = bell_note(987.77, n, 0.055)              # B5
    sig += 0.85 * first
    start = samples(0.075)
    second = bell_note(1318.51, n - start, 0.115)    # E6
    sig[start:] += second
    write_wav("Assets/Audio/point.wav", fade_edges(sig, 0.001, 0.02), peak=0.72)


def make_hit():
    rng = np.random.default_rng(3)
    n = samples(0.38)
    tt = times(n)
    # Low thump with falling pitch
    f = 48.0 + (175.0 - 48.0) * np.exp(-tt / 0.045)
    thump = chirp(f) * attack_decay(n, 0.001, 0.10)
    # Crunchy noise burst
    burst = bandpass(rng.standard_normal(n), 140.0, 1900.0) * attack_decay(n, 0.001, 0.038)
    signal = np.tanh(1.6 * (thump * 1.0 + burst * 0.85))
    write_wav("Assets/Audio/hit.wav", fade_edges(signal, 0.001, 0.03), peak=0.85)


def make_gameover():
    n = samples(1.08)
    sig = np.zeros(n)
    melody = [(0.00, 659.25, 0.10, 0.95),   # E5
              (0.15, 587.33, 0.10, 0.90),   # D5
              (0.30, 523.25, 0.12, 0.95),   # C5
              (0.46, 440.00, 0.34, 1.00)]   # A4 (held)
    for start_s, freq, tau, amp in melody:
        s = samples(start_s)
        m = n - s
        tt = times(m)
        vibrato = 1.0 + 0.006 * np.sin(2 * np.pi * 5.5 * tt) * np.clip(tt / 0.12, 0, 1)
        phase = 2 * np.pi * np.cumsum(freq * vibrato) / SR
        tone = (np.sin(phase) + 0.35 * triangle(freq, m) + 0.12 * square_soft(freq, m))
        env = attack_decay(m, 0.006, tau)
        sig[s:] += tone * env * amp
    write_wav("Assets/Audio/gameover.wav", fade_edges(sig, 0.002, 0.06), peak=0.68)


def make_countdown():
    n = samples(0.15)
    sig = (sine(660.0, n) + 0.3 * sine(1320.0, n)) * attack_decay(n, 0.003, 0.055)
    write_wav("Assets/Audio/countdown.wav", fade_edges(sig, 0.001, 0.02), peak=0.62)


def make_go():
    n = samples(0.55)
    sig = np.zeros(n)
    sig += 0.8 * bell_note(880.0, n, 0.11)
    s = samples(0.09)
    sig[s:] += bell_note(1318.51, n - s, 0.19)
    write_wav("Assets/Audio/go.wav", fade_edges(sig, 0.001, 0.04), peak=0.72)


# ---------------------------------------------------------------------------
# Background music (16 s seamless loop, 120 BPM, C major)
# ---------------------------------------------------------------------------
def make_music():
    bpm = 120.0
    beat = 60.0 / bpm          # 0.5 s
    eighth = beat / 2.0        # 0.25 s
    bars = 8
    bar_len = beat * 4.0       # 2.0 s
    total = samples(bars * bar_len)   # 16.0 s
    mix = np.zeros(total)

    def add(buf, start_s, sig, gain=1.0):
        """Mix `sig` into `buf` at `start_s` with wrap-around (keeps the loop seamless)."""
        s = samples(start_s)
        idx = (s + np.arange(len(sig))) % len(buf)
        np.add.at(buf, idx, sig * gain)

    # ---- Lead melody (eighth-note grid: 8 slots per bar) ----
    N = {  # note name -> MIDI number
        "G4": 67, "A4": 69, "B4": 71, "C5": 72, "D5": 74, "E5": 76, "G5": 79, "A5": 81, "C6": 84,
    }
    melody = [
        ["E5", "G5", "A5", "G5", "E5", "D5", "C5", "D5"],   # bar 1  (C)
        ["E5", "G5", "E5", "D5", "C5", "D5", "E5", None],   # bar 2  (Am)
        ["A5", "G5", "E5", "G5", "A5", "C6", "A5", "G5"],   # bar 3  (F)
        ["G5", "E5", "D5", "E5", "C5", None, None, None],   # bar 4  (G)
        ["C6", "A5", "G5", "A5", "C6", "A5", "G5", "E5"],   # bar 5  (C)
        ["D5", "E5", "G5", "A5", "G5", "E5", "D5", None],   # bar 6  (Am)
        ["E5", "G5", "A5", "G5", "D5", "E5", "D5", "B4"],   # bar 7  (F -> G)
        ["E5", "G5", "E5", "D5", "C5", None, None, None],   # bar 8  (C)
    ]
    lead = np.zeros(total)
    for bar, notes in enumerate(melody):
        for slot, name in enumerate(notes):
            if name is None:
                continue
            start_s = bar * bar_len + slot * eighth
            # Last note of the tune rings a little longer for a natural cadence.
            ring = name in ("C5", "B4") and slot >= 4
            dur = 0.27 if not ring else 0.6
            n = samples(dur)
            f = midi_hz(N[name])
            tt = times(n)
            vib = 1.0 + 0.004 * np.sin(2 * np.pi * 5.2 * tt) * np.clip((tt - 0.07) / 0.1, 0, 1)
            ph = 2 * np.pi * np.cumsum(f * vib) / SR
            tone = np.sin(ph) + 0.45 * triangle(f, n) + 0.15 * np.sin(2 * ph)
            env = np.ones(n) * np.exp(-tt / (0.55 if ring else 0.42))
            a = samples(0.006)
            env[:a] *= np.linspace(0, 1, a)
            r = samples(0.035)
            env[-r:] *= np.linspace(1, 0, r)
            add(lead, start_s, tone * env, 0.30)

    # Circular echo (wraps across the loop point, which makes the seam invisible)
    echo = 0.18 * np.roll(lead, samples(eighth)) + 0.07 * np.roll(lead, samples(2 * eighth))
    mix += lead + echo

    # ---- Bass + pad chords ----
    chords = [
        (48, [60, 64, 67], [60, 64, 67]),   # bar 1 C
        (45, [57, 60, 64], [57, 60, 64]),   # bar 2 Am
        (41, [53, 57, 60], [53, 57, 60]),   # bar 3 F
        (43, [55, 59, 62], [55, 59, 62]),   # bar 4 G
        (48, [60, 64, 67], [60, 64, 67]),   # bar 5 C
        (45, [57, 60, 64], [57, 60, 64]),   # bar 6 Am
        (41, [53, 57, 60], [55, 59, 62]),   # bar 7 F -> G
        (48, [60, 64, 67], [60, 64, 67]),   # bar 8 C
    ]
    bass = np.zeros(total)
    pad = np.zeros(total)
    for bar, (root, first_half, second_half) in enumerate(chords):
        bar_start = bar * bar_len
        # Half-bar chord plan (bar 7 changes chord in the middle)
        plan = [(0.0, 1.0, first_half, root), (1.0, 1.0, second_half, root if bar != 6 else 43)]
        if bar == 6:
            plan = [(0.0, 1.0, first_half, 41), (1.0, 1.0, second_half, 43)]
        for offset, length, chord, bass_root in plan:
            seg_s = bar_start + offset
            # Pad chord (soft triangle, slow attack / release)
            for note in chord:
                n = samples(length)
                tt = times(n)
                f = midi_hz(note)
                tone = triangle(f, n) + 0.25 * np.sin(2 * np.pi * f * tt)
                env = np.ones(n)
                a, r = samples(0.14), samples(0.25)
                env[:a] = np.linspace(0, 1, a)
                env[-r:] = np.linspace(1, 0, r)
                add(pad, seg_s, tone * env, 0.050)
            # Bouncy bass: root, root, fifth, root on the four beats
            fifth = bass_root + 7
            pattern = [(0.0, bass_root, 0.30), (0.5, bass_root, 0.20), (1.0, fifth, 0.22), (1.5, bass_root, 0.18)]
            for boff, bnote, amp in pattern:
                if boff >= length:
                    continue
                n = samples(0.42)
                tt = times(n)
                f = midi_hz(bnote - 12 if bnote > 47 else bnote)
                tone = np.sin(2 * np.pi * f * tt) + 0.35 * triangle(f, n) + 0.12 * np.sin(4 * np.pi * f * tt)
                env = attack_decay(n, 0.006, 0.2)
                add(bass, seg_s + boff, tone * env, amp)
    mix += bass + pad

    # ---- Drums ----
    rng = np.random.default_rng(42)
    drums = np.zeros(total)
    kick_t = times(samples(0.22))
    kick = chirp(46.0 + (125.0 - 46.0) * np.exp(-kick_t / 0.028)) * np.exp(-kick_t / 0.075)
    hat_t = times(samples(0.06))
    hat_noise = highpass(rng.standard_normal(len(hat_t)), 6500.0) * np.exp(-hat_t / 0.013)
    snare_t = times(samples(0.14))
    snare = bandpass(rng.standard_normal(len(snare_t)), 1100.0, 4800.0) * np.exp(-snare_t / 0.045)
    for bar in range(bars):
        b0 = bar * bar_len
        for b in range(4):
            add(drums, b0 + b * beat, kick, 0.34 if b in (0, 2) else 0.20)
            if b in (1, 3):
                add(drums, b0 + b * beat, snare, 0.16)
        for e in range(8):
            add(drums, b0 + e * eighth, hat_noise, 0.12 if e % 2 else 0.075)
    mix += drums

    mix = mix - np.mean(mix)
    write_wav("Assets/Audio/music.wav", mix, peak=0.80)


def main():
    make_wing()
    make_point()
    make_hit()
    make_gameover()
    make_countdown()
    make_go()
    make_music()
    print("Audio written to Assets/Audio")


if __name__ == "__main__":
    main()
