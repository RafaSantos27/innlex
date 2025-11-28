# Configuração do Cursor - InnLex

## 🎯 OBJETIVO
Esta pasta contém todas as configurações necessárias para que o Cursor atue como um **Arquiteto de Software Sênior experiente** no projeto InnLex.

## 📁 ARQUIVOS DE CONFIGURAÇÃO

### `.cursor/rules`
**Regras de Arquitetura e Desenvolvimento**
- Estrutura de camadas do sistema
- Convenções de nomenclatura (Backend e Frontend)
- Padrões de desenvolvimento obrigatórios
- Regras críticas de segurança e performance
- Fluxo de desenvolvimento padronizado

### `.cursor/instructions`
**Instruções Detalhadas para o Cursor**
- Objetivo e contexto do projeto
- Stack tecnológica completa
- Padrões de desenvolvimento
- Objetivos de apoio ao desenvolvimento
- Regras de qualidade e produtividade

### `.cursor/context`
**Contexto Completo do Projeto**
- Visão geral do sistema InnLex
- Domínio de negócio detalhado
- Entidades principais e relacionamentos
- Funcionalidades do sistema
- Padrões de dados e auditoria

### `.cursor/examples.md`
**Guia de Exemplos Práticos**
- 8 categorias de solicitações
- Templates de solicitações eficazes
- Dicas para comunicação com o Cursor
- Exemplos completos de uso
- Fluxo recomendado de solicitações

## 🚀 COMO USAR

### Para Desenvolvedores
1. **Leia** o arquivo `examples.md` para entender como solicitar ajuda
2. **Use** os templates fornecidos para fazer solicitações eficazes
3. **Siga** as regras estabelecidas em `rules`
4. **Consulte** `context` para entender o domínio do projeto

### Para o Cursor
1. **Siga** todas as regras em `rules`
2. **Aplique** os padrões definidos em `instructions`
3. **Use** o contexto em `context` para entender o projeto
4. **Referencie** `examples.md` para exemplos de implementação

## 🎯 FUNCIONALIDADES PRINCIPAIS DO SISTEMA

### Backend (.NET 6)
- **Gestão de Pessoas**: Clientes, advogados, envolvidos
- **Gestão de Casos**: Processos jurídicos com pastas e etiquetas
- **Agenda**: Eventos, audiências, tarefas, prazos
- **Atendimentos**: Gestão de atendimentos aos clientes
- **Sistema de Permissões**: Controle de acesso baseado em roles

### Frontend (Angular 17)
- **Interface Moderna**: PrimeNG 17 com PrimeFlex 3
- **Componentes Reutilizáveis**: Standalone components
- **Formulários**: Reactive Forms e Template-driven
- **Navegação**: Lazy loading e rotas protegidas
- **Estado**: RxJS para gerenciamento reativo

## 🔧 PADRÕES ARQUITETURAIS

### DDD (Domain-Driven Design)
- **Entities**: Aggregate Roots com validação
- **Value Objects**: Objetos de valor imutáveis
- **Repositories**: Acesso a dados através do DbContext
- **Services**: Lógica de negócio encapsulada

### CQRS (Command Query Responsibility Segregation)
- **Commands**: Services para operações de escrita
- **Queries**: Queries para operações de leitura
- **Separação**: Responsabilidades bem definidas

### Clean Architecture
- **Camadas**: API, Domain, Data, Shared, Email
- **Dependências**: Inversão de dependência
- **Testabilidade**: Código testável e manutenível

## 🔒 SEGURANÇA E QUALIDADE

### Autenticação e Autorização
- **JWT Bearer Token**: Autenticação segura
- **Claims-based**: Sistema de permissões granular
- **Roles**: Controle de acesso por função
- **Guards**: Proteção de rotas no frontend

### Validação e Tratamento de Erros
- **FluentValidation**: Validação robusta no backend
- **Angular Validators**: Validação no frontend
- **Error Handling**: Tratamento consistente de erros
- **Logging**: Serilog para auditoria

### Performance e Otimização
- **Query Optimization**: Evitar N+1 queries
- **Caching**: Cache estratégico quando apropriado
- **Lazy Loading**: Carregamento sob demanda
- **Pagination**: Para listagens grandes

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

## 🎯 OBJETIVOS DO CURSOR

### Desenvolvimento
- **Novas Funcionalidades**: Implementar seguindo padrões
- **Correção de Bugs**: Identificar e corrigir problemas
- **Refatoração**: Melhorar código existente
- **Otimização**: Performance e qualidade

### Apoio
- **Orientação**: Guiar desenvolvedores
- **Padrões**: Manter consistência arquitetural
- **Qualidade**: Aplicar boas práticas
- **Produtividade**: Acelerar desenvolvimento

## 📝 COMO SOLICITAR AJUDA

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

### Exemplos de Solicitações
- **Nova Funcionalidade**: "Criar entidade Documento para casos"
- **Correção de Bug**: "Bug na validação de email da Pessoa"
- **Ajuste Rápido**: "Adicionar campo Observacoes no Atendimento"
- **Refatoração**: "Refatorar PessoaService para melhor organização"
- **Melhoria**: "Otimizar query de listagem de casos"

## 🎉 CONCLUSÃO

O Cursor está configurado para atuar como um **Arquiteto de Software Sênior experiente** que:

✅ **Conhece** toda a arquitetura e padrões do projeto InnLex  
✅ **Segue** as convenções de código estabelecidas  
✅ **Aplica** os padrões de desenvolvimento corretos  
✅ **Mantém** a consistência arquitetural  
✅ **Otimiza** performance e segurança  
✅ **Documenta** adequadamente as mudanças  

**O Cursor está pronto para apoiar o desenvolvimento do projeto InnLex!** 🚀
