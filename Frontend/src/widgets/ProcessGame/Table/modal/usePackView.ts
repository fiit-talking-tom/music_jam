import { useState } from "react";
import type { PackDto } from "@/entities/pack";
import type { CellCoords, CellPatch, PackRole, PackViewState } from "@/widgets/ProcessGame/Table/modal/types.ts";
import { toView } from "@/widgets/ProcessGame/Table/modal/mappers.ts";


export const usePackView = (packId: string, initial: PackDto, role: PackRole) => {
  const [pack, setPack] = useState<PackViewState>(() => toView(initial));
  const [roundIndex, setRoundIndex] = useState(0);

  const updateCell = ({ round, row, col }: CellCoords, patch: CellPatch) =>
    setPack((p) => ({
      ...p,
      rounds: p.rounds.map((r, i) =>
        i !== round ? r : {
          ...r,
          questions: r.questions.map((line, y) =>
            y !== row ? line : line.map((c, x) => (x === col ? { ...c, ...patch } : c))
          ),
        }
      ),
    }));

  const openCell = (at: CellCoords, data?: Pick<CellPatch, 'questionId' | 'correctAnswer'>) =>
    updateCell(at, { ...data, status: 'active' });

  const revealAnswer = (at: CellCoords, correctAnswer: string) =>
    updateCell(at, { correctAnswer });

  const markPlayed = (at: CellCoords, correctAnswer: string) =>
    updateCell(at, { status: 'played', correctAnswer });

  const closeCell = (at: CellCoords) =>
    updateCell(at, { status: 'played' });

  return {
    packId,
    role,
    pack,
    round: pack.rounds[roundIndex],
    roundIndex,
    setRoundIndex,
    openCell,
    revealAnswer,
    markPlayed,
    closeCell,
  };
};

export type PackView = ReturnType<typeof usePackView>;