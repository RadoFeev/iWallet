import { ReactNode } from "react";

type DataCardProps = {
  title: string;
  value: string;
  caption: string;
  tone?: "default" | "success" | "warning";
  children?: ReactNode;
};

export function DataCard({ title, value, caption, tone = "default", children }: DataCardProps) {
  return (
    <section className={`data-card data-card-${tone}`}>
      <span className="eyebrow">{title}</span>
      <strong>{value}</strong>
      <p>{caption}</p>
      {children}
    </section>
  );
}
