import { Component } from '@angular/core';
import { AuthService } from '../service/auth.service.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  username: string = '';
  password: string = '';
  error: string = '';

  constructor(
    private authService: AuthService, 
    private router: Router) { }

    login() {
      this.authService.login(this.username, this.password).subscribe({
        next: (data) => {
          this.router.navigate(['/home']);
        },
        error: (err) => {
          this.error = 'Failed to login: ' + (err.error || 'Unknown error');
        }
      });
    }
}
