import { getCards } from "../hooks/getCards";

export interface Card {
  cardId: number;
  name: string;
  imageId: number;
  entities: number[];
  elixirCost: number;
  width: number;
  height: number;
  restrictedDeployment: boolean;
}

export const CARD_DATA: Record<number, Card> = {};

export async function assignCardData(): Promise<void> {
  try {
    const cards = await getCards();
    cards.forEach((card) => {
      CARD_DATA[card.cardId] = card;
    });
  } catch (error) {
    console.error("Error fetching card data:", error);
  }
}
