import { NavLink, Outlet } from "react-router-dom";
import styles from "./Layout.module.css";

export function Layout() {
  return (
    <div className={styles.layout}>
      <nav className={styles.nav}>
        <span className={styles.brand}>Financial Monitor</span>
        <div className={styles.links}>
          <NavLink
            to="/add"
            className={({ isActive }) =>
              isActive ? styles.active : undefined
            }
          >
            Add
          </NavLink>
          <NavLink
            to="/monitor"
            className={({ isActive }) =>
              isActive ? styles.active : undefined
            }
          >
            Monitor
          </NavLink>
        </div>
      </nav>
      <main className={styles.main}>
        <Outlet />
      </main>
    </div>
  );
}
