import { Component, Input, OnInit } from '@angular/core';
import { MyGameState } from '../models/my-game-state';

@Component({
  selector: 'app-my-game-message',
  templateUrl: './my-game-message.component.html',
  styleUrls: ['./my-game-message.component.scss']
})
export class MyGameMessageComponent implements OnInit {
  @Input() state!: MyGameState;

  constructor() { }

  ngOnInit(): void {
  }

}
