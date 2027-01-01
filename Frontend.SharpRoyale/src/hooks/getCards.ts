const API_BASE_URL = "http://localhost:5182";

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

export async function getCards(): Promise<Card[]> {
  const response = await fetch(`${API_BASE_URL}/api/lobby/cards`);
  if (!response.ok) {
    throw new Error(`Failed to fetch cards: ${response.statusText}`);
  }

  return response.json();
}
