#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

#COPY IdentityServer/DuedentIdentityServer/Certificates/duendentidentityserver.pfx /https/duendentidentityserver.pfx 
#
#ENV ASPNETCORE_URLS=https://+:8081
#ENV ASPNETCORE_Kestrel__Certificates__Default__Path=/https/duendentidentityserver.pfx
#ENV ASPNETCORE_Kestrel__Certificates__Default__Password=duendentidentity123

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["IdentityServer/DuedentIdentityServer/DuedentIdentityServer.csproj", "IdentityServer/DuedentIdentityServer/"]
RUN dotnet restore "./IdentityServer/DuedentIdentityServer/DuedentIdentityServer.csproj"
COPY . .
WORKDIR "/src/IdentityServer/DuedentIdentityServer"
RUN dotnet build "./DuedentIdentityServer.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DuedentIdentityServer.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DuedentIdentityServer.dll"]