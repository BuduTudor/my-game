namespace MyGame.Api.Options
{
    public class StorageOptions
    {
        public string Path { get; set; } = "/usr/mygame/packages/";
        public string FfProbePath { get; set; } = "/usr/bin/ffmpeg/ffprobe";
    }
}
