import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AddClientComponent } from '../add-client/add-client.component';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { HttpClient } from '@angular/common/http';
import { ConfigurationService } from 'src/app/services/configuration.service';
import { AddAnimalDTO, AnimalDTO, AnimalDTOWithAnimalTypeName, AnimalTypeDTO } from 'src/app/Entity/serverEntitys';

@Component({
  selector: 'app-add-animal',
  templateUrl: './add-animal.component.html',
  styleUrls: ['./add-animal.component.css']
})
export class AddAnimalComponent implements OnInit {
  animalForm!: FormGroup;
  animalData!: AnimalDTOWithAnimalTypeName;
  error: string = '';
  animalId: number | null;
  animalTypes: AnimalTypeDTO[] = [];
  animalTypeNames: { [key: number]: string } = {};
  isEdit: boolean;
  
  constructor( 
    private fb: FormBuilder, 
    private dialogRef: MatDialogRef<AddClientComponent>,
    private http: HttpClient,
    private readonly config: ConfigurationService,
    @Inject(MAT_DIALOG_DATA) public data: { animalId: number}) {
      this.animalId = data.animalId == null ? null : data.animalId;
      this.isEdit = this.animalId==null ? false : true;
     }

  ngOnInit(): void {
  this.loadAnimalTypes();
  this.loadAnimals(this.animalId);
  this.initializeForm();
  }

  loadAnimals(animalId: number | null) {
    if (animalId != null){
      this.http.get<AnimalDTO>(`${this.config.apiUrl}/api/animals/${animalId}`).subscribe(
       (animal) => {
          const animalWithTypeName: AnimalDTOWithAnimalTypeName = {
            ...animal,
            animalTypename: this.animalTypeNames[animal.animalTypeId] || 'Type not found'
          };
          this.animalData = animalWithTypeName;
          this.fillForm(this.animalData);
        },
        error => {
          console.error('Could not load animals:', error);
        });}
  }

   loadAnimalTypes() {
     this.http.get<AnimalTypeDTO[]>(`${this.config.apiUrl}/api/animaltypes`).subscribe(types => {
      this.animalTypes = types;
      types.forEach(
        type => this.animalTypeNames[type.animalTypeId] = type.description);
    }, error => {
      console.error('Could not load animal types:', error);
    });
  }

  private async saveAnimal(animal: AddAnimalDTO): Promise<void> {
    const url = `${this.config.apiUrl}/api/animals`;
      this.http.post<AddAnimalDTO>(url, animal, { }).toPromise().then(
        () => this.dialogRef.close(true),
        (error) => {
          this.error = error.message;
          console.error("Failed to save new client", error);
        }
      );
  }

  private async updateAnimal(animal: AddAnimalDTO) {
    const url = `${this.config.apiUrl}/api/animals/${this.animalId}`;
    this.http.put<AddAnimalDTO>(url, animal).toPromise().then(
      () => this.dialogRef.close(true),
      (error) => {
        this.error = error.message;
        console.error("Failed to save new client", error);
      }
    );
  }

  async save() {
    if (this.animalForm.valid) {
      const formData: AnimalDTOWithAnimalTypeName  = this.animalForm.getRawValue();
      const animalDataToSend: AddAnimalDTO = {
        name: formData.animalTypename,
        animalTypeId: formData.animalTypeId,
        clientId: formData.clientId
        // Add other fields from AddAnimalDTO as necessary
      };
      if (this.animalId != null) {
        await this.updateAnimal(animalDataToSend);
      } else {
        await this.saveAnimal(animalDataToSend)
      }
    } else {
      this.error = 'Form is not valid';
      console.log('Form is not valid');
    }
}

  validationToSave(): boolean {
  return !this.animalForm.valid;
  }

  cancel() {
    this.dialogRef.close(false);
  }

  initializeForm(): void {
    this.animalForm = this.fb.group({
      clientId: ['', [Validators.required, Validators.pattern(/^\d+$/)]],
      animalTypename: ['', [Validators.required, Validators.maxLength(50)]],
      animalTypeId: ['', [Validators.required]]
    });
  }
  
  fillForm(animal: AnimalDTOWithAnimalTypeName): void{
    this.animalForm.setValue({
      clientId: animal.clientId,
      animalTypename: animal.name,
      animalTypeId: animal.animalTypeId
    });

    if (this.isEdit) {
      this.animalForm.get('clientId')?.disable();
    }
  }
}
