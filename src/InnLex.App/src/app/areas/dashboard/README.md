# Dashboard InnLex

## 📊 Visão Geral

Dashboard completo para o sistema InnLex, fornecendo uma visão abrangente de todas as métricas e indicadores relevantes para a gestão de um escritório jurídico.

## 🎯 Funcionalidades

### 1. Métricas Principais (Cards)
Exibe 8 métricas essenciais em cards visuais:

- **Casos Ativos**: Total de casos em andamento
- **Casos Concluídos**: Total de casos finalizados
- **Atendimentos do Mês**: Quantidade de atendimentos realizados no mês atual
- **Atendimentos Pendentes**: Atendimentos aguardando conclusão
- **Compromissos Hoje**: Agenda do dia atual
- **Compromissos Esta Semana**: Próximos 7 dias
- **Clientes Ativos**: Total de clientes cadastrados
- **Prazos Esta Semana**: Prazos que vencem nos próximos 7 dias

### 2. KPIs de Performance
Indicadores calculados automaticamente:

- **Taxa de Conclusão**: Percentual de casos concluídos vs total
- **Taxa de Atendimentos Pendentes**: Percentual de atendimentos aguardando
- **Casos por Cliente**: Média de casos por cliente
- **Produtividade**: Total de atendimentos no mês

### 3. Gráficos Analíticos

#### Evolução de Casos (Linha)
- Casos Novos por mês
- Casos Concluídos por mês
- Casos Ativos por mês
- Período: últimos 6 meses

#### Evolução de Atendimentos (Barras)
- Atendimentos Realizados
- Atendimentos Agendados
- Atendimentos Cancelados
- Período: últimos 6 meses

#### Casos por Status (Pizza)
- Distribuição de casos por status
- Percentuais calculados automaticamente

#### Atendimentos por Prioridade (Pizza)
- Distribuição por prioridade (Baixa, Média, Alta, Urgente)
- Cores específicas por prioridade

### 4. Próximos Compromissos
Lista dos próximos compromissos ordenados por data:

- Audiências
- Eventos
- Prazos
- Tarefas

Cada item exibe:
- Tipo com tag colorida
- Título e descrição
- Data e hora
- Caso relacionado (quando aplicável)
- Local (para audiências)

## 🏗️ Estrutura de Arquivos

```
dashboard/
├── components/
│   ├── graficos/
│   │   ├── atendimentos-prioridade-chart.component.ts
│   │   ├── casos-status-chart.component.ts
│   │   ├── evolucao-atendimentos-chart.component.ts
│   │   └── evolucao-casos-chart.component.ts
│   ├── listas/
│   │   └── proximos-compromissos.component.ts
│   ├── metricas-cards/
│   │   ├── metrica-card.component.ts
│   │   └── metricas-grid.component.ts
│   └── performance/
│       └── kpi-performance.component.ts
├── models/
│   └── dashboard-dtos.ts
├── services/
│   └── dashboard.service.ts
├── dashboard.component.ts
├── dashboard.routes.ts
└── README.md
```

## 🔧 Tecnologias Utilizadas

### Frontend
- **Angular 17**: Framework principal
- **PrimeNG 17**: Biblioteca de componentes UI
  - Cards
  - Charts (baseado em Chart.js 4.4.0)
  - Tables
  - Tags
  - Progress Spinner
  - Messages
- **PrimeFlex 3**: Utilitários CSS
- **RxJS**: Gerenciamento de estado e requisições

### Backend
- **.NET 6**: Framework do backend
- **Entity Framework Core 7**: ORM
- **SQL Server**: Banco de dados

## 📦 Dependências

As seguintes dependências são necessárias (já incluídas no `package.json`):

```json
{
  "chart.js": "^4.4.0",
  "primeng": "^17.12.0",
  "primeflex": "^3.3.1"
}
```

## 🚀 Como Usar

### 1. Instalação das Dependências

```bash
cd src/InnLex.App
npm install
```

### 2. Execução

O dashboard é a rota padrão do sistema (`/`), acessível após login.

```bash
npm start
```

### 3. API Endpoints

O dashboard consome os seguintes endpoints:

- `GET /api/dashboard` - Retorna todos os dados do dashboard
- `GET /api/dashboard/metricas` - Retorna apenas métricas principais

## 🎨 Personalização

### Cores dos Cards
As cores são definidas usando o sistema de cores do PrimeNG:

- `blue` - Azul
- `green` - Verde
- `purple` - Roxo
- `orange` - Laranja
- `cyan` - Ciano
- `indigo` - Índigo
- `teal` - Turquesa
- `red` - Vermelho

### Adicionar Novas Métricas

1. Adicione o campo no DTO (`MetricasPrincipaisDTO`)
2. Implemente a lógica no backend (`DashboardQueries`)
3. Adicione o card em `metricas-grid.component.ts`

### Adicionar Novos Gráficos

1. Crie um novo componente em `components/graficos/`
2. Implemente usando `ChartModule` do PrimeNG
3. Adicione ao template do `dashboard.component.ts`

## 📊 Exemplo de Dados Retornados

```typescript
{
  metricas: {
    totalCasosAtivos: 45,
    totalCasosConcluidos: 120,
    totalAtendimentosMes: 38,
    totalAtendimentosPendentes: 12,
    totalCompromissosHoje: 5,
    totalCompromissosSemana: 18,
    totalClientesAtivos: 67,
    totalPrazosVencendoSemana: 8
  },
  casosPorStatus: [...],
  atendimentosPorPrioridade: [...],
  proximosCompromissos: [...],
  evolucaoCasos: [...],
  evolucaoAtendimentos: [...]
}
```

## 🔐 Segurança

- Todos os endpoints requerem autenticação (Bearer Token)
- As queries utilizam o contexto do usuário logado
- Validações de acesso implementadas no backend

## 🎯 Boas Práticas Implementadas

### Frontend
✅ Componentes standalone do Angular 17  
✅ Separação de responsabilidades (components/services/models)  
✅ TypeScript com tipagem forte  
✅ Gerenciamento de estado com RxJS  
✅ Loading states e tratamento de erros  
✅ Responsividade com PrimeFlex Grid  
✅ Reutilização de componentes  

### Backend
✅ Arquitetura em camadas (Controller/Service/Queries)  
✅ Padrão CQRS (Commands e Queries separados)  
✅ DTOs para transferência de dados  
✅ Async/await para operações assíncronas  
✅ Tratamento de exceções  
✅ Injeção de dependências  
✅ Queries otimizadas com LINQ  

## 📱 Responsividade

O dashboard é totalmente responsivo:

- **Desktop (lg)**: 4 colunas para métricas, gráficos lado a lado
- **Tablet (md)**: 2 colunas para métricas, gráficos empilhados
- **Mobile**: 1 coluna, todos elementos empilhados

## 🔄 Atualizações Futuras

Possíveis melhorias para versões futuras:

- [ ] Filtros por período personalizável
- [ ] Exportação de relatórios em PDF
- [ ] Comparação de períodos
- [ ] Notificações em tempo real
- [ ] Dashboard personalizável por usuário
- [ ] Mais KPIs financeiros
- [ ] Análise preditiva com IA

## 📝 Notas de Desenvolvimento

- Todos os componentes são standalone (Angular 17)
- Os gráficos são reativos e atualizam automaticamente
- As cores seguem o tema do PrimeNG
- O código está documentado com JSDoc
- Seguindo padrões do guia de desenvolvimento do projeto

## 🤝 Contribuindo

Ao adicionar funcionalidades ao dashboard:

1. Siga os padrões estabelecidos no projeto
2. Documente novos componentes
3. Mantenha a consistência visual
4. Teste em diferentes resoluções
5. Atualize este README

## 📞 Suporte

Para dúvidas ou problemas, consulte:
- Guia de Desenvolvimento: `/GUIA_DESENVOLVIMENTO_CURSOR.md`
- Documentação da API: Swagger UI (ambiente de desenvolvimento)

