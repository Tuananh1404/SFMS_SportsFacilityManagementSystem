import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { OwnerBookingsComponent } from './owner-bookings.component';

const routes: Routes = [
  {
    path: '',
    component: OwnerBookingsComponent,
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./owner-bookings-list/owner-bookings-list.component').then(
            (m) => m.OwnerBookingsListComponent
          ),
      },
      {
        path: 'detail/:id',
        loadComponent: () =>
          import('./owner-booking-detail/owner-booking-detail.component').then(
            (m) => m.OwnerBookingDetailComponent
          )
      },
      {
        path: '**',
        redirectTo: '',
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class OwnerBookingsRoutingModule {}
