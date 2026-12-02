import { useEffect, useRef, useState } from "react";
import {
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
} from "@microsoft/signalr";
import type { Transaction } from "../types/transaction";

const HUB_URL = (import.meta.env.VITE_API_URL || "http://localhost:5000") + "/monitor";

export function useSignalR(
  onAdded: (tx: Transaction) => void,
  onStatusUpdated: (tx: Transaction) => void
) {
  const [connectionState, setConnectionState] = useState<HubConnectionState>(
    HubConnectionState.Disconnected
  );
  const onAddedRef = useRef(onAdded);
  const onStatusUpdatedRef = useRef(onStatusUpdated);

  onAddedRef.current = onAdded;
  onStatusUpdatedRef.current = onStatusUpdated;

  useEffect(() => {
    const connection = new HubConnectionBuilder()
      .withUrl(HUB_URL)
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build();

    connection.on("TransactionAdded", (tx: Transaction) => {
      onAddedRef.current(tx);
    });

    connection.on("TransactionStatusUpdated", (tx: Transaction) => {
      onStatusUpdatedRef.current(tx);
    });

    connection.onreconnecting(() =>
      setConnectionState(HubConnectionState.Reconnecting)
    );
    connection.onreconnected(() =>
      setConnectionState(HubConnectionState.Connected)
    );
    connection.onclose(() =>
      setConnectionState(HubConnectionState.Disconnected)
    );

    connection
      .start()
      .then(() => setConnectionState(HubConnectionState.Connected))
      .catch(() => setConnectionState(HubConnectionState.Disconnected));

    return () => {
      connection.stop();
    };
  }, []);

  return connectionState;
}
