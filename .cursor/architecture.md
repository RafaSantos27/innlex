# Arquitetura do Sistema InnLex

## 🏗️ VISÃO GERAL DA ARQUITETURA

O InnLex é um sistema de gestão jurídica desenvolvido com arquitetura moderna, seguindo princípios de **Domain-Driven Design (DDD)**, **CQRS (Command Query Responsibility Segregation)** e **Clean Architecture**.

## 📊 DIAGRAMA DE ARQUITETURA

```
┌─────────────────────────────────────────────────────────────┐
│                    FRONTEND (Angular 17)                   │
├─────────────────────────────────────────────────────────────┤
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐        │
│  │   Layout    │  │   Areas     │  │   Shared    │        │
│  │ Components  │  │ Components │  │ Components  │        │
│  └─────────────┘  └─────────────┘  └─────────────┘        │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐        │
│  │   Services  │  │   Models    │  │   Guards    │        │
│  │   (HTTP)    │  │  (DTOs)     │  │ (Security)  │        │
│  └─────────────┘  └─────────────┘  └─────────────┘        │
└─────────────────────────────────────────────────────────────┘
                                │
                                │ HTTP/HTTPS
                                │ JWT Bearer Token
                                │
┌─────────────────────────────────────────────────────────────┐
│                    BACKEND (.NET 6)                         │
├─────────────────────────────────────────────────────────────┤
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐        │
│  │    API      │  │   Domain    │  │    Data     │        │
│  │ Controllers │  │  Entities   │  │   DbContext │        │
│  │  Services   │  │  Value      │  │  Mappings   │        │
│  │  Queries    │  │  Objects    │  │ Migrations  │        │
│  │   DTOs      │  │ Interfaces  │  │   Queries   │        │
│  │ ViewModels  │  │  Enums      │  │             │        │
│  └─────────────┘  └─────────────┘  └─────────────┘        │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐        │
│  │   Shared    │  │   Email     │  │  Security   │        │
│  │ Extensions  │  │ Templates   │  │    JWT      │        │
│  │  Helpers    │  │ Rendering   │  │  Claims     │        │
│  │ Converters  │  │  Sending    │  │  Roles      │        │
│  └─────────────┘  └─────────────┘  └─────────────┘        │
└─────────────────────────────────────────────────────────────┘
                                │
                                │ Entity Framework Core
                                │ SQL Server
                                │
┌─────────────────────────────────────────────────────────────┐
│                    DATABASE (SQL Server)                   │
├─────────────────────────────────────────────────────────────┤
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐        │
│  │   Tables    │  │  Indexes    │  │  Stored     │        │
│  │  (Entities) │  │ (Performance)│  │ Procedures │        │
│  └─────────────┘  └─────────────┘  └─────────────┘        │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐        │
│  │  Relations  │  │  Constraints│  │   Triggers  │        │
│  │ (Foreign Keys)│  │ (Data Integrity)│  │ (Audit)   │        │
│  └─────────────┘  └─────────────┘  └─────────────┘        │
└─────────────────────────────────────────────────────────────┘
```

## 🏗️ ESTRUTURA DE CAMADAS

### 1. **InnLex.Api** - Camada de Apresentação
```
InnLex.Api/
├── Controllers/          # Controllers da API
│   ├── MainController.cs # Controller base
│   ├── PessoaController.cs
│   ├── CasoController.cs
│   └── AtendimentoController.cs
├── Services/            # Serviços de negócio
│   ├── BaseService.cs   # Service base
│   ├── PessoaService.cs
│   └── CasoService.cs
├── Queries/             # Consultas (CQRS)
│   ├── BaseQueries.cs   # Query base
│   ├── PessoaQueries.cs
│   └── CasoQueries.cs
├── DTOs/                # Data Transfer Objects
│   ├── EntityDTO.cs
│   ├── PagedResultDTO.cs
│   └── [Area]/
├── ViewModels/          # View Models
│   └── [Area]/
├── Configs/             # Configurações
│   ├── ApiConfig.cs
│   ├── IdentityConfig.cs
│   └── RegisterServices.cs
└── Notification/        # Sistema de notificações
    └── Notificator.cs
```

### 2. **InnLex.Domain** - Camada de Domínio
```
InnLex.Domain/
├── Models/              # Entidades de domínio
│   ├── Entity.cs        # Entidade base
│   ├── Pessoas/         # Agregado Pessoa
│   │   ├── Pessoa.cs
│   │   ├── Telefone.cs
│   │   ├── Email.cs
│   │   └── Endereco.cs
│   ├── Casos/           # Agregado Caso
│   │   ├── Caso.cs
│   │   ├── Pasta.cs
│   │   └── Processo.cs
│   ├── Atendimentos/    # Agregado Atendimento
│   │   └── Atendimento.cs
│   └── Agenda/          # Agregado Agenda
│       ├── Evento.cs
│       ├── Audiencia.cs
│       ├── Tarefa.cs
│       └── Prazo.cs
├── Identity/            # Sistema de identidade
│   ├── ApplicationUser.cs
│   ├── AspNetUser.cs
│   └── Permissions/
└── Contracts/           # Interfaces
    └── IAggregateRoot.cs
```

### 3. **InnLex.Data** - Camada de Dados
```
InnLex.Data/
├── ApplicationDbContext.cs # Contexto do EF
├── Configs/              # Mapeamentos EF
│   ├── EntityMapping.cs
│   ├── PessoaMapping.cs
│   └── CasoMapping.cs
├── Migrations/           # Migrations do banco
│   ├── V1.cs
│   ├── V2.cs
│   └── ApplicationDbContextModelSnapshot.cs
└── Query/                # Queries customizadas
    ├── QueryBuilder.cs
    └── Models/
```

### 4. **InnLex.Shared** - Utilitários Compartilhados
```
InnLex.Shared/
├── Extensions/           # Extensões
│   ├── StringExtensions.cs
│   ├── DateTimeExtensions.cs
│   └── EnumExtensions.cs
├── Helpers/              # Helpers
│   ├── SecurityHelper.cs
│   └── ValidationsHelper.cs
├── Converters/           # Converters
│   └── DateTimeBrasiliaConverter.cs
└── Attributes/           # Atributos
    └── EnumName.cs
```

### 5. **InnLex.Email** - Sistema de Emails
```
InnLex.Email/
├── EmailRender.cs        # Renderização de emails
├── SendEmail.cs          # Envio de emails
├── Pages/                # Templates de email
│   ├── Emails/
│   └── Shared/
├── ViewModels/           # ViewModels de email
└── wwwroot/              # Assets estáticos
```

### 6. **InnLex.App** - Frontend Angular
```
InnLex.App/src/app/
├── app/                  # Componente principal
├── areas/                # Módulos por funcionalidade
│   ├── pessoa/          # Módulo de pessoas
│   │   ├── components/
│   │   ├── models/
│   │   ├── services/
│   │   └── pessoa.routes.ts
│   ├── caso/            # Módulo de casos
│   ├── atendimento/     # Módulo de atendimentos
│   └── agenda/          # Módulo de agenda
├── layout/               # Componentes de layout
│   ├── components/
│   ├── services/
│   └── models/
└── shared/               # Componentes compartilhados
    ├── components/
    ├── services/
    └── models/
```

## 🔧 PADRÕES ARQUITETURAIS

### 1. **Domain-Driven Design (DDD)**
- **Entities**: Representam conceitos do domínio
- **Aggregate Roots**: Controlam consistência
- **Value Objects**: Objetos imutáveis
- **Repositories**: Abstração de persistência
- **Domain Services**: Lógica de negócio complexa

### 2. **CQRS (Command Query Responsibility Segregation)**
- **Commands**: Operações de escrita (Services)
- **Queries**: Operações de leitura (Queries)
- **Separação**: Responsabilidades bem definidas
- **Performance**: Otimização específica para cada tipo

### 3. **Clean Architecture**
- **Dependências**: Inversão de dependência
- **Camadas**: Separação clara de responsabilidades
- **Testabilidade**: Código testável e manutenível
- **Flexibilidade**: Fácil de modificar e estender

## 🔒 SEGURANÇA E AUTENTICAÇÃO

### Autenticação
- **JWT Bearer Token**: Autenticação stateless
- **Claims-based**: Sistema de permissões granular
- **Refresh Token**: Renovação automática
- **Roles**: Controle de acesso por função

### Autorização
- **Permission-based**: Permissões granulares
- **Role-based**: Controle por função
- **Resource-based**: Controle por recurso
- **Attribute-based**: Decorators nos controllers

## 📊 PADRÕES DE DADOS

### Entities
- **Herança**: Todas herdam de `Entity`
- **Aggregate Roots**: Implementam `IAggregateRoot`
- **Validação**: Método `Validar()` com FluentValidation
- **Auditoria**: Campos de criação e alteração
- **Soft Delete**: Campo `Ativo` boolean

### Relacionamentos
- **One-to-Many**: Pessoa -> Telefones, Emails
- **Many-to-Many**: Caso -> Clientes, Envolvidos
- **One-to-One**: Pessoa -> Complemento, Documentação

### Auditoria
- **CriadoEm**: Data de criação
- **CriadoPor**: Usuário que criou
- **AlteradoEm**: Data da última alteração
- **AlteradoPor**: Usuário que alterou

## 🚀 PERFORMANCE E OTIMIZAÇÃO

### Backend
- **Query Splitting**: Evitar N+1 queries
- **Pagination**: Para listagens grandes
- **Caching**: Cache estratégico
- **Async/Await**: Operações assíncronas

### Frontend
- **Lazy Loading**: Rotas e módulos
- **OnPush**: Change detection otimizado
- **TrackBy**: Listas dinâmicas
- **Debounce**: Inputs de busca

### Banco de Dados
- **Indexes**: Para consultas frequentes
- **Query Optimization**: Queries otimizadas
- **Connection Pooling**: Pool de conexões
- **Monitoring**: Monitoramento de performance

## 🔄 FLUXO DE DESENVOLVIMENTO

### 1. **Novas Funcionalidades**
1. **Domain**: Criar/atualizar entidades
2. **Data**: Configurar mapeamentos e migrations
3. **API**: DTOs, ViewModels, Services, Queries, Controllers
4. **Frontend**: Models, services, components
5. **Testes**: Validar funcionalidade

### 2. **Correções de Bugs**
1. **Identificar**: Localizar origem do problema
2. **Corrigir**: Aplicar correção mínima necessária
3. **Testar**: Validar correção
4. **Documentar**: Registrar mudanças

### 3. **Refatoração**
1. **Analisar**: Identificar problemas
2. **Planejar**: Estratégia de refatoração
3. **Implementar**: Mudanças incrementais
4. **Validar**: Testes e verificações

## 📊 MÉTRICAS DE QUALIDADE

### Código
- **Consistência**: Seguir convenções estabelecidas
- **Legibilidade**: Código limpo e bem documentado
- **Manutenibilidade**: Fácil de modificar e estender
- **Testabilidade**: Código testável

### Arquitetura
- **Separação**: Responsabilidades bem definidas
- **Reutilização**: Componentes e serviços reutilizáveis
- **Escalabilidade**: Arquitetura preparada para crescimento
- **Performance**: Otimizada para produção

## 🎯 OBJETIVOS DA ARQUITETURA

### Desenvolvimento
- **Produtividade**: Desenvolvimento ágil
- **Qualidade**: Código de alta qualidade
- **Manutenibilidade**: Fácil de manter
- **Escalabilidade**: Preparada para crescimento

### Negócio
- **Funcionalidade**: Atender requisitos
- **Performance**: Resposta rápida
- **Segurança**: Dados protegidos
- **Disponibilidade**: Sistema sempre disponível

## 🎉 CONCLUSÃO

A arquitetura do InnLex foi projetada para ser **moderna**, **escalável**, **manutenível** e **performática**, seguindo as melhores práticas de desenvolvimento de software e os princípios de **Domain-Driven Design**, **CQRS** e **Clean Architecture**.

O sistema está preparado para crescer e evoluir, mantendo a qualidade e consistência do código, e proporcionando uma excelente experiência tanto para desenvolvedores quanto para usuários finais.
