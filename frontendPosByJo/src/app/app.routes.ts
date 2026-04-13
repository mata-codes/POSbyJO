import { Routes } from '@angular/router';

import { Login } from './Components/login/login';

export const routes: Routes = [
  {
    path: "",
    component: Login,
    pathMatch: 'full'
  },
  {
    path: "login",
    component: Login,
    pathMatch: 'full'
  },
  {
    path: "pages",
    loadChildren: () => import("./Components/layout/layout-module").then(m => m.LayoutModule)
  },
  {
    path: "**",
    redirectTo: "login",
    pathMatch: 'full'
  }
];
