using System.Net.Http.Json;
using System.Text.Json.Serialization;

const string ollamaUrl = "http://localhost:11434";
const string modelName = "lfm3-audio:2b-q4_K_M";

Console.WriteLine("Local Text-to-Speech using Ollama");
Console.WriteLine("--------------------------------");

Console.Write("Enter text to convert to speech: ");

string? text = Console.ReadLine();

if (string.IsNullOrWhiteSpace(text)) {
    Console.WriteLine("No text was entered.");
    return;
}

string outputFile = Path.GetFullPath($"audio/speech-{Guid.NewGuid():N}.wav");

using HttpClient client = new() {
    BaseAddress = new Uri(ollamaUrl),
    Timeout = TimeSpan.FromMinutes(5)
};

var request = new SpeechRequest(
    modelName,
    text,
    "default",
    "wav");

try {
    Console.WriteLine("\nGenerating speech...");

    using HttpResponseMessage response =
        await client.PostAsJsonAsync(
            "/v1/audio/speech",
            request,
            SpeechJsonContext.Default.SpeechRequest);

    if (!response.IsSuccessStatusCode) {
        string error = await response.Content.ReadAsStringAsync();

        Console.WriteLine(
            $"Ollama returned {(int)response.StatusCode}: {error}");

        return;
    }

    byte[] audio = await response.Content.ReadAsByteArrayAsync();

    // A WAV file should begin with RIFF and contain WAVE.
    bool isWav =
        audio.Length >= 12 &&
        audio.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
        audio.AsSpan(8, 4).SequenceEqual("WAVE"u8);

    if (!isWav) {
        Console.WriteLine(
            "The server did not return a valid WAV file.");

        Console.WriteLine(
            "This Ollama model/runtime may not support TTS " +
            "through the speech endpoint.");

        return;
    }

    await File.WriteAllBytesAsync(outputFile, audio);

    Console.WriteLine("\nSpeech generated successfully!");
    Console.WriteLine($"Saved to: {outputFile}");
} catch (HttpRequestException ex) {
    Console.WriteLine($"Cannot communicate with Ollama: {ex.Message}");
} catch (TaskCanceledException) {
    Console.WriteLine("Speech generation timed out.");
} catch (Exception ex) {
    Console.WriteLine($"Error: {ex.Message}");
}

internal sealed record SpeechRequest(
    string Model,
    string Input,
    string Voice,
    string ResponseFormat);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(SpeechRequest))]
internal partial class SpeechJsonContext : JsonSerializerContext {}
