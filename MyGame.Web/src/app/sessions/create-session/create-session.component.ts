import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, FormGroup, FormControl, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AccordionComponent, AccordionPanelComponent } from 'ngx-bootstrap/accordion';
import { TranslatePipe } from '@ngx-translate/core';
import { PackageDetails } from "@/src/app/packages/models/package-details";
import { PackagesService } from "@/src/app/packages/packages.service";
import { SessionsService } from "@/src/app/sessions/sessions.service";
import { CreateSessionCommand } from "@/src/app/sessions/models/create-session-command";

@Component({
  selector: 'mg-create-session',
  templateUrl: './create-session.component.html',
  styleUrls: ['./create-session.component.scss'],
  imports: [ReactiveFormsModule, AccordionComponent, AccordionPanelComponent, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CreateSessionComponent implements OnInit {
  private packagesService = inject(PackagesService);
  private sessionsService = inject(SessionsService);
  private activatedRoute = inject(ActivatedRoute);
  private formBuilder = inject(NonNullableFormBuilder);
  private router = inject(Router);

  private packageId!: string;
  package = signal<PackageDetails | null>(null);
  sessionForm!: FormGroup<{
    name: FormControl<string>,
    maximumNumberOfPlayers: FormControl<number>
  }>;
  processingInProgress = signal(false);

  ngOnInit(): void {
    this.activatedRoute.params.subscribe(x => {
      this.packageId = x.packageId;
      this.loadPackage();
    });

    this.sessionForm = this.formBuilder.group({
      name: ['', Validators.required],
      maximumNumberOfPlayers: [1, [Validators.min(1), Validators.max(8)]]
    });
  }

  handleSubmit(): void {
    if (this.processingInProgress()) return;

    const command: CreateSessionCommand = {
      packageId: this.packageId,
      name: this.sessionForm.value.name!,
      maximumNumberOfPlayers: this.sessionForm.value.maximumNumberOfPlayers!
    };
    this.processingInProgress.set(true);
    this.sessionsService.createSession(command)
      .subscribe({
        next: sessionId => {
          this.processingInProgress.set(false);
          this.router.navigate(['/sessions', sessionId]);
        },
        error: () => {
          this.processingInProgress.set(false);
        }
      });
  }

  private loadPackage() {
    this.packagesService
      .getPackageDetails(this.packageId)
      .subscribe({
        next: result => {
          this.package.set(result);
        }
      })
  }
}
