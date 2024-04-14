import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DeleteAnimalComponent } from './delete-animal.component';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule } from '@angular/material/dialog';



@NgModule({
  declarations: [
    DeleteAnimalComponent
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
export class DeleteAnimalModule { }
