using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace AvaloniaTicTacToe.Services;

public static class AudioService
{
    private static readonly bool IsWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
    private static readonly bool IsMacOS = RuntimeInformation.IsOSPlatform(OSPlatform.OSX);
    private static readonly bool IsLinux = RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
    private static readonly ConcurrentBag<Process> RunningProcesses = new();
    private static volatile bool _isShuttingDown;

    public static void Cleanup()
    {
        _isShuttingDown = true;

        while (RunningProcesses.TryTake(out var process))
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill();
                }
                process.Dispose();
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
    }

    public static void PlayClick()
    {
        PlayTone(800, 80);
    }

    public static void PlayWin()
    {
        PlayMelody([(523, 120), (659, 120), (784, 120), (1047, 250)]);
    }

    public static void PlayDraw()
    {
        PlayMelody([(400, 180), (350, 180), (300, 250)]);
    }

    private static void PlayTone(int frequency, int durationMs)
    {
        if (_isShuttingDown) return;

        try
        {
            if (IsWindows)
            {
                Console.Beep(frequency, durationMs);
            }
            else if (IsMacOS || IsLinux)
            {
                PlayToneWithAfplay(frequency, durationMs);
            }
        }
        catch
        {
            // Silently ignore audio errors
        }
    }

    private static void PlayToneWithAfplay(int frequency, int durationMs)
    {
        if (_isShuttingDown) return;

        var tempFile = Path.Combine(Path.GetTempPath(), $"tone_{frequency}_{durationMs}.wav");

        try
        {
            // Generate WAV file if it doesn't exist (cache it)
            if (!File.Exists(tempFile))
            {
                GenerateWavFile(tempFile, frequency, durationMs);
            }

            var player = IsMacOS ? "afplay" : "aplay";
            var args = IsMacOS ? tempFile : $"-q {tempFile}";

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = player,
                    Arguments = args,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                }
            };

            RunningProcesses.Add(process);
            process.Start();
            process.WaitForExit(durationMs + 500);

            // Clean up completed process
            if (process.HasExited)
            {
                process.Dispose();
            }
        }
        catch
        {
            // Silently ignore if audio player not available
        }
    }

    private static void GenerateWavFile(string filePath, int frequency, int durationMs)
    {
        const int sampleRate = 44100;
        const short bitsPerSample = 16;
        const short channels = 1;

        var numSamples = (int)(sampleRate * durationMs / 1000.0);
        var dataSize = numSamples * channels * (bitsPerSample / 8);

        using var stream = new FileStream(filePath, FileMode.Create);
        using var writer = new BinaryWriter(stream);

        // RIFF header
        writer.Write(new[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F' });
        writer.Write(36 + dataSize);
        writer.Write(new[] { (byte)'W', (byte)'A', (byte)'V', (byte)'E' });

        // fmt chunk
        writer.Write(new[] { (byte)'f', (byte)'m', (byte)'t', (byte)' ' });
        writer.Write(16); // chunk size
        writer.Write((short)1); // PCM format
        writer.Write(channels);
        writer.Write(sampleRate);
        writer.Write(sampleRate * channels * (bitsPerSample / 8)); // byte rate
        writer.Write((short)(channels * (bitsPerSample / 8))); // block align
        writer.Write(bitsPerSample);

        // data chunk
        writer.Write(new[] { (byte)'d', (byte)'a', (byte)'t', (byte)'a' });
        writer.Write(dataSize);

        // Generate sine wave with fade in/out
        var fadeLength = Math.Min(numSamples / 4, sampleRate / 20);
        for (var i = 0; i < numSamples; i++)
        {
            var amplitude = 0.4;

            // Fade in
            if (i < fadeLength)
                amplitude *= (double)i / fadeLength;
            // Fade out
            else if (i > numSamples - fadeLength)
                amplitude *= (double)(numSamples - i) / fadeLength;

            var sample = (short)(amplitude * short.MaxValue * Math.Sin(2 * Math.PI * frequency * i / sampleRate));
            writer.Write(sample);
        }
    }

    private static void PlayMelody((int frequency, int durationMs)[] notes)
    {
        try
        {
            foreach (var (frequency, durationMs) in notes)
            {
                PlayTone(frequency, durationMs);
            }
        }
        catch
        {
            // Silently ignore audio errors
        }
    }
}