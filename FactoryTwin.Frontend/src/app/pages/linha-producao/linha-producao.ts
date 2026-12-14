import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { Api } from '../../services/api';

interface Linha {
  id: number;
  nome: string;
  descricao?: string;
  ativa: boolean;
  dataCriacao: string;
}

interface Estacao {
  id: number;
  nome: string;
  descricao?: string;
  linhaProducaoId: number;
  ativa: boolean;
}

interface Maquina {
  id: number;
  nome: string;
  modelo?: string;
  fabricante?: string;
  status: string;
  estacaoId: number;
  dataCadastro?: string;
}

@Component({
  selector: 'app-linha-producao',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './linha-producao.html',
  styleUrl: './linha-producao.css'
})
export class LinhaProducao implements OnInit {
  @ViewChild('formularioLinha') formularioLinha?: ElementRef<HTMLElement>;
  @ViewChild('campoNomeLinha') campoNomeLinha?: ElementRef<HTMLInputElement>;
  @ViewChild('formularioEstacao') formularioEstacao?: ElementRef<HTMLElement>;
  @ViewChild('campoNomeEstacao') campoNomeEstacao?: ElementRef<HTMLInputElement>;
  @ViewChild('formularioMaquina') formularioMaquina?: ElementRef<HTMLElement>;
  @ViewChild('campoNomeMaquina') campoNomeMaquina?: ElementRef<HTMLInputElement>;

  linhas: Linha[] = [];
  estacoes: Estacao[] = [];
  maquinas: Maquina[] = [];

  carregando = true;
  salvando = false;
  erro = '';
  mensagem = '';

  pesquisa = '';
  filtroSituacao = 'todas';

  formularioAberto = false;
  editando = false;

  linhaFormulario = {
    id: 0,
    nome: '',
    descricao: '',
    ativa: true
  };

  estacaoFormularioAberto = false;
  editandoEstacao = false;
  estacaoFormulario = {
    id: 0,
    nome: '',
    descricao: '',
    linhaProducaoId: 0,
    ativa: true
  };

  maquinaFormularioAberto = false;
  editandoMaquina = false;
  maquinaFormulario = {
    id: 0,
    nome: '',
    modelo: '',
    fabricante: '',
    status: 'Operacional',
    estacaoId: 0
  };

  constructor(private api: Api, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.carregarDados();
  }

  carregarDados(): void {
    this.carregando = true;
    this.erro = '';

    forkJoin({
      linhas: this.api.get<Linha[]>('LinhasProducao'),
      estacoes: this.api.get<Estacao[]>('Estacoes'),
      maquinas: this.api.get<Maquina[]>('Maquinas')
    }).subscribe({
      next: dados => {
        this.linhas = dados.linhas;
        this.estacoes = dados.estacoes;
        this.maquinas = dados.maquinas;
        this.carregando = false;
        this.cdr.markForCheck();
      },
      error: erro => {
        console.error('Erro ao carregar estrutura produtiva:', erro);
        this.erro = 'Não foi possível carregar os dados. Verifique a API e sua autenticação.';
        this.carregando = false;
      }
    });
  }

  get linhasFiltradas(): Linha[] {
    return this.linhas.filter(linha => {
      const termo = this.pesquisa.trim().toLowerCase();

      const correspondeTexto =
        !termo ||
        linha.nome.toLowerCase().includes(termo) ||
        (linha.descricao || '').toLowerCase().includes(termo);

      const correspondeSituacao =
        this.filtroSituacao === 'todas' ||
        (this.filtroSituacao === 'ativas' && linha.ativa) ||
        (this.filtroSituacao === 'inativas' && !linha.ativa);

      return correspondeTexto && correspondeSituacao;
    });
  }

  get totalEstacoes(): number {
    return this.estacoes.length;
  }

  get totalMaquinas(): number {
    return this.maquinas.length;
  }

  get linhasAtivas(): number {
    return this.linhas.filter(linha => linha.ativa).length;
  }

  estacoesDaLinha(linhaId: number): Estacao[] {
    return this.estacoes.filter(estacao => estacao.linhaProducaoId === linhaId);
  }

  maquinasDaEstacao(estacaoId: number): Maquina[] {
    return this.maquinas.filter(maquina => maquina.estacaoId === estacaoId);
  }

  quantidadeEstacoes(linhaId: number): number {
    return this.estacoesDaLinha(linhaId).length;
  }

  abrirCadastro(): void {
    this.editando = false;
    this.linhaFormulario = {
      id: 0,
      nome: '',
      descricao: '',
      ativa: true
    };
    this.erro = '';
    this.mensagem = '';
    this.formularioAberto = true;

    setTimeout(() => {
      this.formularioLinha?.nativeElement.scrollIntoView({
        behavior: 'smooth',
        block: 'center'
      });
      this.campoNomeLinha?.nativeElement.focus();
    }, 100);
  }

  editarLinha(linha: Linha): void {
    this.editando = true;
    this.linhaFormulario = {
      id: linha.id,
      nome: linha.nome,
      descricao: linha.descricao || '',
      ativa: linha.ativa
    };
    this.erro = '';
    this.mensagem = '';
    this.formularioAberto = true;

    setTimeout(() => {
      this.formularioLinha?.nativeElement.scrollIntoView({
        behavior: 'smooth',
        block: 'center'
      });
      this.campoNomeLinha?.nativeElement.focus();
    }, 100);
  }

  fecharFormulario(): void {
    this.formularioAberto = false;
  }

  salvarLinha(): void {
    if (!this.linhaFormulario.nome.trim()) {
      this.erro = 'Informe o nome da linha de produção.';
      return;
    }

    this.salvando = true;
    this.erro = '';

    const dados = {
      id: this.linhaFormulario.id,
      nome: this.linhaFormulario.nome.trim(),
      descricao: this.linhaFormulario.descricao.trim() || null,
      ativa: this.linhaFormulario.ativa,
      dataCriacao: this.editando
        ? this.linhas.find(l => l.id === this.linhaFormulario.id)?.dataCriacao
        : new Date().toISOString()
    };

    const concluirSalvamento = () => {
      this.salvando = false;
      this.formularioAberto = false;
      this.mensagem = this.editando
        ? 'Linha atualizada com sucesso.'
        : 'Linha cadastrada com sucesso.';
      this.cdr.markForCheck();
      this.carregarDados();
    };

    const tratarErro = (erro: unknown) => {
      console.error('Erro ao salvar linha:', erro);
      this.erro = 'Não foi possível salvar a linha. Verifique os dados e tente novamente.';
      this.salvando = false;
      this.cdr.markForCheck();
    };

    if (this.editando) {
      this.api.put<void>(`LinhasProducao/${dados.id}`, dados).subscribe({
        next: concluirSalvamento,
        error: tratarErro
      });
    } else {
      this.api.post<Linha>('LinhasProducao', dados).subscribe({
        next: concluirSalvamento,
        error: tratarErro
      });
    }
  }

  excluirLinha(linha: Linha): void {
    const confirmar = window.confirm(
      `Deseja realmente excluir a linha "${linha.nome}"?`
    );

    if (!confirmar) return;

    this.erro = '';
    this.mensagem = '';

    this.api.delete<void>(`LinhasProducao/${linha.id}`).subscribe({
      next: () => {
        this.mensagem = 'Linha excluída com sucesso.';
        this.cdr.markForCheck();
      this.carregarDados();
      },
      error: erro => {
        console.error('Erro ao excluir linha:', erro);
        this.erro = 'Não foi possível excluir. Verifique se existem estações ou outros registros vinculados a esta linha.';
      this.cdr.markForCheck();
      }
    });
  }

  abrirCadastroEstacao(linhaId: number): void {
    this.editandoEstacao = false;
    this.estacaoFormulario = {
      id: 0,
      nome: '',
      descricao: '',
      linhaProducaoId: linhaId,
      ativa: true
    };
    this.erro = '';
    this.mensagem = '';
    this.estacaoFormularioAberto = true;
    this.maquinaFormularioAberto = false;

    setTimeout(() => {
      this.formularioEstacao?.nativeElement.scrollIntoView({
        behavior: 'smooth',
        block: 'center'
      });
      this.campoNomeEstacao?.nativeElement.focus();
    }, 100);
  }

  editarEstacao(estacao: Estacao): void {
    this.editandoEstacao = true;
    this.estacaoFormulario = {
      id: estacao.id,
      nome: estacao.nome,
      descricao: estacao.descricao || '',
      linhaProducaoId: estacao.linhaProducaoId,
      ativa: estacao.ativa
    };
    this.erro = '';
    this.mensagem = '';
    this.estacaoFormularioAberto = true;
    this.maquinaFormularioAberto = false;

    setTimeout(() => {
      this.formularioEstacao?.nativeElement.scrollIntoView({
        behavior: 'smooth',
        block: 'center'
      });
      this.campoNomeEstacao?.nativeElement.focus();
    }, 100);
  }

  fecharFormularioEstacao(): void {
    this.estacaoFormularioAberto = false;
  }

  salvarEstacao(): void {
    if (!this.estacaoFormulario.nome.trim()) {
      this.erro = 'Informe o nome da estação.';
      return;
    }

    if (!this.estacaoFormulario.linhaProducaoId) {
      this.erro = 'Selecione uma linha de produção.';
      return;
    }

    this.salvando = true;
    this.erro = '';

    const dados = {
      id: this.estacaoFormulario.id,
      nome: this.estacaoFormulario.nome.trim(),
      descricao: this.estacaoFormulario.descricao.trim() || null,
      linhaProducaoId: Number(this.estacaoFormulario.linhaProducaoId),
      ativa: this.estacaoFormulario.ativa
    };

    const sucesso = () => {
      this.salvando = false;
      this.estacaoFormularioAberto = false;
      this.mensagem = this.editandoEstacao
        ? 'Estação atualizada com sucesso.'
        : 'Estação cadastrada com sucesso.';
      this.carregarDados();
    };

    const falha = (erro: unknown) => {
      console.error('Erro ao salvar estação:', erro);
      this.erro = 'Não foi possível salvar a estação. Verifique os dados e tente novamente.';
      this.salvando = false;
      this.cdr.markForCheck();
    };

    if (this.editandoEstacao) {
      this.api.put<void>(`Estacoes/${dados.id}`, dados).subscribe({
        next: sucesso,
        error: falha
      });
    } else {
      this.api.post<Estacao>('Estacoes', dados).subscribe({
        next: sucesso,
        error: falha
      });
    }
  }

  excluirEstacao(estacao: Estacao): void {
    if (this.maquinasDaEstacao(estacao.id).length > 0) {
      this.erro = 'Esta estação possui máquinas vinculadas. Exclua ou transfira as máquinas antes de removê-la.';
      return;
    }

    if (!window.confirm(`Deseja realmente excluir a estação "${estacao.nome}"?`)) {
      return;
    }

    this.erro = '';
    this.mensagem = '';

    this.api.delete<void>(`Estacoes/${estacao.id}`).subscribe({
      next: () => {
        this.mensagem = 'Estação excluída com sucesso.';
        this.carregarDados();
      },
      error: erro => {
        console.error('Erro ao excluir estação:', erro);
        this.erro = 'Não foi possível excluir a estação.';
        this.cdr.markForCheck();
      }
    });
  }

  abrirCadastroMaquina(estacaoId: number): void {
    this.editandoMaquina = false;
    this.maquinaFormulario = {
      id: 0,
      nome: '',
      modelo: '',
      fabricante: '',
      status: 'Operacional',
      estacaoId
    };
    this.erro = '';
    this.mensagem = '';
    this.maquinaFormularioAberto = true;
    this.estacaoFormularioAberto = false;

    setTimeout(() => {
      this.formularioMaquina?.nativeElement.scrollIntoView({
        behavior: 'smooth',
        block: 'center'
      });
      this.campoNomeMaquina?.nativeElement.focus();
    }, 100);
  }

  editarMaquina(maquina: Maquina): void {
    this.editandoMaquina = true;
    this.maquinaFormulario = {
      id: maquina.id,
      nome: maquina.nome,
      modelo: maquina.modelo || '',
      fabricante: maquina.fabricante || '',
      status: maquina.status,
      estacaoId: maquina.estacaoId
    };
    this.erro = '';
    this.mensagem = '';
    this.maquinaFormularioAberto = true;
    this.estacaoFormularioAberto = false;

    setTimeout(() => {
      this.formularioMaquina?.nativeElement.scrollIntoView({
        behavior: 'smooth',
        block: 'center'
      });
      this.campoNomeMaquina?.nativeElement.focus();
    }, 100);
  }

  fecharFormularioMaquina(): void {
    this.maquinaFormularioAberto = false;
  }

  salvarMaquina(): void {
    if (!this.maquinaFormulario.nome.trim()) {
      this.erro = 'Informe o nome da máquina.';
      return;
    }

    if (!this.maquinaFormulario.estacaoId) {
      this.erro = 'Selecione uma estação.';
      return;
    }

    this.salvando = true;
    this.erro = '';

    const dados = {
      id: this.maquinaFormulario.id,
      nome: this.maquinaFormulario.nome.trim(),
      modelo: this.maquinaFormulario.modelo.trim() || null,
      fabricante: this.maquinaFormulario.fabricante.trim() || null,
      status: this.maquinaFormulario.status,
      estacaoId: Number(this.maquinaFormulario.estacaoId),
      dataCadastro: this.editandoMaquina
        ? this.maquinas.find(m => m.id === this.maquinaFormulario.id)?.dataCadastro
        : new Date().toISOString()
    };

    const sucesso = () => {
      this.salvando = false;
      this.maquinaFormularioAberto = false;
      this.mensagem = this.editandoMaquina
        ? 'Máquina atualizada com sucesso.'
        : 'Máquina cadastrada com sucesso.';
      this.carregarDados();
    };

    const falha = (erro: unknown) => {
      console.error('Erro ao salvar máquina:', erro);
      this.erro = 'Não foi possível salvar a máquina. Verifique os dados e tente novamente.';
      this.salvando = false;
      this.cdr.markForCheck();
    };

    if (this.editandoMaquina) {
      this.api.put<void>(`Maquinas/${dados.id}`, dados).subscribe({
        next: sucesso,
        error: falha
      });
    } else {
      this.api.post<Maquina>('Maquinas', dados).subscribe({
        next: sucesso,
        error: falha
      });
    }
  }

  excluirMaquina(maquina: Maquina): void {
    if (!window.confirm(`Deseja realmente excluir a máquina "${maquina.nome}"?`)) {
      return;
    }

    this.erro = '';
    this.mensagem = '';

    this.api.delete<void>(`Maquinas/${maquina.id}`).subscribe({
      next: () => {
        this.mensagem = 'Máquina excluída com sucesso.';
        this.carregarDados();
      },
      error: erro => {
        console.error('Erro ao excluir máquina:', erro);
        this.erro = 'Não foi possível excluir a máquina.';
        this.cdr.markForCheck();
      }
    });
  }

  classeStatus(status: string): string {
    const nome = (status || '').toLowerCase();

    if (nome.includes('operacional') || nome.includes('funcionando')) {
      return 'machine-operational';
    }

    if (nome.includes('atenção') || nome.includes('atencao') || nome.includes('manutenção')) {
      return 'machine-attention';
    }

    if (nome.includes('parada') || nome.includes('inativa') || nome.includes('desligada')) {
      return 'machine-stopped';
    }

    return 'machine-other';
  }
}
