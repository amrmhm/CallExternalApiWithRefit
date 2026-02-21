namespace CallExternalApi.Contract.File;

public record UploadManyFileRequest(
    IFormCollection Files
    );
