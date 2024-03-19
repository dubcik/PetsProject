import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { ConfigurationService } from './services/configuration.service';
import { AuthService } from './service/auth.service.service';
import { Router } from '@angular/router';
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
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  public clients: ClientDTO [] = [];

  constructor(private http: HttpClient,    
    private readonly config: ConfigurationService,
    private authService: AuthService, 
    private router: Router) {}

  ngOnInit() {  
    //this.getForecasts();
  }

  logout() {
    this.authService.logout(); // Assuming `logout` method clears authentication data
    this.router.navigate(['/login']); // Navigate to login or another appropriate route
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

  title = 'petsproject.client';
}
