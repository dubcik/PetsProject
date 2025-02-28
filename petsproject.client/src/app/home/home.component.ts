import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ConfigurationService } from '../services/configuration.service';
import { AnimalDTO, AnimalTypeDTO, BookingDTO, BookingDTOWithNames, ClientDTO, HotelDTO, HotelSpaceDTO, UserDTO } from '../Entity/serverEntitys';
import { Router } from '@angular/router';
import dateFormat from "dateformat";


@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit {
  public clients: ClientDTO[] = [];
  public pets: AnimalDTO[] = [];
  public petsTypes: AnimalTypeDTO[] = [];
  public hotels: HotelDTO[] = [];
  public hotelSpaces: HotelSpaceDTO[] = [];
  public bookings: BookingDTOWithNames[] = [];
  animals: AnimalDTO[] = [];
  users: UserDTO[] = [];

  monthDays: { date?: Date; bookings: BookingDTOWithNames[]; spanStart?: BookingDTOWithNames; spanEnd?: boolean }[] = [];
  animalNames: { [key: number]: string } = {};
  hotelSpaceNames: { [key: number]: string } = {};
  userNames: { [key: number]: string } = {};

  currentMonth: Date = new Date();
  dayNames: string[] = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];

  constructor(
    private http: HttpClient,
    private readonly config: ConfigurationService,
    private router: Router) { }


  async ngOnInit() {
    this.getClients();
    this.getHotels();

    await Promise.all([
      this.loadAnimals(),
      this.loadUsers(),
      this.loadHotelSpaces()
    ]);

    await this.loadBookings();
    this.loadMonth(this.currentMonth);
  }

  previousMonth() {
    this.currentMonth = new Date(this.currentMonth.getFullYear(), this.currentMonth.getMonth() - 1, 1);
    this.loadMonth(this.currentMonth);
  }

  nextMonth() {
    this.currentMonth = new Date(this.currentMonth.getFullYear(), this.currentMonth.getMonth() + 1, 1);
    this.loadMonth(this.currentMonth);
  }

  getClients() {
    this.http.get<ClientDTO[]>(`${this.config.apiUrl}/api/clients`).subscribe(clients => {
      const startOfMonth = new Date();
      startOfMonth.setDate(1);  // Set to the first of the current month
      startOfMonth.setHours(0, 0, 0, 0);  // Reset time to the very start of the day

      this.clients = clients.filter(client =>
        new Date(client.createdDate) >= startOfMonth);
    });
    /*this.http.get<ClientDTO[]>(this.config.apiUrl+'/api/clients').subscribe(
      (result) => {
        this.clients = result.filter( c =>
          {
            var date = new Date();
            return new Date(c.createdDate) >= new Date(date.getFullYear(), date.getMonth(), 1);
          }
        );
      });*/
  }

  getHotels() {
    this.http.get<HotelDTO[]>(this.config.apiUrl + '/api/hotels').subscribe(
      (hotels) => {
        this.hotels = hotels;
      });
  }

  /* getHotelSpaces() {
     this.http.get<HotelSpaceDTO[]>(this.config.apiUrl+'/api/hotelspaces').subscribe(
       (hotelspaces) => {
         this.hotelSpaces = hotelspaces;
       });
   }*/

  goHome(): void {
    this.router.navigate(['/home']);
  }

  dateFormat(data: Date | undefined): string {
    return dateFormat(data);
  }

  loadMonth(date: Date) {
    const startOfMonth = new Date(date.getFullYear(), date.getMonth(), 1);
    const endOfMonth = new Date(date.getFullYear(), date.getMonth() + 1, 0);
    const daysInMonth = endOfMonth.getDate();
    const startDayOfWeek = startOfMonth.getDay() - 1;

    this.monthDays = [];

    // Fill in the days from the previous month
    for (let i = 0; i < startDayOfWeek; i++) {
      this.monthDays.push({ date: null as unknown as Date, bookings: [] });
    }

    // Fill in the days for the current month
    for (let day = 1; day <= daysInMonth; day++) {
      this.monthDays.push({ date: new Date(date.getFullYear(), date.getMonth(), day), bookings: [] });
    }

    // Add bookings to days
    this.bookings.forEach(booking => {
      //const bookingStart = new Date(booking.bookingDateFrom);
      //const bookingEnd = new Date(booking.bookingDateTo);
      const bookingStart = this.stripTime(new Date(booking.bookingDateFrom));
      const bookingEnd = this.stripTime(new Date(booking.bookingDateTo));
      const bookingStartWithinMonth = bookingStart >= startOfMonth && bookingStart <= endOfMonth;
      const bookingEndWithinMonth = bookingEnd >= startOfMonth && bookingEnd <= endOfMonth;

      if (bookingStartWithinMonth || bookingEndWithinMonth) {
        this.monthDays.forEach(monthDay => {

          if (monthDay.date && bookingStart <= monthDay.date && monthDay.date <= bookingEnd) {
            monthDay.bookings.push(booking);

            // Convert both dates to strings for a proper comparison
            const monthDayString = monthDay.date.toISOString().split('T')[0];
            const bookingStartDateString = bookingStart.toISOString().split('T')[0];
            const bookingEndDateString = bookingEnd.toISOString().split('T')[0];

            if (monthDayString === bookingStartDateString) {
              monthDay.spanStart = booking;
            }

            if (monthDayString === bookingEndDateString) {
              monthDay.spanEnd = true;
            }
          }
        });
      }
    });
  }

  private stripTime(date: Date): Date {
    return new Date(date.getFullYear(), date.getMonth(), date.getDate());
  }

  calculateSpanWidth(booking: BookingDTOWithNames): string {
    const start = new Date(booking.bookingDateFrom).getTime();
    const end = new Date(booking.bookingDateTo).getTime();
    const spanDays = (end - start) / (1000 * 3600 * 24) + 1; // Plus one to include the end day
    const spanWidth = spanDays * 14.2857; // Adjust the width (100px here) as per your calendar's cell width
    return `${spanWidth}px`;
  }

  getTooltipText(booking: BookingDTOWithNames): string {
    const formatDate = (date: Date): string => {
      const day = date.getDate().toString().padStart(2, '0');
      const month = (date.getMonth() + 1).toString().padStart(2, '0'); // Months are zero-based
      const year = date.getFullYear();
      return `${day}/${month}/${year}`;
    };

    const bookingStartFormatted = formatDate(new Date(booking.bookingDateFrom));
    const bookingEndFormatted = formatDate(new Date(booking.bookingDateTo));

    return `${booking.animalName}\n${bookingStartFormatted} - ${bookingEndFormatted}\n${booking.hotelSpaceName}`;
  }


  /*getBookingsForDay(date: Date): BookingDTOWithNames[] {
    const dateString = date.toISOString().split('T')[0];
  
    return this.bookings.filter(booking => {
      const bookingDateFrom = new Date(booking.bookingDateFrom).toISOString().split('T')[0];
      const bookingDateTo = new Date(booking.bookingDateTo).toISOString().split('T')[0];
      return bookingDateFrom === dateString || bookingDateTo === dateString;
    });
  }*/
  async loadBookings(history: boolean = false) {
    await this.http.get<BookingDTO[]>(`${this.config.apiUrl}/api/booking`).subscribe(
      bookings => {
        const now = new Date();
        const startOfMonth = new Date(now.getFullYear(), now.getMonth(), 1);
        const endOfMonth = new Date(now.getFullYear(), now.getMonth() + 1, 1);

        let filteredBooking = bookings.filter(b => {
          const bookingDateTo = new Date(b.bookingDateTo);
          return bookingDateTo >= startOfMonth && bookingDateTo < endOfMonth;
        });
        this.bookings = this.mapBookingsWithNames(filteredBooking);
        console.log(this.bookings);
        this.loadMonth(this.currentMonth);
      }, error => {
        console.error('Could not load bookings:', error);
      });
  }

  async loadAnimals(): Promise<boolean> {
    await this.http.get<AnimalDTO[]>(`${this.config.apiUrl}/api/animals`).subscribe(data => {
      this.animals = data;
      data.forEach(
        animal => this.animalNames[animal.id] = animal.name);
    }, error => {
      console.error('Could not load animals:', error);
    });
    return true;
  }

  async loadUsers(): Promise<boolean> {
    await this.http.get<UserDTO[]>(`${this.config.apiUrl}/api/users`).subscribe(data => {
      this.users = data;
      data.forEach(
        user => this.userNames[user.userId] = user.lastName + " " + user.firstName);
    }, error => {
      console.error('Could not load users:', error);
    });
    return true;
  }

  async loadHotelSpaces(): Promise<boolean> {
    await this.http.get<HotelSpaceDTO[]>(`${this.config.apiUrl}/api/hotelspaces`).subscribe(data => {
      this.hotelSpaces = data;
      data.forEach(
        hotelSpace => this.hotelSpaceNames[hotelSpace.hotelSpaceId] = hotelSpace.spaceName);
    }, error => {
      console.error('Could not load hotel spaces:', error);
    });
    return true;
  }


  private mapBookingsWithNames(bookings: BookingDTO[]): BookingDTOWithNames[] {
    return bookings.map(booking => ({
      ...booking,
      userName: this.userNames[booking.userId] || 'User not found',
      hotelSpaceName: this.hotelSpaceNames[booking.hotelSpaceId] || 'Room not found',
      animalName: this.animalNames[booking.animalId] || 'Animal not found'
    }));
  }
}
