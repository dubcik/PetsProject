import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { SessionExpiredDialogComponent } from './session-expired-dialog.component';



@NgModule({
  declarations: [
    SessionExpiredDialogComponent
  ],
  imports: [
    CommonModule,
    MatButtonModule
  ],
})
export class SessionExpiredDialogModule { }
