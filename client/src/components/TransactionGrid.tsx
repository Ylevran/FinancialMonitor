import React from "react";
import type { Transaction } from "../types/transaction";
import { StatusBadge } from "./StatusBadge";
import styles from "./TransactionGrid.module.css";

interface Props {
  transactions: Transaction[];
}

export const TransactionGrid = React.memo(function TransactionGrid({
  transactions,
}: Props) {
  return (
    <div className={styles.wrapper}>
      <table className={styles.table}>
        <thead>
          <tr>
            <th>ID</th>
            <th>Amount</th>
            <th>Currency</th>
            <th>Status</th>
            <th>Timestamp</th>
          </tr>
        </thead>
        <tbody>
          {transactions.map((tx) => (
            <tr key={tx.transactionId}>
              <td title={tx.transactionId}>
                {tx.transactionId.slice(0, 8)}...
              </td>
              <td>{tx.amount.toFixed(2)}</td>
              <td>{tx.currency}</td>
              <td>
                <StatusBadge status={tx.status} />
              </td>
              <td>{new Date(tx.utcTimestamp).toLocaleTimeString()}</td>
            </tr>
          ))}
          {transactions.length === 0 && (
            <tr>
              <td colSpan={5} className={styles.empty}>
                No transactions
              </td>
            </tr>
          )}
        </tbody>
      </table>
    </div>
  );
});
