import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { ConfigurationService } from '../services/configuration.service';
import { Router } from '@angular/router';
import { jwtDecode } from 'jwt-decode';

interface LoginResult {
  token: string;
}

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private currentUserSubject: BehaviorSubject<any>;
  public currentUser: Observable<any>;
  session: any;

  constructor(
    private http: HttpClient,    
    private readonly config: ConfigurationService,
    private router: Router ) {
    const storedUser = localStorage.getItem('currentUser');
    const user = storedUser ? JSON.parse(storedUser) : null;
    this.currentUserSubject = new BehaviorSubject<any>(user);
    this.currentUser = this.currentUserSubject.asObservable();
  }

  public get currentUserValue() {
    return this.currentUserSubject.value;
  }

  login(username: string, password: string) {
    return this.http.post<{token: string}>(`${this.config.apiUrl}/api/auth/login`, { username, password })
      .pipe(
        map(response => {
          const tokenDecoded: any = jwtDecode(response.token);
          const userWithRole = { 
            userId: tokenDecoded.nameid,
            role: tokenDecoded.role , 
            token: response.token};
          localStorage.setItem('currentUser', JSON.stringify(userWithRole));
        
          this.currentUserSubject.next(userWithRole);
          return userWithRole;
        }),
        catchError(error => {
          const backendErrorMessage = error.error || 'Unknown error';
          console.error('Login error:', backendErrorMessage);
          return throwError(() => new Error(backendErrorMessage));
        })
      );
  }

  logout() {
    this.http.post(`${this.config.apiUrl}/api/auth/logout`, {})
      .pipe(
        catchError(error => {
          const backendErrorMessage = error.error?.message || 'Unknown error';
          console.error('Logout error:', backendErrorMessage);
          return throwError(() => new Error(backendErrorMessage));
        })
      )
      .subscribe({
        next: (response) => {
          console.log('Logout successful:', response);
          // Proceed with client-side logout
          localStorage.removeItem('currentUser');
          this.currentUserSubject.next(null);
          this.router.navigateByUrl('/login');
        },
        error: (error) => 
          {
            localStorage.removeItem('currentUser');
            this.currentUserSubject.next(null);
          console.error('Logout failed:', error)
            this.router.navigate(['/login']);
        }
      });
}

  isAuthenticated(): boolean {
    return !!this.currentUserValue;
  }

  getUserId(): any {
    return this.currentUserValue.userId;
  }
}

