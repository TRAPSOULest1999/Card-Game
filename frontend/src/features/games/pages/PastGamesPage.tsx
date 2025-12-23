// Page container for the historical games list.
import { Link } from "react-router-dom";
import { PastGamesList } from "../components/PastGamesList";

export function PastGamesPage() {
  return (
    <div className="app">
      <div className="topbar">
        <Link to="/" className="cg-link">
          {"<- Back"}
        </Link>
      </div>

      <h1>Past Games</h1>
      <PastGamesList />
    </div>
  );
}
