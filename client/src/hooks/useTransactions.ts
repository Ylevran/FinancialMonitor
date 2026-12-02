import { useCallback, useMemo, useState } from "react";
import type { StatusFilter, Transaction } from "../types/transaction";

const MAX_ENTRIES = 1000;

export function useTransactions() {
  const [txMap, setTxMap] = useState<Map<string, Transaction>>(
    () => new Map()
  );
  const [filter, setFilter] = useState<StatusFilter>("All");

  const addTransaction = useCallback((tx: Transaction) => {
    setTxMap((prev) => {
      const next = new Map(prev);
      next.set(tx.transactionId, tx);
      if (next.size > MAX_ENTRIES) {
        const firstKey = next.keys().next().value!;
        next.delete(firstKey);
      }
      return next;
    });
  }, []);

  const updateTransaction = useCallback((tx: Transaction) => {
    setTxMap((prev) => {
      const existing = prev.get(tx.transactionId);
      if (!existing) return prev;
      const next = new Map(prev);
      next.set(tx.transactionId, { ...existing, status: tx.status });
      return next;
    });
  }, []);

  const transactions = useMemo(() => {
    const all = Array.from(txMap.values());
    const filtered =
      filter === "All" ? all : all.filter((t) => t.status === filter);
    return filtered.sort(
      (a, b) =>
        new Date(b.utcTimestamp).getTime() - new Date(a.utcTimestamp).getTime()
    );
  }, [txMap, filter]);

  return {
    transactions,
    totalCount: txMap.size,
    filter,
    setFilter,
    addTransaction,
    updateTransaction,
  };
}
