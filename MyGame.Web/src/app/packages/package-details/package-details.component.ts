import { Component, signal, inject, computed } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { TranslatePipe } from '@ngx-translate/core';
import { PackageDetails } from "@/src/app/packages/models/package-details";
import { PackagesService } from "@/src/app/packages/packages.service";

@Component({
  selector: 'mg-package-details',
  templateUrl: './package-details.component.html',
  styleUrls: ['./package-details.component.scss'],
  imports: [RouterLink, DatePipe, TranslatePipe]
})
export class PackageDetailsComponent {
  private activatedRoute = inject(ActivatedRoute);
  private packagesService = inject(PackagesService);

  packageId = signal<string>('');
  package = signal<PackageDetails>({
    id: '',
    avatar: '',
    name: '',
    rounds: [],
    uploadedBy: '',
    uploadedOn: ''
  });
  avatar = computed(() => {
    return this.package()?.avatar || 'https://static.wikia.nocookie.net/siivagunner/images/4/40/Gachimuchi.jpg';
  });
  loaded = computed(() => this.package().id !== '');

  ngOnInit() {
    this.activatedRoute.params.subscribe(x => {
      this.packageId.set(x.packageId);
      this.loadPackage();
    });
  }

  private loadPackage() {
    this.packagesService
      .getPackageDetails(this.packageId())
      .subscribe({
        next: result => {
          this.package.set(result);
        }
      })
  }
}
