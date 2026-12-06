using System;
using System.IO;
using System.Media;

namespace WorldClock
{
    internal static class ChimePlayer
    {
        private const int SampleRate = 44100;
        private static SoundPlayer currentPlayer;
        private static MemoryStream currentStream;

        internal static void PlayHourly(int hour)
        {
            try
            {
                Stop();
                int strikes = hour % 12;
                if (strikes == 0)
                {
                    strikes = 12;
                }
                if (strikes > 4)
                {
                    strikes = 4;
                }

                double duration = 0.9 + strikes * 0.55;
                int sampleCount = (int)(SampleRate * duration);
                double[] samples = new double[sampleCount];

                for (int strike = 0; strike < strikes; strike++)
                {
                    double start = 0.25 + strike * 0.55;
                    AddBell(samples, start, 0.65, strike % 2 == 0 ? 880.0 : 660.0, 0.38);
                    AddBell(samples, start, 0.65, strike % 2 == 0 ? 1320.0 : 990.0, 0.18);
                }

                byte[] wave = BuildWave(samples);
                MemoryStream stream = new MemoryStream(wave);
                SoundPlayer player = new SoundPlayer(stream);
                player.Load();
                player.Play();
                currentPlayer = player;
                currentStream = stream;
            }
            catch
            {
                Stop();
            }
        }

        internal static void Stop()
        {
            try
            {
                if (currentPlayer != null)
                {
                    currentPlayer.Stop();
                    currentPlayer.Dispose();
                    currentPlayer = null;
                }
                if (currentStream != null)
                {
                    currentStream.Dispose();
                    currentStream = null;
                }
            }
            catch
            {
            }
        }

        private static void AddBell(double[] samples, double startSeconds, double lengthSeconds,
            double frequency, double amplitude)
        {
            int start = (int)(startSeconds * SampleRate);
            int length = (int)(lengthSeconds * SampleRate);
            for (int i = 0; i < length; i++)
            {
                int index = start + i;
                if (index < 0 || index >= samples.Length)
                {
                    continue;
                }
                double t = (double)i / SampleRate;
                double envelope = Math.Exp(-4.5 * t / lengthSeconds);
                double fundamental = Math.Sin(2.0 * Math.PI * frequency * t);
                double harmonic = 0.35 * Math.Sin(2.0 * Math.PI * frequency * 2.01 * t);
                double harmonic2 = 0.15 * Math.Sin(2.0 * Math.PI * frequency * 3.02 * t);
                samples[index] += amplitude * envelope * (fundamental + harmonic + harmonic2);
            }
        }

        private static byte[] BuildWave(double[] samples)
        {
            int dataLength = samples.Length * 2;
            byte[] wave = new byte[44 + dataLength];
            WriteAscii(wave, 0, "RIFF");
            WriteInt32(wave, 4, 36 + dataLength);
            WriteAscii(wave, 8, "WAVE");
            WriteAscii(wave, 12, "fmt ");
            WriteInt32(wave, 16, 16);
            WriteInt16(wave, 20, 1);
            WriteInt16(wave, 22, 1);
            WriteInt32(wave, 24, SampleRate);
            WriteInt32(wave, 28, SampleRate * 2);
            WriteInt16(wave, 32, 2);
            WriteInt16(wave, 34, 16);
            WriteAscii(wave, 36, "data");
            WriteInt32(wave, 40, dataLength);

            int offset = 44;
            for (int i = 0; i < samples.Length; i++)
            {
                double value = samples[i];
                if (value > 1.0)
                {
                    value = 1.0;
                }
                else if (value < -1.0)
                {
                    value = -1.0;
                }
                short pcm = (short)(value * 32767.0);
                wave[offset++] = (byte)(pcm & 0xFF);
                wave[offset++] = (byte)((pcm >> 8) & 0xFF);
            }
            return wave;
        }

        private static void WriteAscii(byte[] buffer, int offset, string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                buffer[offset + i] = (byte)text[i];
            }
        }

        private static void WriteInt16(byte[] buffer, int offset, int value)
        {
            buffer[offset] = (byte)(value & 0xFF);
            buffer[offset + 1] = (byte)((value >> 8) & 0xFF);
        }

        private static void WriteInt32(byte[] buffer, int offset, int value)
        {
            buffer[offset] = (byte)(value & 0xFF);
            buffer[offset + 1] = (byte)((value >> 8) & 0xFF);
            buffer[offset + 2] = (byte)((value >> 16) & 0xFF);
            buffer[offset + 3] = (byte)((value >> 24) & 0xFF);
        }
    }
}
