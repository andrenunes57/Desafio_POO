# Corretora Imobiliária API

## 📝 Descrição

API REST desenvolvida em .NET para gerenciamento de imóveis de uma corretora, permitindo o controle de casas e apartamentos disponíveis para locação.

## 🚀 Funcionalidades

### Gestão de Imóveis

- Cadastro de casas e apartamentos
- Consulta de imóveis disponíveis
- Remoção de imóveis do catálogo
- Verificação de status de locação

### Cálculo de Aluguéis

- Cálculo automático do valor total do aluguel por período
- Sistema de descontos progressivos:
  - 5% para contratos de 6 a 11 meses
  - 10% para contratos de 12 meses ou mais

### Entidades do Sistema

- **Imóvel** (Classe base abstrata)

  - Identificador único (GUID)
  - Endereço
  - Número
  - Status de locação
  - Proprietário
  - Inquilino
  - Valor base do aluguel

- **Casa** (Herda de Imóvel)

  - Implementação específica para cálculo de aluguel com descontos

- **Apartamento** (Herda de Imóvel)
  - Implementação específica para gestão de apartamentos

## 🛠️ Tecnologias Utilizadas

- .NET 9.0
- ASP.NET Core Web API
- Padrão REST
- Arquitetura em camadas (Controllers, DTOs, Models)

## 📡 Endpoints

### Casas

```http
GET /api/casa - Lista todas as casas
GET /api/casa/{id} - Obtém uma casa específica
POST /api/casa - Cadastra uma nova casa
DELETE /api/casa/{id} - Remove uma casa
POST /api/casa/{id}/calcular-aluguel - Calcula o valor do aluguel para um período
```

### Apartamentos

```http
GET /api/apartamento - Lista todos os apartamentos
GET /api/apartamento/{id} - Obtém um apartamento específico
POST /api/apartamento - Cadastra um novo apartamento
DELETE /api/apartamento/{id} - Remove um apartamento
```

## 🎯 Padrões de Projeto Implementados

- DTO Pattern para transferência de dados
- Extension Methods para mapeamento de objetos
- Herança para reuso de código
- Princípios SOLID

## 💡 Regras de Negócio

1. Todo imóvel possui um identificador único gerado automaticamente
2. O cálculo do aluguel considera o período em meses e aplica descontos progressivos
3. Não é possível calcular aluguel para imóveis não alugados
4. O período mínimo de aluguel deve ser maior que zero

## 🔒 Validações

- Verificação de dados obrigatórios
- Validação de períodos de aluguel
- Verificação de disponibilidade do imóvel

## 🚧 Possíveis Melhorias Futuras

- Implementação de autenticação e autorização
- Persistência de dados em banco de dados
- Documentação via Swagger
- Implementação de logs
- Testes automatizados

## ⚙️ Como Executar

1. Clone o repositório
2. Abra o projeto no Visual Studio ou VS Code
3. Restaure os pacotes NuGet
4. Execute o projeto

```bash
dotnet restore
dotnet run
```

---

_Projeto desenvolvido como parte do desafio POO do bootcamp GFT Start 2025 da DIO._
