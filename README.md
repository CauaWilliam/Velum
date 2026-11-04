# Visão Geral | Overview:
O Velum é um projeto que implementa funcionalidades voltadas para a gestão de familiares que precisam de atenção
especial, entre eles:
- Avós
- Filhos
- Pais
- Outros membros
Utilizando tecnologias do ecossistema .NET como o C# e EntityFramework 

===========================================================================================

Velum is a project focused on helping families manage the care of family members who need additional support, including:
- Grandparents
- Children
- Parents
- Other members
Using technologies from the .NET ecosystem, such as C# and Entity Framework
 
## Sobre a aplicação | Application Overview: 
A aplicação back-end é construída utilizando ASP.NET Core e práticas de desenvolvimento baseadas em Clean Architecture.
Essa é uma API REST, que faz uso de:

- Autenticação via JWT
- Uso de Argon2 para hash de senhas 

===========================================================================================

The backend is built with ASP.NET Core and follows Clean Architecture principles.
It is a RESTful API that provides the following features:

- JWT-based authentication
- Password hashing using Argon2

## O que é o Velum? | What is Velum?:
Velum é uma plataforma de cuidados, onde famílias que optam por contratar terceiros para cuidar de seus familiares, 
conseguem gerenciar, juntamente ao cuidador, a rotina do paciente. No Velum, o usuário principal, consegue delegar exatamente 
quem será o cuidador que irá fazer o atendimento do paciente (caso ele tenha mais de um cuidador contratado),
adicionar medicações, medidas de cuidados (caso ele tenha alguma condição especial), adicionar compromissos 
como escola, consulta médica, ir na casa de alguém e etc. Acreditamos que essa aplicação será útil para grande parte das
famílias que possuem crianças pequenas ou idosos, principalmente quando, a família não consegue ter apenas uma pessoa em
específico para ficar nos comandos do cuidador.

===========================================================================================

Velum is a care management platform designed for families who hire caregivers to look after their loved ones. It enables
family members and caregivers to coordinate and manage a patient's daily routine.
The primary account holder can assign specific caregivers to each patient, which is especially useful when multiple 
caregivers are involved in providing care.
The platform also allows users to manage medications, care instructions for patients with specific needs, and scheduled 
activities such as school, medical appointments, and social visits.
Velum aims to help families coordinate caregiving responsibilities more effectively, particularly those with young 
children or elderly relatives who require ongoing care and may be assisted by multiple caregivers.


## Pré requisitos | Prerequisites:

Antes de começar a rodar a aplicação. Certifique-se de ter em sua maquina:
 - [Dotnet](https://dotnet.microsoft.com/en-us/download) Em sua versão 10.0 - SDK completo com run time e gerenciador de pacotes
 - [PostgreSQL](https://www.postgresql.org/download/) - Banco de dados relacional usado na nossa aplicação
 - [Docker](https://www.docker.com/) (opcional) - Para executar via container
 - 
===========================================================================================

Before you begin running the application, ensure that you have the following installed on your machine:
- [Dotnet](https://dotnet.microsoft.com/en-us/download) (version 10.0) – The full SDK, including the runtime and package manager.
- [PostgreSQL](https://www.postgresql.org/download/) – The relational database used in our application.
- [Docker](https://www.docker.com/) (optional) – For running the application via a container.

## Passos Iniciais | Firt Steps

### Clone o repositorio | Clone the repository

```bash
git clone <url-do-repositorio>
cd Velum
```

### 2. Instale as dependências | Install the dependencies

```bash
dotnet restore
```

### 3. Configure as variáveis de ambiente | Configure the enviroment variables

Crie um arquivo `.env` seguindo o exemplo do arquivo .env.example

===========================================================================================

Create a `.env` file by following the example in the .env.example file
```env
# Banco de dados
DB_USER = SEU_USUARIO
DB_PASSWORD = SUA_SENHA
DB_NAME = NOME_DO_SEU_BANCO
DB_PORT1 = 5000
DB_PORT2 = 5000
```

### 4. Configure as user-secrets do seu projeto | Configure the user-secrets for your project

```bash
cd Velum.API

dotnet user-secrets init
dontnet user-secrets set "JwtSettings:RefreshTokenExpirationInDays" "10"
dontnet user-secrets set "JwtSettings:Key" "YOUR_VERY_SECRET_KEY"
dontnet user-secrets set "JwtSettings:Issuer" "Velum"
dontnet user-secrets set "JwtSettings:Audience" "Velum"
dontnet user-secrets set "JwtSettings:AccessTokenExpirationInMinutes" "15"
dontnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=HOST:PORT;Database=DatabaseName;User Id=USER;Password=YOUR_VERY_SECRET_PASSWORD;"
```

### 5. Execute as migrações do banco de dados | Run the database migrations

```bash
# Volte para a pasta raiz | Return to the root folder
dotnet ef database update --project Velum.Infra --startup-project Velum.API
```

### 6. Inicie o servidor de desenvolvimento | Start the development server
```bash
  dotnet run
```

O servidor estára disponivel em `http://localhost:5128` | The server will be available at `http://localhost:5128`
