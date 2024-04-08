import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialogRef } from '@angular/material/dialog';
import { ClientDTO } from 'src/app/Entity/serverEntitys';
import { ConfigurationService } from 'src/app/services/configuration.service';

@Component({
  selector: 'app-add-client',
  templateUrl: './add-client.component.html',
  styleUrls: ['./add-client.component.css']
})
export class AddClientComponent implements OnInit {
  clientForm!: FormGroup;
  clientData!: ClientDTO;
  error: string = '';
  
  constructor( 
    private fb: FormBuilder, 
    private dialogRef: MatDialogRef<AddClientComponent>,
    private http: HttpClient,
    private readonly config: ConfigurationService) { }

  ngOnInit(): void {
  this.initializeForm();
  }

  async saveChanges(client: ClientDTO): Promise<void> {
    const url = `${this.config.apiUrl}/api/clients`;
    this.http.post<ClientDTO>(url, client, { }).toPromise().then(
      () => this.dialogRef.close(true),
      (error) => {
        this.error = error.message;
        console.error("Failed to save new client", error);
      }
    );
  }

  async save() {
    if (this.clientForm.valid) {
      const formData: ClientDTO = this.clientForm.getRawValue();
      await this.saveChanges(formData)
    } else {
      this.error = 'Form is not valid';
      console.log('Form is not valid');
    }
}

  validationToSave(): boolean {
  return !this.clientForm.valid;
  }

  cancel() {
    this.dialogRef.close();
  }

  initializeForm(): void {
    this.clientForm = this.fb.group({
      idnp: ['', [Validators.required, Validators.pattern(/^\d{13}$/)]], // IDNP should be 13 digits
      surname: ['', [Validators.required, Validators.maxLength(50)]],
      name: ['', [Validators.required, Validators.maxLength(50)]],
      phoneNumber: ['', [Validators.required, Validators.pattern(/^\+?\d{10,12}$/)]], // Phone number should be 10-12 digits, optional + at the start
      address: ['', [Validators.required, Validators.maxLength(100)]],
      veterinarName: ['', [Validators.maxLength(50)]],
      veterinarContact: ['', [Validators.pattern(/^\+?\d{10,12}$/)]], // Phone number should be 10-12 digits, optional + at the start
    });
  }
  
}
