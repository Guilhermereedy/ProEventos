export interface Evento {
  eventoId: number;
  local: string;
  dataEvento: string;
  tema: string;
  descricao: string;
  qtdPessoas: number;
  categoria: string;
}

export interface RuntimeConfig {
  apiBaseUrl: string;
}
