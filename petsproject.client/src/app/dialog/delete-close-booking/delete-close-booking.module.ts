import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DeleteCloseBookingComponent } from './delete-close-booking.component';
import { MatButtonModule } from '@angular/material/button';



@NgModule({
  declarations: [
    DeleteCloseBookingComponent
  ],
  imports: [
    CommonModule,
    MatButtonModule
  ],
})
export class DeleteCloseBookingModule { }
