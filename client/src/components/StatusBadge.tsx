import type { Transaction } from "../types/transaction";
import styles from "./StatusBadge.module.css";

const statusClass: Record<Transaction["status"], string> = {
  Pending: styles.pending,
  Completed: styles.completed,
  Failed: styles.failed,
};

export function StatusBadge({ status }: { status: Transaction["status"] }) {
  return (
    <span className={`${styles.badge} ${statusClass[status]}`}>{status}</span>
  );
}
