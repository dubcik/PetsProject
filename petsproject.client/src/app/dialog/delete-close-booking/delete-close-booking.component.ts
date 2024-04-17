import { HttpClient } from '@angular/common/http';
import { Component, Inject, OnInit } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import dateFormat, { masks } from "dateformat";
import * as moment from 'moment';
import { AddBookingDTO, BookingDTO } from 'src/app/Entity/serverEntitys';
import { ConfigurationService } from 'src/app/services/configuration.service';

@Component({
  selector: 'app-delete-close-booking',
  templateUrl: './delete-close-booking.component.html',
  styleUrls: ['./delete-close-booking.component.css']
})
export class DeleteCloseBookingComponent implements OnInit {
  error: string = '';
  selectedBooking: BookingDTO;
  isClose: boolean;

  constructor(
    private dialogRef: MatDialogRef<DeleteCloseBookingComponent>,
    private http: HttpClient,
    private config: ConfigurationService,
    @Inject(MAT_DIALOG_DATA) public data: { selectedBooking: BookingDTO, isClose: boolean }
  ) {
    this.selectedBooking = data.selectedBooking;
    this.isClose = data.isClose;
  }

  ngOnInit(): void {
  }

  async delete(): Promise<void> {
    if(this.isClose)
      {
        let bookingDateFrom = moment(this.selectedBooking.bookingDateFrom).add(3,'hours').toString();
        let bookingDateTo = moment().add(3,"hours").toString();
        const bookingDataToSend: AddBookingDTO = {
          bookingDateFrom: new Date(bookingDateFrom),
          bookingDateTo: new Date(bookingDateTo),
          userId: this.selectedBooking.userId,
          hotelSpaceId: this.selectedBooking.hotelSpaceId,
          animalId: this.selectedBooking.animalId
    };
        await this.updateBooking(bookingDataToSend);
      } else {
        const url = `${this.config.apiUrl}/api/booking/${this.selectedBooking.bookingId}`;
          this.http.delete<any>(url, { }).toPromise().then(
            () => this.dialogRef.close(true),
            (error) => {
              this.error = error.message;
            }
          );
      }
  }

  private async updateBooking(booking: AddBookingDTO) {
    const url = `${this.config.apiUrl}/api/booking/${this.selectedBooking.bookingId}`;
    await this.http.put<AddBookingDTO>(url, booking).toPromise().then(
        () => this.dialogRef.close(true),
        (error) => {
          this.error = error.message;
          console.error("Failed to update booking", error);
        }
      );
  }

  cancel(): void {
   this.dialogRef.close(false);
  }
}
