import { Component, OnInit } from '@angular/core';
import { MyGamePackageListInfo } from '../models/my-game-package-list-info';
import { MyGameService } from '../my-game.service';

@Component({
    selector: 'app-my-game-packages',
    templateUrl: './my-game-packages.component.html',
    styleUrls: ['./my-game-packages.component.scss'],
    standalone: false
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
