# 1- Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 as build
WORKDIR /app

COPY . .
RUN dotnet publish -c Release -o /app

# 2- Ejecutar
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app . 

EXPOSE 8080
ENTRYPOINT ["dotnet", "videogames-library.dll"]