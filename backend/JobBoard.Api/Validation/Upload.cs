using JobBoard.Api.Services;
using SkiaSharp;
using UglyToad.PdfPig;

namespace JobBoard.Api.Validation;

public static class Upload
{
    public static string Mime(string key) => Path.GetExtension(key).ToLowerInvariant() switch
    {
        ".pdf" => "application/pdf",
        ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".webp" => "image/webp",
        _ => throw Invalid()
    };

    private static BoardError Invalid() => new(400,"invalid_file","Choose a valid file of the indicated type.");

    public static async Task<byte[]> ValidateAsync(Stream stream, string name, string mime, bool pdf)
    {
        if (Mime(name) != mime || pdf != (mime == "application/pdf")) throw Invalid();
        var limit = pdf ? 5000000 : 2000000;
        using var data = new MemoryStream();
        var block = new byte[65536];
        int read;
        while ((read = await stream.ReadAsync(block)) > 0)
        {
            if (data.Length + read > limit) throw new BoardError(413,"too_large","File exceeds the size limit.");
            data.Write(block,0,read);
        }
        var bytes = data.ToArray();
        if (bytes.Length == 0) throw Invalid();
        try
        {
            if (pdf)
            {
                if (!bytes.AsSpan().StartsWith("%PDF-"u8) || bytes.AsSpan(Math.Max(0,bytes.Length-1024)).IndexOf("%%EOF"u8) < 0)
                    throw Invalid();
                using var document = PdfDocument.Open(bytes,new ParsingOptions { UseLenientParsing=false });
                if (document.IsEncrypted || document.NumberOfPages < 1) throw Invalid();
                foreach (var page in document.GetPages()) _ = page.Width;
            }
            else
            {
                using var buffer = SKData.CreateCopy(bytes);
                using var codec = SKCodec.Create(buffer);
                if (codec == null || codec.Info.Width is < 1 or > 4096 || codec.Info.Height is < 1 or > 4096 ||
                    codec.FrameCount > 1) throw Invalid();
                var detected = codec.EncodedFormat switch
                {
                    SKEncodedImageFormat.Png => "image/png",
                    SKEncodedImageFormat.Jpeg => "image/jpeg",
                    SKEncodedImageFormat.Webp => "image/webp",
                    _ => throw Invalid()
                };
                if (detected != mime) throw Invalid();
                using var bitmap = new SKBitmap(codec.Info.Width,codec.Info.Height);
                if (codec.GetPixels(bitmap.Info,bitmap.GetPixels()) != SKCodecResult.Success) throw Invalid();
            }
        }
        catch (Exception ex) when (ex is not OutOfMemoryException) { throw Invalid(); }
        return bytes;
    }
}
