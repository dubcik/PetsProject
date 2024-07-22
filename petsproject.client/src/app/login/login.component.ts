import { Component } from '@angular/core';
import { AuthService } from '../service/auth.service';
import { Router } from '@angular/router';
import { ConfigurationService, Configuration } from '../services/configuration.service';
import { OAuthService } from 'angular-oauth2-oidc';
import { authCodeFlowConfig } from '../sso.config';
import { JwksValidationHandler } from 'angular-oauth2-oidc-jwks';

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
    private router: Router,
    private oauthService: OAuthService) { 
      this.configurationSingleSignOn();
    }

    configurationSingleSignOn() {
      this.oauthService.configure(authCodeFlowConfig);
      this.oauthService.tokenValidationHandler = new JwksValidationHandler();
      this.oauthService.loadDiscoveryDocumentAndTryLogin();
    }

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

    loginOAuth() {
      this.oauthService.initImplicitFlow();
    }

    handleOAuthLogin() {
      this.oauthService.events.subscribe(event => {
        if (event.type === 'token_received') {
          const claims = this.oauthService.getIdentityClaims() as any;
          const email = claims.email;
          if (email) {
            this.authService.loginOAuth(email).subscribe({
              next: (data) => {
                this.router.navigate(['/home']);
              },
              error: (err) => {
                console.error('OAuth login failed', err);
                this.error = 'Failed to login with OAuth';
              }
            });
          } else {
            console.error('Email not found in claims');
            this.error = 'Failed to login with OAuth';
          }
        }
      });
    }

    loginWithGoogle() {
      this.authService.loginGoogle();
    }

    logoutOAuth() {
      this.oauthService.logOut();
    }
}
