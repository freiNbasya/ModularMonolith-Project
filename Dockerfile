# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Practice4.ModularMonolith.slnx ./
COPY Api/ Api/
COPY Modules.Core.Application/ Modules.Core.Application/
COPY Modules.Core.Domain/ Modules.Core.Domain/
COPY Modules.Core.Infrastructure/ Modules.Core.Infrastructure/

RUN dotnet restore Api/Api.csproj
RUN dotnet publish Api/Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Api.dll"]
