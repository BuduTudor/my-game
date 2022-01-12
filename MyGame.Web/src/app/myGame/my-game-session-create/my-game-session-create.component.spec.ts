import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGameSessionCreateComponent } from './my-game-session-create.component';

describe('MyGameSessionCreateComponent', () => {
  let component: MyGameSessionCreateComponent;
  let fixture: ComponentFixture<MyGameSessionCreateComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGameSessionCreateComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGameSessionCreateComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
