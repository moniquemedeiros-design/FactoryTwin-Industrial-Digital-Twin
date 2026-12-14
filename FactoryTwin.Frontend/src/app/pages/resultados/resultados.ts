import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { forkJoin } from 'rxjs';
import { Api } from '../../services/api';

interface Linha {
  id: number;
  nome: string;
  ativa: boolean;
}

interface HistoricoProducao {
  id: number;
  linhaProducaoId: number;
  quantidadeProduzida: number;
  quantidadeDefeituosa: number;
  tempoProducaoMinutos: number;
  dataRegistro: string;
}

interface SimulacaoResultado {
  id: number;
  nome: string;
  quantidadeProduzida: number;
  duracaoMinutos: number;
  status: string;
}

interface ResultadoSimulacao {
  id: number;
  simulacaoId: number;
  simulacao: SimulacaoResultado | null;
  produtividade: number;
  eficiencia: number;
  tempoMedioProducao: number;
  totalProduzido: number;
  dataRegistro: string;
  observacoes?: string;
}

interface ResumoLinha {
  id: number;
  nome: string;
  registros: number;
  produzido: number;
  defeituoso: number;
  tempoMinutos: number;
  produtividade: number;
  taxaDefeitos: number;
}

interface EvolucaoDia {
  data: string;
  produzido: number;
}

@Component({
  selector: 'app-resultados',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './resultados.html',
  styleUrl: './resultados.css'
})
export class Resultados implements OnInit {
  historicos: HistoricoProducao[] = [];
  linhas: Linha[] = [];
  resultadosSimulacao: ResultadoSimulacao[] = [];

  carregando = true;
  erro = '';

  constructor(
    private api: Api,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.carregarResultados();
  }

  carregarResultados(): void {
    this.carregando = true;
    this.erro = '';

    forkJoin({
      historicos: this.api.get<HistoricoProducao[]>('HistoricosProducao'),
      linhas: this.api.get<Linha[]>('LinhasProducao'),
      resultados: this.api.get<ResultadoSimulacao[]>('Resultados')
    }).subscribe({
      next: dados => {
        this.historicos = (dados.historicos || []).sort(
          (a, b) => new Date(b.dataRegistro).getTime() -
                   new Date(a.dataRegistro).getTime()
        );

        this.linhas = dados.linhas || [];

        this.resultadosSimulacao = (dados.resultados || []).sort(
          (a, b) => new Date(b.dataRegistro).getTime() -
                   new Date(a.dataRegistro).getTime()
        );

        this.carregando = false;
        this.cdr.markForCheck();
      },
      error: erro => {
        console.error('Erro ao carregar dados de resultados:', erro);
        this.erro = 'Não foi possível carregar os dados. Verifique a API e sua autenticação.';
        this.carregando = false;
        this.cdr.markForCheck();
      }
    });
  }

  get totalRegistros(): number {
    return this.historicos.length;
  }

  get totalProduzido(): number {
    return this.historicos.reduce(
      (total, item) => total + (Number(item.quantidadeProduzida) || 0), 0
    );
  }

  get totalDefeituoso(): number {
    return this.historicos.reduce(
      (total, item) => total + (Number(item.quantidadeDefeituosa) || 0), 0
    );
  }

  get taxaDefeitosGeral(): number {
    return this.totalProduzido > 0
      ? (this.totalDefeituoso / this.totalProduzido) * 100
      : 0;
  }

  get tempoTotalMinutos(): number {
    return this.historicos.reduce(
      (total, item) => total + (Number(item.tempoProducaoMinutos) || 0), 0
    );
  }

  get produtividadeMedia(): number {
    return this.tempoTotalMinutos > 0
      ? this.totalProduzido / (this.tempoTotalMinutos / 60)
      : 0;
  }

  get comparativoLinhas(): ResumoLinha[] {
    return this.linhas.map(linha => {
      const registros = this.historicos.filter(
        item => item.linhaProducaoId === linha.id
      );

      const produzido = registros.reduce(
        (total, item) => total + (Number(item.quantidadeProduzida) || 0), 0
      );

      const defeituoso = registros.reduce(
        (total, item) => total + (Number(item.quantidadeDefeituosa) || 0), 0
      );

      const tempoMinutos = registros.reduce(
        (total, item) => total + (Number(item.tempoProducaoMinutos) || 0), 0
      );

      return {
        id: linha.id,
        nome: linha.nome,
        registros: registros.length,
        produzido,
        defeituoso,
        tempoMinutos,
        produtividade: tempoMinutos > 0
          ? produzido / (tempoMinutos / 60)
          : 0,
        taxaDefeitos: produzido > 0
          ? (defeituoso / produzido) * 100
          : 0
      };
    }).sort((a, b) => b.produzido - a.produzido);
  }

  get rankingProdutividade(): ResumoLinha[] {
    return [...this.comparativoLinhas]
      .filter(linha => linha.tempoMinutos > 0)
      .sort((a, b) => b.produtividade - a.produtividade);
  }

  get melhorLinha(): ResumoLinha | null {
    return this.rankingProdutividade[0] || null;
  }

  get evolucaoProducao(): EvolucaoDia[] {
    const agrupado = new Map<string, number>();

    this.historicos.forEach(item => {
      const data = item.dataRegistro?.substring(0, 10);

      if (!data) return;

      agrupado.set(
        data,
        (agrupado.get(data) || 0) +
        (Number(item.quantidadeProduzida) || 0)
      );
    });

    return Array.from(agrupado.entries())
      .map(([data, produzido]) => ({ data, produzido }))
      .sort((a, b) => a.data.localeCompare(b.data))
      .slice(-10);
  }

  get maiorProducaoDia(): number {
    return Math.max(
      1,
      ...this.evolucaoProducao.map(item => item.produzido)
    );
  }

  alturaBarra(valor: number, maior: number): number {
    return maior > 0 ? Math.max(5, (valor / maior) * 100) : 5;
  }

  nomeData(data: string): string {
    const partes = data.split('-');
    return partes.length === 3 ? `${partes[2]}/${partes[1]}` : data;
  }

  dataResultado(data: string): string {
    return data ? new Date(data).toLocaleString('pt-BR') : '—';
  }
}
