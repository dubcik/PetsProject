import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SessionExpiredDialogComponent } from './session-expired-dialog.component';
import { NgModule } from '@angular/core';
import { MatDialogModule } from '@angular/material/dialog';
import { CommonModule } from '@angular/common';

@NgModule({
  declarations: [SessionExpiredDialogComponent],
  imports: [
    MatDialogModule,
    MatToolbarModule,
    CommonModule,
    MatButtonModule
  ]
})
export class SessionExpiredDialogModule { }
