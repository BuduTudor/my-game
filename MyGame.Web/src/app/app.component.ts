import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ToastsContainerComponent } from "@/src/app/shared/toasts/toasts-container/toasts-container.component";
import { ModalHostComponent } from "@/src/app/shared/modals/modal-host.component";

@Component({
  selector: 'mg-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss'],
  imports: [RouterOutlet, ToastsContainerComponent, ModalHostComponent]
})
export class AppComponent {
}
