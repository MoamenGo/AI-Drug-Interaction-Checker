FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /app

# Copy solution and project files
COPY DrugInteractionChecker.sln ./
COPY src/DrugInteractionChecker.Domain/*.csproj src/DrugInteractionChecker.Domain/
COPY src/DrugInteractionChecker.Infrastructure/*.csproj src/DrugInteractionChecker.Infrastructure/
COPY src/DrugInteractionChecker.API/*.csproj src/DrugInteractionChecker.API/

# Restore
RUN dotnet restore src/DrugInteractionChecker.API/DrugInteractionChecker.API.csproj

# Copy everything and build
COPY src/ src/
RUN dotnet publish src/DrugInteractionChecker.API/DrugInteractionChecker.API.csproj -c Release -o /app/publish

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "DrugInteractionChecker.API.dll"]
