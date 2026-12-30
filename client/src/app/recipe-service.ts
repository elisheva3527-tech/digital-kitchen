import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

export interface Recipe {
  title: string;
  description: string;
  minutes: number;
  ingredients: { name: string; amount: string }[];
  steps: string[];
}

@Injectable({ providedIn: 'root' })
export class RecipeService {
  private http = inject(HttpClient);

  // מבקש מהשרת מתכון חדש לפי סוג הכשרות
  generate(kosher: string) {
    return this.http.post<Recipe>('http://localhost:5104/api/recipes/generate', { kosher });
  }
}
