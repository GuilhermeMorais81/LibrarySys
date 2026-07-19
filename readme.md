## LibrarySys

Um sistema de biblioteca, capaz de diversas funcionalidades. Na parte de administrador, existe um CRUD (adicionar, deletar, procurar e excluir) de livros, além da criação de autores de livros. Na interface de usuario comum, o usuario pode buscar por livros e adiciona-los em sua Order (pedido). Ao final, ele pode cofirma-la, e o seu pedido será registrado.

## Dependencias

- `Microsoft.Data.SqlClient`: Para realizar conexões com o banco de dados
- `BCrypt.Net-Next`: Usada para fazer o hashing das senhas dos usuarios
- `Dapper` e `Dapper.Contrib`: Pacotes utilizados para realizar as interações com o banco de dados

> As versões utilizadas dessas dependencias podem ser consultadas no `LibrarySys.csproj`

## Tecnologias utilizadas

- `SQL Server 2025`
- `.NET 10`
- `C# 14`

## Banco de Dados - Setup

Para esse projeto, foi utilizado o Microsoft SQL Server como DBMS. O arquivo `Script.sql` segue inclusive a sintaxe SQL Server, e contém elementos essenciais como tabelas, constraints, stored procedures etc... Além de views.
Caso você deseje utilizar o sistema e fazer o setup do banco de dados, siga essas etapas:

- 1. Você deve ter o SQL Server 2025 instalado e o [utilitário SqlPackage](https://learn.microsoft.com/en-us/sql/tools/sqlpackage/sqlpackage-download) disponível (Lembre-se de ter instalado o .NET runtime 10.0.10, porque versões mais antigas podem gerar erros ao fazer a importação do banco de dados), além de já possuir uma conexão ativa com o localhost.
- 2. Execute o seguinte comando (é necessario preencher seu nome de usuario em <NOME> e sua senha em <SENHA>):
>```bash
>   sqlpackage /a:import /sf:./database.bacpac /tsn:127.0.0.1 /tdn:LIBRARY /TargetTrustServerCertificate:True /tu:<NOME> "/tp:<SENHA>"
>```
- 3. Crie um arquivo no diretorio raiz do projeto chamado `appsettings.Development.json` e cole esse codigo:
>```json
>{
>    "ConnectionStrings": {
>        "SqlDatabase": "Server=localhost,1433;Database=LIBRARY;User Id=<NOME>;Password=<SENHA>;Encrypt=True;TrustServerCertificate=True;"
>    },
>    "SystemAcess": {
>        "AdminPassword": "mxM4VPgVOdevdIxT",
>        "JonhSmithPasswd": "oXZlV3PeQ6y99TS4"
>    }
>}
>```
Em seguida, preencha seu nome de usuario em <NOME> e sua senha em <SENHA> na connection string presente no atributo "SqlDatabase"

## Para utilizar

- 1: Possuir o .NET 10.0 instalado

- 2: Clonar o repositorio
>    ```Bash
>    git clone https://github.com/GuilhermeMorais81/LibrarySys.git
>    ```
- 3: Fazer o build do projeto
>    ```Bash
>    dotnet build
>    ```
- 4: Siga os passos desse texto contidos no topico "Banco de Dados - Setup", linha 20.

- Antes de executar:
Para acessar a interface de usuario, é possivel cadastre um novo usuario comum, no entanto, não é possivel criar uma conta admin por meio da inteface. Para isso, você pode acessar as informações de uma conta admin no arquivo `appsettings.json` e se registrar com elas, de forma que será possivel acessar a interface de admin.

- 5: Iniciar a execução
>    ```Bash
>    dotnet run
>    ```



## Contribuição

Caso você deseje reportar um bug, possiveis funcionalidades novas ou fazer comentarios relevantes relacionados ao sistema, pode me contatar pelo email registrado em meu perfil.

## Licenças

Para duvidas em relação à licença e direitos autorais, acesse o arquivo `LICENSE`, presente no diretorio raiz do projeto.





