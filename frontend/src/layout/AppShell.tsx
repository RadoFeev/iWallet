import { Link, Outlet } from "react-router-dom";
import type { Role } from "../api/client";

type AppShellProps = {
  roles: Role[];
};

const navItems = [
  { to: "/", label: "Dashboard", roles: ["Customer", "Admin", "Support"] },
  { to: "/wallets", label: "Wallets", roles: ["Customer", "Admin", "Support"] },
  { to: "/transactions", label: "Transactions", roles: ["Customer", "Admin", "Support"] },
  { to: "/beneficiaries", label: "Beneficiaries", roles: ["Customer"] },
  { to: "/notifications", label: "Notifications", roles: ["Customer", "Admin", "Support"] },
  { to: "/support", label: "Support Tickets", roles: ["Customer", "Admin", "Support"] },
  { to: "/admin", label: "Admin Console", roles: ["Admin", "Support"] },
  { to: "/fraud-reviews", label: "Fraud Queue", roles: ["Admin", "Support"] },
  { to: "/audit-logs", label: "Audit Logs", roles: ["Admin", "Support"] },
  { to: "/reports", label: "Reports", roles: ["Admin", "Support"] },
  { to: "/feature-flags", label: "Feature Flags", roles: ["Admin"] },
];

export function AppShell({ roles }: AppShellProps) {
  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div>
          <p className="brand-kicker">Fintech Wallet Platform</p>
          <h1>Operations Console</h1>
        </div>
        <nav>
          {navItems
            .filter((item) => item.roles.some((role) => roles.includes(role as Role)))
            .map((item) => (
              <Link key={item.to} to={item.to}>
                {item.label}
              </Link>
            ))}
        </nav>
      </aside>
      <main className="content">
        <Outlet />
      </main>
    </div>
  );
}
