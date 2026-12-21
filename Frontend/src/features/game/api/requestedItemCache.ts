import type { QueryClient } from "@tanstack/react-query";
import type { RequestedItem } from "@/entities/question/model/state.ts";
import { requestedItemKeys } from "@/entities/question";

export const requestedItemCache = {
  cancel: (qc: QueryClient) =>
    qc.cancelQueries({ queryKey: requestedItemKeys.all }),
  replace: (qc: QueryClient, items: RequestedItem[]) => {
    qc.setQueryData(requestedItemKeys.all, items);
  },
  invalidateAll: (qc: QueryClient) =>
    qc.invalidateQueries({ queryKey: requestedItemKeys.all }),
};