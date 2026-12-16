export type StartRoundResponse = {
  gameId: string;
  roundIdx : number;
};
export type AnswerResponse = {
  teamName: string;
  teamId: string;
  cost: number;
  category: string;
  requested: string;
};
export type AcceptResponse = {
  cost: number;
  category: string;
  requested: string;
  correctAnswer: string;
  teamName : string;
  teamId: string;
  score: number
};
export type RejectResponse = {
  cost: number;
  category: string;
  teamName : string;
  teamId: string;
  score : number;
};
export type EditScoreResponse = { teamId: string; score: number };

export type CloseQuestionResponse = {
  gameId: string;
  cost: number;
  category: string;
  correctAnswer: string;
};

export type CloseGameResponse = {
  gameId: string;
}