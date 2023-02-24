import { Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MyGameCreateSessionCommand } from '../models/my-game-create-session-command';
import { MyGameService } from '../my-game.service';

@Component({
  selector: 'app-my-game-session-create',
  templateUrl: './my-game-session-create.component.html',
  styleUrls: ['./my-game-session-create.component.scss']
})
export class MyGameSessionCreateComponent implements OnInit {
  private packageId!: string;
  sessionForm!: UntypedFormGroup;
  processingInProgress: boolean = false;

  constructor(
    private activatedRoute: ActivatedRoute,
    private formBuilder: UntypedFormBuilder,
    private myGameService: MyGameService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.activatedRoute.params.subscribe(x => {
      this.packageId = x.packageId;
    });

    this.sessionForm = this.formBuilder.group({
      name: ['', Validators.required],
      maximumNumberOfPlayers: [1, [Validators.min(1), Validators.max(8)]]
    });
  }

  handleSubmit(): void {
    const command: MyGameCreateSessionCommand = {
      packageId: this.packageId,
      name: this.sessionForm.value.name,
      maximumNumberOfPlayers: this.sessionForm.value.maximumNumberOfPlayers
    };
    this.processingInProgress = true;
    this.myGameService.createSession(command)
      .subscribe(x => {
        this.processingInProgress = false;
        this.router.navigate(['/sessions', x]);
      });
  }
}
