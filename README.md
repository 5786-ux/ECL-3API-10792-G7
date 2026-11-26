# Gestão de Requisições de Equipamentos

**Escola do Comércio de Lisboa — 3.º API — Módulo 10792**
**Grupo 7:** Mauro e Azan

## Objetivo

Aplicação web para gerir a requisição de portáteis, projetores e outros recursos para as sessões de formação. Permite registar recursos e requisitantes, criar requisições com datas, impedir períodos sobrepostos, devolver ou cancelar requisições, pesquisar e consultar a disponibilidade dos recursos numa data.

## Tecnologias

- C# e ASP.NET Core MVC (Razor)
- Entity Framework Core com SQLite
- Bootstrap

## Pré-requisitos

- .NET SDK 11 (ou a versão indicada em `src/GestaoRequisicoes/GestaoRequisicoes.csproj`)
- Git (opcional, para clonar o repositório)

## Instalação e execução

1. Obter o código (clonar ou descarregar o ZIP) e abrir um terminal.
2. Entrar na pasta do projeto:
   ```
   cd src/GestaoRequisicoes
   ```
3. Executar:
   ```
   dotnet run
   ```
4. Abrir no browser o endereço indicado no terminal (por exemplo `http://localhost:5176`).

## Base de dados

Não é necessária qualquer configuração. Na primeira execução, a aplicação cria automaticamente a base de dados SQLite (`requisicoes.db`) através das migrations e insere dados de demonstração: 5 recursos, 5 requisitantes e 5 requisições. A aplicação não usa autenticação, por isso não existem utilizadores de demonstração nem credenciais.

Para repor a base de dados, parar a aplicação, apagar o ficheiro `requisicoes.db` e voltar a executar `dotnet run`.

## Estrutura

- `src/` — aplicação ASP.NET Core MVC
- `src/GestaoRequisicoes/Migrations` — migrations do Entity Framework Core
- `docs/` — relatório técnico (PDF) e imagens
- `database/` — descrição do esquema da base de dados
