namespace Facade;

public class SimpleConverter
{
    private readonly VideoConverter _converter;
    private readonly VideoFile[] _files;

    public SimpleConverter(VideoConverter converter, VideoFile[] files)
    {
        _converter = converter;
        _files = files;
    }
    public void Convert(string filename, string format)
    {
        var videoFile = _files.First(f => f.FileName == filename);
        var codec = ResolveCodec(format);
        _converter.Convert(videoFile, codec);
    }

    private Codec ResolveCodec(string format)
    {
        return format.ToLowerInvariant() switch
        {
            "mpeg4" => new MPEG4Codec(),
            "ogg" => new OGGCodec(),
            _ => throw new ArgumentException($"Unsupported format: {format}")
        };
    }
}