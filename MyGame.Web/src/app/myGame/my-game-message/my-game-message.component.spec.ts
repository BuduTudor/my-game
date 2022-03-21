import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGameMessageComponent } from './my-game-message.component';

describe('MyGameMessageComponent', () => {
  let component: MyGameMessageComponent;
  let fixture: ComponentFixture<MyGameMessageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGameMessageComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGameMessageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
