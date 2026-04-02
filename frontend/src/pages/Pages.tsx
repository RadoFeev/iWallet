import { DataCard } from "../components/DataCard";

const metricCards = (
  <>
    <DataCard title="Available Balance" value="$4,250.00" caption="Primary USD wallet" tone="success" />
    <DataCard title="Under Review" value="1" caption="Transactions awaiting fraud review" tone="warning" />
    <DataCard title="Open Tickets" value="3" caption="Customer and operations cases" />
  </>
);

export function LoginPage() {
  return (
    <section className="panel auth-panel">
      <div>
        <p className="eyebrow">Secure Access</p>
        <h2>Sign in to the platform</h2>
        <p>Use seeded demo credentials from the README to explore customer, admin, and support workflows.</p>
      </div>
      <form className="form-grid">
        <label>Email<input defaultValue="customer@fintechwallet.local" /></label>
        <label>Password<input type="password" defaultValue="Customer123!" /></label>
        <button type="button">Sign in</button>
      </form>
    </section>
  );
}

export function RegisterPage() {
  return <section className="panel"><h2>Register</h2><p>Customer onboarding form with strong password and contact validation.</p></section>;
}
export function ForgotPasswordPage() {
  return <section className="panel"><h2>Forgot Password</h2><p>Simulated email recovery workflow for local development.</p></section>;
}
export function ResetPasswordPage() {
  return <section className="panel"><h2>Reset Password</h2><p>Enter the demo reset code and a new password to complete the flow.</p></section>;
}
export function DashboardPage() {
  return <section><header className="page-header"><div><p className="eyebrow">Customer Dashboard</p><h2>Wallet overview and operational health</h2></div></header><div className="card-grid">{metricCards}</div></section>;
}
export function WalletsPage() {
  return <section className="panel"><h2>Wallet Details</h2><p>Multi-wallet balances, statuses, currency support, and activity summaries.</p></section>;
}
export function TransferPage() {
  return <section className="panel"><h2>Transfer Funds</h2><p>Idempotent transfer form with beneficiary lookup, validation, and review indicators.</p></section>;
}
export function DepositPage() {
  return <section className="panel"><h2>Deposit Funds</h2><p>Manual funding entry with idempotency protection and notification hooks.</p></section>;
}
export function WithdrawPage() {
  return <section className="panel"><h2>Withdraw Funds</h2><p>Daily limit checks, frozen wallet messaging, and failure states.</p></section>;
}
export function TransactionsPage() {
  return <section className="panel"><h2>Transaction History</h2><p>Filter, search, sort, and status-tracking views for wallet operations.</p></section>;
}
export function BeneficiariesPage() {
  return <section className="panel"><h2>Beneficiaries</h2><p>Trusted recipients management with saved aliases.</p></section>;
}
export function NotificationsPage() {
  return <section className="panel"><h2>Notification Center</h2><p>In-app alerts for transfers, reviews, and support actions.</p></section>;
}
export function SupportTicketsPage() {
  return <section className="panel"><h2>Support Tickets</h2><p>Create and track customer support cases with assignment visibility.</p></section>;
}
export function AdminDashboardPage() {
  return <section><header className="page-header"><div><p className="eyebrow">Operations</p><h2>Admin Dashboard</h2></div></header><div className="card-grid">{metricCards}</div></section>;
}
export function FraudReviewsPage() {
  return <section className="panel"><h2>Flagged Review Queue</h2><p>Approve, reject, and annotate suspicious transfers with audit notes.</p></section>;
}
export function AuditLogsPage() {
  return <section className="panel"><h2>Audit Log Viewer</h2><p>Correlated events for sensitive platform actions.</p></section>;
}
export function ReportsPage() {
  return <section className="panel"><h2>Reports</h2><p>Date range analytics, CSV export, and transaction performance snapshots.</p></section>;
}
export function FeatureFlagsPage() {
  return <section className="panel"><h2>Feature Flags</h2><p>Operational controls for enabling or disabling platform capabilities.</p></section>;
}
