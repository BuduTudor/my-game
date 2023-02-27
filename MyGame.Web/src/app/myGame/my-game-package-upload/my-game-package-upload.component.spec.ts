import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGamePackageUploadComponent } from './my-game-package-upload.component';

describe('MyGamePackageUploadComponent', () => {
  let component: MyGamePackageUploadComponent;
  let fixture: ComponentFixture<MyGamePackageUploadComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGamePackageUploadComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MyGamePackageUploadComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
