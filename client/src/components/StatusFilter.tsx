import type { StatusFilter as StatusFilterType } from "../types/transaction";
import styles from "./StatusFilter.module.css";

const OPTIONS: StatusFilterType[] = ["All", "Pending", "Completed", "Failed"];

interface Props {
  value: StatusFilterType;
  onChange: (value: StatusFilterType) => void;
}

export function StatusFilter({ value, onChange }: Props) {
  return (
    <div className={styles.row}>
      {OPTIONS.map((opt) => (
        <button
          key={opt}
          className={`${styles.btn} ${opt === value ? styles.active : ""}`}
          onClick={() => onChange(opt)}
        >
          {opt}
        </button>
      ))}
    </div>
  );
}
