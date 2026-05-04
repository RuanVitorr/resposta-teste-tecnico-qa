# RUAN VITOR DE LACERDA FERREIRA

# Teste Técnico QA – Pirâmide de Testes

## Sobre o Projeto

Este repositório contém a implementação de testes automatizados e validações manuais para o sistema de controle de gastos residenciais.

O objetivo foi validar regras de negócio, identificar falhas e estruturar uma pirâmide de testes simples e funcional.

---

## Estrutura do Projeto

```
.github/
  workflows

backend-tests/
  unit/
  integration/

frontend-tests/
  e2e/

docs/
  bugs-encontrados.md
  progresso-testes.md

README.md
```

---

## Pirâmide de Testes

### Testes Unitários

- Validam regras de negócio isoladas
- Ferramenta: xUnit

### Testes de Integração
- Validam comportamento da API
- Simulam requisições HTTP
- Ferramenta: xUnit + HttpClient

### Testes E2E

- Simulam o usuário usando o sistema
- Validam o fluxo completo
- Ferramenta: Playwright

---

## Como Rodar os Testes

### Backend

```
cd backend-tests
dotnet test
```

---

### Frontend (E2E)

```
cd frontend-tests
npx playwright test
```

Importante:

- A API deve estar rodando
- O frontend deve estar rodando (`npm run dev`)

---

## Regras de Negócio Validadas

- Menor de idade não pode ter receita
- Categoria deve respeitar sua finalidade
- Criação de transações
- Consulta de dados

---
## Bugs Encontrados na api

### BUG-01

Menor de idade não pode registrar receita, porém retorna HTTP 500.

### BUG-02

Criação de transação válida retorna erro 500.

### BUG-03

Erro ao listar transações:

```
SQLite Error 1: 'no such column: t.Data'
```

## Bugs Encontrados no front

### BUG-04

Não é possível cadastrar categoria pela interface (erro ao salvar).

### BUG-05

Não é possível cadastrar pessoa pela interface (erro ao salvar).

Mais detalhes em:

```
docs/bugs-encontrados.md
```

---

## GitHub Actions

Foi configurado um pipeline básico em:

```
.github/workflows/tests.yml
```

Observação:

Os testes automatizados dependem do repositório original da aplicação (API e frontend).
Como o desafio não permite subir esse código, a pipeline não executa completamente no GitHub.

---

## Observações

- Não foi feita nenhuma alteração no código da aplicação
- Todos os erros foram apenas identificados e documentados
- Foram realizados testes manuais e automatizados

---

## Conclusão

Os testes permitiram identificar falhas importantes no sistema.

Na api o endpoint de Transações não funciona comprometendo outros endpoints.

No frontend os módulos de Pessoas e Categorias apresentam erro no cadastro, o que impacta diretamente o fluxo de Transações e Relatórios.

Os problemas foram validados tanto manualmente quanto por automação.
