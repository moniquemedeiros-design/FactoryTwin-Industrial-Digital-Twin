# Documentação Funcional — FactoryTwin

**Projeto:** FactoryTwin — Industrial Digital Twin

**Tipo:** Aplicação web para gestão e análise de produção industrial

**Data:** Dezembro de 2026

---

## 1. Apresentação

O FactoryTwin é um sistema web desenvolvido para auxiliar na gestão, no acompanhamento e na análise de processos de produção industrial.

A aplicação permite organizar linhas de produção, estações e máquinas, configurar parâmetros operacionais, realizar simulações, consultar históricos e analisar indicadores de desempenho.

## 2. Acesso ao sistema

### 2.1 Cadastro

O usuário pode realizar seu cadastro informando os dados solicitados pelo sistema.

### 2.2 Login

Após o cadastro, o usuário pode acessar o sistema informando suas credenciais.

Após a autenticação, o sistema permite acessar as funcionalidades protegidas.

## 3. Dashboard

O Dashboard apresenta uma visão geral do desempenho e da operação da fábrica, reunindo indicadores e informações consultadas diretamente na API do FactoryTwin.

A área de indicadores gerais apresenta a produção total, a quantidade de peças defeituosas e a taxa de defeitos, calculadas a partir dos históricos de produção. Também apresenta a eficiência média e a produtividade média, calculadas pela média aritmética dos valores retornados pelo módulo de Resultados, além da quantidade de máquinas cadastradas.

O painel de desempenho da produção exibe um gráfico com os sete registros mais recentes do histórico, permitindo acompanhar as quantidades produzidas.

Na área de status da operação, o usuário pode visualizar a quantidade de máquinas agrupadas por situação, facilitando o acompanhamento dos equipamentos cadastrados.

O Dashboard também apresenta as cinco simulações mais recentes, com seus nomes, datas de execução, status e quantidades produzidas.

Por meio da área de acesso rápido, o usuário pode navegar diretamente para os módulos de Linhas de Produção, Simulações, Resultados e Otimização.

Caso ocorram falhas na consulta dos dados, o sistema apresenta mensagens informando quais informações não puderam ser carregadas.

## 4. Linhas de Produção

O módulo de Linhas de Produção permite gerenciar a estrutura produtiva da fábrica, organizando linhas, estações e máquinas em uma hierarquia.

Na parte superior, são apresentados indicadores com o total de linhas cadastradas, o total de estações, o total de máquinas e a quantidade de linhas ativas.

### 4.1 Linhas de produção

O usuário pode cadastrar, consultar, editar e excluir linhas de produção. No cadastro, são informados o nome, a descrição e a situação da linha, que pode ser ativa ou inativa.

A listagem apresenta o nome, a descrição, a quantidade de estações vinculadas, a situação e a data de criação. Também disponibiliza pesquisa por nome ou descrição e filtros para visualizar todas as linhas, somente as ativas ou somente as inativas.

### 4.2 Estações

As estações são cadastradas e vinculadas a uma linha de produção. O formulário permite informar o nome, a descrição, a linha correspondente e a situação da estação.

O usuário pode consultar, editar e excluir estações. O sistema também apresenta a organização das estações dentro de cada linha e informa quando uma linha ainda não possui estações cadastradas.

Para evitar a exclusão de uma estação que ainda possui equipamentos associados, o sistema verifica a existência de máquinas vinculadas antes de permitir sua remoção.

### 4.3 Máquinas

As máquinas são cadastradas dentro de uma estação. O formulário permite informar o nome, o modelo, o fabricante, a estação correspondente e o status do equipamento.

Os status disponíveis são Operacional, Em manutenção, Parada e Desligada. O usuário pode consultar os equipamentos vinculados a cada estação, editar seus dados e excluí-los.

Quando uma estação não possui máquinas cadastradas, o sistema apresenta uma mensagem informativa.

As informações de linhas, estações e máquinas são consultadas e gerenciadas por meio da API do FactoryTwin. O módulo também apresenta mensagens de confirmação e de erro durante as operações.

## 5. Parâmetros de Produção

O módulo de Parâmetros de Produção permite configurar metas e limites operacionais para cada linha de produção. Esses valores servem como referências de planejamento e apoiam as análises realizadas pelo FactoryTwin.

Na parte superior, são apresentados três indicadores: quantidade de parâmetros cadastrados, total de linhas disponíveis e quantidade de linhas que ainda não possuem parâmetros configurados.

### 5.1 Cadastro e configuração

Para cadastrar um conjunto de parâmetros, o usuário seleciona uma linha de produção e informa:

- **Meta de produção:** quantidade esperada de unidades produzidas.
- **Tempo disponível:** período planejado para a produção, informado em minutos.
- **Taxa máxima de defeitos:** limite percentual esperado de unidades defeituosas.
- **Disponibilidade planejada:** percentual de disponibilidade previsto para a linha.

O sistema permite cadastrar um único conjunto de parâmetros para cada linha de produção. Linhas que já possuem configurações não ficam disponíveis para um novo cadastro, mas seus parâmetros podem ser editados.

### 5.2 Gerenciamento dos parâmetros

O módulo apresenta uma tabela com a linha de produção, a meta, o tempo disponível, a taxa de defeitos, a disponibilidade planejada e a data da última atualização.

O usuário pode consultar, editar e excluir os registros existentes. Durante a edição, é possível salvar as alterações ou cancelar a operação.

O sistema valida os valores informados, incluindo os limites da meta de produção, do tempo disponível e dos percentuais de defeitos e disponibilidade. Também apresenta mensagens de sucesso e de erro durante as operações.

Os parâmetros são referências de planejamento utilizadas para comparação com os dados reais da produção. Seu cadastro não altera automaticamente os registros históricos.

## 6. Simulações de Produção

O módulo de Simulações de Produção permite registrar cenários produtivos e visualizar indicadores estimados com base na quantidade produzida e no tempo informado pelo usuário.

Na parte superior, são apresentados indicadores com o total de cenários registrados, a data do último registro, a soma das unidades informadas nos cenários e o status de conexão do módulo com a API.

### 6.1 Cadastro de cenários

Para registrar um cenário, o usuário informa:

- **Nome do cenário:** identificação da situação de produção.
- **Linha de produção:** linha à qual o cenário está associado. Linhas inativas não podem ser selecionadas.
- **Quantidade produzida:** quantidade de unidades considerada no cenário.
- **Duração:** tempo informado em minutos.
- **Observações:** informações complementares, quando necessário.

O sistema valida o preenchimento dos campos obrigatórios e exige valores positivos para a quantidade e a duração. Após o preenchimento, o cenário pode ser registrado ou, caso já exista, atualizado.

### 6.2 Prévia dos indicadores

Durante o preenchimento, o módulo apresenta uma prévia dinâmica com os indicadores calculados a partir dos dados informados:

- **Produtividade estimada:** quantidade de unidades por hora.
- **Produção informada:** total de unidades indicado no cenário.
- **Duração informada:** tempo considerado, em minutos.
- **Tempo por unidade:** média de minutos por unidade produzida.
- **Linha selecionada:** identificação da linha associada ao cenário.

Esses indicadores são estimativas matemáticas e não representam medições reais da fábrica nem uma avaliação automática da eficiência operacional.

### 6.3 Histórico e gerenciamento

A área de histórico apresenta os cenários registrados, organizados pela data de execução, com nome, linha de produção, data, quantidade, duração e status.

O usuário pode consultar os registros, editar seus dados ou excluir um cenário após confirmar a operação. O módulo também apresenta mensagens de sucesso, erro e carregamento, além de informar quando ainda não existem cenários cadastrados.

Os registros são armazenados por meio da API do FactoryTwin.

## 7. Histórico de Produção

O módulo de Histórico de Produção permite registrar e acompanhar os dados reais de produção informados para as linhas da fábrica.

Na parte superior, são apresentados quatro indicadores gerais: quantidade de registros realizados, produção total, quantidade de peças defeituosas e taxa de defeitos sobre o total produzido.

### 7.1 Registro de produção

Para cadastrar um registro, o usuário informa:

- **Linha de produção:** linha à qual o registro pertence. Linhas inativas não podem ser selecionadas.
- **Quantidade produzida:** total de unidades produzidas.
- **Quantidade defeituosa:** total de unidades defeituosas, que não pode superar a quantidade produzida.
- **Tempo de produção:** duração da produção, informada em minutos.
- **Data do registro:** data em que a produção foi realizada.
- **Observações:** informações complementares, com limite de 300 caracteres.

O sistema valida o preenchimento dos campos obrigatórios e os limites dos valores informados. Após o cadastro, apresenta uma mensagem de confirmação ou de erro. O formulário também permite limpar os campos para iniciar um novo registro.

### 7.2 Consulta e acompanhamento

A área de registros apresenta o histórico em ordem decrescente de data, exibindo a data, a linha de produção, as quantidades produzidas e defeituosas, o tempo de produção e as observações.

O usuário pode consultar os lançamentos cadastrados e excluir um registro após confirmar a operação. Quando não existem registros, o sistema apresenta uma mensagem informativa.

Os dados são consultados e armazenados por meio da API do FactoryTwin. Os indicadores do módulo são calculados a partir dos registros de produção cadastrados.

## 8. Resultados e Indicadores

O módulo de Resultados e Indicadores permite acompanhar o desempenho das linhas de produção e consultar os resultados obtidos nas simulações.

Na parte superior, são apresentados indicadores gerais de produtividade, taxa de defeitos, quantidade de linhas cadastradas e número de registros de produção analisados. A produtividade geral é calculada pela divisão da quantidade total produzida pelo tempo total registrado nos históricos, convertido em horas. A taxa de defeitos corresponde à proporção de unidades defeituosas sobre a produção total.

### 8.1 Evolução da produção

O módulo apresenta um gráfico com a quantidade produzida por dia, considerando os dez dias mais recentes que possuem registros de produção. Os dados são agrupados por data para facilitar o acompanhamento da evolução produtiva.

Também destaca a linha com maior produtividade, apresentando sua produtividade em peças por hora, a quantidade produzida e o número de registros analisados.

### 8.2 Comparativo e ranking das linhas

Na área de comparativos, o usuário pode analisar as linhas de produção considerando quantidade produzida, unidades defeituosas, produtividade em peças por hora, taxa de defeitos e quantidade de registros.

O comparativo apresenta as linhas ordenadas pela quantidade produzida. Separadamente, o ranking organiza as linhas pela produtividade calculada em peças por hora, considerando aquelas que possuem tempo de produção registrado.

### 8.3 Resultados das simulações

O módulo também disponibiliza uma tabela com os resultados das simulações, apresentando o nome do cenário, o total produzido, a produtividade, a eficiência, o tempo médio de produção e a data do registro.

Os dados de históricos, linhas de produção e resultados das simulações são consultados diretamente na API do FactoryTwin. Caso não existam dados disponíveis, o sistema apresenta mensagens informativas.

## 9. Otimização da Produção

O módulo de Otimização de Produção permite analisar os dados registrados e identificar oportunidades de melhoria nos processos produtivos de uma linha de produção.

### 9.1 Configuração da análise

Para iniciar uma análise, o usuário seleciona uma linha de produção e escolhe o tipo desejado — Produtividade, Eficiência, Tempo de produção, Qualidade ou Desempenho geral. A interface também disponibiliza um campo de descrição para contextualização, mas esse conteúdo não interfere no processamento nem nos resultados da análise.

A análise considera os históricos de produção e os parâmetros cadastrados para a linha selecionada. Caso não existam registros de produção para a linha, o sistema apresenta um aviso informativo.

### 9.2 Indicadores e comparações

O módulo apresenta indicadores gerais da linha selecionada, incluindo quantidade de históricos analisados, taxa de defeitos, produção registrada e oportunidades identificadas.

Na área de dados observados, são exibidos a produção total, as unidades defeituosas, o tempo total, o tempo médio por registro e a produtividade observada em unidades por hora.

Quando existem parâmetros cadastrados para a linha, também são apresentados o atingimento da meta e o percentual do tempo disponível utilizado. Esses dados são comparados com a meta de produção, a taxa de defeitos configurada, o tempo disponível e a disponibilidade planejada.

O módulo disponibiliza ainda uma tabela com os registros históricos da linha selecionada, incluindo quantidades produzidas e defeituosas, tempo de produção, taxa de defeitos e data do registro.

### 9.3 Oportunidades de melhoria

Após a análise, o sistema apresenta observações e pontos de atenção conforme o tipo selecionado. Entre as situações identificadas estão produção abaixo da meta, taxa de defeitos acima do limite configurado, tempo registrado superior ao disponível e ausência de informações necessárias para determinados cálculos.

Na análise de eficiência, o sistema informa que o cálculo da eficiência real depende também de dados de capacidade produtiva e períodos de parada das máquinas.

As oportunidades são geradas com base em regras e comparações dos dados disponíveis. A análise considera os históricos da linha selecionada e, quando disponíveis, seus parâmetros cadastrados. O módulo possui caráter analítico e indicativo: não utiliza inteligência artificial preditiva e não altera automaticamente os registros nem os parâmetros da produção.
