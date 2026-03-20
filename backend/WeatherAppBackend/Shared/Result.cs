namespace WeatherAppBackend.Shared;

public abstract record Result<T>;

public record Success<T>(T? Data) : Result<T>;
public record NotFound<T>(string Message) : Result<T>;
public record BadRequest<T>(string Message) : Result<T>;
public record ExternalServiceError<T>(string Message) : Result<T>;
public record InternalError<T>(string Message) : Result<T>;