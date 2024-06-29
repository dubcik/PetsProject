import { HTTP_INTERCEPTORS, HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { RouterModule, Routes } from '@angular/router';

import { AppComponent } from './app.component';
import { HomeComponent } from './home/home.component';
import { ClientsComponent } from './clients/clients.component';
import { AnimalsComponent } from './animals/animals.component';
import { BookingComponent } from './booking/booking.component';
import { AuthInterceptor } from './interceptor/auth.interceptor';
import { LoginComponent } from './login/login.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { MatToolbarModule } from '@angular/material/toolbar';
import { AuthService } from './service/auth.service';
import { ConfigurationService } from './services/configuration.service';
import { HeaderComponent } from './components/header/header.component';
import { HotelSpacesComponent } from './hotelSpaces/hotel-spaces/hotel-spaces.component';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { ViewClientModule } from './dialog/view-edit-client/view-edit-client.module';
import { DeleteClientModule } from './dialog/delete-client/delete-client.module';
import { MatTableModule } from '@angular/material/table';
import { AddClientModule } from './dialog/add-client/add-client.module';
import { AddAnimalModule } from './dialog/add-animal/add-animal.module';
import { DeleteAnimalModule } from './dialog/delete-animal/delete-animal.module';
import { AddEditHotelSpaceModule } from './dialog/add-edit-hotel-space/add-edit-hotel-space.module';
import { DeleteHotelSpaceModule } from './dialog/delete-hotel-space/delete-hotel-space.module';
import { MatPaginatorModule } from '@angular/material/paginator';
import { DeleteCloseBookingModule } from './dialog/delete-close-booking/delete-close-booking.module';
import { AddEditBookingModule } from './dialog/add-edit-booking/add-edit-booking.module';
import { SessionExpiredDialogComponent } from './dialog/session-expired-dialog/session-expired-dialog.component';
import { MAT_DATE_LOCALE, MatNativeDateModule } from '@angular/material/core';
import {MatCheckboxModule} from '@angular/material/checkbox';
import { SessionExpiredDialogModule } from './dialog/session-expired-dialog/session-expired-dialog.module';
import { MatTooltipModule } from '@angular/material/tooltip';

import { OAuthModule } from 'angular-oauth2-oidc';

const routes: Routes = [
  { 
    path: '', 
     loadChildren: () =>
        import('./public/public.module').then((m) => m.PublicModule),
  }
];
@NgModule({
  declarations: [
    AppComponent,
    HomeComponent,
    ClientsComponent,
    AnimalsComponent,
    BookingComponent,
    LoginComponent,
    HeaderComponent,
    HotelSpacesComponent
  ],
  imports: [
    BrowserModule, 
    HttpClientModule,
    FormsModule,
    RouterModule.forRoot(routes),
    BrowserAnimationsModule,
    ViewClientModule,
    DeleteClientModule,
    AddClientModule,
    AddAnimalModule,
    DeleteAnimalModule,
    AddEditHotelSpaceModule,
    DeleteHotelSpaceModule,
    AddEditBookingModule,
    DeleteCloseBookingModule,
    SessionExpiredDialogModule,
    MatToolbarModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatTableModule,
    MatPaginatorModule,
    MatCheckboxModule,
    MatNativeDateModule,
    MatTooltipModule,
    OAuthModule.forRoot()
  ],
  exports: [RouterModule],
  providers: [AuthService,
    ConfigurationService,
    { provide: HTTP_INTERCEPTORS, useClass: AuthInterceptor, multi: true },
    { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
