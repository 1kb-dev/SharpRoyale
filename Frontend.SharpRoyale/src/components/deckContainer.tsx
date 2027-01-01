import React from "react";
import Card from "./card";
import { getDeck } from "../services/deckService";

interface DeckContainerProps {
  deck: number[];
  onCardPointerDown: (cardId: number, e: React.PointerEvent) => void;
}

const DeckContainer = ({ deck, onCardPointerDown }: DeckContainerProps) => {
  return (
    <div className="deck-container">
      {Object.entries(deck).map(([slotId, cardId]) => (
        <Card cardId={cardId} key={slotId} onPointerDown={(e) => onCardPointerDown(Number(slotId), e)} />
      ))}
    </div>
  );
};

export default DeckContainer;
