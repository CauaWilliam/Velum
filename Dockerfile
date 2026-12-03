FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Velum.API/Velum.API.csproj", "Velum.API/"]
COPY ["Velum.Application/Velum.Application.csproj", "Velum.Application/"]
COPY ["Velum.Domain/Velum.Domain.csproj", "Velum.Domain/"]
COPY ["Velum.Infra/Velum.Infra.csproj", "Velum.Infra/"]

RUN dotnet restore "Velum.API/Velum.API.csproj"

COPY . .

WORKDIR "/src/Velum.API"
RUN dotnet publish "Velum.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "Velum.API.dll"]
 
