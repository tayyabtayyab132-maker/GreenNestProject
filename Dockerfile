# GreenNest — multi-stage .NET 10 image
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/GreenNest/GreenNest.csproj src/GreenNest/
RUN dotnet restore src/GreenNest/GreenNest.csproj
COPY src/ src/
RUN dotnet publish src/GreenNest/GreenNest.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p /app/wwwroot/uploads/products && chown -R $APP_UID /app/wwwroot/uploads
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "GreenNest.dll"]
