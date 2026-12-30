import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

export interface PantryItem {
  id: number;
  name: string;
  zone: string;
  kosher: string;
  inStock: boolean;
}

@Injectable({ providedIn: 'root' })
export class PantryService {
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<PantryItem[]>('http://localhost:5104/api/pantry');
  }
}