import { useMutation } from "@tanstack/react-query";
import { questionMutations } from "@/features/question";
import { queryClient } from "@/shared/api/queryClient.ts";
import { requestedItemKeys } from "@/entities/question";
import { requestedItemCache } from "@/features/game/api/requestedItemCache.ts";

export const useSaveRequestedItems = () => {
  return useMutation({
    mutationKey: requestedItemKeys.save(),
    scope: { id: "requestedItems" },
    mutationFn: questionMutations.saveRequested,
    onMutate: async (items) => {
      await requestedItemCache.cancel(queryClient);
      requestedItemCache.replace(queryClient, items);
    },
    onSuccess: (saved) => {
      if (queryClient.isMutating({ mutationKey: requestedItemKeys.save() }) === 1) {
        requestedItemCache.replace(queryClient, saved);
      }
    },
    onError: () => requestedItemCache.invalidateAll(queryClient),  });
};