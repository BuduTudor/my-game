export interface MyGameSessionListInfo {
  id: string;
  name: string;
  createdOn: string;
  finishedOn?: string;
  canJoin: boolean;
}