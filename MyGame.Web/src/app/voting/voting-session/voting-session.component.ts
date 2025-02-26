import { Component, OnDestroy, OnInit } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { fromEvent, Subscription } from 'rxjs';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { environment } from 'src/environments/environment';
import { VotingOption } from '../models/voting-option.model';
import { VotingSessionParticipant } from '../models/voting-session-participant.model';
import { VotingSessionVote } from '../models/voting-session-vote.model';
import { VotingService } from '../voting.service';

@Component({
    selector: 'app-voting-session',
    templateUrl: './voting-session.component.html',
    styleUrls: ['./voting-session.component.scss'],
    standalone: false
})
export class VotingSessionComponent implements OnInit, OnDestroy {
  private hubConnection!: signalR.HubConnection;
  keySubscription?: Subscription;
  participants: VotingSessionParticipant[] = [];
  voteState: VotingSessionVote = { votes: [] };
  leftVotes: VotingSessionParticipant[] = [];
  rightVotes: VotingSessionParticipant[] = [];
  skipVotes: VotingSessionParticipant[] = [];
  winner: string = '';
  isDraw = false;

  constructor(
    private votingService: VotingService,
    private authenticationService: AuthenticationService) {
  }

  async ngOnInit() {
    await this.createHubConnection();
    await this.startHubListeners();

    this.keySubscription = fromEvent<KeyboardEvent>(document, 'keyup')
      .subscribe(x => {
        if (x.key === 'ArrowLeft') {
          this.vote(VotingOption.Left);
        } else if (x.key === 'ArrowRight') {
          this.vote(VotingOption.Right);
        } else if (x.key === 'ArrowDown') {
          this.vote(VotingOption.Skip);
        }
      });
  }

  ngOnDestroy(): void {
    this.hubConnection.stop();
    this.keySubscription?.unsubscribe();
  }

  vote(option: string) {
    if (this.voteState.autoDecidedOption != null) return;

    this.votingService.vote(option as VotingOption).subscribe(() => {});
  }

  reset() {
    this.votingService.reset().subscribe(() => {});
  }

  autoDecide() {
    this.votingService.autoDecide().subscribe(() => {});
  }

  private createHubConnection() {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.baseUrl}hubs/voting`, { accessTokenFactory: () => this.authenticationService.getJwtToken() })
      .build();
    return this.hubConnection.start().then(() => console.log('Connection started'));
  }

  private async startHubListeners() {
    this.hubConnection.on('Players', (value: VotingSessionParticipant[]) => {
      this.participants = value;
    });
    this.hubConnection.on('Votes', (value: VotingSessionVote) => {
      this.voteState = value;
      this.leftVotes = this.filterParticipants(VotingOption.Left);
      this.rightVotes = this.filterParticipants(VotingOption.Right);
      this.skipVotes = this.filterParticipants(VotingOption.Skip);
      this.isDraw = value.autoDecidedOption == null && this.leftVotes.length == this.rightVotes.length && this.rightVotes.length > 0;
      this.winner = value.autoDecidedOption || (
        (this.leftVotes.length == 0 && this.rightVotes.length == 0) || this.leftVotes.length == this.rightVotes.length
          ? ''
          : (this.leftVotes.length > this.rightVotes.length ? VotingOption.Left : VotingOption.Right));
    });
    await this.hubConnection.send('JoinSession');
  }

  private filterParticipants(votingOption: VotingOption) : VotingSessionParticipant[] {
    return this.participants.filter(x => !!this.voteState.votes.find(y => y.voteOption === votingOption && y.userId == x.id));
  }
}
