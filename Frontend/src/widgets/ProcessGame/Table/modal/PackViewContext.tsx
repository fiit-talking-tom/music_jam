import { createContext, type ReactNode, useContext } from "react";
import type { PackView } from "@/widgets/ProcessGame/Table/modal/usePackView.ts";

const PackViewContext = createContext<PackView | null>(null);

export const PackViewProvider = ({ view, children }: { view: PackView; children: ReactNode }) => (
  <PackViewContext.Provider value={view}>{children}</PackViewContext.Provider>
);

export const usePackViewContext = () => {
  const ctx = useContext(PackViewContext);
  if (!ctx) throw new Error("Нужен PackViewProvider");
  return ctx;
};