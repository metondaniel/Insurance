# =========================
# Build stage
# =========================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 1) Copia somente os .csproj para aproveitar cache do restore
COPY src/BuildingBlocks/Contracts/Contracts.csproj                       src/BuildingBlocks/Contracts/
COPY src/BuildingBlocks/Shared.Abstractions/Shared.Abstractions.csproj    src/BuildingBlocks/Shared.Abstractions/

COPY src/Contratacoes/ContratacaoService.Domain/ContratacaoService.Domain.csproj                 src/Contratacoes/ContratacaoService.Domain/
COPY src/Contratacoes/ContratacaoService.Application/ContratacaoService.Application.csproj       src/Contratacoes/ContratacaoService.Application/
COPY src/Contratacoes/ContratacaoService.Infrastructure/ContratacaoService.Infrastructure.csproj src/Contratacoes/ContratacaoService.Infrastructure/
COPY src/Contratacoes/ContratacaoService.Api/ContratacaoService.Api.csproj                       src/Contratacoes/ContratacaoService.Api/

# Restore apenas do projeto de API (puxa as dependências e os ProjectReferences)
RUN dotnet restore src/Contratacoes/ContratacaoService.Api/ContratacaoService.Api.csproj

# 2) Copia o restante do código e publica
COPY . .
WORKDIR /src/src/Contratacoes/ContratacaoService.Api
RUN dotnet publish ContratacaoService.Api.csproj -c Release -o /app/publish

# =========================
# Runtime stage
# =========================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "ContratacaoService.Api.dll"]
