import type { CellState, CellStateDto, GameState, GameStateDto, RoundState, RoundStateDto } from "@/entities/game";

export const mapCell = ({ state, ...rest }: CellStateDto): CellState => ({
  ...rest,
  state: state ? 'played' : 'hidden',
});

export const mapRound = (round: RoundStateDto): RoundState => ({
  ...round,
  questions: round.questions.map(row => row.map(mapCell)),
});

export const mapGameState = (dto: GameStateDto): GameState => ({
  ...dto,
  rounds: dto.rounds.map(mapRound),
});