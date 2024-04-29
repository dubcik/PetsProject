import { HttpClient } from '@angular/common/http';
import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import * as moment from 'moment';
import { AddBookingDTO, AnimalDTO, AnimalTypeDTO, BookingDTO, BookingDTOWithNames, HotelSpaceDTO, UserDTO } from 'src/app/Entity/serverEntitys';
import { ConfigurationService } from 'src/app/services/configuration.service';
import dateFormat, { masks } from "dateformat";

@Component({
  selector: 'app-add-edit-booking',
  templateUrl: './add-edit-booking.component.html',
  styleUrls: ['./add-edit-booking.component.css']
})
export class AddEditBookingComponent implements OnInit {
  minDate: Date = new Date();
  minToDate: Date = new Date();
  minToTime: string = "10:00:00";
  isEdit: boolean = false;
  bookingId!: number | null;
  error: string = '';
  bookingForm!: FormGroup;
  bookingData!: BookingDTOWithNames;
  animals: AnimalDTO[] = [];
  hotelSpaces: HotelSpaceDTO[] = [];
  users: UserDTO[] = [];
  animalTypes: AnimalTypeDTO[] = [];
  
  animalNames: { [key: number]: string } = {};
  hotelSpaceNames: { [key: number]: string } = {};
  userNames: { [key: number]: string } = {};

  constructor(
    private fb: FormBuilder, 
    private http: HttpClient,
    private config: ConfigurationService,
    private dialogRef: MatDialogRef<AddEditBookingComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { bookingId: number}) {
      this.bookingId = data.bookingId == null ? null : data.bookingId;
      this.isEdit = this.bookingId == null ? false : true;
      this.bookingForm = this.fb.group({
        bookingId: [{value:'', disabled: true}, [ Validators.pattern(/^\d+$/)]],
        bookingDateFrom: ['', [Validators.required]],
        bookingTimeFrom: ['', Validators.required],
        bookingDateTo: ['', [Validators.required]],
        bookingTimeTo: ['', Validators.required],
        userId:  ['', [Validators.required]],
        userName: [''],
        hotelSpaceId: ['', [Validators.required]],
        hotelSpaceName: [''],
        animalId: ['', [Validators.required]],
        animalName: [''],
      },{ validators: dateTimeValidator
      }, );
    }

  async ngOnInit(): Promise<void> {
    this.onChanges();
    try {
      await this.loadAnimals();
      await this.loadUsers();
      await this.loadHotelSpaces();
      await this.loadAnimalTypes();
      if (this.bookingId != null ) {
        await this.loadBooking(this.bookingId);
      }
    } catch (error) {
      console.error('Failed to initialize component:', error);
    }
  }

  onChanges(): void {
    this.bookingForm.get('bookingDateFrom')!.valueChanges.subscribe(val => {
      this.minToDate = new Date(val); 
      if (new Date(this.bookingForm.get('bookingDateTo')!.value) < this.minToDate) {
        this.bookingForm.get('bookingDateTo')!.setValue('');
      }
    });

    this.bookingForm.get('bookingTimeFrom')!.valueChanges.subscribe(val => {
      const fromTime = moment(val, 'HH:mm:ss');
      this.minToTime = fromTime.add(1, 'minutes').format('HH:mm:ss'); 
      const toTime = moment(this.bookingForm.get('bookingTimeTo')!.value, 'HH:mm:ss');
      if (toTime.isBefore(fromTime) && this.bookingForm.get('bookingDateFrom')!.value === this.bookingForm.get('bookingDateTo')!.value) {
        this.bookingForm.get('bookingTimeTo')!.setValue(this.minToTime);
      }
    });
  }
  
  private async updateBooking(booking: AddBookingDTO) {
    const url = `${this.config.apiUrl}/api/booking/${this.bookingId}`;
  this.http.put<AddBookingDTO>(url, booking).toPromise().then(
    () => this.dialogRef.close(true),
    (error) => {
      this.error = error.message;
      console.error("Failed to update booking", error);
    }
  );}

  private async saveBooking(booking: AddBookingDTO) {
    const url = `${this.config.apiUrl}/api/booking`;
      this.http.post<AddBookingDTO>(url, booking, { }).toPromise().then(
        () => this.dialogRef.close(true),
        (error) => {
          this.error = error.message;
          console.error("Failed to save new booking", error);
        }
      );
  }

  async loadBooking(bookingId: number | null) {
    if (bookingId != null) {
      await this.http.get<BookingDTO>(`${this.config.apiUrl}/api/booking/${bookingId}`).subscribe(
        (booking) => {
          const bookingWithNames: BookingDTOWithNames = {
            ...booking,
            userName: this.userNames[booking.userId] || 'User not found',
            hotelSpaceName: this.hotelSpaceNames[booking.hotelSpaceId] || 'Room not found',
            animalName: this.animalNames[booking.animalId] || 'Animal not found'
          };
          this.bookingData = bookingWithNames;
          if (this.isEdit) {
            this.minDate = bookingWithNames.bookingDateFrom;
          }
          this.fillForm(this.bookingData);
        },
        error => {
          console.error('Could not load booking:', error);
        }
      );
    }
  }
  
  async loadAnimals() {
    await this.http.get<AnimalDTO[]>(`${this.config.apiUrl}/api/animals`).subscribe(data => {
      this.animals = data;
      data.forEach(
        animal => this.animalNames[animal.animalId] = animal.name);
    }, error => {
      console.error('Could not load animals:', error);
    });
  }

  async loadUsers() {
    await this.http.get<UserDTO[]>(`${this.config.apiUrl}/api/users`).subscribe(data => {
      this.users = data;
      data.forEach(
        user => this.userNames[user.userId] = user.lastName+" "+user.firstName);
    }, error => {
      console.error('Could not load users:', error);
    });
  }

  async loadHotelSpaces() {
    await this.http.get<HotelSpaceDTO[]>(`${this.config.apiUrl}/api/hotelspaces`).subscribe(data => {
      this.hotelSpaces = data;
      data.forEach(
        hotelSpace => this.hotelSpaceNames[hotelSpace.hotelSpaceId] = hotelSpace.spaceName);
    }, error => {
      console.error('Could not load hotel spaces:', error);
    });
  }

  async loadAnimalTypes() {
    await this.http.get<AnimalTypeDTO[]>(`${this.config.apiUrl}/api/animaltypes`).subscribe(data => {
      this.animalTypes = data;
    }, error => {
      console.error('Could not load animal types:', error);
    });
  }


  async save() {
    const formValues = this.bookingForm.value;
    const formData: BookingDTOWithNames  = this.bookingForm.getRawValue();
    const timeFrom = formValues.bookingTimeFrom;
    const timeTo = formValues.bookingTimeTo;

    let anymal = this.animals.filter(a => a.animalId == formData.animalId);
      let hotelSpace = this.hotelSpaces.filter(h => h.hotelSpaceId == formData.hotelSpaceId)
      let anymalTypeName = this.animalTypes.filter(t => t.animalTypeId == hotelSpace[0].animalTypeId)
      if (formData != null && anymal[0].animalTypeId != hotelSpace[0].animalTypeId) {
        this.error = 'The Room is only for ' + anymalTypeName[0].description + '\'s';
      } else if (timeFrom > timeTo) {
        this.error = 'The time To is incorrect';
      } else if (this.bookingForm.valid) {
        const formattedBookingDateFrom = moment(formValues.bookingDateFrom).format('YYYY-MM-DD') + 'T' + formValues.bookingTimeFrom + moment(formValues.bookingDateFrom).format('ZZ'); 
        const formattedBookingDateTo = moment(formValues.bookingDateTo).format('YYYY-MM-DD') + 'T' + formValues.bookingTimeTo + moment(formValues.bookingDateTo).format('ZZ');; 

        const bookingDataToSend: AddBookingDTO = {
            bookingDateFrom: moment(formattedBookingDateFrom).toDate(),
            bookingDateTo: moment(formattedBookingDateTo).toDate(),
            userId: formData.userId,
            hotelSpaceId: formData.hotelSpaceId,
            animalId: formData.animalId
      };
      if (this.bookingId != null) {
        await this.updateBooking(bookingDataToSend);
      } else {
        if (await this.verifyBookingAvailability(formData)) {
          this.error = 'This pet is already booked for the selected time.';
        } else {
          await this.saveBooking(bookingDataToSend)
        }
      }
    } else {
      this.error = 'Form is not valid';
    }
}

  validationToSave(): boolean {
    return !this.bookingForm.valid;
    }

  cancel() {
    this.dialogRef.close(false);
  }

  fillForm(booking: BookingDTOWithNames): void{
    this.bookingForm.setValue({
      bookingId: booking.bookingId,
      bookingDateFrom: moment(booking.bookingDateFrom).format('YYYY-MM-DD'),
      bookingTimeFrom: moment(booking.bookingDateFrom).format('HH:mm'),
      bookingDateTo: moment(booking.bookingDateTo).format('YYYY-MM-DD'),
      bookingTimeTo: moment(booking.bookingDateTo).format('HH:mm'),
      userId: booking.userId,
      userName: booking.userName,
      hotelSpaceId: booking.hotelSpaceId,
      hotelSpaceName: booking.hotelSpaceName,
      animalId: booking.animalId,
      animalName: booking.animalName,
    });
  }

  async verifyBookingAvailability(data: BookingDTOWithNames): Promise<boolean> { // false - exist
    try {
      const bookings = await this.http.get<BookingDTO[]>(`${this.config.apiUrl}/api/booking/animal/${data.animalId}`).toPromise();
      if (!bookings || !Array.isArray(bookings)) {
        console.error('Bookings data is invalid or not an array:', bookings);
        return false;
      }
      const isOverlap = bookings.some(booking => {
        const existingFrom = new Date(booking.bookingDateFrom);
        const existingTo = new Date(booking.bookingDateTo);
        return (existingFrom < data.bookingDateTo && existingTo > data.bookingDateFrom);
      });
      return isOverlap;
    } catch (error) {
      console.error('Could not load bookings:', error);
      return false;
    }
  }
  
  
  dateFormat(data: Date): string
  {
    return dateFormat(data);
  }
}
function dateTimeValidator(group: FormGroup): { [key: string]: any } | null {
  const dateFromControl = group.get('bookingDateFrom');
  const timeFromControl = group.get('bookingTimeFrom');
  const dateToControl = group.get('bookingDateTo');
  const timeToControl = group.get('bookingTimeTo');

  if (dateFromControl && timeFromControl && dateToControl && timeToControl) {
    const fromDateTime = new Date(`${dateFromControl.value}T${timeFromControl.value}`);
    const toDateTime = new Date(`${dateToControl.value}T${timeToControl.value}`);

    // Check if "to" datetime is after "from" datetime
    if (toDateTime <= fromDateTime) {
      return { dateTimeInvalid: 'End date and time must be later than start date and time.' };
    }
  }
  return null;
}
