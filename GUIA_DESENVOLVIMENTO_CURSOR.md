# Guia de Desenvolvimento com Cursor - InnLex

## 🎯 OBJETIVO
Este guia contém todas as informações necessárias para que desenvolvedores utilizem o Cursor de forma eficaz no projeto InnLex, seguindo as regras e padrões estabelecidos.

## 📁 CONFIGURAÇÃO COMPLETA DO CURSOR

### Arquivos de Configuração Criados
A pasta `.cursor` contém todos os arquivos necessários para configurar o Cursor como um Arquiteto de Software Sênior:

#### **Arquivos Principais:**
- **`.cursor/rules`** - Regras de arquitetura e desenvolvimento
- **`.cursor/instructions`** - Instruções detalhadas para o Cursor
- **`.cursor/context`** - Contexto completo do projeto
- **`.cursor/examples.md`** - Guia de exemplos práticos

#### **Arquivos Complementares:**
- **`.cursor/README.md`** - Documentação completa da configuração
- **`.cursor/prompts`** - Prompts específicos para o Cursor
- **`.cursor/architecture.md`** - Arquitetura detalhada do sistema

## 🏗️ ARQUITETURA DO SISTEMA INNLEX

### Stack Tecnológica
- **Backend**: .NET 6, ASP.NET Core Web API, Entity Framework Core 7.0
- **Frontend**: Angular 17, PrimeNG 17, PrimeFlex 3
- **Banco**: SQL Server com Code First
- **Autenticação**: JWT Bearer Token
- **Validação**: FluentValidation
- **Logging**: Serilog

### Padrões Arquiteturais
- **DDD (Domain-Driven Design)**: Entities como Aggregate Roots
- **CQRS**: Separação entre Commands (Services) e Queries
- **Repository Pattern**: Acesso a dados através do DbContext
- **Dependency Injection**: Todos os serviços registrados no container
- **FluentValidation**: Validação de entidades e ViewModels

## 🎯 FUNCIONALIDADES PRINCIPAIS

### 1. Gestão de Pessoas
- **Entidades**: Pessoa, Telefone, Email, Endereco, Credencial
- **Tipos**: Física/Jurídica, Cliente/Advogado/Envolvido
- **Validações**: Nome obrigatório, documentos válidos, contatos

### 2. Gestão de Casos
- **Entidades**: Caso, Pasta, Processo, Etiqueta
- **Relacionamentos**: Pessoas, Atendimentos, Tarefas, Prazos
- **Validações**: Título obrigatório, responsável válido

### 3. Agenda
- **Entidades**: Evento, Audiencia, Tarefa, Prazo
- **Funcionalidades**: Calendário, lembretes, notificações

### 4. Atendimentos
- **Entidades**: Atendimento, AtendimentoCliente
- **Status**: Agendado, Em Andamento, Concluído, Cancelado
- **Prioridades**: Baixa, Média, Alta, Urgente

### 5. Sistema de Permissões
- **Roles**: Admin, Advogado, Cliente
- **Permissions**: Controle granular de acesso
- **Claims**: Sistema baseado em claims

## 🔧 CONVENÇÕES DE NOMENCLATURA

### Backend (.NET 6)
- **Controllers**: `[Nome]Controller` (ex: `PessoaController`)
- **Services**: `I[Nome]Service` (interface) e `[Nome]Service` (implementação)
- **Queries**: `I[Nome]Queries` (interface) e `[Nome]Queries` (implementação)
- **DTOs**: `[Nome]DTO` (ex: `PessoaDTO`)
- **ViewModels**: `[Nome]ViewModel` (ex: `AddPessoaViewModel`)
- **Entities**: Nome do domínio (ex: `Pessoa`, `Caso`, `Atendimento`)
- **Enums**: PascalCase (ex: `TipoPessoa`, `SituacaoAtendimento`)

### Frontend (Angular 17)
- **Components**: `[nome].component.ts` (ex: `pessoa-form.component.ts`)
- **Services**: `[nome].service.ts` (ex: `pessoa.service.ts`)
- **Models**: `[nome]-[tipo].ts` (ex: `pessoa-dtos.ts`, `pessoa-viewmodels.ts`)
- **Routes**: `[nome].routes.ts` (ex: `pessoa.routes.ts`)

## 🔒 PADRÕES DE DESENVOLVIMENTO

### Controllers
- **SEMPRE** herdar de `MainController`
- **SEMPRE** usar `[Authorize("Bearer")]` para autenticação
- **SEMPRE** implementar métodos: `List`, `Get`, `Add`, `Update`, `Delete`
- **SEMPRE** usar `CustomResponse()` para padronizar respostas
- **SEMPRE** validar `ModelState` antes de processar

### Services
- **SEMPRE** herdar de `BaseService`
- **SEMPRE** implementar interface correspondente
- **SEMPRE** usar `ExecuteValidation()` para validações
- **SEMPRE** usar `Notify()` para adicionar erros
- **SEMPRE** retornar entidades ou DTOs

### Entities
- **SEMPRE** herdar de `Entity`
- **SEMPRE** implementar `IAggregateRoot` quando necessário
- **SEMPRE** usar propriedades privadas com setters privados
- **SEMPRE** usar `IReadOnlyCollection` para collections
- **SEMPRE** implementar método `Validar()` com FluentValidation

### Queries
- **SEMPRE** implementar interface correspondente
- **SEMPRE** usar `TableFilterModel` para filtros
- **SEMPRE** retornar DTOs ou ViewModels
- **SEMPRE** usar LINQ para consultas complexas

## ⚠️ REGRAS CRÍTICAS

### NUNCA FAZER
- ❌ Modificar entidades sem validação
- ❌ Quebrar contratos de interfaces
- ❌ Ignorar tratamento de erros
- ❌ Criar dependências circulares
- ❌ Usar strings hardcoded

### SEMPRE FAZER
- ✅ Validar entrada de dados
- ✅ Tratar exceções adequadamente
- ✅ Usar async/await corretamente
- ✅ Manter consistência de nomenclatura
- ✅ Seguir padrões estabelecidos
- ✅ Testar funcionalidades
- ✅ Documentar mudanças significativas

## 🎯 COMO SOLICITAR AJUDA AO CURSOR

### Template Básico
```
**Tipo**: [Nova Funcionalidade/Bug/Ajuste/Refatoração/Melhoria]

**Contexto**: 
- O que precisa ser feito
- Onde está localizado
- Qual o comportamento esperado

**Detalhes**:
- Implementação necessária
- Padrões a seguir
- Validações requeridas

**Resultado Esperado**:
- Funcionalidade funcionando
- Código seguindo padrões
- Testes validados
```

### Exemplos de Solicitações Eficazes

#### 1. Nova Funcionalidade
```
**Tipo**: Nova Funcionalidade

**Contexto**: 
Preciso criar funcionalidade de "Documentos" para casos jurídicos. Cada caso pode ter múltiplos documentos (petições, sentenças, etc.).

**Detalhes**:
- Entidade Documento: Nome, Tipo, Arquivo, DataUpload, Tamanho
- Relacionamento: Many-to-One com Caso
- Backend: DocumentoService, DocumentoController, DTOs, ViewModels
- Frontend: DocumentoComponent, upload de arquivos, listagem
- Validações: Tipos permitidos, tamanho máximo, nome obrigatório
- Seguir padrões: Entity, IAggregateRoot, auditoria, soft delete

**Resultado Esperado**:
- Funcionalidade completa de documentos
- Upload e download de arquivos
- Validações funcionando
- Código seguindo padrões do projeto
```

#### 2. Correção de Bug
```
**Tipo**: Bug

**Contexto**: 
Bug na validação de email da entidade Pessoa. Está aceitando emails inválidos.

**Detalhes**:
- Local: ValidatorEmailValido.cs
- Problema: Regex de validação incorreta
- Comportamento esperado: Rejeitar emails inválidos
- Comportamento atual: Aceita emails como "teste@" ou "teste.com"
- Corrigir: Regex adequada para validação de email
- Manter: Mensagens de erro em português

**Resultado Esperado**:
- Validação de email funcionando corretamente
- Mensagens de erro adequadas
- Testes validando correção
```

#### 3. Ajuste Rápido
```
**Tipo**: Ajuste Rápido

**Contexto**: 
Adicionar campo "Observacoes" na entidade Atendimento.

**Detalhes**:
- Tipo: string, opcional, máximo 500 caracteres
- Backend: Atualizar entidade, DTO, ViewModel
- Frontend: Adicionar ao formulário
- Banco: Criar migration
- Seguir: Padrões de auditoria

**Resultado Esperado**:
- Campo adicionado em todas as camadas
- Migration criada e aplicada
- Formulário atualizado
- Validações funcionando
```

#### 4. Refatoração
```
**Tipo**: Refatoração

**Contexto**: 
Refatorar PessoaService para melhor organização.

**Detalhes**:
- Separar: Lógica de validação em métodos privados
- Extrair: Constantes para mensagens de erro
- Melhorar: Tratamento de exceções
- Manter: Funcionalidade existente
- Seguir: Padrões de clean code

**Resultado Esperado**:
- Código mais organizado e legível
- Melhor tratamento de erros
- Funcionalidade mantida
- Testes passando
```

#### 5. Melhoria de Performance
```
**Tipo**: Melhoria de Performance

**Contexto**: 
Otimizar query de listagem de casos.

**Detalhes**:
- Problema: Query lenta com muitos joins
- Solução: Usar projection ou DTO específico
- Manter: Funcionalidade de filtros
- Aplicar: Padrões de otimização do projeto

**Resultado Esperado**:
- Query otimizada sem N+1
- Performance melhorada
- Funcionalidade mantida
- Código seguindo padrões
```

## 🔄 FLUXO DE DESENVOLVIMENTO

### Novas Funcionalidades
1. **Domain**: Criar/atualizar entidades
2. **Data**: Configurar mapeamentos e migrations
3. **API**: DTOs, ViewModels, Services, Queries, Controllers
4. **Frontend**: Models, services, components
5. **Testes**: Validar funcionalidade

### Correções de Bugs
1. **Identificar**: Localizar origem do problema
2. **Corrigir**: Aplicar correção mínima necessária
3. **Testar**: Validar correção
4. **Documentar**: Registrar mudanças

### Refatoração
1. **Analisar**: Identificar problemas
2. **Planejar**: Estratégia de refatoração
3. **Implementar**: Mudanças incrementais
4. **Validar**: Testes e verificações

## 📊 VALIDAÇÃO DOS EXEMPLOS

### ✅ Exemplos que Seguem as Regras
Os exemplos fornecidos estão seguindo corretamente as regras estabelecidas:

1. **Nomenclatura**: Todos os exemplos usam as convenções corretas
2. **Padrões**: Seguem os padrões de desenvolvimento estabelecidos
3. **Estrutura**: Mantêm a estrutura de camadas correta
4. **Validação**: Incluem validações adequadas
5. **Auditoria**: Consideram campos de auditoria
6. **Segurança**: Incluem autenticação e autorização

### 🔧 Melhorias Implementadas
- **Exemplos mais específicos**: Detalhamento completo das implementações
- **Validação de regras**: Todos os exemplos seguem as regras do `.cursor`
- **Padrões consistentes**: Manutenção da consistência arquitetural
- **Documentação completa**: Explicação detalhada de cada passo

## 🎯 DICAS PARA SOLICITAÇÕES EFICAZES

### ✅ FAÇA
- **Seja específico**: Descreva exatamente o que precisa
- **Mencione contexto**: Onde está o problema ou onde quer adicionar
- **Inclua exemplos**: Se possível, mostre código ou comportamento
- **Siga padrões**: Peça para seguir os padrões do projeto
- **Teste**: Solicite validação da solução

### ❌ EVITE
- **Vaguedade**: "Preciso melhorar isso"
- **Ignorar padrões**: Não mencionar que deve seguir padrões
- **Sem contexto**: Não explicar onde está o problema
- **Mudanças grandes**: Solicitar muitas mudanças de uma vez
- **Sem validação**: Não pedir para testar a solução

## 🚀 CAPACIDADES DO CURSOR CONFIGURADO

### Conhecimento Completo
- **Arquitetura**: DDD, CQRS, Clean Architecture
- **Tecnologias**: .NET 6, Angular 17, Entity Framework Core
- **Padrões**: Repository, Dependency Injection, FluentValidation
- **Funcionalidades**: Pessoas, Casos, Agenda, Atendimentos, Permissões

### Apoio ao Desenvolvimento
- **Novas Funcionalidades**: Implementação completa seguindo padrões
- **Correção de Bugs**: Identificação e correção de problemas
- **Refatoração**: Melhoria de código existente
- **Otimização**: Performance e qualidade

### Qualidade e Consistência
- **Padrões**: Manter padrões estabelecidos
- **Convenções**: Seguir convenções de nomenclatura
- **Arquitetura**: Manter consistência arquitetural
- **Segurança**: Aplicar regras de segurança

## 🎉 CONCLUSÃO

O Cursor está **completamente configurado** para atuar como um **Arquiteto de Software Sênior experiente** no projeto InnLex. Com esta configuração, o Cursor:

✅ **Conhece** toda a arquitetura e padrões do projeto  
✅ **Segue** as convenções de código estabelecidas  
✅ **Aplica** os padrões de desenvolvimento corretos  
✅ **Mantém** a consistência arquitetural  
✅ **Otimiza** performance e segurança  
✅ **Documenta** adequadamente as mudanças  

**O Cursor está pronto para apoiar o desenvolvimento do projeto InnLex com excelência!** 🚀

## 📚 RECURSOS ADICIONAIS

### Arquivos de Referência
- **`.cursor/README.md`** - Documentação completa da configuração
- **`.cursor/architecture.md`** - Arquitetura detalhada do sistema
- **`.cursor/prompts`** - Prompts específicos para o Cursor

### Exemplos Práticos
- **`.cursor/examples.md`** - Guia completo com exemplos práticos
- **Templates**: Para solicitações eficazes
- **Fluxos**: Para diferentes tipos de desenvolvimento

### Suporte
- **Regras**: Todas as regras em `.cursor/rules`
- **Instruções**: Detalhes em `.cursor/instructions`
- **Contexto**: Informações em `.cursor/context`

**Use este guia como referência para maximizar a eficácia do Cursor no desenvolvimento do projeto InnLex!**
