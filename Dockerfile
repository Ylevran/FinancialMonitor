FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
WORKDIR /src

COPY FinancialMonitor.slnx ./
COPY src/FinancialMonitor/FinancialMonitor.csproj src/FinancialMonitor/
RUN dotnet restore src/FinancialMonitor/FinancialMonitor.csproj

COPY src/FinancialMonitor/ src/FinancialMonitor/
RUN dotnet publish src/FinancialMonitor/FinancialMonitor.csproj \
    -c Release \
    -o /app \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS runtime
RUN addgroup -S app && adduser -S app -G app
WORKDIR /app
COPY --from=build /app .
USER app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "FinancialMonitor.dll"]
