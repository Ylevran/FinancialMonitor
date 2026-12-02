import { useState } from "react";
import { addTransaction } from "../api/transactionApi";
import type { Transaction } from "../types/transaction";
import styles from "./TransactionForm.module.css";

interface Props {
  onCreated: (tx: Transaction) => void;
}

export function TransactionForm({ onCreated }: Props) {
  const [amount, setAmount] = useState("100");
  const [currency, setCurrency] = useState("USD");
  const [submitting, setSubmitting] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    try {
      const tx = await addTransaction(Number(amount), currency);
      onCreated(tx);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <form className={styles.form} onSubmit={handleSubmit}>
      <h3>Add Transaction</h3>
      <label>
        Amount
        <input
          type="number"
          step="0.01"
          value={amount}
          onChange={(e) => setAmount(e.target.value)}
          required
        />
      </label>
      <label>
        Currency
        <input
          type="text"
          value={currency}
          onChange={(e) => setCurrency(e.target.value)}
          required
        />
      </label>
      <button type="submit" disabled={submitting}>
        {submitting ? "Submitting..." : "Submit"}
      </button>
    </form>
  );
}
