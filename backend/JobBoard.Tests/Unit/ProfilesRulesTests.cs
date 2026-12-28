using JobBoard.Api.Services;
using JobBoard.Api.Validation;
using SkiaSharp;
using UglyToad.PdfPig.Writer;

namespace JobBoard.Tests.Unit;

public class ProfilesRulesTests
{
    public static byte[] Pdf()
    {
        var pdf = new PdfDocumentBuilder();
        pdf.AddPage(120, 120);
        return pdf.Build();
    }

    public static byte[] ImageBytes(string ext)
    {
        using var bitmap = new SKBitmap(2,2);
        bitmap.Erase(SKColors.Teal);
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(ext switch
        {
            "png" => SKEncodedImageFormat.Png,
            "webp" => SKEncodedImageFormat.Webp,
            _ => SKEncodedImageFormat.Jpeg
        }, 90);
        return data.ToArray();
    }

    [Theory]
    [InlineData("pdf","application/pdf")]
    [InlineData("png","image/png")]
    [InlineData("jpg","image/jpeg")]
    [InlineData("jpeg","image/jpeg")]
    [InlineData("webp","image/webp")]
    public async Task ExactLimitAndContent(string ext,string mime)
    {
        bool pdf = ext == "pdf";
        var bytes = pdf ? Pdf() : ImageBytes(ext);
        var size = pdf ? 5000000 : 2000000;
        var padded = new byte[size];
        bytes.CopyTo(padded,0);
        if (pdf)
        {
            var start = System.Text.Encoding.ASCII.GetString(bytes).LastIndexOf("startxref", StringComparison.Ordinal);
            Array.Fill(padded,(byte)' ',start,size-start);
            bytes[start..].CopyTo(padded,size-bytes.Length+start);
        }
        Task<byte[]> Check(byte[] data,string type) => Upload.ValidateAsync(new MemoryStream(data),"a."+ext,type,pdf);
        Assert.Equal(size,(await Check(padded,mime)).Length);
        Assert.Equal(413,(await Assert.ThrowsAsync<BoardError>(()=>Check(new byte[size+1],mime))).Status);
        await Assert.ThrowsAsync<BoardError>(()=>Check(bytes,"text/plain"));
        await Assert.ThrowsAsync<BoardError>(()=>Check(bytes[..8],mime));
        await Assert.ThrowsAsync<BoardError>(()=>Check([],mime));
    }
}
