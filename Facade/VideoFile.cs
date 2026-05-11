namespace Facade;

public class VideoFile
{
    public string FileName { get; set; }
    public Codec Codec { get; set; } = null!;

    public VideoFile(string fileName)
    {
        FileName = fileName;
    }
}