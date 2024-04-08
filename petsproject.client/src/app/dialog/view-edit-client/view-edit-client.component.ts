import { HttpClient } from '@angular/common/http';
import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MatDialogModule } from '@angular/material/dialog';

import { ClientDTO } from 'src/app/Entity/serverEntitys';
import { ConfigurationService } from 'src/app/services/configuration.service';

@Component({
  selector: 'app-view-edit-client',
  templateUrl: './view-edit-client.component.html',
  styleUrls: ['./view-edit-client.component.css']
})
export class ViewEditClientComponent implements OnInit {
  clientForm!: FormGroup;
  isEdit: boolean;
  clientData!: ClientDTO;
  clientId: number;
  error: string = '';

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<ViewEditClientComponent>,
    private http: HttpClient,
    private readonly config: ConfigurationService,
    @Inject(MAT_DIALOG_DATA) public data: { clientId: number, isEdit: boolean }
  ) {
    this.isEdit = data.isEdit;
    this.clientId = data.clientId;
    
  }

  ngOnInit(): void {
    this.getData(this.clientId);
    this.initializeForm();
  }

  getData(id: number): void {
    const url = `${this.config.apiUrl}/api/clients/${id}`;
    this.http.get<ClientDTO>(url).subscribe({
      next: (data) => {
                this.clientData = data;
                this.fillForm(this.clientData);
      },
      error: (error) => {
        this.error = error.message;
        console.error("Failed to fetch client data", error);
      }
    });
  }

  async saveChanges(id: number, input: ClientDTO): Promise<void> {
    const url = `${this.config.apiUrl}/api/clients/${id}`;
    this.http.put<ClientDTO>(url, input, { }).toPromise().then(
      () => this.dialogRef.close(this.isEdit),
      (error) => {
        this.error = error.message;
        console.error("Failed to save client data", error);
      }
    );
  }

  fillForm(client: ClientDTO): void{
    this.clientForm = this.fb.group({
      clientId: [client.clientId ],
      idnp: [{value: client.idnp , disabled: true}],
      surname: [{value: client.surname , disabled: !this.isEdit}],
      name: [{value: client.name , disabled: !this.isEdit}],
      phoneNumber: [{value: client.phoneNumber , disabled: !this.isEdit}],
      address: [{value: client.address , disabled: !this.isEdit}],
      createdDate: [{value: client.createdDate , disabled: !this.isEdit}],
      veterinarName: [{value: client.veterinarName , disabled: !this.isEdit}],
      veterinarContact: [{value: client.veterinarContact , disabled: !this.isEdit}],
    });
    
  }

  async save() {
      console.log('Updated Client with id: ', this.clientId);
      if (this.clientForm.valid) {
        const formData: ClientDTO = this.clientForm.getRawValue();
        await this.saveChanges(this.clientId, formData)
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