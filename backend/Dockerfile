FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY MakePc.Entities/MakePc.Entities.csproj MakePc.Entities/
COPY MakePc.Data/MakePc.Data.csproj MakePc.Data/
COPY MakePc.Services/MakePc.Services.csproj MakePc.Services/
COPY MakePc.API/MakePc.API.csproj MakePc.API/
RUN dotnet restore MakePc.API/MakePc.API.csproj

COPY . .
RUN dotnet publish MakePc.API/MakePc.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MakePc.API.dll"]
