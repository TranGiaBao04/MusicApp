using System;
using NAudio.Dsp;

namespace Group03.MusicPlayerApp.Services.Implementations
{
    /// <summary>
    /// Class ?? thu th?p audio samples và th?c hi?n FFT (Fast Fourier Transform).
    /// Dùng ?? phân tích t?n s? cho visualizer.
    /// </summary>
    public class SampleAggregator
    {
        // FFT Configuration
        private const int FFT_SIZE = 1024; // Phải là lũy thừa của 2 (512, 1024, 2048, etc.)
        private readonly Complex[] fftBuffer;
        private readonly float[] fftResult;
        private int fftBufferPosition = 0;

        // Public properties
        public bool FftCalculated { get; private set; }
        public float[] FftResult => fftResult;

        public SampleAggregator()
        {
            fftBuffer = new Complex[FFT_SIZE];
            fftResult = new float[FFT_SIZE / 2]; // Chỉ cần nửa đầu (do tính đối xứng)
        }

        /// <summary>
        /// Thêm một sample vào buffer và tính FFT khi đủ samples.
        /// </summary>
        public void Add(float sample)
        {
            // Thêm sample vào buffer
            if (fftBufferPosition < fftBuffer.Length)
            {
                fftBuffer[fftBufferPosition].X = sample; // Real part
                fftBuffer[fftBufferPosition].Y = 0;      // Imaginary part
                fftBufferPosition++;
            }

            // Khi đủ samples, tính FFT
            if (fftBufferPosition >= fftBuffer.Length)
            {
                fftBufferPosition = 0;
                PerformFFT();
            }
        }

        /// <summary>
        /// Reset FFT state (gọi khi stop/load bài mới).
        /// </summary>
        public void Reset()
        {
            fftBufferPosition = 0;
            FftCalculated = false;
            Array.Clear(fftBuffer, 0, fftBuffer.Length);
            Array.Clear(fftResult, 0, fftResult.Length);
        }

        /// <summary>
        /// Thực hiện FFT và lưu kết quả vào fftResult.
        /// </summary>
        private void PerformFFT()
        {
            // Apply Hamming window để giảm spectral leakage
            ApplyHammingWindow(fftBuffer);

            // Perform FFT (NAudio.Dsp.FastFourierTransform)
            FastFourierTransform.FFT(true, (int)Math.Log(fftBuffer.Length, 2), fftBuffer);

            // Convert complex numbers to magnitudes
            for (int i = 0; i < fftResult.Length; i++)
            {
                // Magnitude = sqrt(real^2 + imaginary^2)
                float real = fftBuffer[i].X;
                float imaginary = fftBuffer[i].Y;
                float magnitude = (float)Math.Sqrt(real * real + imaginary * imaginary);

                // Normalize và apply log scale để dễ visualization
                fftResult[i] = magnitude / FFT_SIZE;

                // Optional: Apply logarithmic scale (20 * log10)
                // Để tần số thấp (bass) dễ nhìn hơn
                if (fftResult[i] > 0)
                {
                    fftResult[i] = (float)(20 * Math.Log10(fftResult[i] + 1e-10));
                    // Clamp to reasonable range
                    fftResult[i] = Math.Max(0, fftResult[i] + 100); // +100 để shift về dương
                    fftResult[i] = Math.Min(100, fftResult[i]); // Cap ở 100
                }
            }

            FftCalculated = true;
        }

        /// <summary>
        /// Apply Hamming window function để giảm spectral leakage.
        /// </summary>
        private void ApplyHammingWindow(Complex[] buffer)
        {
            for (int i = 0; i < buffer.Length; i++)
            {
                // Hamming window formula: 0.54 - 0.46 * cos(2π * i / N)
                double window = 0.54 - 0.46 * Math.Cos(2 * Math.PI * i / buffer.Length);
                buffer[i].X *= (float)window;
            }
        }
    }
}
