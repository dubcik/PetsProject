import { Component, OnInit } from '@angular/core';
import { MatDialogRef } from '@angular/material/dialog';
import { AuthService } from 'src/app/service/auth.service';

@Component({
  selector: 'app-session-expired-dialog',
  templateUrl: './session-expired-dialog.component.html',
  styleUrls: ['./session-expired-dialog.component.css']
})
export class SessionExpiredDialogComponent {

  constructor(
    public dialogRef: MatDialogRef<SessionExpiredDialogComponent>,
    private authService: AuthService
  ) {}

  logout(): void {
    this.authService.logout();
    this.dialogRef.close(true);
  }

  close(): void {
    this.dialogRef.close(false);
  }
}