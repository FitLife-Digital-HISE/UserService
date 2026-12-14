FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore UserService/UserService.csproj
RUN dotnet publish UserService/UserService.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# Install certificate support
RUN apt-get update && apt-get install -y ca-certificates \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app .

EXPOSE 8080
ENTRYPOINT ["sh", "-c", "update-ca-certificates && exec dotnet UserService.dll"]