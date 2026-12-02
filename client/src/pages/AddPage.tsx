import { BulkGenerator } from "../components/BulkGenerator";
import { TransactionForm } from "../components/TransactionForm";
import styles from "./AddPage.module.css";

export function AddPage() {
  return (
    <div>
      <h2>Transaction Simulator</h2>
      <div className={styles.panels}>
        <TransactionForm />
        <BulkGenerator />
      </div>
    </div>
  );
}
