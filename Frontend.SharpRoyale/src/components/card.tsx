import React from "react";
import { CARD_DATA } from "../game/CardData";
import { getEntitySprite } from "../game/spriteHandler";

interface CardProps {
  cardId: number;
  onPointerDown: (e: React.PointerEvent) => void;
}

const Card = ({ cardId, onPointerDown }: CardProps) => {
  const card = CARD_DATA[cardId];
  const spritePath = getEntitySprite(card?.imageId ?? -1);

  // Card and entity metadata are fetched at startup; skip until they have arrived.
  if (!card) return null;

  return (
    <div className="card" onPointerDown={onPointerDown}>
      <img className="entity-shape" src={spritePath} alt={card.name} draggable={false} />
    </div>
  );
};

export default Card;
