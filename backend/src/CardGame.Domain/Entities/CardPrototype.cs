using CardGame.Domain.Enums;

namespace CardGame.Domain.Entities;

public readonly record struct CardPrototype(Rank Rank, Suit Suit);
