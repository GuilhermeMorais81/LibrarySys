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

## Banco de Dados

Para esse projeto, foi utilizado o Microsoft SQL Server como DBMS. O arquivo `Script.sql` segue inclusive a sintaxe SQL Server, e contém elementos essenciais como tabelas, constraints, stored procedures etc... Além de views.
O repositorio inclui um arquivo .bacpa, que basta importa-lo para começar a utilizar o banco de dados da aplicação. Para facilitar o teste do sistema, ele também já possui registros populados. Sinta-se à vontade para usa-los.

## Para utilizar

- 1: Possuir o .NET 10.0 instalado (Disponivel em https://dotnet.microsoft.com/pt-br/download)

- 2: Clonar o repositorio
>    ```Bash
>    git clone https://github.com/GuilhermeMorais81/LibrarySys.git
>    ```

- 3. instalar as dependencias
>    ```Bash
>    dotnet restore
>    ```

- 4. Fazer o build do projeto
>    ```Bash
>    dotnet build
>    ```
- 5. Você deve ter o SQL Server 2025 instalado e o [utilitário SqlPackage](https://learn.microsoft.com/en-us/sql/tools/sqlpackage/sqlpackage-download) disponível (Lembre-se de ter instalado o .NET runtime 10.0.10, porque versões mais antigas podem gerar erros ao fazer a importação do banco de dados), além de já possuir uma conexão ativa com o localhost.
- 6. Execute o seguinte comando no diretorio raiz do projeto (é necessario preencher seu nome de usuario e sua senha):
>```bash
>   sqlpackage /a:import /sf:./database.bacpac /tsn:127.0.0.1 /tdn:LIBRARY /TargetTrustServerCertificate:True /tu:<NOME> "/tp:<SENHA>"
>```
- 7. Crie um arquivo no diretorio raiz do projeto chamado `appsettings.Development.json` e cole esse codigo:
>```json
>{
>    "ConnectionStrings": {
>        "SqlDatabase": "Server=localhost,1433;Database=LIBRARY;User Id=<NOME>;Password=<SENHA>;Encrypt=True;TrustServerCertificate=True;"
>    },
>    "SystemAcess": {
>        "AdminPassword": "mxM4VPgVOdevdIxT",
>        "AdminEmail": "ito@email.com"
>    }
>}
>```
Em seguida, preencha seu nome de usuario e sua senha na connection string presente no atributo "SqlDatabase"

- Antes de executar:
Para acessar a interface de usuario, é possivel cadastrar um novo usuario comum, no entanto, não é possivel criar uma conta admin por meio da inteface. Para isso, você pode acessar as informações de uma conta admin no arquivo `appsettings.Development.json` e se registrar com elas, de forma que será possivel acessar a interface de admin.

- 8. Iniciar a execução
>    ```Bash
>    dotnet run
>    ```

## Como usar a interface

O usuario interage com o programa por meio do console.
>1 - Add Books<br>
>2 - Search for a book<br>
>3 - Update a book<br>
>4 - Increase book Quantity<br>
>5 - Delete a book<br>
>6 - Add author<br>
>7 - Exit 
- No menu acima, por exemplo, o usuario deve digitar o numero correspondente a opção e clicar ENTER. É Importante ressaltar que ao digitar o input, o usuario precisa selecionar ENTER para envia-lo.

## Como usar a interface - Adicionando um livro

No exemplo a seguir, o usuario adiciona um livro ao sistema:

- Adicionando um autor
>Enter the author's name: immanuel kant<br>
>Enter the birth country of the author: Germany<br>
>Enter the magnum opus of this author (most famous work): Critique of Pure Reason<br>
>immanuel kant was successfully registered.

- Adicionando um livro:
>Enter the name of the book: Critique of Pure Reason<br>
>Enter the name of the author (The author should be already registered on the system): immanuel kant<br>
>1 - immanuel kant | Author from Critique of Pure Reason | Country: Germany<br>                                                                                   
>Select one author by its index on the list: 1<br>
>Enter the Release Year: 1781<br>
>Enter the price of the book: 15<br>
>Enter the quantity of books: 200<br>
>Critique of Pure Reason was Sucessfully added.

## Contribuição

Caso você deseje reportar um bug, possiveis funcionalidades novas ou fazer comentarios relevantes relacionados ao sistema, sinta-se a vontade em abrir um issue nesse repositorio.

## Licenças

Para duvidas em relação à licença e direitos autorais, acesse o arquivo `LICENSE`, presente no diretorio raiz do projeto.





