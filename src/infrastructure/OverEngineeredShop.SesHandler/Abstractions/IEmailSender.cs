using OverEngineeredShop.SesHandler.Models;

namespace OverEngineeredShop.SesHandler.Abstractions;

public interface IEmailSender
{
    Task SendAsync
    (
        EmailParams @params,
        CancellationToken cancellationToken
    );
}
