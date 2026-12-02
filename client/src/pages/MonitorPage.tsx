import { HubConnectionState } from "@microsoft/signalr";
import { useSignalR } from "../hooks/useSignalR";
import { useTransactions } from "../hooks/useTransactions";
import { StatusFilter } from "../components/StatusFilter";
import { TransactionGrid } from "../components/TransactionGrid";
import styles from "./MonitorPage.module.css";

const stateLabel: Record<HubConnectionState, string> = {
  [HubConnectionState.Connected]: "Connected",
  [HubConnectionState.Connecting]: "Connecting...",
  [HubConnectionState.Disconnected]: "Disconnected",
  [HubConnectionState.Disconnecting]: "Disconnecting...",
  [HubConnectionState.Reconnecting]: "Reconnecting...",
};

const stateColor: Record<HubConnectionState, string> = {
  [HubConnectionState.Connected]: "#059669",
  [HubConnectionState.Connecting]: "#d97706",
  [HubConnectionState.Disconnected]: "#dc2626",
  [HubConnectionState.Disconnecting]: "#dc2626",
  [HubConnectionState.Reconnecting]: "#d97706",
};

export function MonitorPage() {
  const {
    transactions,
    totalCount,
    filter,
    setFilter,
    addTransaction,
    updateTransaction,
  } = useTransactions();

  const connectionState = useSignalR(addTransaction, updateTransaction);

  return (
    <div>
      <div className={styles.header}>
        <h2>Live Dashboard</h2>
        <div className={styles.meta}>
          <span
            className={styles.dot}
            style={{ background: stateColor[connectionState] }}
          />
          <span>{stateLabel[connectionState]}</span>
          <span className={styles.count}>{totalCount} transactions</span>
        </div>
      </div>
      <StatusFilter value={filter} onChange={setFilter} />
      <TransactionGrid transactions={transactions} />
    </div>
  );
}
