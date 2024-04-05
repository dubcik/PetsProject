import { Component } from '@angular/core';
import { AuthService } from '../service/auth.service';
import { Router } from '@angular/router';
import { ConfigurationService } from '../services/configuration.service';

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
          console.log("Current user value after login: ", this.authService.currentUserValue);
          this.router.navigate(['/home']);
        },
        error: (err) => {
          this.error = 'Failed to login: ' + (err.message == "Unauthorized" ? "Incorrect username or password" : 'Unknown error');
        }
      });
    }
}
