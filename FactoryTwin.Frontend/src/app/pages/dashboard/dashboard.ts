import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { forkJoin, of } from 'rxjs';
import { catchError } from 'rxjs/operators';

import { Api } from '../../services/api';

interface HistoricoProducao {
  id: number;
  quantidadeProduzida: number;
  quantidadeDefeituosa: number;
  tempoProducaoMinutos: number;
  dataRegistro: string;
}

interface Resultado {
  id: number;
  produtividade: number;
  eficiencia: number;
  totalProduzido: number;
  dataRegistro: string;
}

interface Maquina {
  id: number;
  nome: string;
  status: string;
}

interface Simulacao {
  id: number;
  nome: string;
  status: string;
  quantidadeProduzida: number;
  dataExecucao: string;
}

interface PontoGrafico {
  data: string;
  quantidade: number;
  altura: number;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements OnInit {
  carregando = true;
  erros: string[] = [];

  producaoTotal = 0;
  pecasDefeituosas = 0;
  taxaDefeitos = 0;
  eficienciaMedia = 0;
  produtividadeMedia = 0;
  totalMaquinas = 0;
  totalHistoricos = 0;

  statusMaquinas: { nome: string; quantidade: number }[] = [];
  simulacoesRecentes: Simulacao[] = [];
  graficoProducao: PontoGrafico[] = [];

  constructor(
    private api: Api,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.carregarDashboard();
  }

  carregarDashboard(): void {
    this.carregando = true;
    this.erros = [];

    forkJoin({
      historicos: this.api.get<HistoricoProducao[]>('HistoricosProducao')
        .pipe(catchError(() => {
          this.erros.push('Históricos de produção');
          return of([]);
        })),

      resultados: this.api.get<Resultado[]>('Resultados')
        .pipe(catchError(() => {
          this.erros.push('Resultados');
          return of([]);
        })),

      maquinas: this.api.get<Maquina[]>('Maquinas')
        .pipe(catchError(() => {
          this.erros.push('Máquinas');
          return of([]);
        })),

      simulacoes: this.api.get<Simulacao[]>('Simulacoes')
        .pipe(catchError(() => {
          this.erros.push('Simulações');
          return of([]);
        }))
    }).subscribe({
      next: (dados) => {
        this.producaoTotal = dados.historicos.reduce(
          (total, item) => total + (Number(item.quantidadeProduzida) || 0),
          0
        );

        this.pecasDefeituosas = dados.historicos.reduce(
          (total, item) => total + (Number(item.quantidadeDefeituosa) || 0),
          0
        );

        this.taxaDefeitos = this.producaoTotal > 0
          ? (this.pecasDefeituosas / this.producaoTotal) * 100
          : 0;

        this.totalHistoricos = dados.historicos.length;
        this.gerarGraficoProducao(dados.historicos);

        this.eficienciaMedia = this.calcularMedia(
          dados.resultados.map(item => item.eficiencia)
        );

        this.produtividadeMedia = this.calcularMedia(
          dados.resultados.map(item => item.produtividade)
        );

        this.totalMaquinas = dados.maquinas.length;
        this.agruparStatusMaquinas(dados.maquinas);

        this.simulacoesRecentes = [...dados.simulacoes]
          .sort((a, b) =>
            new Date(b.dataExecucao).getTime() -
            new Date(a.dataExecucao).getTime()
          )
          .slice(0, 5);

        this.carregando = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.erros = ['Não foi possível carregar os dados do Dashboard.'];
        this.carregando = false;
        this.cdr.markForCheck();
      }
    });
  }

  private gerarGraficoProducao(historicos: HistoricoProducao[]): void {
    const registros = [...historicos]
      .sort((a, b) =>
        new Date(a.dataRegistro).getTime() -
        new Date(b.dataRegistro).getTime()
      )
      .slice(-7);

    const maiorQuantidade = Math.max(
      ...registros.map(item => Number(item.quantidadeProduzida) || 0),
      1
    );

    this.graficoProducao = registros.map((item, indice) => {
      const quantidade = Number(item.quantidadeProduzida) || 0;
      const data = item.dataRegistro
        ? new Date(item.dataRegistro).toLocaleDateString('pt-BR', {
            day: '2-digit',
            month: '2-digit'
          })
        : `Registro ${indice + 1}`;

      return {
        data,
        quantidade,
        altura: Math.max(8, (quantidade / maiorQuantidade) * 100)
      };
    });
  }

  classeStatus(status: string): string {
    const nome = status.toLowerCase();

    if (nome.includes('operacional') || nome.includes('funcionando')) {
      return 'status-operational';
    }

    if (nome.includes('atenção') || nome.includes('atencao') || nome.includes('manutenção')) {
      return 'status-attention';
    }

    if (nome.includes('parada') || nome.includes('inativa') || nome.includes('desligada')) {
      return 'status-stopped';
    }

    return 'status-other';
  }

  private calcularMedia(valores: number[]): number {
    if (valores.length === 0) {
      return 0;
    }

    const soma = valores.reduce(
      (total, valor) => total + (Number(valor) || 0),
      0
    );

    return soma / valores.length;
  }

  private agruparStatusMaquinas(maquinas: Maquina[]): void {
    const agrupamento = new Map<string, number>();

    maquinas.forEach(maquina => {
      const status = maquina.status?.trim() || 'Não informado';

      agrupamento.set(
        status,
        (agrupamento.get(status) || 0) + 1
      );
    });

    this.statusMaquinas = Array.from(agrupamento.entries())
      .map(([nome, quantidade]) => ({ nome, quantidade }))
      .sort((a, b) => a.nome.localeCompare(b.nome));
  }
}
