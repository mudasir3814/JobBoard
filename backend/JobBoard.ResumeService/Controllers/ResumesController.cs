using Microsoft.AspNetCore.Mvc;
using ResumeService.Storage;
using UglyToad.PdfPig;

namespace ResumeService.Controllers;

[ApiController,Route("internal/v1/resumes")]
public class ResumesController(EncryptedResumeStore store):ControllerBase
{
    [HttpPut("{key}"),Consumes("application/pdf"),RequestSizeLimit(5000000)]
    public async Task<IActionResult> Put(string key,CancellationToken ct)
    {
        if(!EncryptedResumeStore.Valid(key)) return BadRequest();
        if(Request.ContentType!="application/pdf") return StatusCode(415);
        using var stream=new MemoryStream();
        try { await Request.Body.CopyToAsync(stream,ct); }
        catch(BadHttpRequestException ex) { return StatusCode(ex.StatusCode); }
        byte[] bytes=stream.ToArray();
        if(!bytes.AsSpan().StartsWith("%PDF-"u8) ||
            bytes.AsSpan(Math.Max(0,bytes.Length-1024)).IndexOf("%%EOF"u8)<0) return BadRequest();
        try
        {
            using var document=PdfDocument.Open(bytes,new ParsingOptions{UseLenientParsing=false});
            if(document.IsEncrypted || document.NumberOfPages<1) return BadRequest();
            foreach(var page in document.GetPages()) _=page.Width;
        }
        catch(Exception ex) when(ex is not OutOfMemoryException) { return BadRequest(); }
        return StatusCode(store.Put(key,bytes));
    }

    [HttpGet("{key}")]
    public IActionResult Read(string key)
    {
        if(!EncryptedResumeStore.Valid(key)) return BadRequest();
        return store.Read(key) is {} bytes ? File(bytes,"application/pdf") : NotFound();
    }

    [HttpDelete("{key}")]
    public IActionResult Remove(string key)
    {
        if(!EncryptedResumeStore.Valid(key)) return BadRequest();
        store.Delete(key);
        return NoContent();
    }

    [HttpGet]
    public IActionResult List([FromQuery]DateTimeOffset before,[FromQuery]string? cursor)
    {
        if(cursor!=null && !EncryptedResumeStore.Valid(cursor)) return BadRequest();
        var keys=store.Page(before,cursor);
        return Ok(new { keys, next=keys.Length==100?keys[^1]:null });
    }
}
