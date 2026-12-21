import { http } from "@/shared/api/axios.ts";
import type { PageParams } from "@/shared/api/pagination.ts";
import type { QuestionDtoCard } from "@/entities/question";
import type { RequestedItem } from "@/entities/question/model/state.ts";

export const requestedItemKeys = {
  all: ["requestedItems"] as const,
  save: () => [...requestedItemKeys.all, "save"] as const,
};

export const questionApi = {
  getAll: async ({ skip = 0, take = 20 }: PageParams = {}) => {
    const { data } = await http.get<QuestionDtoCard[]>(`/questions?skip=${skip}&take=${take}`);
    return data ?? [];
  },
  getById: async (id: string) => {
    const { data } = await http.get<QuestionDtoCard>(`/questions/${id}`);
    return data ?? [];
  },
  gelAllRequested: async () => {
    const { data } = await http.get<RequestedItem[]>("/requested-items");
    return data;
  }
}