# Guia de Exemplos - Como Solicitar Ajuda ao Cursor

## 🎯 OBJETIVO
Este guia contém exemplos práticos de como solicitar ajuda ao Cursor para desenvolvimento no projeto InnLex, seguindo as regras e padrões estabelecidos.

## 📋 CATEGORIAS DE SOLICITAÇÕES

### 1. 🆕 NOVAS FUNCIONALIDADES

#### Exemplo 1: Criar nova entidade
```
Preciso criar uma nova entidade "Contrato" no sistema. A entidade deve ter:
- Propriedades: Numero, DataInicio, DataFim, Valor, Status
- Relacionamento: Many-to-One com Pessoa (Cliente)
- Validações: Numero obrigatório, DataFim > DataInicio, Valor > 0
- Seguir padrões do projeto: herdar de Entity, implementar IAggregateRoot
- Criar também: DTO, ViewModel, Service, Controller, Queries
- Frontend: Component, Service, Models, Routes
```

#### Exemplo 2: Adicionar funcionalidade a entidade existente
```
Preciso adicionar funcionalidade de "Notas" à entidade Pessoa:
- Criar entidade Nota com: Titulo, Conteudo, Data, Autor
- Relacionamento: One-to-Many com Pessoa
- Backend: Adicionar métodos na PessoaService
- Frontend: Component para listar e adicionar notas
- Seguir padrões: validação, auditoria, soft delete
```

#### Exemplo 3: Nova funcionalidade completa
```
Preciso implementar funcionalidade de "Relatórios":
- Backend: RelatorioService, RelatorioQueries, RelatorioController
- Tipos: RelatorioPessoas, RelatorioCasos, RelatorioAtendimentos
- Frontend: RelatorioComponent com filtros e exportação
- Seguir padrões: DTOs, ViewModels, validação, permissões
```

### 2. 🐛 CORREÇÃO DE BUGS

#### Exemplo 1: Bug em validação
```
Encontrei um bug na validação da entidade Pessoa:
- Problema: Validação de CPF não está funcionando corretamente
- Local: ValidatorPessoaValido.cs
- Comportamento esperado: Rejeitar CPFs inválidos
- Comportamento atual: Aceita CPFs inválidos
- Corrigir seguindo padrões do projeto
```

#### Exemplo 2: Bug em relacionamento
```
Bug no relacionamento entre Caso e Cliente:
- Problema: Ao adicionar cliente a um caso, não está salvando no banco
- Local: CasoService.AdicionarCasoCliente()
- Verificar: Mapeamento EF, método de adição, transação
- Corrigir mantendo padrões de auditoria
```

#### Exemplo 3: Bug de performance
```
Problema de performance na listagem de pessoas:
- Problema: Query está fazendo N+1 queries
- Local: PessoaQueries.GetList()
- Solução: Usar Include() ou projection
- Otimizar seguindo padrões de performance do projeto
```

### 3. 🔧 AJUSTES RÁPIDOS

#### Exemplo 1: Ajustar validação
```
Preciso ajustar a validação do campo "Nome" da Pessoa:
- Mudança: Máximo de 100 para 150 caracteres
- Local: ValidatorPessoaValido.cs
- Manter: Mensagens de erro em português
- Aplicar: Em todas as validações relacionadas
```

#### Exemplo 2: Adicionar campo
```
Adicionar campo "Observacoes" na entidade Atendimento:
- Tipo: string, opcional, máximo 500 caracteres
- Backend: Atualizar entidade, DTO, ViewModel
- Frontend: Adicionar ao formulário
- Banco: Criar migration
- Seguir: Padrões de auditoria
```

#### Exemplo 3: Modificar interface
```
Ajustar interface da listagem de pessoas:
- Adicionar: Coluna "Último Atendimento"
- Modificar: Ordenação padrão por nome
- Manter: Filtros existentes
- Seguir: Padrões de UI do projeto
```

### 4. 🔄 REFATORAÇÃO

#### Exemplo 1: Refatorar service
```
Refatorar PessoaService para melhor organização:
- Separar: Lógica de validação em métodos privados
- Extrair: Constantes para mensagens de erro
- Melhorar: Tratamento de exceções
- Manter: Funcionalidade existente
- Seguir: Padrões de clean code
```

#### Exemplo 2: Refatorar componente
```
Refatorar PessoaFormComponent:
- Separar: Lógica de validação em service
- Extrair: Componentes menores reutilizáveis
- Melhorar: Performance com OnPush
- Manter: Funcionalidade existente
- Seguir: Padrões do Angular
```

#### Exemplo 3: Refatorar query
```
Refatorar PessoaQueries.GetList():
- Otimizar: Query para evitar N+1
- Melhorar: Filtros dinâmicos
- Adicionar: Paginação eficiente
- Manter: Compatibilidade com frontend
- Seguir: Padrões de performance
```

### 5. 🚀 MELHORIAS DE PERFORMANCE

#### Exemplo 1: Otimizar query
```
Otimizar query de listagem de casos:
- Problema: Query lenta com muitos joins
- Solução: Usar projection ou DTO específico
- Manter: Funcionalidade de filtros
- Aplicar: Padrões de otimização do projeto
```

#### Exemplo 2: Implementar cache
```
Implementar cache para dados de configuração:
- Local: ConfiguracaoService
- Estratégia: Cache em memória com expiração
- Manter: Consistência de dados
- Seguir: Padrões de cache do projeto
```

#### Exemplo 3: Otimizar frontend
```
Otimizar performance do componente de listagem:
- Implementar: Virtual scrolling para listas grandes
- Adicionar: Debounce em filtros de busca
- Melhorar: Change detection strategy
- Manter: Funcionalidade existente
```

### 6. 🔒 SEGURANÇA E PERMISSÕES

#### Exemplo 1: Adicionar permissão
```
Adicionar nova permissão "Relatorios.Visualizar":
- Backend: Criar permission, adicionar ao controller
- Frontend: Adicionar ao guard de rotas
- Testar: Com diferentes tipos de usuário
- Seguir: Padrões de segurança do projeto
```

#### Exemplo 2: Melhorar validação
```
Melhorar validação de entrada de dados:
- Adicionar: Sanitização de inputs
- Implementar: Validação de XSS
- Manter: Funcionalidade existente
- Seguir: Padrões de segurança
```

### 7. 📊 RELATÓRIOS E EXPORTAÇÃO

#### Exemplo 1: Criar relatório
```
Criar relatório de pessoas por período:
- Backend: RelatorioService, DTO, Controller
- Frontend: Component com filtros e exportação
- Formato: PDF e Excel
- Seguir: Padrões de relatórios do projeto
```

#### Exemplo 2: Exportar dados
```
Implementar exportação de casos:
- Formato: Excel com múltiplas abas
- Filtros: Por data, status, responsável
- Performance: Paginação para grandes volumes
- Seguir: Padrões de exportação
```

### 8. 🎨 INTERFACE E UX

#### Exemplo 1: Melhorar formulário
```
Melhorar UX do formulário de pessoa:
- Adicionar: Validação em tempo real
- Implementar: Autocomplete para CEP
- Melhorar: Layout responsivo
- Manter: Funcionalidade existente
```

#### Exemplo 2: Adicionar componente
```
Criar componente de busca avançada:
- Funcionalidade: Filtros múltiplos, ordenação
- Reutilização: Para diferentes entidades
- Performance: Debounce e lazy loading
- Seguir: Padrões de UI do projeto
```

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

## 🔄 FLUXO RECOMENDADO

### 1. Identificar Necessidade
- O que precisa ser feito?
- Onde está o problema?
- Qual o comportamento esperado?

### 2. Descrever Contexto
- Arquivo ou componente afetado
- Funcionalidade relacionada
- Padrões a seguir

### 3. Solicitar Solução
- Implementação específica
- Validação e testes
- Manutenção de padrões

### 4. Validar Resultado
- Testar funcionalidade
- Verificar padrões
- Documentar mudanças

## 📝 TEMPLATE DE SOLICITAÇÃO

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

## 🎯 EXEMPLOS DE SOLICITAÇÕES COMPLETAS

### Exemplo Completo 1: Nova Funcionalidade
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

### Exemplo Completo 2: Correção de Bug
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

### Exemplo Completo 3: Melhoria de Performance
```
**Tipo**: Melhoria de Performance

**Contexto**: 
Listagem de pessoas está lenta quando há muitos registros. Precisa otimizar a query.

**Detalhes**:
- Local: PessoaQueries.GetList()
- Problema: Query fazendo N+1 para buscar telefones e emails
- Solução: Usar Include() ou projection para carregar dados relacionados
- Manter: Funcionalidade de filtros existente
- Aplicar: Padrões de otimização do projeto

**Resultado Esperado**:
- Query otimizada sem N+1
- Performance melhorada
- Funcionalidade mantida
- Código seguindo padrões
```

## 🎯 CONCLUSÃO

Use este guia como referência para fazer solicitações eficazes ao Cursor. Lembre-se de sempre:

1. **Ser específico** sobre o que precisa
2. **Mencionar contexto** e localização
3. **Seguir padrões** do projeto
4. **Validar soluções** implementadas
5. **Documentar mudanças** significativas

O Cursor está configurado para atuar como um Arquiteto de Software sênior experiente, seguindo todas as regras e padrões estabelecidos no projeto InnLex.
