# Progresso dos Testes em BDD

Dado que a aplicação de controle de gastos está disponível para teste

## Testes Unitários

### Cenário: Bloquear receita para pessoa menor de idade
E existe uma pessoa menor de idade  
E existe uma categoria do tipo receita  
Quando for criada uma transação do tipo receita para essa pessoa  
Então o sistema deve bloquear a operação  
E a regra de negócio deve ser aplicada corretamente  

Resultado: Passou

---

### Cenário: Bloquear categoria incompatível com o tipo da transação
E existe uma categoria com finalidade despesa  
Quando essa categoria for usada em uma transação do tipo receita  
Então o sistema deve impedir a criação da transação  
E a regra de compatibilidade entre categoria e tipo deve ser aplicada  

Resultado: Passou

---

### Cenário: Criar transação válida no nível de serviço
E existe uma pessoa maior de idade  
E existe uma categoria com finalidade receita  
Quando for criada uma transação do tipo receita  
Então a transação deve ser criada com sucesso  
E os dados principais devem ser retornados corretamente  

Resultado: Passou

---

## Testes de Integração

### Cenário: Menor de idade tenta registrar receita pela API
E existe uma pessoa menor de idade cadastrada  
E existe uma categoria com finalidade receita  
Quando for enviada uma requisição para criar uma receita para essa pessoa  
Então a API deve bloquear a operação  
E atualmente retorna HTTP 500, caracterizando o BUG-01  

Resultado: Passou

---

### Cenário: Pessoa maior de idade tenta registrar uma transação válida pela API
E existe uma pessoa maior de idade cadastrada  
E existe uma categoria com finalidade receita  
Quando for enviada uma requisição para criar uma transação válida  
Então a API deveria retornar HTTP 201 Created  
E atualmente retorna HTTP 500, caracterizando o BUG-02  

Resultado: Passou

---

### Cenário: Usuário consulta a listagem de transações pela API
E a API está em execução  
Quando for enviada uma requisição para listar transações  
Então a API deveria retornar a listagem de transações  
E atualmente retorna erro de banco relacionado à coluna `t.Data`, caracterizando o BUG-03  

Resultado: Passou

---

## Testes End-to-End

### Cenário: Usuário acessa o dashboard
E o usuário acessa a página inicial do sistema  
Quando o dashboard for carregado  
Então a mensagem de boas-vindas deve ser exibida  
E o saldo atual deve aparecer na tela  

Resultado: Passou

---

### Cenário: Usuário visualiza erro no dashboard
E o usuário acessa o dashboard  
Quando o sistema tenta carregar os dados da aplicação  
Então uma mensagem de erro deve ser exibida  
E o erro indica falha de comunicação/carregamento dos dados  

Resultado: Passou

---

### Cenário: Usuário tenta cadastrar uma categoria pela interface
E o usuário acessa a tela de categorias  
E abre o formulário de nova categoria  
Quando preenche a descrição da categoria  
E clica em salvar  
Então o sistema deve tentar salvar a categoria  
E atualmente exibe a mensagem "Erro ao salvar categoria. Tente novamente.", caracterizando o BUG-04  

Resultado: Passou

---

### Cenário: Usuário tenta cadastrar uma pessoa pela interface
E o usuário acessa a tela de pessoas  
E abre o formulário de nova pessoa  
Quando preenche nome e data de nascimento  
E clica em salvar  
Então o sistema deve tentar salvar a pessoa  
E atualmente exibe a mensagem "Erro ao salvar pessoa. Tente novamente.", caracterizando o BUG-05  

Resultado: Passou

---

## Testes Manuais

### Cenário: Validação manual dos principais fluxos da aplicação
E o usuário acessa as telas de pessoas, categorias, transações e totais  
Quando tenta executar os principais fluxos do sistema  
Então pessoas e categorias apresentam erro ao salvar pela interface  
E transações não funcionam corretamente  
E relatórios ficam comprometidos por dependerem das transações  

Resultado: Falhas documentadas