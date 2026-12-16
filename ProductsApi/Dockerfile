
# Stage 1: Restore dependencies
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS restore

WORKDIR /src

COPY ProductsApi.csproj ./

RUN dotnet restore ProductsApi.csproj


# Stage 2: Publish application
FROM restore AS publish

COPY . .

RUN dotnet publish ProductsApi.csproj \
    -c Release \
    -o /app/publish \
    --no-restore


# Stage 3: Final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final

WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

COPY --from=publish /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "ProductsApi.dll"]

