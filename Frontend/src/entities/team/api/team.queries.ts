import { useQuery } from "@tanstack/react-query"
import { teamApi } from "@/entities/team/api/team.api.ts";

export const ratingKey = (gameId: string) => ["rating", gameId] as const;

export const useRating = (gameId: string) => {
  return useQuery({
    queryKey: ratingKey(gameId),
    queryFn: async () => await teamApi.getRating(gameId),
  });
};