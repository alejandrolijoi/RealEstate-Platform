FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/RealEstate.API/RealEstate.API.csproj src/RealEstate.API/
RUN dotnet restore src/RealEstate.API/RealEstate.API.csproj

COPY src/RealEstate.API/ src/RealEstate.API/
RUN dotnet publish src/RealEstate.API/RealEstate.API.csproj -c Release --no-restore -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
USER $APP_UID

ENTRYPOINT ["dotnet", "RealEstate.API.dll"]
