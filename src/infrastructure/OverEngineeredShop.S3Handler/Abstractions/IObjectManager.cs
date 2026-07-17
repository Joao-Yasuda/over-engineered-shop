using System.Net;
using OverEngineeredShop.S3Handler.Models;

namespace OverEngineeredShop.S3Handler.Abstractions;

public interface IObjectManager
{
    Task<string> GetPreSignedUrlAsync(string objectKey, CancellationToken cancellationToken);
    Task<string> PutObjectAsync(ObjectRegister @object, CancellationToken cancellationToken);
    Task<HttpStatusCode> DeleteObjectAsync(string objectKey, CancellationToken cancellationToken);
}
