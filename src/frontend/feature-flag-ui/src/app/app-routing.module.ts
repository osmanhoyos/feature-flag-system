import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

const routes: Routes = [
  {
    path: '',
    redirectTo: '/flags',
    pathMatch: 'full'
  },
  {
    path: 'flags',
    loadChildren: () => import('./feature-flags/feature-flags.module').then(m => m.FeatureFlagsModule)
  },
  {
    path: '**',
    redirectTo: '/flags'
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
