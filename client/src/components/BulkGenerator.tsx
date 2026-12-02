import { useState } from "react";
import { addTransaction } from "../api/transactionApi";
import { CURRENCIES } from "../constants/currencies";
import styles from "./BulkGenerator.module.css";
const BATCH_SIZE = 5;

export function BulkGenerator() {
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

      await Promise.allSettled(batch);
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
