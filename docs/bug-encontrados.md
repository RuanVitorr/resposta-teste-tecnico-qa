## BUG-01 - Violação de regra de negócio retorna HTTP 500 ao criar receita para menor de idade

### Regra de negócio esperada
Menores de idade não devem possuir transações do tipo receita.

### Comportamento atual
Ao tentar criar uma transação do tipo receita para uma pessoa menor de idade, a API bloqueia corretamente a operação, porém retorna HTTP 500.

### Evidência
Requisição:
POST /api/v1/Transacoes

Resposta:
HTTP 500  
"Menores de 18 anos não podem registrar receitas."

### Evidência automatizada
Teste de integração: `BUG_01_Menor_De_Idade_Com_Receita_Deve_Retornar_500`

### Impacto
Retorno HTTP incorreto pode dificultar o tratamento no front-end.

### Resultado esperado
Retornar HTTP 400 ou 422.

---

## BUG-02 - Erro 500 ao criar transação válida

### Cenário
Pessoa maior de idade, categoria válida e transação do tipo receita.

### Resultado obtido

A API retornou HTTP 500:
"Ocorreu um erro interno no servidor."
"An error occurred while saving the entity changes. See the inner exception for details."


### Evidência automatizada
Teste de integração: `BUG_02_Transacao_Valida_Deve_Retornar_500_Ao_Tentar_Salvar`

### Impacto
Fluxo principal do sistema não funciona (não é possível registrar transações).

---

## BUG-03 - Erro ao listar transações

### Cenário
GET /api/v1/Transacoes

### Resultado obtido
HTTP 500  
Erro: SQLite - coluna inexistente `t.Data`

### Evidência automatizada
Teste de integração: `BUG_03_GET_Transacoes_Deve_Retornar_500_Por_Erro_De_Banco`

### Impacto
Não é possível visualizar transações.

---

# frontend

## BUG-04 - Não é possível cadastrar categoria (Front + API)

### Cenário
Usuário tenta cadastrar categoria pela interface web.

### Resultado obtido
Mensagem de erro:
"Erro ao salvar categoria. Tente novamente."

### Evidência
- evidencia na pasta frontend-tests/evidencias
- Teste manual no front
- Teste E2E com Playwright

### Impacto
Impede o cadastro de categorias, afetando diretamente:
- criação de transações
- funcionamento do sistema

---

## BUG-05 - Não é possível cadastrar pessoa (Front + API)

### Cenário
Usuário tenta cadastrar pessoa pela interface web.

### Resultado obtido
Mensagem de erro:
"Erro ao salvar pessoa. Tente novamente."

### Evidência
- evidencia na pasta frontend-tests/evidencias
- Teste manual no front
- Teste E2E com Playwright

### Impacto
Impede o cadastro de pessoas, afetando:
- criação de transações
- funcionamento geral do sistema

---

## Conclusão Geral

O sistema apresenta falhas críticas apenas nos endpoints de Transações fazendo com o que não seja possível testar alguns outros endpoints de transações .

E nas telas de cadastros de Categorias e Pessoas no frontend não é possível realizar o cadastro diferente de testes direto na api que foram feitos com sucesso.

Esses problemas impedem o uso normal da aplicação, já que:
- não é possível cadastrar categorias no front
- não é possível cadastrar pessoas no front
- não é possível registrar transações na api e possívelmente o mesmo comportamento no front
- relatórios ficam comprometidos e não é possível usar

Todos os problemas foram identificados por meio de:
- testes manuais (API e Frontend)
- testes automatizados (Integração e E2E)