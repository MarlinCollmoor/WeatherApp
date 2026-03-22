using System.Net;

namespace WeatherAppBackend.Test.Helpers;

public class HttpMessageHandlerMock : HttpMessageHandler
{
    private HttpResponseMessage _response;
    public string LastRequestUri { get; private set; }

    public void SetResponse(HttpResponseMessage response)
    {
        _response = response;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        LastRequestUri = request.RequestUri.AbsoluteUri;
        _response ??= new HttpResponseMessage(HttpStatusCode.OK);
        return Task.FromResult(_response);
    }
}