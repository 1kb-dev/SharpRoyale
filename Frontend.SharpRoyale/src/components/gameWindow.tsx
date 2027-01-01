import { useState, useEffect, useRef, use } from "react";
import { connectToMatch } from "../services/WSconnection";
import { sendSpawnAction } from "../services/gameRequests";
import { renderFrame, setupCanvasResolution, TILE_COLS, TILE_ROWS } from "../game/renderer";
import { applyMatchEvent } from "../services/gameEvents";
import DeckContainer from "./deckContainer";
import { getCardId, getDeck, initializeDeck, useEntity } from "../services/deckService";
import { gameState } from "../game/gameState";
import { preloadAllSprites } from "../game/spriteHandler";
import { updateAllProjectiles } from "../game/Projectile";
import { getWholeDeck } from "../hooks/getDeck";

interface GameWindowProps {
  matchId: number | null;
  setMatchId: React.Dispatch<React.SetStateAction<number | null>>;
}

let eventSource: EventSource | null = null;
let autoJoin: Boolean = true;

const GameWindow = ({ matchId, setMatchId }: GameWindowProps) => {
  const [matchStatus, setMatchStatus] = useState("");
  const [isJoining, setIsJoining] = useState(false);
  const [winnerId, setWinnerId] = useState<number | null>(null);
  const canvasRef = useRef<HTMLCanvasElement>(null);
  const activeCard = useRef<number | null>(null);
  const previewTile = useRef<{ x: number; y: number; valid: boolean } | null>(null);

  const [deck, setDeck] = useState<number[] | null>(null);

  useEffect(() => {
    if (autoJoin) {
      autoJoin = false;
      handleJoinMatchClick(setMatchId, setMatchStatus, setIsJoining);
    }
  }, []);

  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas) return;
    const ctx = canvas.getContext("2d");
    if (!ctx) return;

    setupCanvasResolution(canvas);
    const observer = new ResizeObserver(() => setupCanvasResolution(canvas));
    observer.observe(canvas);

    let frameId: number;
    let cancelled = false;

    const start = async () => {
      await preloadAllSprites();
      if (cancelled) return;

      const loop = () => {
        if (cancelled) return;
        updateAllProjectiles(gameState.projectiles);
        renderFrame(ctx, activeCard.current, previewTile.current);
        frameId = requestAnimationFrame(loop);
      };
      frameId = requestAnimationFrame(loop);
    };

    start();

    return () => {
      cancelled = true;
      cancelAnimationFrame(frameId);
      observer.disconnect();
    };
  }, []);

  useEffect(() => {
    if (matchId == null) return;

    let cancelled = false;
    let cleanup: (() => void) | undefined;

    async function start(id: NonNullable<typeof matchId>) {
      cleanup = connectToMatch(
        id,
        (event) => {
          void applyMatchEvent(event, setWinnerId);
        },
        async () => {
          const deck = await getWholeDeck();
          if (cancelled) return;

          if (deck.availableEntities.length > 0) {
            initializeDeck(deck);
            setDeck([...getDeck()]);
          }
        },
      );
    }

    void start(matchId);

    return () => {
      cancelled = true;
      cleanup?.();
    };
  }, [matchId]);

  const onPointerMove = (e: PointerEvent) => {
    const canvas = canvasRef.current;
    if (!canvas || activeCard.current == null) return;

    const rect = canvas.getBoundingClientRect();
    const x = e.clientX - rect.left;
    const y = e.clientY - rect.top;

    const gridX = Math.floor((x / rect.width) * TILE_COLS) + 0.5;
    const gridY = Math.floor((y / rect.height) * TILE_ROWS) + 0.5;

    previewTile.current = {
      x: gridX,
      y: gridY,
      valid: true, // TODO: Implement placement validation logic
    };
  };

  const onPointerUp = () => {
    window.removeEventListener("pointermove", onPointerMove);

    if (gameState.winnerId !== null) return;

    if (previewTile.current?.valid && activeCard.current != null) {
      let cardId = getCardId(activeCard.current);
      if (cardId == null) {
        console.error("Invalid card ID:", activeCard.current);
        return;
      }

      let spawnY = previewTile.current.y;
      if (gameState.isMirrored) {
        spawnY = TILE_ROWS - spawnY;
      }

      useEntity(activeCard.current);
      sendSpawnAction("Spawn", {
        cardId: cardId,
        Position: { x: previewTile.current.x, y: spawnY },
      });
      setDeck([...getDeck()]);
      console.info("Spawn action sent for cardId:", cardId, "at position:", previewTile.current);
    }

    activeCard.current = null;
    previewTile.current = null;
  };

  const handleCardPointerDown = (cardId: number, e: React.PointerEvent) => {
    if (gameState.winnerId !== null) return;

    console.log("pointer down", cardId);
    e.currentTarget.setPointerCapture(e.pointerId);
    activeCard.current = cardId;
    window.addEventListener("pointermove", onPointerMove);
    window.addEventListener("pointerup", onPointerUp, { once: true });
  };

  return (
    <div className="game-window" onDragStart={(e) => e.preventDefault()}>
      <canvas ref={canvasRef} draggable={false} />
      {matchId === null && <p>{matchStatus}</p>}
      {matchId === null && (
        <button
          disabled={isJoining}
          className="join-match-button"
          onClick={() => handleJoinMatchClick(setMatchId, setMatchStatus, setIsJoining)}
        >
          Join Before Its Too Late!!!
        </button>
      )}
      {deck && <DeckContainer deck={deck} onCardPointerDown={handleCardPointerDown} />}
      {winnerId !== null && (
        <div className={`game-result ${winnerId === gameState.playerId ? "game-result--win" : "game-result--lose"}`}>
          <h1>{winnerId === gameState.playerId ? "Victory!" : "Defeat"}</h1>
        </div>
      )}
    </div>
  );
};

function handleJoinMatchClick(
  setMatchId: React.Dispatch<React.SetStateAction<number | null>>,
  setMatchStatus: React.Dispatch<React.SetStateAction<string>>,
  setIsJoining: React.Dispatch<React.SetStateAction<boolean>>,
) {
  setIsJoining(true);
  eventSource = new EventSource(`http://localhost:5182/api/lobby/stream/join`, {
    withCredentials: true,
  });
  eventSource.onmessage = (event) => {
    const data = JSON.parse(event.data);
    if (data.matchId) {
      setMatchId(data.matchId);
      setMatchStatus("Found Match!!! joining: " + data.matchId + "...");
      eventSource?.close();
    }
  };
}

export default GameWindow;
