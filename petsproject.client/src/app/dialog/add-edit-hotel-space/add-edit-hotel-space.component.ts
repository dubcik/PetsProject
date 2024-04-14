import { HttpClient } from '@angular/common/http';
import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { AnimalTypeDTO, HotelSpaceDTO, HotelSpaceDTOWithAnimalTypeName } from 'src/app/Entity/serverEntitys';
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

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<AddEditHotelSpaceComponent>,
    private http: HttpClient,
    private config: ConfigurationService,
    @Inject(MAT_DIALOG_DATA) public data: { hotelSpaceId?: number }
  ) {
    this.hotelSpaceForm = this.fb.group({
      hotelName: ['', Validators.required],
      spaceName: ['', Validators.required],
      totalCapacity: [0, [Validators.required, Validators.min(1)]],
      animalTypeId: ['', [Validators.required]],
      createdById: [{value:'',disabled: true},],
      createdDate: [{value:'',disabled: true},],
      lastModifiedById: [{value:'',disabled: true},],
      lastModifiedDate: [{value:'',disabled: true},],
    });

    this.hotelSpaceId = data?.hotelSpaceId == null ? null : data.hotelSpaceId;
    this.isEdit = this.hotelSpaceId == null ? false : true;
    this.loadAnimalTypes();

  }

  ngOnInit(): void {
    if (this.hotelSpaceId != null) {
      this.loadHotelSpace(this.hotelSpaceId);
    }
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
       type => this.animalTypeNames[type.animalTypeId] = type.description);
   }, error => {
     console.error('Could not load animal types:', error);
   });
 }

  save(): void {
    if (this.hotelSpaceForm.valid) {
      const hotelSpaceData = this.hotelSpaceForm.value;
      // Perform save or update operation based on this.isEdit
      this.dialogRef.close('refresh');
    }
  }

  cancel(): void {
    this.dialogRef.close();
  }
  validationToSave(): boolean {
    return !this.hotelSpaceForm.valid;
  }

  fillForm(hotelSpace: HotelSpaceDTOWithAnimalTypeName): void{
    console.log("Hotel Space Data:", hotelSpace);
    this.hotelSpaceForm.setValue({
      hotelName: hotelSpace.hotelName,
      spaceName: hotelSpace.spaceName,
      totalCapacity: hotelSpace.totalCapacity,
      animalTypeId: hotelSpace.animalTypeId,
      createdById: hotelSpace.createdById,
      createdDate: moment(hotelSpace.createdDate).format('YYYY-MM-DD HH:mm:ss'),
      lastModifiedById: hotelSpace.lastModifiedById,
      lastModifiedDate: moment(hotelSpace.lastModifiedDate).format('YYYY-MM-DD HH:mm:ss')
    });
  }
}