using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Generates simple synthesized WAV sound effects and a seamless background loop in Assets/Audio.
/// </summary>
public static class AudioGenerator
{
    private const int SampleRate = 44100;
    private const string OutputDir = "Assets/Audio";

    [MenuItem("Tools/Crystal Catcher/2. Generate Audio")]
    public static void Generate()
    {
        Directory.CreateDirectory(OutputDir);

        WriteWav(Path.Combine(OutputDir, "SFX_Click.wav"), GenerateClick());
        WriteWav(Path.Combine(OutputDir, "SFX_Collect.wav"), GenerateCollect());
        WriteWav(Path.Combine(OutputDir, "SFX_Hit.wav"), GenerateHit());
        WriteWav(Path.Combine(OutputDir, "SFX_Win.wav"), GenerateWin());
        WriteWav(Path.Combine(OutputDir, "SFX_Lose.wav"), GenerateLose());
        WriteWav(Path.Combine(OutputDir, "SFX_Countdown.wav"), GenerateCountdown());
        WriteWav(Path.Combine(OutputDir, "Music_Loop.wav"), GenerateMusicLoop());

        AssetDatabase.Refresh();
        Debug.Log("[AudioGenerator] Generated WAV audio files in Assets/Audio.");
    }

    private static float[] GenerateClick()
    {
        float dur = 0.06f;
        int n = Mathf.RoundToInt(dur * SampleRate);
        float[] samples = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / SampleRate;
            float env = Envelope(i, n, 0.004f, dur) * Mathf.Exp(-t * 38f);
            samples[i] = Mathf.Sin(2f * Mathf.PI * 880f * t) * env * 0.45f;
        }
        return samples;
    }

    private static float[] GenerateCollect()
    {
        float dur = 0.25f;
        int n = Mathf.RoundToInt(dur * SampleRate);
        float[] samples = new float[n];
        float phase = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / SampleRate;
            float freq = Mathf.Lerp(1046.5f, 1568f, t / dur);
            phase += 2f * Mathf.PI * freq / SampleRate;
            float env = Envelope(i, n, 0.008f, dur) * Mathf.Exp(-t * 6f);
            samples[i] = Mathf.Sin(phase) * env * 0.5f;
        }
        return samples;
    }

    private static float[] GenerateHit()
    {
        float dur = 0.3f;
        int n = Mathf.RoundToInt(dur * SampleRate);
        float[] samples = new float[n];
        System.Random rng = new System.Random(42);
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / SampleRate;
            float env = Envelope(i, n, 0.005f, dur) * Mathf.Exp(-t * 10f);
            float low = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(140f, 70f, t / dur) * t);
            float noise = ((float)rng.NextDouble() * 2f - 1f) * 0.35f;
            samples[i] = (low * 0.7f + noise) * env * 0.55f;
        }
        return samples;
    }

    private static float[] GenerateWin()
    {
        float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
        return GenerateArpeggio(notes, 0.8f);
    }

    private static float[] GenerateLose()
    {
        float[] notes = { 493.88f, 392.00f, 329.63f, 261.63f };
        return GenerateArpeggio(notes, 0.8f);
    }

    private static float[] GenerateArpeggio(float[] notes, float totalDur)
    {
        int n = Mathf.RoundToInt(totalDur * SampleRate);
        float[] samples = new float[n];
        float stepDur = totalDur / notes.Length;

        for (int i = 0; i < n; i++)
        {
            float t = (float)i / SampleRate;
            int idx = Mathf.Min(notes.Length - 1, Mathf.FloorToInt(t / stepDur));
            float localT = t - idx * stepDur;
            float env = Mathf.Min(1f, localT / 0.01f) * Mathf.Exp(-localT * 4.5f);
            float globalFade = Envelope(i, n, 0.01f, totalDur);
            samples[i] = Mathf.Sin(2f * Mathf.PI * notes[idx] * localT) * env * globalFade * 0.5f;
        }
        return samples;
    }

    private static float[] GenerateCountdown()
    {
        float dur = 0.12f;
        int n = Mathf.RoundToInt(dur * SampleRate);
        float[] samples = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / SampleRate;
            float env = Envelope(i, n, 0.008f, dur) * Mathf.Exp(-t * 14f);
            samples[i] = Mathf.Sin(2f * Mathf.PI * 660f * t) * env * 0.45f;
        }
        return samples;
    }

    private static float[] GenerateMusicLoop()
    {
        // 16 seconds, 16 bars of 1 second -> seamless integer cycles at base tempo
        float dur = 16f;
        int n = Mathf.RoundToInt(dur * SampleRate);
        float[] samples = new float[n];

        // Am - F - C - G soft arpeggio
        float[][] chords =
        {
            new[] { 220f, 261.63f, 329.63f, 440f },
            new[] { 174.61f, 220f, 261.63f, 349.23f },
            new[] { 261.63f, 329.63f, 392f, 523.25f },
            new[] { 196f, 246.94f, 293.66f, 392f }
        };

        float noteDur = 0.5f; // 32 notes over 16s
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / SampleRate;
            int bar = Mathf.FloorToInt(t / 4f) % chords.Length;
            int step = Mathf.FloorToInt(t / noteDur) % 4;
            float localT = t % noteDur;

            float noteFreq = chords[bar][step];
            float padFreq = chords[bar][0] * 0.5f;

            float noteEnv = Mathf.Min(1f, localT / 0.03f) * Mathf.Exp(-localT * 3.5f);
            float loopFade = Envelope(i, n, 0.05f, dur);

            float arp = Mathf.Sin(2f * Mathf.PI * noteFreq * t) * noteEnv * 0.16f;
            float pad = Mathf.Sin(2f * Mathf.PI * padFreq * t) * 0.09f;

            samples[i] = (arp + pad) * loopFade;
        }
        return samples;
    }

    private static float Envelope(int index, int totalSamples, float fadeSec, float totalDur)
    {
        float t = (float)index / SampleRate;
        float fadeIn = Mathf.Clamp01(t / fadeSec);
        float fadeOut = Mathf.Clamp01((totalDur - t) / fadeSec);
        return Mathf.Min(fadeIn, fadeOut);
    }

    private static void WriteWav(string path, float[] samples)
    {
        using FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        using BinaryWriter bw = new BinaryWriter(fs);

        int byteRate = SampleRate * 2;
        int dataSize = samples.Length * 2;

        bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
        bw.Write(36 + dataSize);
        bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
        bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
        bw.Write(16);
        bw.Write((short)1); // PCM
        bw.Write((short)1); // Mono
        bw.Write(SampleRate);
        bw.Write(byteRate);
        bw.Write((short)2); // Block align
        bw.Write((short)16); // Bits per sample
        bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
        bw.Write(dataSize);

        for (int i = 0; i < samples.Length; i++)
        {
            short pcm = (short)Mathf.Clamp(Mathf.RoundToInt(samples[i] * short.MaxValue), short.MinValue, short.MaxValue);
            bw.Write(pcm);
        }
    }
}
