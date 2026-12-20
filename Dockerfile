# Dockerfile for Tsebo API
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Tsebo.slnx", "./"]
COPY ["Tsebo/Tsebo.csproj", "Tsebo/"]
COPY ["Tsebo.Tests/Tsebo.Tests.csproj", "Tsebo.Tests/"]
RUN dotnet restore "Tsebo.slnx" -c Release
COPY . .
RUN dotnet build "Tsebo/Tsebo.csproj" -c Release -o /app/build --no-restore

FROM build AS test
RUN dotnet test "Tsebo.Tests/Tsebo.Tests.csproj" -c Release --no-build

FROM build AS publish
RUN dotnet publish "Tsebo/Tsebo.csproj" -c Release -o /app/publish --no-build

FROM base AS final
ENV ASPNETCORE_HTTP_PORTS=8080
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Tsebo.dll"]