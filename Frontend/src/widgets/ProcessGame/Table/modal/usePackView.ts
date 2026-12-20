import { useCallback, useEffect, useRef, useState } from "react";
import type {
  AcceptResponse,
  AnswerResponse,
  RejectResponse,
  ReleaseAnswerResponse,
  StartRoundResponse
} from "@/features/game-process/model/types.ts";
import type { CellPatch, PackRole } from "@/widgets/ProcessGame/Table/modal/types.ts";
import { useSignalR } from "@/features/signalr-connection";
import { useCheckHost } from "@/features/auth/api/useCheckHost.ts";
import type { GameState } from "@/entities/game";
import type { TeamRating } from "@/entities/team";

export const usePackView = (gameId: string, initialGameState : GameState, allRounds : string[], initialRating : TeamRating[] = [], role: PackRole) => {
  const { connection, state } = useSignalR();
  const [game, setGame] = useState<GameState>(initialGameState);
  const [currentRound, setCurrentRound] = useState(0);
  const [selectedRoundIdx, setSelectedRoundIdx] = useState(0);
  const [answeringTeam, setAnsweringTeam] = useState<string | null>(null);
  const [blockedTeams, setBlockedTeams] = useState(initialGameState.blocked);
  const [playedRounds, setPlayedRounds] = useState(initialGameState.playedRounds);
  const [rating, setRating] = useState<TeamRating[]>(initialRating);
  const [countPlayedQuestions, setCountPlayedQuestions] = useState<number>(
    game.rounds
      .flatMap((r) => r.questions.flat())
      .filter((q) => q.state === 'played')
      .length
  );

  const { data : isHost } = useCheckHost(gameId);

  const liveRoundRef = useRef(0);

  const isRoundLocked = (i: number) => !isHost && !playedRounds.includes(i);

  const lockedRounds = allRounds
    .map((_, i) => i)
    .filter(isRoundLocked);

  const selectRound = (i: number) => {
    if (i < 0 || i >= allRounds.length) return;
    if (isRoundLocked(i)) return;
    setSelectedRoundIdx(i);
  };

  const updateTeamScore = useCallback(
    (teamId: string, delta: number) => {
      setRating(prev =>
        prev
          .map(team =>
            team.teamId === teamId
              ? { ...team, score: team.score + delta }
              : team
          )
          .sort((a, b) => b.score - a.score)
      );
    },
    []
  );

  useEffect(() => {
    if (initialRating.length > 0) {
      setRating(initialRating);
    }
  }, [initialRating]);

  const isLiveRoundView = selectedRoundIdx === currentRound;

  const patchCell = (cost: number, category: string, patch: CellPatch) =>
    setGame((p) => ({
      ...p,
      rounds: p.rounds.map((r, i) => {
        if (i !== liveRoundRef.current) return r;
        const col = r.costs.indexOf(cost);
        const row = r.categories.indexOf(category);
        return {
          ...r,
          questions: r.questions.map((line, y) =>
            line.map((c, x) => (y === row && x === col ? { ...c, ...patch } : c))
          ),
        };
      }),
    }));

  const onAnswer = (res: AnswerResponse) => {
    patchCell(res.cost, res.category, { state: "active" });
    setAnsweringTeam(res.teamId);
  };

  const onAccept = (res: AcceptResponse) => {
    patchCell(res.cost, res.category, { state: "played", correctAnswer: res.correctAnswer });
    setAnsweringTeam(null);
    setBlockedTeams([]);
    setCountPlayedQuestions(prev => prev + 1);
  };

  const onReject = (res: RejectResponse) => {
    setAnsweringTeam(null);
    setBlockedTeams((b) => [...b, res.teamId]);
  };

  const onRelease = (res: ReleaseAnswerResponse) => {
    patchCell(res.cost, res.category, {
      state: "played",
      correctAnswer: res.correctAnswer,
    });

    setCountPlayedQuestions(prev => prev + 1);
  };

  const onClose = () => {
    setAnsweringTeam(null);
    setBlockedTeams([]);
  };

  const onStartRound = (res: StartRoundResponse) => {
    liveRoundRef.current = res.roundIdx;
    setCurrentRound(res.roundIdx);
    setSelectedRoundIdx(res.roundIdx);
    setPlayedRounds((prev) => prev.includes(res.roundIdx) ? prev : [...prev, res.roundIdx]);
    setAnsweringTeam(null);
    setBlockedTeams([]);
    setCountPlayedQuestions(0);
  };

  const onTeamLeft = (teamId: string) => {
    setRating(prev => prev.filter(team => team.teamId !== teamId));
  };

  const replaceGameState = useCallback((next: GameState) => {
    setGame(next);
    setBlockedTeams(next.blocked);
    setAnsweringTeam(null);
  }, []);

  let canStartNextRound = countPlayedQuestions === game.rounds[currentRound].categories.length * game.rounds[currentRound].costs.length;

  const isRoundPlayed = (i: number) => playedRounds.includes(i);
  const isSelectedRoundPlayed = isRoundPlayed(selectedRoundIdx);

  useEffect(() => {
    if (state !== "connected" || !connection) return;
    connection.on("Answer", onAnswer);
    connection.on("Accept", onAccept);
    connection.on("Reject", onReject);
    connection.on("ReleaseAnswer", onRelease);
    connection.on("CloseQuestion", onClose);
    connection.on("StartRound", onStartRound);
    connection.on("TeamLeft", onTeamLeft);
    return () => {
      connection.off("Answer", onAnswer);
      connection.off("Accept", onAccept);
      connection.off("Reject", onReject);
      connection.off("ReleaseAnswer", onRelease);
      connection.off("CloseQuestion", onClose);
      connection.off("StartRound", onStartRound);
      connection.off("TeamLeft", onTeamLeft);
    };
  }, [connection, state]);

  return {
    gameId, role, game, allRounds, selectedRoundIdx, round: game.rounds[selectedRoundIdx],
    answeringTeam, blockedTeams,
    currentRound, isLiveRoundView,
    canStartNextRound,
    isRoundLocked, lockedRounds, isSelectedRoundPlayed,
    selectRound,

    onAnswer, onAccept, onReject, onClose, onStartRound,
    replaceGameState,

    rating,
    setRating,
    updateTeamScore,
  };
};

export type PackView = ReturnType<typeof usePackView>;