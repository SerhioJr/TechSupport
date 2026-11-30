FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/SupportTicketSystem.API/SupportTicketSystem.API.csproj", "src/SupportTicketSystem.API/"]
COPY ["src/SupportTicketSystem.Application/SupportTicketSystem.Application.csproj", "src/SupportTicketSystem.Application/"]
COPY ["src/SupportTicketSystem.Domain/SupportTicketSystem.Domain.csproj", "src/SupportTicketSystem.Domain/"]
COPY ["src/SupportTicketSystem.Infrastructure/SupportTicketSystem.Infrastructure.csproj", "src/SupportTicketSystem.Infrastructure/"]
RUN dotnet restore "src/SupportTicketSystem.API/SupportTicketSystem.API.csproj"

COPY . .
RUN dotnet publish "src/SupportTicketSystem.API/SupportTicketSystem.API.csproj" \
	--configuration Release \
	--no-restore \
	--output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SupportTicketSystem.API.dll"]
