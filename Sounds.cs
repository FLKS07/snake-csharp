using NAudio.Wave;
static class Sounds
{
    public static void PlayClip(string soundFilePath)
    {
        Task.Run(() =>
        {
            using (var audioFileReader = new AudioFileReader(soundFilePath))
            using (var waveOutEvent = new WaveOutEvent())
            {
                waveOutEvent.Init(audioFileReader);
                waveOutEvent.Play(); // Play the audio asynchronously

                while (waveOutEvent.PlaybackState == PlaybackState.Playing)
                {
                    // Busy-wait or handle other background tasks here if needed
                    Task.Delay(100).Wait(); // Small delay to prevent CPU overuse
                }
            }
        });
    }

    public static void PlayMusic(string musicFilePath)
    {
        Task.Run(() =>
        {

            while (true)
            {
                using (var audioFileReader = new AudioFileReader(musicFilePath))
                using (var waveOutEvent = new WaveOutEvent())
                {
                    waveOutEvent.Init(audioFileReader);
                    waveOutEvent.Play(); // Play the audio asynchronously

                    while (waveOutEvent.PlaybackState == PlaybackState.Playing)
                    {
                        // Busy-wait or handle other background tasks here if needed
                        Task.Delay(100).Wait(); // Small delay to prevent CPU overuse
                    }
                }
            }
        });
    }
}