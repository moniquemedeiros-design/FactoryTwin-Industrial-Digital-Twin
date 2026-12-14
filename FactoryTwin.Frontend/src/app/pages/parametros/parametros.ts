import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { forkJoin, Observable } from 'rxjs';
import { Api } from '../../services/api';

interface Linha {
  id: number;
  nome: string;
  ativa: boolean;
}

interface Parametro {
  id: number;
  linhaProducaoId: number;
  metaProducao: number;
  tempoDisponivelMinutos: number;
  taxaDefeitos: number;
  disponibilidade: number;
  dataAtualizacao?: string;
  linhaProducao?: { nome: string };
}

interface FormularioParametro {
  linhaProducaoId: number | null;
  metaProducao: number;
  tempoDisponivelMinutos: number;
  taxaDefeitos: number;
  disponibilidade: number;
}

@Component({
  selector: 'app-parametros',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './parametros.html',
  styleUrl: './parametros.css'
})
export class Parametros implements OnInit {
  linhas: Linha[] = [];
  parametros: Parametro[] = [];

  formulario: FormularioParametro = this.novoFormulario();
  parametroEditandoId: number | null = null;

  carregando = true;
  salvando = false;
  erro = '';
  sucesso = '';

  constructor(
    private api: Api,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.carregarDados();
  }

  novoFormulario(): FormularioParametro {
    return {
      linhaProducaoId: null,
      metaProducao: 100,
      tempoDisponivelMinutos: 480,
      taxaDefeitos: 5,
      disponibilidade: 95
    };
  }

  carregarDados(): void {
    this.carregando = true;
    this.erro = '';

    forkJoin({
      linhas: this.api.get<Linha[]>('LinhasProducao'),
      parametros: this.api.get<Parametro[]>('ParametrosProducao')
    }).subscribe({
      next: dados => {
        this.linhas = dados.linhas || [];
        this.parametros = dados.parametros || [];
        this.carregando = false;
        this.cdr.markForCheck();
      },
      error: erro => {
        console.error('Erro ao carregar parâmetros:', erro);
        this.erro =
          'Não foi possível carregar os parâmetros. Verifique a API e sua autenticação.';
        this.carregando = false;
        this.cdr.markForCheck();
      }
    });
  }

  get totalParametros(): number {
    return this.parametros.length;
  }

  get linhasSemParametros(): number {
    return this.linhas.filter(
      linha => !this.parametros.some(
        parametro => parametro.linhaProducaoId === linha.id
      )
    ).length;
  }

  get nomeLinhaFormulario(): string {
    return this.linhas.find(
      linha => linha.id === this.formulario.linhaProducaoId
    )?.nome || '';
  }

  nomeLinha(parametro: Parametro): string {
    return parametro.linhaProducao?.nome ||
      this.linhas.find(
        linha => linha.id === parametro.linhaProducaoId
      )?.nome || 'Linha não identificada';
  }

  get linhasDisponiveis(): Linha[] {
    return this.linhas.filter(linha => {
      const existente = this.parametros.find(
        parametro => parametro.linhaProducaoId === linha.id
      );

      return !existente || existente.id === this.parametroEditandoId;
    });
  }

  salvar(): void {
    this.erro = '';
    this.sucesso = '';

    const linhaId = Number(this.formulario.linhaProducaoId);
    const meta = Number(this.formulario.metaProducao);
    const tempo = Number(this.formulario.tempoDisponivelMinutos);
    const defeitos = Number(this.formulario.taxaDefeitos);
    const disponibilidade = Number(this.formulario.disponibilidade);

    if (!linhaId) {
      this.erro = 'Selecione uma linha de produção.';
      return;
    }

    if (meta < 1 || meta > 100000 || !Number.isInteger(meta)) {
      this.erro = 'A meta deve ser um número inteiro entre 1 e 100.000.';
      return;
    }

    if (tempo < 1 || tempo > 1440 || !Number.isInteger(tempo)) {
      this.erro = 'O tempo disponível deve ser entre 1 e 1.440 minutos.';
      return;
    }

    if (!Number.isFinite(defeitos) || defeitos < 0 || defeitos > 100) {
      this.erro = 'A taxa de defeitos deve estar entre 0% e 100%.';
      return;
    }

    if (
      !Number.isFinite(disponibilidade) ||
      disponibilidade < 0 ||
      disponibilidade > 100
    ) {
      this.erro = 'A disponibilidade deve estar entre 0% e 100%.';
      return;
    }

    const duplicado = this.parametros.some(
      parametro =>
        parametro.linhaProducaoId === linhaId &&
        parametro.id !== this.parametroEditandoId
    );

    if (duplicado) {
      this.erro = 'Esta linha já possui parâmetros cadastrados. Edite o registro existente.';
      return;
    }

    const dados = {
      id: this.parametroEditandoId ?? 0,
      linhaProducaoId: linhaId,
      metaProducao: meta,
      tempoDisponivelMinutos: tempo,
      taxaDefeitos: defeitos,
      disponibilidade,
      dataAtualizacao: new Date().toISOString()
    };

    this.salvando = true;

    const requisicao: Observable<unknown> = this.parametroEditandoId !== null
      ? this.api.put<void>(
          `ParametrosProducao/${this.parametroEditandoId}`,
          dados
        )
      : this.api.post<Parametro>('ParametrosProducao', dados);

    requisicao.subscribe({
      next: () => {
        this.salvando = false;
        this.sucesso = this.parametroEditandoId !== null
          ? 'Parâmetros atualizados com sucesso!'
          : 'Parâmetros cadastrados com sucesso!';

        this.cancelarEdicao();
        this.carregarDados();
        this.cdr.markForCheck();
      },
      error: erro => {
        console.error('Erro ao salvar parâmetros:', erro);
        this.erro =
          erro?.error?.title ||
          erro?.error ||
          'Não foi possível salvar os parâmetros. Verifique os dados e tente novamente.';
        if (typeof this.erro !== 'string') {
          this.erro = 'Não foi possível salvar os parâmetros. Verifique os dados e tente novamente.';
        }
        this.salvando = false;
        this.cdr.markForCheck();
      }
    });
  }

  editar(parametro: Parametro): void {
    this.erro = '';
    this.sucesso = '';
    this.parametroEditandoId = parametro.id;

    this.formulario = {
      linhaProducaoId: parametro.linhaProducaoId,
      metaProducao: parametro.metaProducao,
      tempoDisponivelMinutos: parametro.tempoDisponivelMinutos,
      taxaDefeitos: parametro.taxaDefeitos,
      disponibilidade: parametro.disponibilidade
    };
  }

  excluir(parametro: Parametro): void {
    const confirmado = window.confirm(
      `Deseja realmente excluir os parâmetros da linha ${this.nomeLinha(parametro)}?`
    );

    if (!confirmado) return;

    this.erro = '';
    this.sucesso = '';

    this.api.delete<void>(
      `ParametrosProducao/${parametro.id}`
    ).subscribe({
      next: () => {
        this.sucesso = 'Parâmetros excluídos com sucesso!';

        if (this.parametroEditandoId === parametro.id) {
          this.cancelarEdicao();
        }

        this.carregarDados();
      },
      error: erro => {
        console.error('Erro ao excluir parâmetros:', erro);
        this.erro = 'Não foi possível excluir os parâmetros.';
        this.cdr.markForCheck();
      }
    });
  }

  cancelarEdicao(): void {
    this.parametroEditandoId = null;
    this.formulario = this.novoFormulario();
  }
}
