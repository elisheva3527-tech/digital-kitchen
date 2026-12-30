import { Component, inject, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { PantryItem, PantryService } from './pantry-service';

@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('המטבח הדיגיטלי');
  protected readonly items = signal<PantryItem[]>([]);
  private pantryService = inject(PantryService);

  constructor() {
    this.pantryService.getAll().subscribe(data => this.items.set(data));
  }
}