using CallExternalApi.Contract.File;

namespace CallExternalApi.Clients.FileStore;

public interface IFileStoreClient
{
    //[Multipart]
    //[Post("/api/Files/upload")]
    //Task UploadAsync([AliasAs("file")] StreamPart streamPart);

    [Multipart]
    [Post("/api/Files/upload")]
    Task<ApiResponse<object>> UploadAsync([AliasAs("file")] StreamPart streamPart);

    //[Multipart]
    //[Post("/api/Files/upload-many")]
    //Task<IEnumerable<Guid>> UploadManyAsync([AliasAs("files")] IEnumerable<StreamPart> streamParts);

    [Multipart]
    [Post("/api/Files/upload-many")]
    Task<ApiResponse<IEnumerable<Guid>>> UploadManyAsync([AliasAs("files")] IEnumerable<StreamPart> streamParts);

    //[Get("/api/Files/download/{id}")]
    //Task<Stream> DownloadAsync([AliasAs("id")] Guid fileId);

    [Get("/api/Files/download/{id}")]
    Task<ApiResponse<Stream>> DownloadAsync([AliasAs("id")] Guid fileId);

    //[Get("/api/Files/stream/{id}")]
    //Task<Stream> StreamAsync([AliasAs("id")] Guid fileId);

    [Get("/api/Files/stream/{id}")]
    Task<ApiResponse<Stream>> StreamAsync([AliasAs("id")] Guid fileId);
}
