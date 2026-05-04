# Regras de Negócio Identificadas

## RN01 - Menor de idade não pode ter receitas

Uma pessoa menor de idade não deve conseguir receber transações do tipo receita.

### Cenários esperados
- Pessoa menor de idade + receita: deve ser bloqueado.
- Pessoa menor de idade + despesa: deve ser permitido.

## RN02 - Categoria deve respeitar sua finalidade

Uma categoria só pode ser usada em transações compatíveis com sua finalidade.

### Cenários esperados
- Categoria de receita pode ser usada em receita.
- Categoria de despesa pode ser usada em despesa.
- Categoria de ambas pode ser usada em receita e despesa.
- Categoria de receita não pode ser usada em despesa.
- Categoria de despesa não pode ser usada em receita.

## RN03 - Exclusão em cascata de transações ao excluir pessoa

Ao excluir uma pessoa, todas as transações vinculadas a ela devem ser removidas.

## RN04 - Consulta de totais por pessoa

O sistema calcula corretamente receitas, despesas e saldo por pessoa.