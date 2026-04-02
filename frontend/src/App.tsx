import { Navigate, Route, Routes } from "react-router-dom";
import { demoUser } from "./api/client";
import { AppShell } from "./layout/AppShell";
import {
  AdminDashboardPage,
  AuditLogsPage,
  BeneficiariesPage,
  DashboardPage,
  DepositPage,
  FeatureFlagsPage,
  ForgotPasswordPage,
  FraudReviewsPage,
  LoginPage,
  NotificationsPage,
  RegisterPage,
  ReportsPage,
  ResetPasswordPage,
  SupportTicketsPage,
  TransactionsPage,
  TransferPage,
  WalletsPage,
  WithdrawPage,
} from "./pages/Pages";

export default function App() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route path="/register" element={<RegisterPage />} />
      <Route path="/forgot-password" element={<ForgotPasswordPage />} />
      <Route path="/reset-password" element={<ResetPasswordPage />} />
      <Route element={<AppShell roles={demoUser.roles} />}>
        <Route path="/" element={<DashboardPage />} />
        <Route path="/wallets" element={<WalletsPage />} />
        <Route path="/transfer" element={<TransferPage />} />
        <Route path="/deposit" element={<DepositPage />} />
        <Route path="/withdraw" element={<WithdrawPage />} />
        <Route path="/transactions" element={<TransactionsPage />} />
        <Route path="/beneficiaries" element={<BeneficiariesPage />} />
        <Route path="/notifications" element={<NotificationsPage />} />
        <Route path="/support" element={<SupportTicketsPage />} />
        <Route path="/admin" element={<AdminDashboardPage />} />
        <Route path="/fraud-reviews" element={<FraudReviewsPage />} />
        <Route path="/audit-logs" element={<AuditLogsPage />} />
        <Route path="/reports" element={<ReportsPage />} />
        <Route path="/feature-flags" element={<FeatureFlagsPage />} />
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}
