import { Component, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { BsModalRef } from 'ngx-bootstrap/modal';

@Component({
    selector: 'app-confirmation-modal',
    templateUrl: './confirmation-modal.component.html',
    changeDetection: ChangeDetectionStrategy.Eager,
    styleUrls: ['./confirmation-modal.component.scss']
})
export class ConfirmationModalComponent implements OnInit {
  constructor(
    public bsModalRef: BsModalRef
  ) { }

  ngOnInit(): void {
  }

  yes() {
    this.bsModalRef.onHide?.next(true);
    this.bsModalRef.hide();
  }

  no() {
    this.bsModalRef.onHide?.next(false);
    this.bsModalRef.hide();
  }
}
