import { inject, Injectable } from "@angular/core";
import { HubConnectionBuilder } from "@microsoft/signalr";
import { AuthenticationService } from "src/app/authentication/authentication.service";
import { environment } from 'src/environments/environment';

type SignalrHub = 'packageUpload' | 'session';

@Injectable({
  providedIn: 'root'
})
export class SignalrService {
  private authenticationService = inject(AuthenticationService);

  async createHubConnection(hubName: SignalrHub) {
    const connection = new HubConnectionBuilder()
      .withUrl(`${environment.baseUrl}hubs/${hubName}`, { accessTokenFactory: () => this.authenticationService.getJwtToken() })
      .build();

    await connection.start();

    return connection;
  }
}
