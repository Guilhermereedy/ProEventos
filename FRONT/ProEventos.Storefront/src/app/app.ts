import { DatePipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { Evento } from './models/evento.model';
import { EventoService } from './services/evento.service';

@Component({
  imports: [DatePipe],
  selector: 'app-root',
  templateUrl: './app.html',
})
export class App implements OnInit {
  private readonly eventoService = inject(EventoService);
  readonly eventos = signal<Evento[]>([]);
  readonly selectedCategory = signal('todos');
  readonly isLoading = signal(true);
  readonly loadError = signal('');

  readonly categorias = [
    { id: 'todos', label: 'Todos os encontros' },
    { id: 'Tecnologia', label: 'Tecnologia' },
    { id: 'Produto', label: 'Produto' },
    { id: 'Comunidade', label: 'Comunidade' },
  ];

  readonly eventosFiltrados = computed(() => {
    const category = this.selectedCategory();
    return this.eventos().filter(evento =>
      category === 'todos' || evento.categoria === category
    );
  });

  ngOnInit(): void {
    this.carregarEventos();
  }

  carregarEventos(): void {
    this.isLoading.set(true);
    this.loadError.set('');

    this.eventoService.getEventos().subscribe({
      next: eventos => {
        this.eventos.set(eventos);
        this.isLoading.set(false);
      },
      error: () => {
        this.loadError.set('Não foi possível carregar os encontros. Verifique a conexão com a API e tente novamente.');
        this.isLoading.set(false);
      }
    });
  }
}
