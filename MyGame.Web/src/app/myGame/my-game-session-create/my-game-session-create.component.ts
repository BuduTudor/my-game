import { Component, OnInit } from '@angular/core';
import { NonNullableFormBuilder, FormGroup, FormControl, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MyGameCreateSessionCommand } from '../models/my-game-create-session-command';
import { MyGamePackageDetailsInfo } from '../models/my-game-package-details-info';
import { MyGameService } from '../my-game.service';

@Component({
    selector: 'app-my-game-session-create',
    templateUrl: './my-game-session-create.component.html',
    styleUrls: ['./my-game-session-create.component.scss'],
    standalone: false
})
export class MyGameSessionCreateComponent implements OnInit {
  private packageId!: string;
  package!: MyGamePackageDetailsInfo;
  sessionForm!: FormGroup<{
    name: FormControl<string>,
    maximumNumberOfPlayers: FormControl<number>
  }>;
  processingInProgress: boolean = false;

  constructor(
    private activatedRoute: ActivatedRoute,
    private formBuilder: NonNullableFormBuilder,
    private myGameService: MyGameService,
    private router: Router
  ) { }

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
    const command: MyGameCreateSessionCommand = {
      packageId: this.packageId,
      name: this.sessionForm.value.name!,
      maximumNumberOfPlayers: this.sessionForm.value.maximumNumberOfPlayers!
    };
    this.processingInProgress = true;
    this.myGameService.createSession(command)
      .subscribe(x => {
        this.processingInProgress = false;
        this.router.navigate(['/sessions', x]);
      });
  }

  private loadPackage() {
    this.myGameService.getPackage(this.packageId)
      .subscribe(result => {
        this.package = result;
      })
  }
}
