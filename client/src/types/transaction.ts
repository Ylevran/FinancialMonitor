export interface Transaction {
  transactionId: string;
  amount: number;
  currency: string;
  status: "Pending" | "Completed" | "Failed";
  utcTimestamp: string;
}

export type StatusFilter = "All" | "Pending" | "Completed" | "Failed";
