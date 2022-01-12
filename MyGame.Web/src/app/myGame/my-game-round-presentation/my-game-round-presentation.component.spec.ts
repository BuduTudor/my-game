import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGameRoundPresentationComponent } from './my-game-round-presentation.component';

describe('MyGameRoundPresentationComponent', () => {
  let component: MyGameRoundPresentationComponent;
  let fixture: ComponentFixture<MyGameRoundPresentationComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGameRoundPresentationComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGameRoundPresentationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
