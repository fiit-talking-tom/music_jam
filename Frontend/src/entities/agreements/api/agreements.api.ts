
import { http } from "@/shared/api/axios.ts";

export const agreementsApi = {
  getPrivacyPolicy: async () => {
    const { data } = await http.get<string>("/agreements/privacy-policy");
    return data;
  },
  getTerms: async () => {
    const { data } = await http.get<string>("/agreements/terms");
    return data;
  }
}