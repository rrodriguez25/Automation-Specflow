using AngusHttpTest.Authentication.Handler;

namespace AngusHttpTest.API.APIHandler
{
    public interface IApiModel
    {
        string ApiName { get; }
        string? RootUrl { get; }
        EntryPoint Auth { get; }
    }
}
