import { HttpClient } from '@angular/common/http';
import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { AddHotelSpaceDTO, AnimalTypeDTO, HotelSpaceDTO, HotelSpaceDTOWithAnimalTypeName } from 'src/app/Entity/serverEntitys';
import { ConfigurationService } from 'src/app/services/configuration.service';
import * as moment from 'moment';

@Component({
  selector: 'app-add-edit-hotel-space',
  templateUrl: './add-edit-hotel-space.component.html',
  styleUrls: ['./add-edit-hotel-space.component.scss']
})
export class AddEditHotelSpaceComponent implements OnInit {
  hotelSpaceForm: FormGroup;
  error: string = '';
  isEdit: boolean = false;
  hotelSpaceData!: HotelSpaceDTOWithAnimalTypeName;
  animalTypes: AnimalTypeDTO[] = [];
  animalTypeNames: { [key: number]: string } = {};
  hotelSpaceId: number | null;
  userId: string;

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<AddEditHotelSpaceComponent>,
    private http: HttpClient,
    private config: ConfigurationService,
    @Inject(MAT_DIALOG_DATA) public data: { hotelSpaceIds?: number, userId: string }
  ) {
    this.userId = data.userId;
    this.hotelSpaceForm = this.fb.group({
      hotelName: ['', Validators.required],
      spaceName: ['', Validators.required],
      totalCapacity: [0, [Validators.required, Validators.min(1)]],
      animalTypeId: ['', [Validators.required]],
      createdById: [{ value: '', disabled: true },],
      createdDate: [{ value: '', disabled: true },],
      lastModifiedById: [{ value: '', disabled: true },],
      lastModifiedDate: [{ value: '', disabled: true },],
    });

    this.hotelSpaceId = data?.hotelSpaceIds == null ? null : data.hotelSpaceIds;
    this.isEdit = this.hotelSpaceId == null ? false : true;
    this.loadAnimalTypes();

  }

  ngOnInit(): void {
    if (this.hotelSpaceId != null) {
      this.loadHotelSpace(this.hotelSpaceId);
    }
  }

  private async updateHotelSpace(hotelSpace: AddHotelSpaceDTO) {
    const url = `${this.config.apiUrl}/api/hotelspaces/${this.hotelSpaceId}`;
    this.http.put<AddHotelSpaceDTO>(url, hotelSpace).toPromise().then(
      () => this.dialogRef.close('refresh'),
      (error) => {
        this.error = error.message;
        console.error("Failed to update hotelspaces", error);
      }
    );
  }

  private async saveHotelSpace(hotelSpace: AddHotelSpaceDTO) {
    const url = `${this.config.apiUrl}/api/hotelspaces`;
    this.http.post<AddHotelSpaceDTO>(url, hotelSpace, {}).toPromise().then(
      () => this.dialogRef.close('refresh'),
      (error) => {
        this.error = error.message;
        console.error("Failed to save new hotelspace", error);
      }
    );
  }

  loadHotelSpace(hotelSpaceId: number | null): void {
    this.http.get<HotelSpaceDTO>(`${this.config.apiUrl}/api/hotelspaces/${hotelSpaceId}`).subscribe(data => {
      const hotelSpaceDTOWithAnimalTypeName: HotelSpaceDTOWithAnimalTypeName = {
        ...data,
        animalTypename: this.animalTypeNames[data.animalTypeId] || 'Type not found'
      };
      this.hotelSpaceData = hotelSpaceDTOWithAnimalTypeName;
      this.fillForm(this.hotelSpaceData);
    }, error => {
      console.error('Could not load hotel spaces:', error);
    });
  }

  loadAnimalTypes() {
    this.http.get<AnimalTypeDTO[]>(`${this.config.apiUrl}/api/animaltypes`).subscribe(types => {
      this.animalTypes = types;
      types.forEach(
        type => this.animalTypeNames[type.id] = type.description);
    }, error => {
      console.error('Could not load animal types:', error);
    });
  }

  async save(): Promise<void> {
    if (this.hotelSpaceForm.valid) {
      const formData: HotelSpaceDTOWithAnimalTypeName = this.hotelSpaceForm.getRawValue();
      const hotelSpaceDataToSend: AddHotelSpaceDTO = {
        ...formData,
        /*hotelName: formData.hotelName,
        spaceName: formData.spaceName,
        totalCapacity: formData.totalCapacity,
        animalTypeId: formData.animalTypeId,*/
        createdById: Number(formData.createdById) != 0 ? Number(formData.createdById) : Number(this.userId),
        lastModifiedById: Number(this.userId),
        createdDate: formData.createdDate ? new Date(formData.createdDate) : new Date(),
        lastModifiedDate: new Date()
      };
      if (this.hotelSpaceId != null) {
        await this.updateHotelSpace(hotelSpaceDataToSend);
      } else {
        await this.saveHotelSpace(hotelSpaceDataToSend)
      }
    } else {
      this.error = 'Form is not valid';
    }
    if (this.hotelSpaceForm.valid) {
      const hotelSpaceData = this.hotelSpaceForm.value;
      this.dialogRef.close('refresh');
    }
  }

  cancel(): void {
    this.dialogRef.close();
  }
  validationToSave(): boolean {
    return !this.hotelSpaceForm.valid;
  }

  fillForm(hotelSpace: HotelSpaceDTOWithAnimalTypeName): void {
    this.hotelSpaceForm.setValue({
      hotelName: hotelSpace.hotelName,
      spaceName: hotelSpace.spaceName,
      totalCapacity: hotelSpace.totalCapacity,
      animalTypeId: hotelSpace.animalTypeId,
      createdById: hotelSpace.createdById != null ? hotelSpace.createdById : Number(this.userId),
      createdDate: /*new Date(hotelSpace.createdDate),*/moment(hotelSpace.createdDate).format('YYYY-MM-DD HH:mm:ss'),
      lastModifiedById: hotelSpace.lastModifiedById,
      lastModifiedDate: /*hotelSpace.lastModifiedDate ? new Date(hotelSpace.lastModifiedDate) : null */moment(hotelSpace.lastModifiedDate).format('YYYY-MM-DD HH:mm:ss')
    });
  }
}