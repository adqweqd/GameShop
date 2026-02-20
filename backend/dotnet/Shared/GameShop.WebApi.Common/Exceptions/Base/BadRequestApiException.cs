using System.Net;

namespace GameShop.WebApi.Common.Exceptions.Base;

public class BadRequestApiException : BaseApiException
{
    public override HttpStatusCode StatusCode => HttpStatusCode.BadRequest;

    public override string ErrorCode => "BAD_REQUEST";

    /// <summary>
    ///     Инициализирует новый экземпляр <see cref="BadRequestApiException" />.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <param name="innerException">Вложенное исключение (если есть).</param>
    public BadRequestApiException(string? message = null, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}