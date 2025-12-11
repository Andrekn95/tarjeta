import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

export type ToastType = 'success' | 'error' | 'info' | 'warning';

export interface Toast {
  id: number;
  type: ToastType;
  text: string;
}

@Injectable({ providedIn: 'root' })
export class ToastService {
  private _messages = new BehaviorSubject<Toast[]>([]);
  messages$ = this._messages.asObservable();
  private seq = 1;

  private push(toast: Toast) {
    const current = this._messages.getValue();
    this._messages.next([toast, ...current]);
    // auto remove after 4s
    setTimeout(() => this.remove(toast.id), 4000);
  }

  show(text: string, type: ToastType = 'info') {
    const t: Toast = { id: this.seq++, type, text };
    this.push(t);
  }

  success(text: string) { this.show(text, 'success'); }
  error(text: string) { this.show(text, 'error'); }
  info(text: string) { this.show(text, 'info'); }
  warning(text: string) { this.show(text, 'warning'); }

  remove(id: number) {
    const current = this._messages.getValue();
    this._messages.next(current.filter(m => m.id !== id));
  }

  clear() { this._messages.next([]); }
}
