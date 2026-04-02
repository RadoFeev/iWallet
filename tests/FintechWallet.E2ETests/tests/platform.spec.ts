import { test, expect } from "@playwright/test";

test("login page renders", async ({ page }) => {
  await page.goto("/login");
  await expect(page.getByText("Sign in to the platform")).toBeVisible();
});

test("dashboard renders seeded metrics", async ({ page }) => {
  await page.goto("/");
  await expect(page.getByText("Wallet overview and operational health")).toBeVisible();
  await expect(page.getByText("Available Balance")).toBeVisible();
});

test("admin routes are present in navigation", async ({ page }) => {
  await page.goto("/");
  await expect(page.getByText("Admin Console")).toBeVisible();
  await expect(page.getByText("Fraud Queue")).toBeVisible();
});
