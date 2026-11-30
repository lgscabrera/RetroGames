
# RetroGames

Está aparecendo que foi criado a poucas horas, mas foi porque cometi um erro muito grande e eu não consegui concertar, não consegui recuperar versão anterior pois estava aparecendo um erro. Então a minha solução foi baixar a versão do github, apagar o repositório e criar outro.

Aplicação acadêmica para catálogo e compra de jogos retrô. O projeto é dividido em uma API ASP.NET Core, um site React e scripts SQL para o MySQL.

## Tecnologias

- **API:** .NET 10, ASP.NET Core Controllers, ADO.NET e MySqlConnector.
- **Banco de dados:** MySQL 8.
- **Front-end:** React, Vite, Bootstrap e Axios.
- **Testes:** xUnit e Moq.

## Estrutura do repositório

- `RetroGames.Model`: modelos e filtros.
- `RetroGames.Repository`: acesso parametrizado ao MySQL.
- `RetroGames.Services`: regras de negócio e composição dos dados.
- `RetroGames.WebApi.ApiModels`: modelos de entrada e saída da API.
- `RetroGames.WebApi`: controllers, validação, autenticação e configuração da API.
- `RetroGames.WebApi.UnitTests`: testes unitários.
- `retrogames.web`: aplicação React.
- `database`: scripts de estrutura, dados de exemplo e consultas.

## Pré-requisitos

- .NET 10 SDK.
- MySQL 8.
- Node.js e npm.

## Configuração do banco de dados

1. Crie um banco vazio no MySQL, por exemplo:

   ```sql
   CREATE DATABASE retrogames CHARACTER SET utf8mb4;
   ```

2. Na raiz do repositório, copie o modelo de ambiente:

   ```powershell
   Copy-Item .env.example .env
   ```

3. Edite `.env` e configure a connection string para o banco criado, além de `AdminInicial__Email` e `AdminInicial__Senha`. Use valores locais e não compartilhe nem versione esse arquivo. O modelo versionado é [.env.example](./.env.example).

4. Conecte-se ao banco criado pelo MySQL Workbench e execute estes scripts, nesta ordem:

   1. [01_criar_tabelas.sql](./database/01_criar_tabelas.sql)
   2. [02_dados_exemplo.sql](./database/02_dados_exemplo.sql)
   3. [05_ajustar_tamanhos_colunas.sql](./database/05_ajustar_tamanhos_colunas.sql)
   4. [06_modulo_compras.sql](./database/06_modulo_compras.sql)
   5. [07_adicionar_blizzard.sql](./database/07_adicionar_blizzard.sql)

   Os scripts `03_consultas.sql` e `04_testes_integridade.sql` são opcionais. **Não execute `00_remover_tabelas.sql`** a menos que queira remover as tabelas e os dados existentes.

## Executar a aplicação

Inicie a API e o front-end em **terminais separados**. Mantenha ambos abertos durante o uso.

### API

Na raiz do repositório:

```powershell
dotnet run --project .\RetroGames.WebApi\RetroGames.WebApi.csproj
```

- API: <http://localhost:5080>
- Swagger: <http://localhost:5080/swagger>

O endereço raiz da API (`/`) não é a página do site e pode solicitar autenticação.

### Front-end

Em outro terminal:

```powershell
cd .\retrogames.web
npm.cmd install
npm.cmd run dev
```

Abra <http://localhost:5173>. O Vite encaminha as chamadas `/api` para a API em `http://localhost:5080`, portanto os dois processos precisam estar ativos.

No PowerShell do Windows, use `npm.cmd` para evitar bloqueios de política de execução associados ao `npm.ps1`.

## Verificações

Na raiz do repositório:

```powershell
dotnet build
dotnet test
```

Para verificar o front-end, na raiz do repositório:

```powershell
cd .\retrogames.web
npm.cmd run lint
npm.cmd run build
```
