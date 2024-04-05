import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { HomeComponent } from '../home/home.component';
import { ClientsComponent } from '../clients/clients.component';
import { AnimalsComponent } from '../animals/animals.component';
import { BookingComponent } from '../booking/booking.component';
import { LoginComponent } from '../login/login.component';
import { AuthGuard } from '../guard/auth.guard';
import { HotelSpacesComponent } from '../hotelSpaces/hotel-spaces/hotel-spaces.component';


const routes: Routes = [
  { path: 'home', component: HomeComponent, canActivate: [AuthGuard] },
  { path: 'clients', component: ClientsComponent, canActivate: [AuthGuard] },
  { path: 'animals', component: AnimalsComponent, canActivate: [AuthGuard] },
  { path: 'booking', component: BookingComponent, canActivate: [AuthGuard] },
  { path: 'hotelSpaces', component: HotelSpacesComponent, canActivate: [AuthGuard] },
  { path: 'login', component: LoginComponent },
  { path: '', redirectTo: '/login', pathMatch: 'full' } // Default route
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class PublicRoutingModule { }
