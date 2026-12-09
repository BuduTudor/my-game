import { Component, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { MyGamePackageListInfo } from '../models/my-game-package-list-info';
import { MyGameService } from '../my-game.service';
import { RouterLink } from '@angular/router';
import { PaginationComponent } from 'ngx-bootstrap/pagination';
import { DatePipe } from '@angular/common';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
    selector: 'app-my-game-packages',
    templateUrl: './my-game-packages.component.html',
    styleUrls: ['./my-game-packages.component.scss'],
    changeDetection: ChangeDetectionStrategy.Eager,
    imports: [RouterLink, PaginationComponent, DatePipe, TranslatePipe]
})
export class MyGamePackagesComponent implements OnInit {
  packages: MyGamePackageListInfo[] = [];

  loadedPercentage: number = 0;
  uploadInProgress: boolean = false;
  totalPackages: number = 0;
  page: number = 1;
  pageSize: number = 10;

  constructor(
    private myGameService: MyGameService
  ) { }

  ngOnInit(): void {
    this.loadPackages();
  }

  remove(packageId: string) {
    this.myGameService.removePackage(packageId).subscribe(() => {
      this.loadPackages();
    });
  }

  pageChanged(event: any): void {
    this.page = event.page;
    this.loadPackages();
  }

  private loadPackages() {
    this.myGameService
      .getPackages(this.page, this.pageSize)
      .subscribe(result => {
        this.packages = result.items;
        this.totalPackages = result.totalItems;
      });
  }
}
