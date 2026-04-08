# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Layout mirrors repo: /src/Shared and /src/CoreService (no extra "src" segment under WORKDIR)
COPY src/Shared/Shared.Contracts/Shared.Contracts.csproj Shared/Shared.Contracts/
COPY src/CoreService/CoreService.csproj CoreService/
COPY src/CoreService/Modules.Core.Domain/Modules.Core.Domain.csproj CoreService/Modules.Core.Domain/
COPY src/CoreService/Modules.Core.Application/Modules.Core.Application.csproj CoreService/Modules.Core.Application/
COPY src/CoreService/Modules.Core.Infrastructure/Modules.Core.Infrastructure.csproj CoreService/Modules.Core.Infrastructure/

RUN dotnet restore CoreService/CoreService.csproj

# Full contract sources (restore layer only had the .csproj; without this, Shared.Contracts builds empty)
COPY src/Shared/Shared.Contracts/ Shared/Shared.Contracts/
COPY src/CoreService/ CoreService/

RUN dotnet publish CoreService/CoreService.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "CoreService.dll"]
