import { type Deck } from "../hooks/getDeck";
let currentDeck: number[] = [];
let pendingCardsQueue: number[] = [];

export function initializeDeck(deck: Deck) {
  currentDeck = [...deck.availableEntities];
  pendingCardsQueue = [...deck.poolEntities];
}

export function getDeck() {
  return currentDeck;
}

export function getCardId(slotId: number): number | undefined {
  return currentDeck[slotId];
}

export function useEntity(slotId: number): number | undefined {
  if (slotId < 0 || slotId >= currentDeck.length) {
    return undefined;
  }

  const cardId = getCardId(slotId);
  if (cardId === undefined) return undefined;

  currentDeck[slotId] = pendingCardsQueue.shift() ?? 0;
  pendingCardsQueue.push(cardId);

  return cardId;
}
