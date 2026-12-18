#:package NAudio@3.3.0

using NAudio.Wave;

const string inputPath = @"../audio/ChristineSinclair2BCPlace.wav";
const string outputPath = @"../audio/ChristineSinclair2BCPlace-16k-mono.wav";

var targetFormat = new WaveFormat(16000, 16, 1);

using var source = new WaveFileReader(inputPath);
using var resampler = new MediaFoundationResampler(source, targetFormat)
{
    ResamplerQuality = 60
};

WaveFileWriter.CreateWaveFile(outputPath, resampler);