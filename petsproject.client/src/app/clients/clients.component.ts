import { AfterViewInit, Component, OnInit, ViewChild } from '@angular/core';
import { ClientDTO } from '../Entity/serverEntitys';
import { HttpClient } from '@angular/common/http';
import { ConfigurationService } from '../services/configuration.service';
import { MatDialog } from '@angular/material/dialog';
import { ViewEditClientComponent } from '../dialog/view-edit-client/view-edit-client.component';
import { AuthService } from '../service/auth.service';
import { DeleteClientComponent } from '../dialog/delete-client/delete-client.component';
import { MatTableDataSource } from '@angular/material/table';
import { AddClientComponent } from '../dialog/add-client/add-client.component';
import { MatPaginator } from '@angular/material/paginator';

@Component({
  selector: 'app-clients',
  templateUrl: './clients.component.html',
  styleUrls: ['./clients.component.css']
})
export class ClientsComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  
  isAdmin: boolean = false;
  clients = new MatTableDataSource<ClientDTO>();
  displayedColumns: string[] = ['clientId', 'name', 'surname', 'phoneNumber', 'hasPet', 'actions'];

  constructor(
    private http: HttpClient,
    private config: ConfigurationService,
    private dialog: MatDialog,
    private authService: AuthService
    ) { 
      this.authService.currentUserValue.role === 'Admin' ? this.isAdmin = true : this.isAdmin = false;
    }

  ngOnInit(): void {
    this.clients.filterPredicate = (data: ClientDTO, filter: string) => {
      const dataStr = Object.keys(data).reduce((currentTerm: string, key: string) => {
        return currentTerm + (data as any)[key] + '◬';
      }, '').toLowerCase();
      const transformedFilter = filter.trim().toLowerCase();
      return dataStr.indexOf(transformedFilter) != -1;
    };
    this.loadClients();
  }

  ngAfterViewInit() {
    this.clients.paginator = this.paginator;
  }

  loadClients() {
    this.http.get<ClientDTO[]>(`${this.config.apiUrl}/api/clients`).subscribe(data => {
      this.clients.data = data;
    });
  }

  viewClient(clientId: number) {
    const dialogRef = this.dialog.open(ViewEditClientComponent, {
      width: '300px',
      data: { clientId: clientId, isEdit: false }
    });
    dialogRef.afterClosed().subscribe(
      result => {
        this.reloadIfNeeded(result);
      });
  }

  editClient(clientId: number) {
    const dialogRef = this.dialog.open(ViewEditClientComponent, {
      width: '300px',
      data: { clientId: clientId, isEdit: true }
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
        this.loadClients();
        break;
      case 'false':
        break;
      default:
        break;
    }
  }

  deleteClient(clientId: number) {
    const dialogRef = this.dialog.open(DeleteClientComponent, {
      width: '300px',
      data: { clientId: clientId }
    });
    dialogRef.afterClosed().subscribe(
      result => {
        this.reloadIfNeeded(result);
      });
  }

  addClient() {
    const dialogRef = this.dialog.open(AddClientComponent, {
      width: '300px'
    });
    dialogRef.afterClosed().subscribe(
      result => {
        this.reloadIfNeeded(result);
      });
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;
    this.clients.filter = filterValue.trim().toLowerCase();
  
    if (this.clients.paginator) {
      this.clients.paginator.firstPage();
    }
  }
}
