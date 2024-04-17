// hotel-spaces.component.ts
import { AfterViewInit, ChangeDetectorRef, Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { HttpClient } from '@angular/common/http';
import { ConfigurationService } from 'src/app/services/configuration.service';
import { AuthService } from 'src/app/service/auth.service';
import { HotelSpaceDTO } from 'src/app/Entity/serverEntitys';
import { AddEditHotelSpaceComponent } from 'src/app/dialog/add-edit-hotel-space/add-edit-hotel-space.component';
import { DeleteHotelSpaceComponent } from 'src/app/dialog/delete-hotel-space/delete-hotel-space.component';
import { MatPaginator } from '@angular/material/paginator';

@Component({
  selector: 'app-hotel-spaces',
  templateUrl: './hotel-spaces.component.html',
  styleUrls: ['./hotel-spaces.component.css']
})
export class HotelSpacesComponent implements OnInit, AfterViewInit {

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  authenticatedUser: any;

  hotelSpaces = new MatTableDataSource<HotelSpaceDTO>(); 
  isAdmin: boolean = false;
  displayedColumns: string[] = ['hotelName', 'spaceName', 'totalCapacity', 'freeSpaces', 'actions'];

  constructor(
    private changeDetectorRefs: ChangeDetectorRef,
    private http: HttpClient,
    private config: ConfigurationService,
    private dialog: MatDialog,
    private authService: AuthService
  ) { 
    this.authService.currentUserValue.role === 'Admin' ? this.isAdmin = true : this.isAdmin = false;
    this.authenticatedUser = this.authService.getUserId();
  }

  async ngOnInit(): Promise<void> {
    this.hotelSpaces.filterPredicate = (data: HotelSpaceDTO, filter: string) => {
      const dataStr = Object.keys(data).reduce((currentTerm: string, key: string) => {
        return currentTerm + (data as any)[key] + '◬';
      }, '').toLowerCase();
      const transformedFilter = filter.trim().toLowerCase();
      return dataStr.indexOf(transformedFilter) != -1;
    };
    this.loadHotelSpaces();
  }

  ngAfterViewInit() {
    this.hotelSpaces.paginator = this.paginator;
  }
  
  refreshData() {
    this.loadHotelSpaces();
    this.changeDetectorRefs.detectChanges();
  }

  loadHotelSpaces() {
      this.http.get<HotelSpaceDTO[]>(`${this.config.apiUrl}/api/hotelspaces`).subscribe(data => {
        this.hotelSpaces.data = data;
      }, error => {
        console.error('Could not load hotel spaces:', error);
      });
  }

  addHotelSpace() {
      const dialogRef = this.dialog.open(AddEditHotelSpaceComponent, {
        width: '400px',
        data: { userId: this.authenticatedUser}
      });
      dialogRef.afterClosed().subscribe(result => {
        if (result === 'refresh') {
          this.loadHotelSpaces();
        }
      }); 
  }
  
  editHotelSpace(hotelSpaceId: number) { 
      const dialogRef = this.dialog.open(AddEditHotelSpaceComponent, {
        width: '400px',
        data: { hotelSpaceIds: hotelSpaceId, userId: this.authenticatedUser }
      });
      dialogRef.afterClosed().subscribe(result => {
        if (result === 'refresh') {
          this.loadHotelSpaces();
        }
      });
  }

  deleteHotelSpace(hotelSpaceId: number) { 
      const dialogRef = this.dialog.open(DeleteHotelSpaceComponent, {
        width: '400px',
        data: { hotelSpaceId }
      });
      dialogRef.afterClosed().subscribe(result => {
        if (result === 'refresh') {
          this.loadHotelSpaces();
        }
      });
  }
  
  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;
    this.hotelSpaces.filter = filterValue.trim().toLowerCase();
  
    if (this.hotelSpaces.paginator) {
      this.hotelSpaces.paginator.firstPage();
    }
  }
}
