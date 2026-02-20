using System.Net;

namespace GameShop.WebApi.Common.Exceptions.Base;

public class InternalErrorApiException : BaseApiException
{
    public override HttpStatusCode StatusCode => HttpStatusCode.InternalServerError;

    public override string ErrorCode => "INTERNAL_SERVER_EXCEPTION";

    /// <summary>
    ///     Инициализирует новый экземпляр <see cref="InternalErrorApiException" />.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <param name="innerException">Вложенное исключение (если есть).</param>
    public InternalErrorApiException(string? message = null, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}