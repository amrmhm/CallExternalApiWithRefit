using CallExternalApi.Clients.FileStore;
using CallExternalApi.Contract.File;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CallExternalApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FilesController(IFileStoreClient fileStoreClient) : ControllerBase
{
    private readonly IFileStoreClient _fileStoreClient = fileStoreClient;

    [HttpPost("upload")]
    public async Task<IActionResult> Upload ([FromForm] UploadFileRequest request)
    {
        var streamPart = new StreamPart(request.File.OpenReadStream(), request.File.FileName, request.File.ContentType);
        var result = await _fileStoreClient.UploadAsync(streamPart);

        if (!result.IsSuccessful)
            return StatusCode((int)result.StatusCode, result.Error.Content);

        return Created();
    }
    [HttpPost("upload-many")]
    public async Task<IActionResult> UploadMany ([FromForm] UploadManyFileRequest request)
    {
        //var streamParts = new List<StreamPart>();

        //foreach (var file in request.Files.Files)
        //{
        //    var streamPart = new StreamPart(file.OpenReadStream(), file.FileName, file.ContentType);
        //    streamParts.Add(streamPart);
        //}

        //Or Use 
        var streamParts = request.Files.Files.Select(c => new StreamPart(c.OpenReadStream(), c.FileName, c.ContentType));


       var result = await _fileStoreClient.UploadManyAsync(streamParts);
        if (!result.IsSuccessful)
            return StatusCode((int)result.StatusCode, result.Error.Content);

        return Ok(result.Content);
    }
    [HttpGet("download/{fileId}")]
    public async Task<IActionResult> Download ([FromRoute] Guid fileId)
    {
        
       var result = await _fileStoreClient.DownloadAsync(fileId);

        if (!result.IsSuccessful)
            return StatusCode((int)result.StatusCode, result.Error.Content);

        return Ok(result.Content);
    }

    [HttpGet("stream/{fileId}")]
    public async Task<IActionResult> Stream ([FromRoute] Guid fileId)
    {
        
       var result = await _fileStoreClient.StreamAsync(fileId);

        if (!result.IsSuccessful)
            return StatusCode((int)result.StatusCode, result.Error.Content);

        return Ok(result.Content);
    }
}
