import { useMutation } from "@tanstack/react-query";
import { authApi } from "@/features/auth";
import { useNavigate } from "react-router";
import { queryClient } from "@/shared/api/queryClient.ts";

export const useLogout = () => {
  const navigate = useNavigate();

  return useMutation({
    mutationKey: ["auth", "logout"],
    mutationFn: authApi.logout,
    onSuccess: () => {
      queryClient.removeQueries({ queryKey: ["auth", "me"] });
      navigate("/", { replace: true });
    },
    retry: false,
  })
}