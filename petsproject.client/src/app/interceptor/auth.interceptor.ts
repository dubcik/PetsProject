import { Injectable } from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor,
  HttpErrorResponse
} from '@angular/common/http';
import { Observable, catchError, throwError } from 'rxjs';
import { AuthService } from '../service/auth.service.service';
import { MatDialog } from '@angular/material/dialog';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {

  private isRefreshingToken: boolean = false;
  
  constructor(
    private authService: AuthService,
    private readonly dialog: MatDialog
    ) {}
  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    const currentUser = this.authService.currentUserValue;
    if (currentUser && currentUser.token) {
      request = request.clone({
        setHeaders: { 
          Authorization: `Bearer ${currentUser.token}`
        }
      });
    }
  
    return next.handle(request).pipe(
      catchError(error => {
          if (error instanceof HttpErrorResponse) {
              switch (error.status) {
                  case 400:
                      return this.handle4XXError(request, error);
                  case 401:
                    return this.handle4XXError(request, error);
              }
          }

          return throwError(() => error);
      }));
  }

  private handle4XXError(request: HttpRequest<any>, error: HttpErrorResponse): Observable<HttpEvent<any>> {
    if (request.url.includes('/api/auth/login')) {
        //this.dialog.open(SessionExpiredDialogComponent);
        throw new InvalidRefreshTokenError();
    }
    return throwError(() => error);
}

}
export class InvalidRefreshTokenError extends Error {
  constructor() {
      super('invalid refresh token');

      this.name = InvalidRefreshTokenError.name;

      Object.setPrototypeOf(this, InvalidRefreshTokenError.prototype);
  }
}