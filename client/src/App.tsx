import { BrowserRouter, Navigate, Route, Routes } from "react-router-dom";
import { Layout } from "./components/Layout";
import { AddPage } from "./pages/AddPage";
import { MonitorPage } from "./pages/MonitorPage";

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<Layout />}>
          <Route index element={<Navigate to="/monitor" replace />} />
          <Route path="add" element={<AddPage />} />
          <Route path="monitor" element={<MonitorPage />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}
