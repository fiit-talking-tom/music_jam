export type TeamState = 'ready' | 'disconnected';

export type TeamShort = {
  teamId : string;
  teamName : string;
}
export type Team = TeamShort & {
  state: TeamState;
};

export type TeamRating = TeamShort & {
  score : number;
}