# RUAN VITOR DE LACERDA FERREIRA 

# Teste Técnico QA – Pirâmide de Testes

## Sobre o Projeto

Este repositório contém a implementação de testes automatizados e validações manuais para o sistema de controle de gastos residenciais.

O objetivo foi validar regras de negócio, identificar falhas e estruturar uma pirâmide de testes.

---

## Estrutura do Projeto

```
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

##  Pirâmide de Testes

A estratégia adotada segue o modelo:

### Testes Unitários

- Focados nas regras de negócio do domínio
- Executados diretamente nos services
- Ferramenta: xUnit

### Testes de Integração

- Validam o comportamento real da API
- Simulam requisições HTTP
- Identificam falhas reais do sistema
- Ferramenta: xUnit + HttpClient

### Testes End-to-End (E2E)

- Simulam o comportamento do usuário
- Executados via navegador
- Validam integração Front + API
- Ferramenta: Playwright

---

## Como Rodar os Testes

### Backend – Testes Unitários e de Integração

Acesse a pasta:

```
cd backend-tests
```

Execute:

```
dotnet test
```

---

### Frontend – Testes E2E (Playwright)

Acesse a pasta:

```
cd frontend-tests
```

Execute:

```
npx playwright test
```

Importante:

- A API deve estar rodando
- O frontend deve estar rodando (`npm run dev`)

---

## Regras de Negócio Validadas

- Menor de idade não pode ter receitas
- Categoria deve ser compatível com o tipo da transação
- Fluxo de criação de transação válida
- Listagem e cálculo de totais

---

## Bugs Encontrados

### BUG-01

Menor de idade não pode registrar receita, porém a API retorna HTTP 500 ao invés de erro controlado.

### BUG-02

Criação de transação válida falha com erro 500, indicando problema na persistência.

### BUG-03

Listagem de transações falha com erro de banco:

```
SQLite Error 1: 'no such column: t.Data'
```

Todos os bugs estão detalhados em:

```
docs/bugs-encontrados.md
```

---

## 📊 Justificativa das Escolhas

- Testes unitários foram usados para validar regras isoladas
- Testes de integração foram usados para identificar falhas reais da API
- Testes E2E validam o comportamento do sistema do ponto de vista do usuário

A abordagem priorizou:

- cobertura de regras críticas
- identificação de bugs reais
- simplicidade e clareza dos testes

---

## Observações Finais

- Nenhuma alteração foi feita no código da aplicação
- Todos os erros identificados foram documentados
- O foco foi validar comportamento e regras de negócio

---

## Conclusão

Os módulos de Pessoas, Categorias e Totais estão funcionando corretamente.

O módulo de Transações apresenta falhas críticas tanto na criação quanto na listagem, comprometendo o fluxo principal do sistema.

Os problemas foram identificados e validados por meio de testes automatizados e validação manual.
