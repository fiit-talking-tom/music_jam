import type { PackShort } from "@/entities/pack";

export const MODES = {
  Hosted : {value : 'Hosted', label : 'С ведущим'},
  Hostless : {value : 'Hostless', label : 'Без ведущего'}
} as const;

type Mode = keyof typeof MODES;
export const MODE_KEYS = Object.keys(MODES) as [Mode, ...Mode[]];

export type GameShort = {
  gameId: string;
  name: string;
}

export type GameDto = GameShort & {
  pack : PackShort;
  description: string;
  date: string;
  mode : Mode;
  state : string;
}

export type GameInviteInfo = {
  gameId: string;
  packName : string;
  inviteCode : string;
  inviteLink : string;
}

export type BackUrlResponse = {
  backUrl : string;
}

export type CellStatus = 'played' | 'active' | 'hidden'

export type CellState = {
  questionId : string;
  category : string;
  cost : number;
  correctAnswer : string | null;
  state : CellStatus;
}

export type RoundState = {
  name: string
  categories : string[]
  costs : number[]
  questions : CellState[][]
}

export type GameState = {
  blocked: string[];
  playedRounds: number[];
  rounds: RoundState[];
}

export type CellStateDto = Omit<CellState, 'state'> & {
  state: boolean;
};

export type RoundStateDto = Omit<RoundState, 'questions'> & {
  questions: CellStateDto[][];
};

export type GameStateDto = Omit<GameState, 'rounds'> & {
  rounds: RoundStateDto[];
};

export type GameStatus = 'pending' | 'inProgress' | 'finished';

export type ActiveGameInfo = {
  gameId : string;
  packId : string;
  gameStatus : GameStatus;
}