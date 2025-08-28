FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Bot/Bot.csproj", "src/Bot/"]
COPY ["src/Application/Application.csproj", "src/Application/"]
COPY ["src/Domain/Domain.csproj", "src/Domain/"]
COPY ["src/Infrastructure/Infrastructure.csproj", "src/Infrastructure/"]
RUN dotnet restore "src/Bot/Bot.csproj"
COPY . .
WORKDIR "/src/src/Bot"
RUN dotnet build "Bot.csproj" -c Release -r linux-x64 -o /app/build

FROM build AS publish
RUN dotnet publish "Bot.csproj" -c Release -r linux-x64 -o /app/publish --self-contained false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Bot.dll"]
