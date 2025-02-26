import { Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { MyGamePackageDetailsInfo } from '../models/my-game-package-details-info';
import { MyGameService } from '../my-game.service';

@Component({
    selector: 'app-my-game-package',
    templateUrl: './my-game-package.component.html',
    styleUrls: ['./my-game-package.component.scss'],
    standalone: false
})
export class MyGamePackageComponent {
  private packageId!: string;
  public package!: MyGamePackageDetailsInfo;

  constructor(
    private activatedRoute: ActivatedRoute,
    private myGameService: MyGameService) {
  }

  get avatar(): string {
    return this.package.avatar || 'https://static.wikia.nocookie.net/siivagunner/images/4/40/Gachimuchi.jpg';
  }

  ngOnInit() {
    this.activatedRoute.params.subscribe(x => {
      this.packageId = x.packageId;
      this.loadPackage();
    });
  }

  private loadPackage() {
    this.myGameService
      .getPackage(this.packageId)
      .subscribe(result => {
        this.package = result;
      })
  }
}
