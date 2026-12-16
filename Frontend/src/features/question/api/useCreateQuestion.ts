import { useMutation } from "@tanstack/react-query";
import { questionMutations } from "@/features/question";
import { questionCache } from "@/entities/question";
import { queryClient } from "@/shared/api/queryClient.ts";
import toast from "react-hot-toast";
import { getErrorMessage } from "@/shared/api/errorMessages.ts";

export const useCreateQuestion = () => {
  return useMutation({
    mutationFn : questionMutations.create,
    onSuccess: () => questionCache.invalidateAll(queryClient),
    onError: (e) => toast.error(getErrorMessage(e)),
  })
}