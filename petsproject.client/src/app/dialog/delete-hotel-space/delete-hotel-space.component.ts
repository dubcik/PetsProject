import { HttpClient } from '@angular/common/http';
import { Component, Inject, OnInit } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { ConfigurationService } from 'src/app/services/configuration.service';

@Component({
  selector: 'app-delete-hotel-space',
  templateUrl: './delete-hotel-space.component.html',
  styleUrls: ['./delete-hotel-space.component.css']
})
export class DeleteHotelSpaceComponent implements OnInit {
  error: string = '';
  hotelSpaceId: number;

  constructor(
    private dialogRef: MatDialogRef<DeleteHotelSpaceComponent>,
    private http: HttpClient,
    private config: ConfigurationService,
    @Inject(MAT_DIALOG_DATA) public data: { hotelSpaceId: number }
  ) {
    this.hotelSpaceId = data.hotelSpaceId;
  }

  ngOnInit(): void {}

  delete(): void {
    console.log('Delete Hotel Space with id: ', this.hotelSpaceId);
      const url = `${this.config.apiUrl}/api/hotelspaces/${this.hotelSpaceId}`;
      this.http.delete<any>(url, { }).toPromise().then(
        () => this.dialogRef.close('refresh'),
        (error) => {
          this.error = error.message;
        }
      );
  }

  cancel(): void {
    this.dialogRef.close();
  }
}
