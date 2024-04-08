import { HttpClient } from '@angular/common/http';
import { Component, Inject, OnInit } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { ConfigurationService } from 'src/app/services/configuration.service';

@Component({
  selector: 'app-delete-animal',
  templateUrl: './delete-animal.component.html',
  styleUrls: ['./delete-animal.component.css']
})
export class DeleteAnimalComponent implements OnInit {
  error: string = '';
  animalId: number;
  animalForm!: FormGroup;
  constructor(
    private dialogRef: MatDialogRef<DeleteAnimalComponent>,
    private http: HttpClient,
    private readonly config: ConfigurationService,
    @Inject(MAT_DIALOG_DATA) public data: { clientId: number }) { 
      
    this.animalId = data.clientId;
    }

  ngOnInit(): void {
  }

  async delete() {
    console.log('Delete Animal with id: ', this.animalId);
      const url = `${this.config.apiUrl}/api/animals/${this.animalId}`;
      this.http.delete<any>(url, { }).toPromise().then(
        () => this.dialogRef.close(true),
        (error) => {
          this.error = error.message;
          console.error("Failed to delete animal data", error);
        }
      );
}

  cancel() {
    this.dialogRef.close(false);
  }
}
