import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGamePlayerComponent } from './my-game-player.component';

describe('MyGamePlayerComponent', () => {
  let component: MyGamePlayerComponent;
  let fixture: ComponentFixture<MyGamePlayerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGamePlayerComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGamePlayerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
