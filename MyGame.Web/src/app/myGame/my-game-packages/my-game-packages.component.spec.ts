import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGamePackagesComponent } from './my-game-packages.component';

describe('MyGamePackageComponent', () => {
  let component: MyGamePackagesComponent;
  let fixture: ComponentFixture<MyGamePackagesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGamePackagesComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGamePackagesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
