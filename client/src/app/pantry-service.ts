import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

export interface PantryItem {
  id: number;
  name: string;
  zone: string;
  kosher: string;
  inStock: boolean;
  quantity: number;
  unit: string;
}

@Injectable({ providedIn: 'root' })
export class PantryService {
  private http = inject(HttpClient);
  private url = 'http://localhost:5104/api/pantry';

  // קריאה
  getAll() {
    return this.http.get<PantryItem[]>(this.url);
  }

  // הוספה
  add(item: PantryItem) {
    return this.http.post(this.url, item);
  }

  // עדכון
  update(item: PantryItem) {
    return this.http.put(`${this.url}/${item.id}`, item);
  }

  // מחיקה
  remove(id: number) {
    return this.http.delete(`${this.url}/${id}`);
  }
}
