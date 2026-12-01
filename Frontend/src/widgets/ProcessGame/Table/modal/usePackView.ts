import { useEffect, useState } from "react";
import type {
  AcceptResponse,
  AnswerResponse,
  CloseQuestionResponse,
  RejectResponse, StartRoundResponse
} from "@/features/game-process/model/types.ts";
import type { CellPatch, PackRole, PackViewState, RoundInfo } from "@/widgets/ProcessGame/Table/modal/types.ts";
import { useSignalR } from "@/features/signalr-connection";
import { toRoundView, toView } from "@/widgets/ProcessGame/Table/modal/mappers.ts";
import type { PackDto } from "@/entities/pack";
import { useCheckHost } from "@/features/auth/api/useCheckHost.ts";

export const usePackView = (gameId: string, initial: PackDto, role: PackRole, initialRounds: RoundInfo[]) => {
  const { connection, state } = useSignalR();
  const [pack, setPack] = useState<PackViewState>(() => toView(initial));
  const [rounds, setRounds] = useState(initialRounds);
  const [liveRound, setLiveRound] = useState(0);
  const [roundIndex, setRoundIndex] = useState(0);
  const [answeringTeam, setAnsweringTeam] = useState<string | null>(null);
  const [blocked, setBlocked] = useState<string[]>([]);
  const { data : isHost } = useCheckHost(gameId);

  const isRoundLocked = (i: number) => !isHost && !rounds[i]?.started;

  const lockedRounds = rounds
    .map((_, i) => i)
    .filter(isRoundLocked);

  const selectRound = (i: number) => {
    if (i < 0 || i >= rounds.length) return;
    if (isRoundLocked(i)) return;
    setRoundIndex(i);
  };

  const isLiveRoundView = roundIndex === liveRound;

  const patchCell = (cost: number, category: string, patch: CellPatch) =>
    setPack((p) => ({
      ...p,
      rounds: p.rounds.map((r, i) => {
        if (i !== liveRound) return r;
        const col = r.categories.indexOf(category);
        const row = r.costs.indexOf(cost);
        return {
          ...r,
          questions: r.questions.map((line, y) =>
            line.map((c, x) => (y === row && x === col ? { ...c, ...patch } : c))
          ),
        };
      }),
    }));

  const onAnswer = (res: AnswerResponse) => {
    patchCell(res.cost, res.category, { status: "active" });
    setAnsweringTeam(res.teamId);
  };

  const onAccept = (res: AcceptResponse) => {
    patchCell(res.cost, res.category, { status: "played", correctAnswer: res.correctAnswer });
    setAnsweringTeam(null);
    setBlocked([]);
  };

  const onReject = (res: RejectResponse) => {
    setAnsweringTeam(null);
    setBlocked((b) => [...b, res.teamId]);
  };

  const onClose = (res: CloseQuestionResponse) => {
    patchCell(res.cost, res.category, { status: "played", correctAnswer: res.correctAnswer });
    setAnsweringTeam(null);
    setBlocked([]);
  };

  const onStartRound = (res: StartRoundResponse) => {
    setPack((p) => ({
      ...p,
      rounds: p.rounds.map((r, i) => (i === res.roundIdx ? toRoundView(res.round) : r))
    }));
    setRounds((rs) => rs.map((r, i) => (i === res.roundIdx ? { ...r, started: true } : r)));
    setLiveRound(res.roundIdx);
    setRoundIndex(res.roundIdx);
    setAnsweringTeam(null);
    setBlocked([]);
  };

  // события от сервера (для тех, кому они приходят)
  useEffect(() => {
    if (state !== "connected" || !connection) return;
    connection.on("Answer", onAnswer);
    connection.on("Accept", onAccept);
    connection.on("Reject", onReject);
    connection.on("CloseQuestion", onClose);
    connection.on("StartRound", onStartRound);
    return () => {
      connection.off("Answer", onAnswer);
      connection.off("Accept", onAccept);
      connection.off("Reject", onReject);
      connection.off("CloseQuestion", onClose);
      connection.off("StartRound", onStartRound);
    };
  });

  return {
    gameId, role, pack, rounds, roundIndex, round: pack.rounds[roundIndex],
    answeringTeam, blocked,
    liveRound, isLiveRoundView,
    isRoundLocked, lockedRounds,
    selectRound,
    // для отправителя: сервер ему событие не шлёт, он применяет результат invoke
    onAnswer, onAccept, onReject, onClose, onStartRound,
  };
};

export type PackView = ReturnType<typeof usePackView>;