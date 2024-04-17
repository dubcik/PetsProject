import { AfterViewInit, Component, OnInit, ViewChild } from '@angular/core';
import { MatPaginator } from '@angular/material/paginator';
import { AnimalDTO, BookingDTO, BookingDTOWithNames, HotelSpaceDTO, UserDTO } from '../Entity/serverEntitys';
import { MatTableDataSource } from '@angular/material/table';
import { HttpClient } from '@angular/common/http';
import { ConfigurationService } from '../services/configuration.service';
import { MatDialog } from '@angular/material/dialog';
import { AuthService } from '../service/auth.service';
import { AddEditBookingComponent } from '../dialog/add-edit-booking/add-edit-booking.component';
import { DeleteCloseBookingComponent } from '../dialog/delete-close-booking/delete-close-booking.component';
import dateFormat, { masks } from "dateformat";

@Component({
  selector: 'app-booking',
  templateUrl: './booking.component.html',
  styleUrls: ['./booking.component.css']
})
export class BookingComponent implements OnInit, AfterViewInit {
  
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  bookings = new MatTableDataSource<BookingDTOWithNames>();
  isAdmin: boolean = false;
  displayedColumns: string[] = ['bookingId', 'bookingDateFrom', 'bookingDateTo', 'userName', 'hotelSpaceName', 'animalName', 'actions'];
  animals: AnimalDTO[] = [];
  hotelSpaces: HotelSpaceDTO[] = [];
  users: UserDTO[] = [];
  today= new Date();
  todayLocal = '';
  history: boolean = false;
    
  animalNames: { [key: number]: string } = {};
  hotelSpaceNames: { [key: number]: string } = {};
  userNames: { [key: number]: string } = {};
  constructor( 
    private http: HttpClient,
    private config: ConfigurationService,
    private dialog: MatDialog,
    private authService: AuthService) { 
      this.authService.currentUserValue.role === 'Admin' ? this.isAdmin = true : this.isAdmin = false;
    }

  async ngOnInit(): Promise<void> {
    await this.initializeData();
  }
  
  async initializeData(): Promise<void> {
    await this.loadAnimals();
    await this.loadUsers();
    await this.loadHotelSpaces();
    await this.loadBookings(); // Pass the current state of `history` to loadBookings
  }

  ngAfterViewInit() {
    this.bookings.paginator = this.paginator;
  }
  
  async loadBookings(history: boolean = false) { 
    this.history = history;
    await this.http.get<BookingDTO[]>(`${this.config.apiUrl}/api/booking`).subscribe(
      bookings => {
        let filteredBooking = bookings.filter(b => 
          {
            return new Date(b.bookingDateTo) >= new Date();
          }
        );
        let validBookings = history ? bookings : filteredBooking;
        console.log(validBookings);
        const bookingWithNames = validBookings.map(booking => ({
          ...booking,
          userName: this.userNames[booking.userId] || 'User not found',
          hotelSpaceName: this.hotelSpaceNames[booking.hotelSpaceId] || 'Room not found',
          animalName: this.animalNames[booking.animalId] || 'Animal not found',
          bookingDateFrom: new Date(booking.bookingDateFrom),
          bookingDateTo: new Date(booking.bookingDateTo),
        }));
    this.bookings.data = bookingWithNames;
    this.bookings.paginator = this.paginator;
  }, error => {
    console.error('Could not load bookings:', error);
  });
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


  addBooking() {
    const dialogRef = this.dialog.open(AddEditBookingComponent, {
    width: '300px',
    data: { animalId: null }
  });
  dialogRef.afterClosed().subscribe(
    result => {
      this.reloadIfNeeded(result);
    });
  }

  editBooking(Id: number) {
    const dialogRef = this.dialog.open(AddEditBookingComponent, {
    width: '300px',
    data: { bookingId: Id }
  });
  dialogRef.afterClosed().subscribe(
    result => {
      this.reloadIfNeeded(result);
    });}

  deleteBooking(booking: BookingDTO, close: boolean) {
    const dialogRef = this.dialog.open(DeleteCloseBookingComponent, {
    width: '300px',
    data: { 
      selectedBooking: booking,
      isClose: close 
    }
  });
  dialogRef.afterClosed().subscribe(
    result => {
      this.reloadIfNeeded(result);
    });}

  
  private reloadIfNeeded(result: any) {
    switch (result) {
      case true:
        this.loadBookings();
        break;
      case false:
        break;
      default:
        break;
    }
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;
    this.bookings.filter = filterValue.trim().toLowerCase();
  
    if (this.bookings.paginator) {
      this.bookings.paginator.firstPage();
    }
  }

  dateFormat(data: Date): string
  {
    return dateFormat(data);
  }
}
