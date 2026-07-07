FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY TicketingSystem.slnx ./
COPY src/TicketingSystem.Domain/TicketingSystem.Domain.csproj src/TicketingSystem.Domain/
COPY src/TicketingSystem.Application/TicketingSystem.Application.csproj src/TicketingSystem.Application/
COPY src/TicketingSystem.Infrastructure/TicketingSystem.Infrastructure.csproj src/TicketingSystem.Infrastructure/
COPY src/TicketingSystem.Api/TicketingSystem.Api.csproj src/TicketingSystem.Api/
COPY tests/TicketingSystem.UnitTests/TicketingSystem.UnitTests.csproj tests/TicketingSystem.UnitTests/
RUN dotnet restore src/TicketingSystem.Api/TicketingSystem.Api.csproj

COPY . .
RUN dotnet publish src/TicketingSystem.Api/TicketingSystem.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "TicketingSystem.Api.dll"]
