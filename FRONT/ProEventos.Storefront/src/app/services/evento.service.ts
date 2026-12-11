import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, switchMap, throwError } from 'rxjs';
import { Evento, RuntimeConfig } from '../models/evento.model';

@Injectable({ providedIn: 'root' })
export class EventoService {
  private readonly http = inject(HttpClient);

  getEventos(): Observable<Evento[]> {
    return this.http.get<RuntimeConfig>('/runtime-config.json').pipe(
      switchMap(config => {
        const apiBaseUrl = config.apiBaseUrl.trim().replace(/\/+$/, '');
        if (!apiBaseUrl) {
          return throwError(() => new Error('API_BASE_URL não foi configurada.'));
        }

        return this.http.get<Evento[]>(`${apiBaseUrl}/api/Eventos`);
      })
    );
  }
}
