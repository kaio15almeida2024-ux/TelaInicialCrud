# TelaInicialCrud

Projeto desenvolvido em **ASP.NET Core MVC**, utilizando **C#**, **Entity Framework Core** e **ASP.NET Core Identity**. O projeto tem como objetivo aplicar na prática os conceitos de arquitetura MVC, CRUD, autenticação de usuários e acesso a banco de dados.

## 👨‍💻 Autor

**David Kaio Sousa Almeida**

## 👨‍🏫 Professor

**Wallace Oliveira**

---

## 🛠️ Tecnologias utilizadas

* **C#**
* **ASP.NET Core MVC**
* **Razor**
* **Entity Framework Core**
* **ASP.NET Core Identity**
* **Bootstrap**
* **HTML5**
* **CSS3**
* **JavaScript**
* **SQL Server**

## 📦 Pacotes e ferramentas

O projeto utiliza o pacote:

```bash
Microsoft.VisualStudio.Web.CodeGeneration.Design
```

Esse pacote é utilizado para auxiliar na geração de código através do **Scaffolding** do ASP.NET Core.

Para instalar:

```bash
dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
```

Também pode ser utilizada a ferramenta de scaffolding:

```bash
dotnet tool install -g dotnet-aspnet-codegenerator
```

---

# 🏗️ Arquitetura MVC

O projeto utiliza o padrão arquitetural **MVC (Model-View-Controller)**.

A arquitetura divide a aplicação em três partes principais:

### Model

Responsável pela representação dos dados da aplicação e pelas entidades utilizadas pelo sistema.

Exemplo:

```text
Models/
```

### View

Responsável pela interface que é apresentada ao usuário.

As páginas são desenvolvidas utilizando **Razor**, através de arquivos `.cshtml`.

Exemplo:

```text
Views/
├── Home/
├── Vendas/
└── Shared/
```

### Controller

Responsável por receber as requisições do usuário, executar as ações necessárias e retornar uma resposta.

Exemplo:

```text
Controllers/
├── HomeController.cs
└── VendasController.cs
```

---

# 📁 Estrutura do projeto

A estrutura principal do projeto segue o padrão:

```text
TelaInicialCrud/
│
├── Areas/
│   └── Identity/
│       └── Pages/
│           └── Account/
│
├── Controllers/
│   ├── HomeController.cs
│   └── VendasController.cs
│
├── Data/
│
├── Models/
│
├── Views/
│   ├── Home/
│   ├── Vendas/
│   └── Shared/
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/
│
├── Program.cs
├── appsettings.json
└── TelaInicialCrud.csproj
```

---

# 🔐 Autenticação com Identity

O projeto utiliza o **ASP.NET Core Identity** para realizar o gerenciamento dos usuários.

Entre as funcionalidades disponíveis estão:

* Cadastro de usuários;
* Login;
* Logout;
* Gerenciamento da conta;
* Controle de usuários autenticados;
* Proteção de páginas através de autenticação.

As páginas relacionadas à autenticação estão localizadas em:

```text
Areas/Identity/Pages/
```

O projeto também utiliza `SignInManager` e `UserManager` para controlar o processo de autenticação e acesso aos usuários.

---

# 🗃️ CRUD

O projeto utiliza o conceito de **CRUD**, que representa as quatro operações básicas de manipulação de dados:

| Operação   | Significado                 |
| ---------- | --------------------------- |
| **Create** | Criar/cadastrar um registro |
| **Read**   | Consultar registros         |
| **Update** | Alterar um registro         |
| **Delete** | Excluir um registro         |

Essas operações são utilizadas para trabalhar com os dados da aplicação através dos Controllers, Models e Views.

---

# 🧰 Scaffolding

O projeto pode utilizar o **Scaffolding** do ASP.NET Core para gerar automaticamente Controllers e Views.

Para instalar a ferramenta:

```bash
dotnet tool install -g dotnet-aspnet-codegenerator
```

Depois, é possível gerar um Controller MVC utilizando um comando semelhante a:

```bash
dotnet aspnet-codegenerator controller \
    -name VendasController \
    -m Venda \
    -dc ApplicationDbContext \
    --relativeFolderPath Controllers \
    --useDefaultLayout
```

> Os nomes `Venda` e `ApplicationDbContext` devem ser alterados caso as classes do projeto possuam nomes diferentes.

---

# 💾 Banco de dados

O projeto utiliza **Entity Framework Core** para realizar a comunicação com o banco de dados.

As configurações da conexão ficam no arquivo:

```text
appsettings.json
```

Exemplo:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "SUA_STRING_DE_CONEXAO"
  }
}
```

A aplicação pode utilizar **Migrations** para criar e atualizar a estrutura do banco de dados.

Para aplicar as migrations:

```bash
dotnet ef database update
```

Caso seja necessário criar uma nova migration:

```bash
dotnet ef migrations add NomeDaMigration
```

---

# ▶️ Como executar o projeto

## 1. Clonar o projeto

```bash
git clone URL_DO_REPOSITORIO
```

Depois, entre na pasta:

```bash
cd TelaInicialCrud
```

## 2. Restaurar os pacotes

Execute:

```bash
dotnet restore
```

## 3. Configurar o banco de dados

Verifique a string de conexão no arquivo:

```text
appsettings.json
```

Depois, execute:

```bash
dotnet ef database update
```

## 4. Executar o projeto

Execute:

```bash
dotnet run
```

O terminal exibirá o endereço local em que a aplicação estará disponível.

---

# 🎨 Interface

A interface utiliza **Bootstrap** para auxiliar na criação de uma estrutura responsiva e organizada.

Também foram utilizados estilos personalizados para deixar a aplicação mais simples e discreta, mantendo uma navegação clara para o usuário.

A aplicação possui uma barra de navegação com opções como:

* **Início**
* **Vendas**
* **Cadastro**
* **Entrar**
* **Sair**

---

# 📚 Objetivos do projeto

O projeto foi desenvolvido com o objetivo de praticar e demonstrar conhecimentos em:

* Desenvolvimento Web com ASP.NET Core;
* Arquitetura MVC;
* Linguagem C#;
* Entity Framework Core;
* Operações CRUD;
* Banco de dados;
* Migrations;
* ASP.NET Core Identity;
* Autenticação de usuários;
* Razor Pages e Views;
* Scaffolding;
* HTML, CSS e Bootstrap.

---

# 👨‍💻 Informações acadêmicas

**Aluno:** David Kaio Sousa Almeida

**Professor:** Wallace Oliveira

**Projeto:** TelaInicialCrud

**Tecnologia principal:** ASP.NET Core MVC

---

# 📄 Licença

Este projeto foi desenvolvido para fins **acadêmicos e educacionais**.
