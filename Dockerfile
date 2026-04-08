FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["aldea amigos.csproj", "./"]
RUN dotnet restore "aldea amigos.csproj"

COPY . .
RUN dotnet publish "aldea amigos.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Render sets PORT dynamically; default to 10000 for local container runs.
ENV ASPNETCORE_URLS=http://0.0.0.0:${PORT:-10000}

ENTRYPOINT ["dotnet", "aldea_amigos.dll"]
