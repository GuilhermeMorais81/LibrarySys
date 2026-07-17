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

Para esse projeto, foi utilizado o Microsoft SQL Server como DBMS. O arquivo `Script.sql` segue inclusive a sintaxe Microsoft Server, e contém elementos essenciais como tabelas, constraints, stored procedures etc... Além de views.
Caso você deseje utilizar o sistema e fazer o setup do banco de dados, siga essas etapas:

- 1. Você deve ter o SQL Server instalado e o [utilitário SqlPackage](https://learn.microsoft.com/en-us/sql/tools/sqlpackage/sqlpackage-download) disponível.
- 2. Execute o seguinte comando:
>```bash
>   sqlpackage /a:import /sf:./LIBRARY.bacpac /tsn:localhost /tdn:LIBRARY
>```
- 3. Será necessario adicionar uma connection string do banco de dados. Para isso, adicione uma connection string para o banco de dados recém importado da etapa anterior, e adicione no atributo `"SqlDatabase"`. Preenchendo com suas credenciais de acesso, ele deve permanecer dessa forma:
>```json
>   {
>        "ConnectionStrings": {
>            "SqlDatabase": "Server=localhost,1433;Database=LIBRARY;User Id=<USERNAME>;Password=<SENHA>;Encrypt=True;TrustServerCertificate=True;"
>        }
>    }
>```

## Para utilizar

- 1: Clonar o repositorio
>    ```Bash
>    git clone https://github.com/GuilhermeMorais81/LibrarySys.git
>    ```
- 2: Fazer o build do projeto
>    ```Bash
>    dotnet build
>    ```
- 3: Siga os passos desse texto contidos no topico "Banco de Dados - Setup", linha 20.

- Antes de executar:
Para acessar a interface de usuario, é possivel cadastre um novo usuario comum, no entanto, não é possivel criar uma conta admin por meio da inteface. Para isso, você pode acessar as informações de uma conta admin no arquivo `appsettings.json` e se registrar com elas, de forma que será possivel acessar a interface de admin.

- 4: Iniciar a execução
>    ```Bash
>    dotnet run
>    ```



## Contribuição

Caso você deseje reportar um bug, possiveis funcionalidades novas ou fazer comentarios relevantes relacionados ao sistema, pode me contatar pelo email registrado em meu perfil.

## Licenças

Para duvidas em relação à licença e direitos autorais, acesse o arquivo `LICENSE`, presente no diretorio raiz do projeto.





