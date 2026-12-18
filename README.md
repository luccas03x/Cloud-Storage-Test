<h1 align="center">☁️ Cloud Storage Test</h1>

<p align="center">
  API em C# com .NET 8 que recebe uma foto de perfil, confere se é mesmo uma imagem JPEG e envia o arquivo para o Google Drive.
</p>

## 📌 Sobre

Projeto feito em 2024 acompanhando a aula prática **"Criando uma API para Upload de Arquivos"**, do evento **C# na Prática** da Rocketseat, com o Welisson Arley e o Mayk Brito.

A solução é dividida em camadas, cada uma com um projeto:

| Projeto | Responsabilidade |
| --- | --- |
| `CloudStorageTest.API` | Controller, injeção de dependência e Swagger |
| `CloudStorageTest.Application` | Caso de uso `UploadProfilePhoto` (valida o arquivo e chama o storage) |
| `CloudStorageTest.Domain` | Entidade `User` e o contrato `IStorageService` |
| `CloudStorageTest.Infrastructure` | `GoogleDriveStorageService`, a implementação que fala com o Google Drive |

## ✨ Funcionalidades

- Endpoint `POST /api/storage` que recebe um arquivo via `multipart/form-data`
- Validação do tipo do arquivo pela assinatura dos bytes (e não pela extensão), usando o FileTypeChecker
- Upload para o Google Drive com OAuth 2.0, devolvendo o `id` do arquivo criado
- `IStorageService` como interface, para dar para trocar o Google Drive por outro serviço (Dropbox, S3...) sem mexer no caso de uso
- Documentação e teste da API pelo Swagger

## 🛠️ Tecnologias

- C# / .NET 8 (ASP.NET Core Web API)
- Google.Apis.Drive.v3
- File.TypeChecker
- Swagger (Swashbuckle)
- Google Cloud Console e OAuth 2.0 Playground

## ▶️ Como executar

1. No [Google Cloud Console](https://console.cloud.google.com/), crie um projeto, ative a **Google Drive API**, configure a tela de consentimento OAuth (adicionando seu e-mail como usuário de teste) e crie um **ID do cliente OAuth** do tipo *Aplicativo da Web*, com `https://developers.google.com/oauthplayground` como URI de redirecionamento autorizado.
2. Copie `src/CloudStorageTest.API/appsettings.Development.example.json` para `appsettings.Development.json` e preencha o `ClientId` e o `ClientSecret`.
3. No [OAuth 2.0 Playground](https://developers.google.com/oauthplayground), clique na engrenagem, marque *Use your own OAuth credentials*, informe o mesmo Client ID e Secret, autorize o escopo `https://www.googleapis.com/auth/drive` e troque o código pelos tokens.
4. Cole o *access token*, o *refresh token* e o seu e-mail no método `GetFromDatabase()` de `UploadProfilePhotoUseCase.cs` (na aula ainda não tem banco de dados, então o usuário é montado ali).
5. Rode a API:

```bash
dotnet run --project src/CloudStorageTest.API
```

6. Abra `https://localhost:7054/swagger`, use o `POST /api/storage`, envie uma imagem `.jpg` e confira o arquivo no seu Google Drive.

> ⚠️ O `appsettings.Development.json` está no `.gitignore`. Nunca suba o Client Secret nem os tokens para o GitHub.

## 🧠 O que eu aprendi

- Criar uma solução .NET separada em camadas (API, Application, Domain e Infrastructure) e ligar os projetos por referência
- Usar injeção de dependência com `AddScoped`, inclusive com uma *factory* para montar o serviço a partir da configuração
- Receber arquivos com `IFormFile` e testar uploads pelo Swagger
- Validar o tipo real de um arquivo lendo a assinatura dele, em vez de confiar na extensão
- Configurar um projeto no Google Cloud, criar credenciais OAuth 2.0 e gerar tokens pelo OAuth 2.0 Playground
- Usar o SDK do Google Drive para enviar arquivos
- Programar para uma interface (`IStorageService`) para não ficar preso a um provedor

## 🙏 Créditos

Projeto desenvolvido a partir da aula **"Criando uma API para Upload de Arquivos"** do evento **C# na Prática**, da **[Rocketseat](https://www.rocketseat.com.br/)**.
