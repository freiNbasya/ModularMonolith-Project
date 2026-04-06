# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/CoreService/CoreService.csproj src/CoreService/
COPY src/CoreService/Modules.Core.Domain/Modules.Core.Domain.csproj src/CoreService/Modules.Core.Domain/
COPY src/CoreService/Modules.Core.Application/Modules.Core.Application.csproj src/CoreService/Modules.Core.Application/
COPY src/CoreService/Modules.Core.Infrastructure/Modules.Core.Infrastructure.csproj src/CoreService/Modules.Core.Infrastructure/

RUN dotnet restore src/CoreService/CoreService.csproj

COPY src/CoreService/ src/CoreService/

RUN dotnet publish src/CoreService/CoreService.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "CoreService.dll"]
