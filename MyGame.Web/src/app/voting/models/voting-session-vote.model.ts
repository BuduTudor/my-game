import { VotingOption } from './voting-option.model';

export interface VotingSessionParticipantVote {
  userId: string;
  voteOption: VotingOption;
}

export interface VotingSessionVote {
  autoDecidedOption?: VotingOption;
  votes: VotingSessionParticipantVote[];
}