FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY DiarioAdestramento/DiarioAdestramento.csproj DiarioAdestramento/
RUN dotnet restore DiarioAdestramento/DiarioAdestramento.csproj
COPY DiarioAdestramento/ DiarioAdestramento/
RUN dotnet publish DiarioAdestramento/DiarioAdestramento.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "DiarioAdestramento.dll"]
