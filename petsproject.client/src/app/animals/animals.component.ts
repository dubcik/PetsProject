import { Component, OnInit } from '@angular/core';
import { AnimalDTO, AnimalDTOWithAnimalTypeName, AnimalTypeDTO } from '../Entity/serverEntitys';
import { HttpClient } from '@angular/common/http';
import { ConfigurationService } from '../services/configuration.service';
import { MatTableDataSource } from '@angular/material/table';
import { MatDialog } from '@angular/material/dialog';
import { AuthService } from '../service/auth.service';
import { DeleteAnimalComponent } from '../dialog/delete-animal/delete-animal.component';
import { AddAnimalComponent } from '../dialog/add-animal/add-animal.component';

@Component({
  selector: 'app-animals',
  templateUrl: './animals.component.html',
  styleUrls: ['./animals.component.css']
})
export class AnimalsComponent implements OnInit {
  animals = new MatTableDataSource<AnimalDTOWithAnimalTypeName>(); 
  isAdmin: boolean = false;
  displayedColumns: string[] = ['clientId', 'animalName', 'animalType', 'actions'];
  animalTypeNames: { [key: number]: string } = {};

  constructor(
    private http: HttpClient,
    private config: ConfigurationService,
    private dialog: MatDialog,
    private authService: AuthService) { 
      this.authService.currentUserValue.role === 'Admin' ? this.isAdmin = true : this.isAdmin = false;}

  async ngOnInit(): Promise<void> {
    await this.loadAnimalTypes();
    this.loadAnimals();
  }

  loadAnimals() {
    this.http.get<AnimalDTO[]>(`${this.config.apiUrl}/api/animals`).subscribe(data => {
      const animalsWithTypeName = data.map(animal => ({
        ...animal,
        animalTypename: this.animalTypeNames[animal.animalTypeId] || 'Type not found'
      }));
      this.animals.data = animalsWithTypeName;
    }, error => {
      console.error('Could not load animals:', error);
    });
  }
  async loadAnimalTypes() {
    await this.http.get<AnimalTypeDTO[]>(`${this.config.apiUrl}/api/animaltypes`).subscribe(data => {
      data.forEach(
        type => this.animalTypeNames[type.animalTypeId] = type.description);
    }, error => {
      console.error('Could not load animal types:', error);
    });
  }
  

  addAnimal() {
    const dialogRef = this.dialog.open(AddAnimalComponent, {
      width: '300px',
      data: { animalId: null }
    });
    dialogRef.afterClosed().subscribe(
      result => {
        this.reloadIfNeeded(result);
      });
  }

  editAnimal(animalId: number)  {
    const dialogRef = this.dialog.open(AddAnimalComponent, {
      width: '300px',
      data: { animalId: animalId }
    });
    dialogRef.afterClosed().subscribe(
      result => {
        this.reloadIfNeeded(result);
      });
  }

  deleteAnimal(animalId: number) {
    const dialogRef = this.dialog.open(DeleteAnimalComponent, {
      width: '300px',
      data: { animalId: animalId }
    });
    dialogRef.afterClosed().subscribe(
      result => {
        this.reloadIfNeeded(result);
      });
  }

  private reloadIfNeeded(result: any) {
    let resultCase = 'default';
    if (result === true) {
      resultCase = 'true';
    } else if (result === false) {
      resultCase = 'false';
    }

    switch (resultCase) {
      case 'true':
        this.loadAnimals();
        break;
      case 'false':
        break;
      default:
        break;
    }
  }
}
