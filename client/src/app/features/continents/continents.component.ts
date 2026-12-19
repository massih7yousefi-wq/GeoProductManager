import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ContinentService } from '../../core/services/continent.service';
import { Continent } from '../../core/models/continent.model';

@Component({
  selector: 'app-continents',
  standalone: true,
  imports: [FormsModule],
  template: `
    <h2 class="text-primary-soft mb-4">Continents</h2>

    <div class="glass-card mb-4">
      <h5 class="text-primary-soft">{{ editingId ? 'Edit Continent' : 'New Continent' }}</h5>
      <div class="row g-2">
        <div class="col-md-4">
          <input class="form-control" placeholder="Code" [(ngModel)]="form.code" />
        </div>
        <div class="col-md-5">
          <input class="form-control" placeholder="Name" [(ngModel)]="form.name" />
        </div>
        <div class="col-md-3">
          <button class="btn btn-glass-primary w-100" (click)="save()">{{ editingId ? 'Update' : 'Create' }}</button>
        </div>
      </div>
      @if (message()) {
        <div class="alert mt-3 mb-0" [class.alert-success]="success()" [class.alert-danger]="!success()">{{ message() }}</div>
      }
    </div>

    <div class="table-glass">
      <table class="table mb-0">
        <thead>
          <tr><th>Code</th><th>Name</th><th>Countries</th><th>Actions</th></tr>
        </thead>
        <tbody>
          @for (c of continents(); track c.id) {
            <tr>
              <td>{{ c.code }}</td>
              <td>{{ c.name }}</td>
              <td>{{ c.countryCount }}</td>
              <td>
                <button class="btn btn-sm btn-glass me-1" (click)="edit(c)">Edit</button>
                <button class="btn btn-sm btn-glass text-danger" (click)="remove(c)">Delete</button>
              </td>
            </tr>
          } @empty {
            <tr><td colspan="4" class="text-center text-muted py-4">No continents yet.</td></tr>
          }
        </tbody>
      </table>
    </div>
  `
})
export class ContinentsComponent implements OnInit {
  private service = inject(ContinentService);
  continents = signal<Continent[]>([]);
  form = { code: '', name: '' };
  editingId: number | null = null;
  message = signal('');
  success = signal(true);

  ngOnInit(): void { this.load(); }

  load(): void {
    this.service.getAll().subscribe(res => this.continents.set(res.data));
  }

  save(): void {
    if (this.editingId) {
      this.service.update(this.editingId, this.form).subscribe(res => {
        this.message.set(res.message || 'Updated');
        this.success.set(res.success);
        this.reset();
        this.load();
      });
    } else {
      this.service.create(this.form).subscribe(res => {
        this.message.set(res.message || 'Created');
        this.success.set(res.success);
        this.reset();
        this.load();
      });
    }
  }

  edit(c: Continent): void {
    this.editingId = c.id;
    this.form = { code: c.code, name: c.name };
  }

  remove(c: Continent): void {
    if (!confirm(`Delete "${c.name}"?`)) return;
    this.service.delete(c.id).subscribe(res => {
      this.message.set(res.message || '');
      this.success.set(res.success);
      this.load();
    });
  }

  reset(): void {
    this.editingId = null;
    this.form = { code: '', name: '' };
  }
}
