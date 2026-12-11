import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { appConfig } from './app.config';
import { App } from './app';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [...appConfig.providers, provideHttpClientTesting()],
    })
      .compileComponents();
  });

  it('loads events from the configured API and renders them', () => {
    const fixture = TestBed.createComponent(App);
    const http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();

    http.expectOne('/runtime-config.json').flush({ apiBaseUrl: 'https://api.example.test' });
    http.expectOne('https://api.example.test/api/Eventos').flush([{
      eventoId: 1,
      local: 'Uberaba · MG',
      dataEvento: '2027-02-20T00:00:00',
      tema: 'Encontro de demonstração',
      descricao: 'Uma conversa sobre tecnologia.',
      qtdPessoas: 80,
      categoria: 'Tecnologia',
    }]);

    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('h1')?.textContent).toContain('Encontros para');
    expect(compiled.querySelector('.event-card h3')?.textContent).toContain('Encontro de demonstração');

    http.verify();
  });
});
