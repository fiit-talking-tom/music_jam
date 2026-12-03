import { useEffect, useRef, useState } from "react";
import type {
  AcceptResponse,
  AnswerResponse,
  CloseQuestionResponse,
  RejectResponse, StartRoundResponse
} from "@/features/game-process/model/types.ts";
import type { CellPatch, PackRole, PackViewState, RoundInfo } from "@/widgets/ProcessGame/Table/modal/types.ts";
import { useSignalR } from "@/features/signalr-connection";
import { toView } from "@/widgets/ProcessGame/Table/modal/mappers.ts";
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
  const [countPlayedQuestions, setCountPlayedQuestions] = useState<number>(0);
  const { data : isHost } = useCheckHost(gameId);

  const liveRoundRef = useRef(0);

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
    patchCell(res.cost, res.category, { status: "active" });
    setAnsweringTeam(res.teamId);
  };

  const onAccept = (res: AcceptResponse) => {
    patchCell(res.cost, res.category, { status: "played", correctAnswer: res.correctAnswer });
    setAnsweringTeam(null);
    setBlocked([]);
    setCountPlayedQuestions(prev => prev + 1);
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
    liveRoundRef.current = res.roundIdx;
    setRounds((rs) => rs.map((r, i) => (i === res.roundIdx ? { ...r, started: true } : r)));
    setLiveRound(res.roundIdx);
    setRoundIndex(res.roundIdx);
    setAnsweringTeam(null);
    setBlocked([]);
    setCountPlayedQuestions(0);
  };

  let canStartNextRound = countPlayedQuestions === pack.rounds[liveRound].categories.length * pack.rounds[liveRound].costs.length;

  useEffect(() => {
    if (state !== "connected" || !connection) return;
    connection.on("Answer", onAnswer);
    connection.on("Accept", onAccept);
    connection.on("Reject", onReject);
    connection.on("CloseResponse", onClose);
    connection.on("StartRound", onStartRound);
    return () => {
      connection.off("Answer", onAnswer);
      connection.off("Accept", onAccept);
      connection.off("Reject", onReject);
      connection.off("CloseResponse", onClose);
      connection.off("StartRound", onStartRound);
    };
  }, [connection, state]);

  return {
    gameId, role, pack, rounds, roundIndex, round: pack.rounds[roundIndex],
    answeringTeam, blocked,
    liveRound, isLiveRoundView,
    canStartNextRound,
    isRoundLocked, lockedRounds,
    selectRound,

    onAnswer, onAccept, onReject, onClose, onStartRound,
  };
};

export type PackView = ReturnType<typeof usePackView>;