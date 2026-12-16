import { http } from "@/shared/api/axios.ts";
import type { TeamRating } from "@/entities/team";

export const teamApi = {
  getRating: async (gameId : string) => {
    const { data } = await http.get<TeamRating[]>(`/runtime/games/${gameId}/statistic`);
    return data;
  }
}