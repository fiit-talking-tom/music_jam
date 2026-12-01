import type { CellDto, PackDto, RoundDto } from "@/entities/pack";
import type { CellView, PackViewState, RoundView } from "@/widgets/ProcessGame/Table/modal/types.ts";

export const toCellView = (cell: CellDto): CellView => ({
  cost: cell.cost,
  category: cell.category,
  questionId: cell.questionId,
  correctAnswer: cell.correctAnswer,
  status: 'hidden',
});

export const toRoundView = (r: RoundDto): RoundView => ({
  name: r.name,
  categories: r.categories,
  costs: r.costs,
  questions: r.questions.map((line) => line.map(toCellView)),
});

export const toView = (pack: PackDto): PackViewState => ({
  name: pack.name,
  rounds: pack.rounds.map(toRoundView),
});