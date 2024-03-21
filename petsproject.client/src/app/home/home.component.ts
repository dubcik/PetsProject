import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../service/auth.service';
import { ConfigurationService } from '../services/configuration.service';

interface AnimalDTO {
  // Assuming structure for AnimalDTO; adjust according to actual definition
}
interface ClientDTO  {
  clientId: number;
  idnp: string;
  surname: string;
  name: string;
  phoneNumber: string;
  address: string;
  createdDate: Date;
  veterinarName: string;
  veterinarContact: string;
  animals?: AnimalDTO[];
}

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit {
  public clients: ClientDTO [] = [];
  constructor(
    private http: HttpClient,
    private authService: AuthService,
    private readonly config: ConfigurationService ) {}


  ngOnInit() {
    this.getForecasts();
  }

  getForecasts() {
    this.http.get<ClientDTO[]>(this.config.apiUrl+'/api/clients').subscribe(
      (result) => {
        this.clients = result;
      },
      (error) => {
        console.error(error);
      }
    );
  }

  logout(): void {
    this.authService.logout();
  }

  title = 'petsproject.client';

}
