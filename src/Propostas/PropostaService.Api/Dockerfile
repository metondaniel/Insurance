# Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 1) Copia somente os csproj (melhor cache)
COPY src/BuildingBlocks/Contracts/Contracts.csproj src/BuildingBlocks/Contracts/
COPY src/BuildingBlocks/Shared.Abstractions/Shared.Abstractions.csproj src/BuildingBlocks/Shared.Abstractions/

COPY src/Propostas/PropostaService.Domain/PropostaService.Domain.csproj src/Propostas/PropostaService.Domain/
COPY src/Propostas/PropostaService.Application/PropostaService.Application.csproj src/Propostas/PropostaService.Application/
COPY src/Propostas/PropostaService.Infrastructure/PropostaService.Infrastructure.csproj src/Propostas/PropostaService.Infrastructure/
COPY src/Propostas/PropostaService.Api/PropostaService.Api.csproj src/Propostas/PropostaService.Api/

RUN dotnet restore src/Propostas/PropostaService.Api/PropostaService.Api.csproj

# 2) Copia o resto do código e publica
COPY . .
WORKDIR /src/src/Propostas/PropostaService.Api
RUN dotnet publish -c Release -o /app/publish

# Run
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "PropostaService.Api.dll"]
