import { useMutation } from "@tanstack/react-query";
import { packApi } from "@/entities/pack";

export const useCheckPackIsFull = () => {
  return useMutation({
    mutationFn: (id? : string) => packApi.getCheckIsFull(id!),
  })
}