# 📌 Sistema de Agendamento de Salas

Aplicação desktop desenvolvida em **C# com Windows Forms** utilizando **PostgreSQL** como banco de dados.

---

## 📌 Desafio Técnico

Este projeto foi desenvolvido como parte de um teste técnico com foco na implementação de regras de negócio diretamente no banco de dados.

---

## 🚀 Funcionalidades

* Cadastro de salas
* Cadastro de agendamentos
* Validação de conflitos de horário
* Controle de integridade diretamente no banco de dados
* Registro automático de logs (INSERT, UPDATE, DELETE)

---

## 🧱 Tecnologias utilizadas

* C#
* Windows Forms
* PostgreSQL
* Npgsql

---

## 🗄️ Banco de Dados

O banco possui as seguintes tabelas:

* `sala`
* `agendamento`
* `log_operacao`

---

## ⚙️ Regras implementadas no banco

* Nome da sala obrigatório e único
* Não permite nomes vazios ou apenas espaços
* Data final deve ser maior que a inicial
* Não permite conflito de horários na mesma sala
* Não permite exclusão de sala com agendamento futuro
* Registro automático de operações em log

---

## ▶️ Como executar o projeto

1. Criar o banco de dados no PostgreSQL:

```sql
CREATE DATABASE AgendamentoSalas;
```

---

2. Executar o script SQL localizado em:

```bash
/database/script.sql
```

👉 Esse script irá criar todas as tabelas, constraints, triggers e funções necessárias.

---

3. Configurar a string de conexão no projeto

No arquivo `Form1.cs` e `Form2.cs`, ajustar conforme seu ambiente:

```csharp
Host=localhost;Port=5432;Database=AgendamentoSalas;Username=postgres;Password=*****
```

---

## 👨‍💻 Autor

Tiago Bauer de Matos
