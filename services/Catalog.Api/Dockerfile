FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Contracts/Contracts.csproj", "Contracts/"] 
COPY ["Catalog.Api/Catalog.Api.csproj", "Catalog.Api/"] 
RUN dotnet restore "Catalog.Api/Catalog.Api.csproj"

COPY . .
WORKDIR "/src/Catalog.Api"
RUN dotnet publish -c Release -o /app/publish

# run stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT [ "dotnet", "Catalog.Api.dll" ]

