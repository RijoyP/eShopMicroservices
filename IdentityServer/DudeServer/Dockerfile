#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY IdentityServer/DudeServer/Certificates/auth.pfx /https/auth.pfx 

ENV ASPNETCORE_URLS=https://+:443
ENV ASPNETCORE_Kestrel__Certificates__Default__Path=/https/auth.pfx
ENV ASPNETCORE_Kestrel__Certificates__Default__Password=duende123
ENV ASPNETCORE_URLS=https://+:8081
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["IdentityServer/DudeServer/DudeServer.csproj", "IdentityServer/DudeServer/"]
RUN dotnet restore "./IdentityServer/DudeServer/DudeServer.csproj"
COPY . .
WORKDIR "/src/IdentityServer/DudeServer"
RUN dotnet build "./DudeServer.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DudeServer.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DudeServer.dll"]