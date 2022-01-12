import { TestBed } from '@angular/core/testing';

import { UnauthenticatedOnlyGuard } from './unauthenticated-only.guard';

describe('UnauthenticatedOnlyGuard', () => {
  let guard: UnauthenticatedOnlyGuard;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    guard = TestBed.inject(UnauthenticatedOnlyGuard);
  });

  it('should be created', () => {
    expect(guard).toBeTruthy();
  });
});
