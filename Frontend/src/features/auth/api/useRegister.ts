import { useMutation } from "@tanstack/react-query";
import { authApi } from "@/features/auth";
import { useNavigate } from "react-router";
import toast from "react-hot-toast";
import { getErrorMessage } from "@/shared/api/errorMessages.ts";

export const useRegister = () => {
  const navigate = useNavigate();
  console.log("Ты же зашел сука")
  return useMutation({
    mutationFn: authApi.register,
    onSuccess: () => {
      navigate('/account', { replace: true })
    },
    onError: (e) => toast.error(getErrorMessage(e)),
  })
}