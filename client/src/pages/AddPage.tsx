import { useState } from "react";
import { BulkGenerator } from "../components/BulkGenerator";
import { TransactionForm } from "../components/TransactionForm";
import type { Transaction } from "../types/transaction";
import styles from "./AddPage.module.css";
import { StatusBadge } from "../components/StatusBadge";

export function AddPage() {
  const [recent, setRecent] = useState<Transaction[]>([]);

  const handleCreated = (tx: Transaction) => {
    setRecent((prev) => [tx, ...prev].slice(0, 20));
  };

  return (
    <div>
      <h2>Transaction Simulator</h2>
      <div className={styles.panels}>
        <TransactionForm onCreated={handleCreated} />
        <BulkGenerator onCreated={handleCreated} />
      </div>

      {recent.length > 0 && (
        <div className={styles.recent}>
          <h3>Recently Created</h3>
          <ul className={styles.list}>
            {recent.map((tx) => (
              <li key={tx.transactionId}>
                <span className={styles.id}>
                  {tx.transactionId.slice(0, 8)}
                </span>
                <span>
                  {tx.amount.toFixed(2)} {tx.currency}
                </span>
                <StatusBadge status={tx.status} />
              </li>
            ))}
          </ul>
        </div>
      )}
    </div>
  );
}
