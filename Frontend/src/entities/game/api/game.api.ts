import type { PageParams } from "@/shared/api/pagination.ts";
import type {
  ActiveGameInfo,
  BackUrlResponse,
  GameDto,
  GameInviteInfo,
  GameState,
  GameStateDto
} from "@/entities/game";
import { http } from "@/shared/api/axios.ts";
import type { PackDto } from "@/entities/pack";
import { mapGameState } from "@/entities/game/model/mappers.ts";

export const gameApi = {
  getAll: async ({ skip = 0, take = 20 } : PageParams) => {
    const { data } = await http.get<GameDto[]>(`/games?skip=${skip}&take=${take}`)
    return data;
  },
  getById: async (id: string) => {
    const { data } = await http.get<GameDto>(`/games/${id}`)
    return data;
  },
  getByCode: async (code: string) => {
    const { data } = await http.get<BackUrlResponse>(`/runtime/invites/join-game/by-code?code=${code}`);
    return data.backUrl;
  },
  getInviteInfo: async (gameId: string) => {
    const { data } = await http.get<GameInviteInfo>(`/runtime/games/${gameId}`);
    return data;
  },
  getPack: async (gameId: string) => {
    const { data } = await http.get<PackDto>(`/runtime/games/${gameId}/pack`);
    return data;
  },
  getRounds: async (gameId: string) => {
    const { data } = await http.get<string[]>(`/runtime/games/${gameId}/rounds`);
    return data;
  },
  getGameState: async (gameId: string): Promise<GameState> => {
    const { data } = await http.get<GameStateDto>(`/runtime/games/${gameId}/state`);
    return mapGameState(data);
  },
  getActiveGame: async () => {
    const { data, status } = await http.get<ActiveGameInfo | null>(`/runtime/games/active`);
    return status === 204 ? null : data;
  }
}