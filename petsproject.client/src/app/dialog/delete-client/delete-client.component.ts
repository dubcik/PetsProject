import { HttpClient } from '@angular/common/http';
import { Component, Inject, OnInit } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { ConfigurationService } from 'src/app/services/configuration.service';

@Component({
  selector: 'app-delete-client',
  templateUrl: './delete-client.component.html',
  styleUrls: ['./delete-client.component.css']
})
export class DeleteClientComponent implements OnInit {
  error: string = '';
  clientId: number;
  clientForm!: FormGroup;
  constructor(
    private dialogRef: MatDialogRef<DeleteClientComponent>,
    private http: HttpClient,
    private readonly config: ConfigurationService,
    @Inject(MAT_DIALOG_DATA) public data: { clientId: number }) { 
      
    this.clientId = data.clientId;
    }

  ngOnInit(): void {
  }

  async delete() {
    console.log('Delete Client with id: ', this.clientId);
      const url = `${this.config.apiUrl}/api/clients/${this.clientId}`;
      this.http.delete<any>(url, { }).toPromise().then(
        () => this.dialogRef.close(true),
        (error) => {
          this.error = error.message;
          console.error("Failed to delete client data", error);
        }
      );
}

  cancel() {
    this.dialogRef.close(false);
  }
}
