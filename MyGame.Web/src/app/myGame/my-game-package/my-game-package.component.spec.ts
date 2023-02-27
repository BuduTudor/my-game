import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGamePackageComponent } from './my-game-package.component';

describe('MyGamePackageComponent', () => {
  let component: MyGamePackageComponent;
  let fixture: ComponentFixture<MyGamePackageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGamePackageComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MyGamePackageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
