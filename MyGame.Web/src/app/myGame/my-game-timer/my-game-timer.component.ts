import { Component, Input, OnChanges, OnInit, SimpleChanges } from '@angular/core';

@Component({
  selector: 'app-my-game-timer',
  templateUrl: './my-game-timer.component.html',
  styleUrls: ['./my-game-timer.component.scss']
})
export class MyGameTimerComponent implements OnInit{
  @Input() percentage: number = 100;

  constructor() { }

  ngOnInit(): void {
  }
}
