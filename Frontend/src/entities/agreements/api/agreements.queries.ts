import { useQuery } from "@tanstack/react-query";
import { agreementsApi } from "@/entities/agreements/api/agreements.api.ts";

export const usePrivacyPolicy = () => {
  return useQuery({
    queryKey: ['privacyPolicy'],
    queryFn: agreementsApi.getPrivacyPolicy
  })
}

export const useTerms = () => {
  return useQuery({
    queryKey: ['terms'],
    queryFn: agreementsApi.getTerms
  })
}