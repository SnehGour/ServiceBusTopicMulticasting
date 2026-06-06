FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

COPY . .

RUN dotnet restore src/Analytics.Customer/Analytics.Customer.csproj

RUN dotnet publish \
    src/Analytics.Customer/Analytics.Customer.csproj \
    -c Release \
    -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Analytics.Customer.dll"]