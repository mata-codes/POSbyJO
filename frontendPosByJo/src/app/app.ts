import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { SharedModule } from './Reutilizable/shared/shared-module';
@Component({
  selector: 'app-root',
  imports: [RouterOutlet,
    SharedModule
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('frontendPosByJo');
}
