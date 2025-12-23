namespace CardGame.Api.Contracts.Games;

public sealed class CreateGameRequest
{
    public List<string>? PlayerNames { get; set; }
}