FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY Directory.Build.props .
COPY src/BuildingBlocks/Messaging.Contracts src/BuildingBlocks/Messaging.Contracts
COPY src/Services/ProcessingService src/Services/ProcessingService
RUN dotnet publish src/Services/ProcessingService/ProcessingService.API -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "ProcessingService.API.dll"]
