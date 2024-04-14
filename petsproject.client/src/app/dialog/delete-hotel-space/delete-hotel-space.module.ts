import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DeleteHotelSpaceComponent } from './delete-hotel-space.component';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule } from '@angular/material/dialog';



@NgModule({
  declarations: [
    DeleteHotelSpaceComponent
  ],
  imports: [
    CommonModule,
    MatButtonModule
  ],
  exports: [ 
    MatDialogModule,
    MatButtonModule,
  ]
})
export class DeleteHotelSpaceModule { }
