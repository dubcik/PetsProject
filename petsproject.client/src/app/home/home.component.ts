import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ConfigurationService } from '../services/configuration.service';
import { AnimalDTO, AnimalTypeDTO, ClientDTO, HotelDTO, HotelSpaceDTO } from '../Entity/serverEntitys';
import { Router } from '@angular/router';
import dateFormat, { masks } from "dateformat";


@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit {
  public clients: ClientDTO [] = [];
  public pets: AnimalDTO [] = [];
  public petsTypes: AnimalTypeDTO [] = [];
  public hotels: HotelDTO [] = [];
  public hotelSpaces: HotelSpaceDTO [] = [];
  
  weekDays: { date: Date; display: string }[] = [];

  constructor(
    private http: HttpClient,
    private readonly config: ConfigurationService,
    private router: Router ) {}


  ngOnInit() {
    this.getClients();
    this.getHotels();
    this.getHotelSpaces();
    this.loadWeek(new Date());
  }

  getClients() {
    this.http.get<ClientDTO[]>(this.config.apiUrl+'/api/clients').subscribe(
      (result) => {
        this.clients = result.filter( c =>
          {
            var date = new Date();
            return new Date(c.createdDate) >= new Date(date.getFullYear(), date.getMonth(), 1);
          }
        );
      });
  }

  getHotels() {
    this.http.get<HotelDTO[]>(this.config.apiUrl+'/api/hotels').subscribe(
      (hotels) => {
        this.hotels = hotels;
      });
  }

  getHotelSpaces() {
    this.http.get<HotelSpaceDTO[]>(this.config.apiUrl+'/api/hotelspaces').subscribe(
      (hotelspaces) => {
        this.hotelSpaces = hotelspaces;
      });
  }
  
  goHome(): void {
    this.router.navigate(['/home']);
  }
    title = 'petsproject.client';

  
  dateFormat(data: Date|undefined): string
  {
    return dateFormat(data);
  }

  loadWeek(date: Date) {
 //   const start = startOfWeek(date, { weekStartsOn: 1 }); // Consider Monday as the first day of the week

    this.weekDays = [];
    for (let i = 0; i < 7; i++) {
   //   const date = addDays(start, i);
      this.weekDays.push({ date: date, display: date.toLocaleDateString() });
    }
  }

  getWeekDays() {
    const currentDate = new Date();
    const week = [];
  
    // Starting from Sunday
    const startOfWeek = currentDate.getDate() - currentDate.getDay();
    
    for (let i = 0; i < 7; i++) {
      let day = new Date(currentDate.setDate(startOfWeek + i));
      week.push({
        date: day,
        display: day.toDateString() // You can format this as you need
      });
    }
  
    return week;
  }
  
}
