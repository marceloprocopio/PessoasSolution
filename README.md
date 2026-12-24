# PessoasSolution
Solução em C# .NET Core (.NET 8) para gerenciar o cadastro de pessoas com operações de CRUD, estruturada seguindo os princípios SOLID, Clean Architecture (separação por camadas) e oferecendo suporte tanto a API REST quanto a MVC tradicional (Razor Views).

## TEXTO GERADO PELO DEEP SEEK HARNESS AO CONCLUIR A OPERAÇÃO

Desenvolvi uma solução completa, modular e robusta em **C# .NET Core (.NET 8)** para gerenciar o cadastro de pessoas com operações **CRUD**, estruturada seguindo os princípios **SOLID**, **Clean Architecture** (separação por camadas) e oferecendo suporte tanto a **API REST** quanto a **MVC tradicional (Razor Views)**.

---

### 🏛️ Estrutura da Solução (`PessoasSolution`)

A solução foi dividida em 4 projetos interconectados (`PessoasManager.sln`):

1. **`Pessoas.Domain`** *(Camada de Domínio)*
   * **Entidade `Pessoa`**: Implementa encapsulamento robusto e validações de domínio (propriedades `IdPessoa` e `Nome`, com restrições de tamanho e obrigatoriedade).
   * **Interface `IPessoaRepository`**: Contrato de persistência para desacoplar as regras de negócio dos detalhes de infraestrutura (princípio da Inversão de Dependência - DIP).

2. **`Pessoas.Application`** *(Camada de Aplicação)*
   * **DTOs**: `PessoaDto`, `CreatePessoaDto` e `UpdatePessoaDto` para transferência segura de dados entre as camadas.
   * **Interface `IPessoaService`** e **`PessoaService`**: Orquestra os casos de uso do CRUD, convertendo entidades de domínio em DTOs e aplicando regras de fluxo.

3. **`Pessoas.Infrastructure`** *(Camada de Infraestrutura)*
   * **`AppDbContext`**: Configuração do **Entity Framework Core**, mapeando a tabela para o esquema exato solicitado: `pessoa` (`idpessoa`, `nome`).
   * **`PessoaConfiguration`**: Mapeamento fluente (`Fluent API`) garantindo os nomes corretos das colunas e restrições de tamanho (`max 100` caracteres, obrigatório).
   * **`PessoaRepository`**: Implementação concreta do repositório utilizando EF Core.

4. **`Pessoas.Web`** *(Camada de Apresentação - Web & API)*
   * **API REST (`PessoasApiController`)**: Endpoints completos sob `/api/pessoas` (`GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}`) com respostas padronizadas (`200 OK`, `210/201 Created`, `204 No Content`, `400 Bad Request`, `404 Not Found`).
   * **MVC Controller & Views (`PessoasController`)**: Interface web completa construída com **Bootstrap** e **Razor Pages**, contendo as telas de Listagem (`Index`), Criação (`Create`), Edição (`Edit`), Detalhes (`Details`) e Exclusão (`Delete`).
   * **Injeção de Dependências & Inicialização (`Program.cs`)**: Configurado para trabalhar com SQLite (para testes locais imediatos) ou SQL Server, incluindo criação automática do banco ao iniciar a aplicação.

---

### 📂 Principais Arquivos Criados na Solução

* `PessoasSolution/PessoasManager.sln`
* `PessoasSolution/Pessoas.Domain/Entities/Pessoa.cs`
* `PessoasSolution/Pessoas.Domain/Interfaces/IPessoaRepository.cs`
* `PessoasSolution/Pessoas.Application/DTOs/PessoaDtos.cs`
* `PessoasSolution/Pessoas.Application/Interfaces/IPessoaService.cs`
* `PessoasSolution/Pessoas.Application/Services/PessoaService.cs`
* `PessoasSolution/Pessoas.Infrastructure/Persistence/AppDbContext.cs`
* `PessoasSolution/Pessoas.Infrastructure/Persistence/Configurations/PessoaConfiguration.cs`
* `PessoasSolution/Pessoas.Infrastructure/Repositories/PessoaRepository.cs`
* `PessoasSolution/Pessoas.Web/Controllers/Api/PessoasApiController.cs`
* `PessoasSolution/Pessoas.Web/Controllers/PessoasController.cs`
* `PessoasSolution/Pessoas.Web/Views/Pessoas/Index.cshtml`
* `PessoasSolution/Pessoas.Web/Views/Pessoas/Create.cshtml`
* `PessoasSolution/Pessoas.Web/Views/Pessoas/Edit.cshtml`
* `PessoasSolution/Pessoas.Web/Views/Pessoas/Details.cshtml`
* `PessoasSolution/Pessoas.Web/Views/Pessoas/Delete.cshtml`
* `PessoasSolution/Pessoas.Web/Program.cs`
* `PessoasSolution/Pessoas.Web/appsettings.json`

---

### 🚀 Como Executar e Testar

1. Navegue até o diretório da solução:
   ```bash
   cd PessoasSolution/Pessoas.Web
   ```
2. Restaure as dependências e execute o projeto:
   ```bash
   dotnet run
   ```
3. **Acesse no Navegador**:
   * **Interface MVC**: Abra `https://localhost:5001/Pessoas` (ou a porta HTTP exibida no console) para utilizar o CRUD visual completo.
   * **API REST**: Utilize ferramentas como Swagger, Postman ou `curl` apontando para `https://localhost:5001/api/pessoas`.
