namespace CurrencyExchange.Server;

public sealed class ServerOptions
{
    public int Port { get; set; } = 5555;
    public string BindAddress { get; set; } = "0.0.0.0";
}
