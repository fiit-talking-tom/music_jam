import { useQuery } from "@tanstack/react-query";
import { gameApi } from "@/entities/game";

export const useGameByCode = (code : string) => {
  return useQuery({
    queryKey: ['gameByCode', code],
    queryFn : () => gameApi.getByCode(code),
    enabled: !!code,
  })
}

export const useInviteInfoGame = (gameId?: string, enabled = true) => {
  return useQuery({
    queryKey: ['inviteInfoGame', gameId],
    queryFn: () => gameApi.getInviteInfo(gameId!),
    enabled: !!gameId && enabled,
  })
}

export const usePackByGameId = (gameId?: string) => {
  return useQuery({
    queryKey: ['packByGame', gameId],
    queryFn: () => gameApi.getPack(gameId!),
    enabled: !!gameId,
  })
}

export const useRoundsByGameId = (gameId?: string) => {
  return useQuery({
    queryKey: ['roundByGameId', gameId],
    queryFn: () => gameApi.getRounds(gameId!),
    enabled: !!gameId,
  })
}

export const useGameState = (gameId?: string) => {
  return useQuery({
    queryKey: ['game-state', gameId],
    queryFn: () => gameApi.getGameState(gameId!),
    staleTime: Infinity,
    gcTime: Infinity,
    refetchOnWindowFocus: false,
    refetchOnReconnect: false,
    refetchOnMount: false,
    enabled: !!gameId,
  })
}

export const useActiveGame = () => {
  return useQuery({
    queryKey: ['activeGame'],
    queryFn: () => gameApi.getActiveGame(),
  })
}
