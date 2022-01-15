import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGamePlayersComponent } from './my-game-players.component';

describe('MyGamePlayersComponent', () => {
  let component: MyGamePlayersComponent;
  let fixture: ComponentFixture<MyGamePlayersComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGamePlayersComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGamePlayersComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
