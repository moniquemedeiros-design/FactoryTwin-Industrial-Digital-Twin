import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { Api } from '../../services/api';

interface LinhaRegistro {
  id: number;
  nome: string;
  ativa: boolean;
}

interface HistoricoRegistro {
  id: number;
  linhaProducaoId: number;
  linhaProducao?: { nome: string };
  quantidadeProduzida: number;
  quantidadeDefeituosa: number;
  tempoProducaoMinutos: number;
  dataRegistro: string;
  observacoes?: string;
}

interface ParametroRegistro {
  id: number;
  linhaProducaoId: number;
  metaProducao: number;
  tempoDisponivelMinutos: number;
  taxaDefeitos: number;
  disponibilidade: number;
}

interface Oportunidade {
  titulo: string;
  descricao: string;
  tipo: string;
}

@Component({
  selector: 'app-otimizacao',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './otimizacao.html',
  styleUrl: './otimizacao.css'
})
export class Otimizacao implements OnInit {
  linhas: LinhaRegistro[] = [];
  historicos: HistoricoRegistro[] = [];
  parametros: ParametroRegistro[] = [];

  linhaSelecionadaId: number | null = null;
  tipoAnalise = 'Desempenho geral';
  descricaoAnalise = '';

  carregando = true;
  analisando = false;
  erro = '';
  aviso = '';
  analiseExecutada = false;

  oportunidades: Oportunidade[] = [];

  constructor(
    private api: Api,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.carregarDados();
  }

  carregarDados(): void {
    this.carregando = true;
    this.erro = '';

    forkJoin({
      linhas: this.api.get<LinhaRegistro[]>('LinhasProducao'),
      historicos: this.api.get<HistoricoRegistro[]>('HistoricosProducao'),
      parametros: this.api.get<ParametroRegistro[]>('ParametrosProducao')
    }).subscribe({
      next: dados => {
        this.linhas = dados.linhas || [];
        this.historicos = dados.historicos || [];
        this.parametros = dados.parametros || [];

        const linhaExiste = this.linhas.some(
          linha => linha.id === this.linhaSelecionadaId
        );

        if (!linhaExiste) {
          this.linhaSelecionadaId = this.linhas[0]?.id ?? null;
        }

        this.carregando = false;
        this.cdr.markForCheck();
      },
      error: erro => {
        console.error('Erro ao carregar dados da otimização:', erro);
        this.erro = 'Não foi possível carregar os dados. Verifique a API e sua autenticação.';
        this.carregando = false;
        this.cdr.markForCheck();
      }
    });
  }

  get historicosFiltrados(): HistoricoRegistro[] {
    if (this.linhaSelecionadaId === null) return [];

    return this.historicos
      .filter(item => item.linhaProducaoId === this.linhaSelecionadaId)
      .sort((a, b) =>
        new Date(b.dataRegistro).getTime() -
        new Date(a.dataRegistro).getTime()
      );
  }

  get parametroAtual(): ParametroRegistro | undefined {
    if (this.linhaSelecionadaId === null) return undefined;

    return this.parametros.find(
      item => item.linhaProducaoId === this.linhaSelecionadaId
    );
  }

  get nomeLinhaSelecionada(): string {
    return this.linhas.find(
      item => item.id === this.linhaSelecionadaId
    )?.nome || 'Linha não selecionada';
  }

  get totalProduzido(): number {
    return this.historicosFiltrados.reduce(
      (soma, item) => soma + (Number(item.quantidadeProduzida) || 0),
      0
    );
  }

  get totalDefeituoso(): number {
    return this.historicosFiltrados.reduce(
      (soma, item) => soma + (Number(item.quantidadeDefeituosa) || 0),
      0
    );
  }

  get tempoTotal(): number {
    return this.historicosFiltrados.reduce(
      (soma, item) => soma + (Number(item.tempoProducaoMinutos) || 0),
      0
    );
  }

  get taxaDefeitosObservada(): number {
    if (this.totalProduzido <= 0) return 0;
    return (this.totalDefeituoso / this.totalProduzido) * 100;
  }

  get tempoMedioRegistro(): number {
    if (!this.historicosFiltrados.length) return 0;
    return this.tempoTotal / this.historicosFiltrados.length;
  }

  get totalRegistros(): number {
    return this.historicosFiltrados.length;
  }

  get produtividadeObservada(): number {
    if (this.tempoTotal <= 0) return 0;
    return this.totalProduzido / (this.tempoTotal / 60);
  }

  get percentualMeta(): number {
    const meta = Number(this.parametroAtual?.metaProducao) || 0;
    if (meta <= 0) return 0;
    return (this.totalProduzido / meta) * 100;
  }

  get percentualTempoUtilizado(): number {
    const disponivel =
      Number(this.parametroAtual?.tempoDisponivelMinutos) || 0;

    if (disponivel <= 0) return 0;
    return (this.tempoTotal / disponivel) * 100;
  }

  get totalOportunidades(): number {
    return this.oportunidades.length;
  }

  analisar(): void {
    this.erro = '';
    this.aviso = '';
    this.oportunidades = [];
    this.analiseExecutada = false;

    if (this.linhaSelecionadaId === null) {
      this.erro = 'Selecione uma linha de produção.';
      return;
    }

    if (this.historicosFiltrados.length === 0) {
      this.aviso =
        'Não existem históricos cadastrados para esta linha. Cadastre registros de produção para realizar a análise.';

      this.analiseExecutada = true;
      this.cdr.markForCheck();
      return;
    }

    this.analisando = true;

    const parametros = this.parametroAtual;

    const geral = this.tipoAnalise === 'Desempenho geral';
    const qualidade = geral || this.tipoAnalise === 'Qualidade';
    const produtividade = geral || this.tipoAnalise === 'Produtividade';
    const tempo = geral || this.tipoAnalise === 'Tempo de produção';
    const eficiencia = geral || this.tipoAnalise === 'Eficiência';

    if (qualidade) {
      if (this.totalDefeituoso > 0) {
        this.oportunidades.push({
          titulo: 'Qualidade da produção',
          descricao:
            `${this.totalDefeituoso} unidade(s) defeituosa(s) foram registradas. ` +
            `A taxa observada é de ${this.taxaDefeitosObservada.toFixed(2)}%. ` +
            'Investigue as etapas em que essas ocorrências aconteceram.',
          tipo: 'Qualidade'
        });
      }

      if (
        parametros &&
        this.taxaDefeitosObservada > Number(parametros.taxaDefeitos)
      ) {
        this.oportunidades.push({
          titulo: 'Taxa de defeitos acima do parâmetro',
          descricao:
            `A taxa observada é ${this.taxaDefeitosObservada.toFixed(2)}%, ` +
            `enquanto o limite configurado é ${Number(parametros.taxaDefeitos).toFixed(2)}%. ` +
            'Recomenda-se investigar as causas das não conformidades.',
          tipo: 'Atenção'
        });
      }
    }

    if (produtividade) {
      if (this.tempoTotal > 0) {
        this.oportunidades.push({
          titulo: 'Produtividade calculada',
          descricao:
            `A produtividade observada foi de ${this.produtividadeObservada.toFixed(2)} unidades por hora, ` +
            'considerando a quantidade produzida e o tempo registrado.',
          tipo: 'Produtividade'
        });
      } else {
        this.oportunidades.push({
          titulo: 'Tempo de produção não informado',
          descricao:
            'Não há tempo de produção válido nos registros. Confira os dados para calcular a produtividade.',
          tipo: 'Atenção'
        });
      }

      if (parametros && Number(parametros.metaProducao) > 0) {
        if (this.totalProduzido < Number(parametros.metaProducao)) {
          this.oportunidades.push({
            titulo: 'Produção abaixo da meta',
            descricao:
              `Foram produzidas ${this.totalProduzido} unidades, ` +
              `de uma meta cadastrada de ${parametros.metaProducao}. ` +
              `O atingimento atual é de ${this.percentualMeta.toFixed(2)}%. ` +
              'Avalie as possíveis causas da diferença.',
            tipo: 'Atenção'
          });
        }
      }
    }

    if (tempo) {
      if (parametros && Number(parametros.tempoDisponivelMinutos) > 0) {
        if (this.tempoTotal > Number(parametros.tempoDisponivelMinutos)) {
          this.oportunidades.push({
            titulo: 'Tempo registrado acima do disponível',
            descricao:
              `O tempo registrado foi de ${this.tempoTotal.toFixed(2)} minutos, ` +
              `superior aos ${parametros.tempoDisponivelMinutos} minutos configurados. ` +
              'Verifique o período e os registros utilizados na comparação.',
            tipo: 'Atenção'
          });
        } else {
          this.oportunidades.push({
            titulo: 'Utilização do tempo disponível',
            descricao:
              `${this.percentualTempoUtilizado.toFixed(2)}% do tempo disponível ` +
              'está representado nos registros de produção.',
            tipo: 'Informação'
          });
        }
      } else {
        this.oportunidades.push({
          titulo: 'Tempo disponível não configurado',
          descricao:
            'Cadastre o tempo disponível para esta linha para permitir a comparação com os registros de produção.',
          tipo: 'Atenção'
        });
      }
    }

    if (eficiencia) {
      this.oportunidades.push({
        titulo: 'Análise de eficiência operacional',
        descricao:
          'Os dados atuais permitem analisar produção, tempo e qualidade. ' +
          'Para calcular a eficiência real, também são necessários dados de capacidade produtiva e períodos de parada das máquinas.',
        tipo: 'Informação'
      });
    }

    if (!parametros) {
      this.oportunidades.push({
        titulo: 'Parâmetros não cadastrados',
        descricao:
          'Cadastre parâmetros para esta linha para permitir comparações com a meta de produção, a taxa de defeitos e o tempo disponível.',
        tipo: 'Atenção'
      });
    }

    if (this.totalProduzido <= 0) {
      this.oportunidades.push({
        titulo: 'Produção sem volume registrado',
        descricao:
          'Os históricos encontrados não possuem quantidade produzida válida. Verifique os registros cadastrados.',
        tipo: 'Atenção'
      });
    }

    this.analisando = false;
    this.analiseExecutada = true;
    this.cdr.markForCheck();
  }

  nomeTipoAnalise(): string {
    return this.tipoAnalise;
  }
}
