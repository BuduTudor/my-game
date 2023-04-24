import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { environment } from 'src/environments/environment';
import { VotingOption } from './models/voting-option.model';

@Injectable({
  providedIn: 'root'
})
export class VotingService {

  constructor(private httpClient: HttpClient) { }

  public vote(voteOption: VotingOption) {
    return this.httpClient.put(`${environment.apiUrl}voting/vote`, { voteOption });
  }

  public autoDecide() {
    return this.httpClient.put(`${environment.apiUrl}voting/autodecide`, {});
  }

  public reset() {
    return this.httpClient.put(`${environment.apiUrl}voting/reset`, {});
  }
}
