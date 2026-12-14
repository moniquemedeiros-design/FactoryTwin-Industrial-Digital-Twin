import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { Api } from '../../services/api';

interface Linha {
  id: number;
  nome: string;
  ativa: boolean;
}

interface SimulacaoRegistro {
  id: number;
  nome: string;
  linhaProducaoId: number;
  linhaProducao?: { nome: string };
  dataExecucao: string;
  status: string;
  quantidadeProduzida: number;
  duracaoMinutos: number;
  observacoes?: string;
}

@Component({
  selector: 'app-simulacao',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './simulacao.html',
  styleUrl: './simulacao.css'
})
export class Simulacao implements OnInit {
  linhas: Linha[] = [];
  simulacoes: SimulacaoRegistro[] = [];

  carregando = true;
  salvando = false;
  erro = '';
  mensagem = '';
  editando = false;

  formulario = {
    id: 0,
    nome: '',
    linhaProducaoId: 0,
    quantidadeProduzida: 0,
    duracaoMinutos: 0,
    observacoes: ''
  };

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
      linhas: this.api.get<Linha[]>('LinhasProducao'),
      simulacoes: this.api.get<SimulacaoRegistro[]>('Simulacoes')
    }).subscribe({
      next: dados => {
        this.linhas = dados.linhas;
        this.simulacoes = dados.simulacoes.sort(
          (a, b) => new Date(b.dataExecucao).getTime() -
                   new Date(a.dataExecucao).getTime()
        );
        this.carregando = false;
        this.cdr.markForCheck();
      },
      error: erro => {
        console.error('Erro ao carregar simulações:', erro);
        this.erro = 'Não foi possível carregar os dados. Verifique a API e sua autenticação.';
        this.carregando = false;
        this.cdr.markForCheck();
      }
    });
  }

  get totalSimulacoes(): number {
    return this.simulacoes.length;
  }

  get ultimaSimulacao(): string {
    return this.simulacoes.length
      ? this.simulacoes[0].dataExecucao
      : '';
  }

  get totalProduzido(): number {
    return this.simulacoes.reduce(
      (total, item) => total + item.quantidadeProduzida, 0
    );
  }

  get nomeLinhaSelecionada(): string {
    return this.linhas.find(
      linha => linha.id === Number(this.formulario.linhaProducaoId)
    )?.nome || 'Nenhuma linha selecionada';
  }

  get previaValida(): boolean {
    return Number(this.formulario.quantidadeProduzida) > 0 &&
      Number(this.formulario.duracaoMinutos) > 0;
  }

  get produtividadePorHora(): number {
    if (!this.previaValida) return 0;

    return (
      Number(this.formulario.quantidadeProduzida) /
      Number(this.formulario.duracaoMinutos)
    ) * 60;
  }

  get tempoMedioPorUnidade(): number {
    if (!this.previaValida) return 0;

    return (
      Number(this.formulario.duracaoMinutos) /
      Number(this.formulario.quantidadeProduzida)
    );
  }

  get formularioValido(): boolean {
    return !!this.formulario.nome.trim() &&
      Number(this.formulario.linhaProducaoId) > 0 &&
      Number(this.formulario.quantidadeProduzida) > 0 &&
      Number(this.formulario.duracaoMinutos) > 0;
  }

  novaSimulacao(): void {
    this.editando = false;
    this.erro = '';

    this.formulario = {
      id: 0,
      nome: '',
      linhaProducaoId: 0,
      quantidadeProduzida: 0,
      duracaoMinutos: 0,
      observacoes: ''
    };
  }

  editarSimulacao(item: SimulacaoRegistro): void {
    this.editando = true;
    this.erro = '';
    this.mensagem = '';

    this.formulario = {
      id: item.id,
      nome: item.nome,
      linhaProducaoId: item.linhaProducaoId,
      quantidadeProduzida: item.quantidadeProduzida,
      duracaoMinutos: item.duracaoMinutos,
      observacoes: item.observacoes || ''
    };

    document.querySelector('.configuration-panel')?.scrollIntoView({
      behavior: 'smooth',
      block: 'start'
    });
  }

  salvarSimulacao(): void {
    if (!this.formularioValido) {
      this.erro = 'Preencha o nome, a linha de produção, a quantidade e a duração.';
      return;
    }

    this.salvando = true;
    this.erro = '';
    this.mensagem = '';

    const estavaEditando = this.editando;

    const dados = {
      id: this.formulario.id,
      nome: this.formulario.nome.trim(),
      linhaProducaoId: Number(this.formulario.linhaProducaoId),
      dataExecucao: estavaEditando
        ? this.simulacoes.find(s => s.id === this.formulario.id)?.dataExecucao
        : new Date().toISOString(),
      status: 'Registrada',
      quantidadeProduzida: Number(this.formulario.quantidadeProduzida),
      duracaoMinutos: Number(this.formulario.duracaoMinutos),
      observacoes: this.formulario.observacoes.trim() || null
    };

    const concluir = () => {
      this.salvando = false;
      this.novaSimulacao();
      this.mensagem = estavaEditando
        ? 'Simulação atualizada com sucesso.'
        : 'Simulação registrada com sucesso.';

      this.carregarDados();
      this.cdr.markForCheck();
    };

    const tratarErro = (erro: unknown) => {
      console.error('Erro ao salvar simulação:', erro);
      this.erro = 'Não foi possível salvar a simulação. Verifique os dados e tente novamente.';
      this.salvando = false;
      this.cdr.markForCheck();
    };

    if (estavaEditando) {
      this.api.put<void>(`Simulacoes/${dados.id}`, dados).subscribe({
        next: concluir,
        error: tratarErro
      });
    } else {
      this.api.post<SimulacaoRegistro>('Simulacoes', dados).subscribe({
        next: concluir,
        error: tratarErro
      });
    }
  }

  excluirSimulacao(item: SimulacaoRegistro): void {
    const confirmar = window.confirm(
      `Deseja realmente excluir a simulação "${item.nome}"?`
    );

    if (!confirmar) return;

    this.erro = '';
    this.mensagem = '';

    this.api.delete<void>(`Simulacoes/${item.id}`).subscribe({
      next: () => {
        this.mensagem = 'Simulação excluída com sucesso.';
        this.cdr.markForCheck();
        this.carregarDados();
      },
      error: erro => {
        console.error('Erro ao excluir simulação:', erro);
        this.erro = 'Não foi possível excluir a simulação.';
        this.cdr.markForCheck();
      }
    });
  }

  nomeDaLinha(item: SimulacaoRegistro): string {
    return item.linhaProducao?.nome ||
      this.linhas.find(l => l.id === item.linhaProducaoId)?.nome ||
      'Linha não identificada';
  }
}
