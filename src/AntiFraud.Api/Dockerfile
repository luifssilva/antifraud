# Build a partir da raiz do repositório:  docker build -f src/AntiFraud.Api/Dockerfile -t antifraud-api .
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY global.json Directory.Build.props ./
COPY src/AntiFraud.Domain/AntiFraud.Domain.csproj src/AntiFraud.Domain/
COPY src/AntiFraud.Application/AntiFraud.Application.csproj src/AntiFraud.Application/
COPY src/AntiFraud.Infrastructure/AntiFraud.Infrastructure.csproj src/AntiFraud.Infrastructure/
COPY src/AntiFraud.Api/AntiFraud.Api.csproj src/AntiFraud.Api/
RUN dotnet restore src/AntiFraud.Api/AntiFraud.Api.csproj

COPY src/ src/
RUN dotnet publish src/AntiFraud.Api/AntiFraud.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app ./
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "AntiFraud.Api.dll"]
