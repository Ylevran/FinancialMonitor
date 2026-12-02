import type { Transaction } from "../types/transaction";

const BASE_URL = import.meta.env.VITE_API_URL || "http://localhost:5000";

export async function addTransaction(
  amount: number,
  currency: string
): Promise<Transaction> {
  const res = await fetch(`${BASE_URL}/api/transactions/add`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ amount, currency }),
  });
  if (!res.ok) throw new Error(`Request failed: ${res.status}`);
  return res.json();
}
