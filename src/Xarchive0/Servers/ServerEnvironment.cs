namespace Xarchive0.Servers;

public enum ServerEnvironment
{
    /// <summary>
    /// Production API
    /// </summary>
    Production,
}

public static class ServerEnvironmentExtensions
{
    extension(ServerEnvironment)
    {
        public static ServerEnvironment Default() => ServerEnvironment.Production;
    }
}
