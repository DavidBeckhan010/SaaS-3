FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/SaaS3.Api/SaaS3.Api.csproj", "SaaS3.Api/"]
COPY ["src/SaaS3.BuildingBlocks/SaaS3.BuildingBlocks.csproj", "SaaS3.BuildingBlocks/"]
COPY ["src/SaaS3.Core/SaaS3.Core.csproj", "SaaS3.Core/"]
RUN dotnet restore "SaaS3.Api/SaaS3.Api.csproj"

COPY src/ .
RUN dotnet build "SaaS3.Api/SaaS3.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SaaS3.Api/SaaS3.Api.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "SaaS3.Api.dll"]
