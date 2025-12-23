// Visual card tile for a player's hand.
import type { CardResponse } from "../../../api/types";

const suitSymbol = (suit: string) => {
    switch (suit.toLowerCase()) {
      case "spades": return "♠";
      case "hearts": return "♥";
      case "diamonds": return "♦";
      case "clubs": return "♣";
      default: return suit;
    }
  };
  
const rankShort = (rank: string) => {
  const r = rank.toLowerCase();
  if (r === "ace") return "A";
  if (r === "king") return "K";
  if (r === "queen") return "Q";
  if (r === "jack") return "J";
  if (r === "ten") return "10";
  if (r === "nine") return "9";
  if (r === "eight") return "8";
  if (r === "seven") return "7";
  if (r === "six") return "6";
  if (r === "five") return "5";
  if (r === "four") return "4";
  if (r === "three") return "3";
  if (r === "two") return "2";
  return rank;
};

export function CardTile({ card }: { card: CardResponse }) {
  const isRed = ["hearts", "diamonds"].includes(card.suit.toLowerCase());
  return (
    <div className={`cg-card ${isRed ? "red" : ""}`}>
      <div className="cg-card-top">
        <span className="cg-rank">{rankShort(card.rank)}</span>
        <span className="cg-suit">{suitSymbol(card.suit)}</span>
      </div>
      <div className="cg-card-mid">{suitSymbol(card.suit)}</div>
      <div className="cg-card-foot">Deck {card.deckId} v={card.value}</div>
    </div>
  );
}
