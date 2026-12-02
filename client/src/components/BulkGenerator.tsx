import { useState } from "react";
import { addTransaction } from "../api/transactionApi";
import type { Transaction } from "../types/transaction";
import styles from "./BulkGenerator.module.css";

const CURRENCIES = ["USD", "EUR", "GBP", "JPY", "CHF"];
const BATCH_SIZE = 5;

interface Props {
  onCreated: (tx: Transaction) => void;
}

export function BulkGenerator({ onCreated }: Props) {
  const [count, setCount] = useState(10);
  const [progress, setProgress] = useState<number | null>(null);

  const generate = async () => {
    setProgress(0);
    let done = 0;

    for (let i = 0; i < count; i += BATCH_SIZE) {
      const batch = Array.from(
        { length: Math.min(BATCH_SIZE, count - i) },
        () => {
          const amount = Math.round((Math.random() * 9999 + 1) * 100) / 100;
          const currency =
            CURRENCIES[Math.floor(Math.random() * CURRENCIES.length)];
          return addTransaction(amount, currency);
        }
      );

      const results = await Promise.allSettled(batch);
      for (const r of results) {
        if (r.status === "fulfilled") onCreated(r.value);
      }
      done += batch.length;
      setProgress(done);
    }

    setProgress(null);
  };

  return (
    <div className={styles.container}>
      <h3>Bulk Generate</h3>
      <div className={styles.row}>
        <label>
          Count (1-100)
          <input
            type="number"
            min={1}
            max={100}
            value={count}
            onChange={(e) =>
              setCount(Math.min(100, Math.max(1, Number(e.target.value))))
            }
          />
        </label>
        <button onClick={generate} disabled={progress !== null}>
          {progress !== null ? `${progress}/${count}` : "Generate"}
        </button>
      </div>
    </div>
  );
}
