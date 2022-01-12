import { Component, Input, OnInit } from '@angular/core';
import { MyGameState } from '../models/my-game-state';

@Component({
  selector: 'app-my-game-round-presentation',
  templateUrl: './my-game-round-presentation.component.html',
  styleUrls: ['./my-game-round-presentation.component.scss']
})
export class MyGameRoundPresentationComponent implements OnInit {
  @Input() state!: MyGameState;

  constructor() { }

  ngOnInit(): void {
  }

}
