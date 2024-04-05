import { Component, OnInit } from '@angular/core';
import { AnimalDTO } from '../Entity/serverEntitys';
import { HttpClient } from '@angular/common/http';
import { ConfigurationService } from '../services/configuration.service';

@Component({
  selector: 'app-animals',
  templateUrl: './animals.component.html',
  styleUrls: ['./animals.component.css']
})
export class AnimalsComponent implements OnInit {
  public animals: AnimalDTO[] = [];

  constructor(private http: HttpClient, private config: ConfigurationService) { }

  ngOnInit(): void {
    this.loadAnimals();
  }

  loadAnimals() {
    this.http.get<AnimalDTO[]>(`${this.config.apiUrl}/api/animals`).subscribe(data => {
      this.animals = data;
    });
  }

}
