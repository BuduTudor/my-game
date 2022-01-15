import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGameSidebarComponent } from './my-game-sidebar.component';

describe('MyGameSidebarComponent', () => {
  let component: MyGameSidebarComponent;
  let fixture: ComponentFixture<MyGameSidebarComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGameSidebarComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGameSidebarComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
