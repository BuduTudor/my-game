import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PaginationComponent } from 'ngx-bootstrap/pagination';
import { DatePipe } from '@angular/common';
import { TranslatePipe } from '@ngx-translate/core';
import { PackageListItem } from "@/src/app/packages/models/package-list-item";
import { PackagesService } from "@/src/app/packages/packages.service";
import { BehaviorSubject, switchMap, timer } from "rxjs";
import { takeUntilDestroyed } from "@angular/core/rxjs-interop";

@Component({
  selector: 'mg-packages-list',
  templateUrl: './packages-list.component.html',
  styleUrls: ['./packages-list.component.scss'],
  imports: [RouterLink, PaginationComponent, DatePipe, TranslatePipe]
})
export class PackagesListComponent{
  private packagesService = inject(PackagesService);
  private reset$ = new BehaviorSubject<void>(undefined);

  packages = signal<PackageListItem[]>([]);
  totalPackages = signal(0);
  page = signal(1);
  pageSize = signal(10);

  constructor() {
    this.reset$.pipe(
      switchMap(() => timer(0, 5000)),
      switchMap(() => this.loadPackages()),
      takeUntilDestroyed()
    ).subscribe((result) => {
      this.packages.set(result.items);
      this.totalPackages.set(result.totalItems);
    });
  }

  pageChanged(event: any): void {
    this.page = event.page;
    this.loadPackages();
  }

  private loadPackages() {
    return this.packagesService.getPackages(this.page(), this.pageSize());
  }
}
