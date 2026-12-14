import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Api } from '../../services/api';
import { LinhaProducao } from '../../models/linha-producao.model';
import { HistoricoProducao } from '../../models/historico-producao.model';

@Component({
  selector: 'app-historico-producao',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './historico-producao.html',
  styleUrl: './historico-producao.css'
})
export class HistoricoProducaoPage implements OnInit {
  private api = inject(Api);
  private cdr = inject(ChangeDetectorRef);

  linhas: LinhaProducao[] = [];
  historicos: HistoricoProducao[] = [];

  linhaProducaoId: number | null = null;
  quantidadeProduzida: number | null = null;
  quantidadeDefeituosa: number | null = 0;
  tempoProducaoMinutos: number | null = null;
  dataRegistro = this.dataAtual();
  observacoes = '';

  carregando = false;
  salvando = false;
  mensagemSucesso = '';
  mensagemErro = '';

  ngOnInit(): void {
    this.carregarDados();
  }

  private dataAtual(): string {
    const agora = new Date();
    const ano = agora.getFullYear();
    const mes = String(agora.getMonth() + 1).padStart(2, '0');
    const dia = String(agora.getDate()).padStart(2, '0');
    return `${ano}-${mes}-${dia}`;
  }

  carregarDados(): void {
    this.carregando = true;

    this.api.get<LinhaProducao[]>('LinhasProducao').subscribe({
      next: linhas => {
        this.linhas = linhas;
        this.cdr.markForCheck();
      },
      error: () => {
        this.mensagemErro = 'Não foi possível carregar as linhas de produção.';
        this.cdr.markForCheck();
      }
    });

    this.api.get<HistoricoProducao[]>('HistoricosProducao').subscribe({
      next: historicos => {
        this.historicos = historicos.sort(
          (a, b) => new Date(b.dataRegistro).getTime() -
                   new Date(a.dataRegistro).getTime()
        );
        this.carregando = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.mensagemErro = 'Não foi possível carregar o histórico de produção.';
        this.carregando = false;
        this.cdr.markForCheck();
      }
    });
  }

  get totalProduzido(): number {
    return this.historicos.reduce(
      (total, item) => total + item.quantidadeProduzida, 0
    );
  }

  get totalDefeituoso(): number {
    return this.historicos.reduce(
      (total, item) => total + item.quantidadeDefeituosa, 0
    );
  }

  get totalRegistros(): number {
    return this.historicos.length;
  }

  get percentualDefeitos(): number {
    return this.totalProduzido > 0
      ? (this.totalDefeituoso / this.totalProduzido) * 100
      : 0;
  }

  salvarHistorico(): void {
    this.mensagemErro = '';
    this.mensagemSucesso = '';

    if (!this.linhaProducaoId || !this.dataRegistro ||
        this.quantidadeProduzida === null ||
        this.quantidadeDefeituosa === null ||
        this.tempoProducaoMinutos === null) {
      this.mensagemErro = 'Preencha todos os campos obrigatórios.';
      return;
    }

    if (
      this.quantidadeProduzida < 0 ||
      this.quantidadeProduzida > 1000000 ||
      this.quantidadeDefeituosa < 0 ||
      this.quantidadeDefeituosa > this.quantidadeProduzida ||
      this.tempoProducaoMinutos < 0 ||
      this.tempoProducaoMinutos > 100000
    ) {
      this.mensagemErro = 'Confira os valores informados. A quantidade defeituosa não pode superar a produzida.';
      return;
    }

    if (this.observacoes.length > 300) {
      this.mensagemErro = 'As observações devem ter no máximo 300 caracteres.';
      return;
    }

    const dados = {
      linhaProducaoId: this.linhaProducaoId,
      quantidadeProduzida: this.quantidadeProduzida,
      quantidadeDefeituosa: this.quantidadeDefeituosa,
      tempoProducaoMinutos: this.tempoProducaoMinutos,
      dataRegistro: `${this.dataRegistro}T12:00:00`,
      observacoes: this.observacoes.trim() || null
    };

    this.salvando = true;

    this.api.post<HistoricoProducao>('HistoricosProducao', dados).subscribe({
      next: () => {
        this.mensagemSucesso = 'Registro de produção cadastrado com sucesso!';
        this.limparFormulario();
        this.carregarDados();
        this.salvando = false;
      },
      error: erro => {
        this.mensagemErro =
          typeof erro.error === 'string'
            ? erro.error
            : 'Não foi possível cadastrar o histórico. Verifique a conexão com a API.';
        this.salvando = false;
      }
    });
  }

  excluirHistorico(id: number): void {
    if (!confirm('Deseja realmente excluir este registro de produção?')) {
      return;
    }

    this.mensagemErro = '';
    this.mensagemSucesso = '';

    this.api.delete<void>(`HistoricosProducao/${id}`).subscribe({
      next: () => {
        this.mensagemSucesso = 'Registro excluído com sucesso!';
        this.carregarDados();
      },
      error: () => {
        this.mensagemErro = 'Não foi possível excluir o registro.';
      }
    });
  }

  limparFormulario(): void {
    this.linhaProducaoId = null;
    this.quantidadeProduzida = null;
    this.quantidadeDefeituosa = 0;
    this.tempoProducaoMinutos = null;
    this.dataRegistro = this.dataAtual();
    this.observacoes = '';
  }
}
