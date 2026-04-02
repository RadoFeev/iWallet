import axios from "axios";

export const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? "http://localhost:8080",
});

apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem("access_token");
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }

  return config;
});

export type Role = "Customer" | "Admin" | "Support";

export const demoUser = {
  name: "Olivia Carter",
  roles: ["Customer"] as Role[],
};
