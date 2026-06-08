FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Contracts/Contracts.csproj", "Contracts/"] 
COPY ["Ordering.Api/Ordering.Api.csproj", "Ordering.Api/"] 
RUN dotnet restore "Ordering.Api/Ordering.Api.csproj"

COPY . .
WORKDIR "/src/Ordering.Api"
RUN dotnet publish -c Release -o /app/publish

# run stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT [ "dotnet", "Ordering.Api.dll" ]

