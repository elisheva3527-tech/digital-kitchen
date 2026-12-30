import { Component, computed, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { RouterOutlet } from '@angular/router';
import { Observable } from 'rxjs';
import { PantryItem, PantryService } from './pantry-service';
import { Recipe, RecipeService } from './recipe-service';

@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  private pantryService = inject(PantryService);
  private recipeService = inject(RecipeService);

  protected readonly kosherTypes = ['בשרי', 'חלבי', 'פרווה'];
  protected readonly zones = ['מקרר', 'מקפיא', 'ארון יבש'];
  protected readonly units = ['יחידות', 'גרם', 'ק"ג', 'מ"ל', 'ליטר'];

  // הנתונים של המסך
  protected readonly items = signal<PantryItem[]>([]);
  protected readonly kosherFilter = signal('הכל');
  protected readonly formItem = signal<PantryItem | null>(null); // המוצר שפתוח בטופס
  protected readonly errorMessage = signal('');

  // יצירת מתכון
  protected readonly recipeKosher = signal('פרווה');
  protected readonly recipe = signal<Recipe | null>(null);
  protected readonly isCreating = signal(false); // האם מחכים עכשיו ל-AI
  protected readonly recipeError = signal('');

  // ערכים שמחושבים לבד מתוך הנתונים
  protected readonly filteredItems = computed(() => {
    const filter = this.kosherFilter();
    return this.items().filter(item => filter === 'הכל' || item.kosher === filter);
  });
  protected readonly inStockCount = computed(() => this.items().filter(item => item.inStock).length);

  constructor() {
    this.load();
  }

  // מביא את המוצרים מהשרת
  private load() {
    this.pantryService.getAll().subscribe({
      next: data => this.items.set(data),
      error: err => this.showError(err),
    });
  }

  // פותח טופס ריק להוספה. מספר 0 אומר "מוצר חדש"
  protected openAdd() {
    this.errorMessage.set('');
    this.formItem.set({ id: 0, name: '', zone: 'מקרר', kosher: 'פרווה', inStock: true, quantity: 1, unit: 'יחידות' });
  }

  // פותח את הטופס עם פרטי מוצר קיים
  protected openEdit(item: PantryItem) {
    this.errorMessage.set('');
    this.formItem.set(item);
  }

  // שומר את הטופס: מוסיף מוצר חדש או מעדכן קיים
  protected save(item: PantryItem, name: string, zone: string, kosher: string, quantity: number, unit: string) {
    const changed = { ...item, name: name.trim(), zone, kosher, quantity, unit };
    this.send(item.id === 0 ? this.pantryService.add(changed) : this.pantryService.update(changed));
  }

  protected toggleStock(item: PantryItem) {
    this.send(this.pantryService.update({ ...item, inStock: !item.inStock }));
  }

  protected remove(item: PantryItem) {
    if (confirm(`למחוק את "${item.name}" מהמזווה?`)) {
      this.send(this.pantryService.remove(item.id));
    }
  }

  // מבקש מהשרת מתכון, ומציג אותו כשהוא מגיע
  protected createRecipe() {
    this.isCreating.set(true);
    this.recipeError.set('');
    this.recipe.set(null);

    this.recipeService.generate(this.recipeKosher()).subscribe({
      next: recipe => {
        this.recipe.set(recipe);
        this.isCreating.set(false);
      },
      error: (err: HttpErrorResponse) => {
        this.recipeError.set(
          err.status === 400
            ? 'אין במלאי מוצרים שמתאימים לסוג הזה.'
            : `לא הצלחנו ליצור מתכון (קוד ${err.status}). נסי שוב.`
        );
        this.isCreating.set(false);
      },
    });
  }

  // שולח בקשה לשרת, ואם הצליחה סוגר את הטופס ומרענן את הרשימה
  private send(request: Observable<unknown>) {
    this.errorMessage.set('');
    request.subscribe({
      next: () => {
        this.formItem.set(null);
        this.load();
      },
      error: err => this.showError(err),
    });
  }

  // קוד 0 אומר שלא הייתה תשובה מהשרת בכלל
  private showError(err: HttpErrorResponse) {
    this.errorMessage.set(
      err.status === 0
        ? 'אין תשובה מהשרת. בדקי שהוא פועל.'
        : `הפעולה לא הצליחה (קוד ${err.status}).`
    );
  }
}
