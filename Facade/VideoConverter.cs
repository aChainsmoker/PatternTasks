namespace Facade;

public class VideoConverter
{
    public void Convert(VideoFile file, Codec codec)
    {
        file.Codec = codec;
    }
}