import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule } from '@angular/material/dialog';
import { DeleteClientComponent } from './delete-client.component';


@NgModule({
  declarations: [
    DeleteClientComponent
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
export class DeleteClientModule { }
