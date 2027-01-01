import { HubConnectionState } from "@microsoft/signalr";
import { connection } from "../services/WSconnection";

export async function getWholeDeck(): Promise<Deck> {
  if (connection?.state !== HubConnectionState.Connected) {
    throw new Error("SignalR connection is not established.");
  }

  const deck = await connection.invoke<Deck>("GetPlayerDeck");
  if (!deck) {
    throw new Error("Failed to fetch entities.");
  }
  console.log("Fetched deck:", deck);
  return deck;
}

export interface Deck {
  availableEntities: number[];
  poolEntities: number[];
}
