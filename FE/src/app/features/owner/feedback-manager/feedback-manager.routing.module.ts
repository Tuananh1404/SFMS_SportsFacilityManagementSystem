import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { FeedbackManagerComponent } from './feedback-manager.component';

const routes: Routes = [
  {
    path: '',
    component: FeedbackManagerComponent,
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./feedback-manager-list/feedback-manager-list.component').then(
            (m) => m.FeedbackManagerListComponent
          ),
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
export class OwnerFeedbackRoutingModule {}
