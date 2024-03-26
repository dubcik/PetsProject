import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../service/auth.service';
import { ConfigurationService } from '../services/configuration.service';
import { AnimalDTO, AnimalTypeDTO, ClientDTO, HotelDTO, HotelSpaceDTO } from '../Entity/serverEntitys';
import { Router } from '@angular/router';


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
  constructor(
    private http: HttpClient,
    private authService: AuthService,
    private readonly config: ConfigurationService,
    private router: Router ) {}


  ngOnInit() {
    this.getClients();
    this.getPets();
    this.getPetTypes();
    this.getHotels();
    this.getHotelSpaces();
  }

  getClients() {
    this.http.get<ClientDTO[]>(this.config.apiUrl+'/api/clients').subscribe(
      (result) => {
        this.clients = result;
      });
  }

  getPets() {
    this.http.get<AnimalDTO[]>(this.config.apiUrl+'/api/animals').subscribe(
      (pets) => {
        this.pets = pets;
      });
  }

  getPetTypes() {
    this.http.get<AnimalTypeDTO[]>(this.config.apiUrl+'/api/animaltypes').subscribe(
      (petsTypes) => {
        this.petsTypes = petsTypes;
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

  logout(): void {
    this.authService.logout();
  }
  
goHome(): void {
  this.router.navigate(['/home']);
}
  title = 'petsproject.client';

}
