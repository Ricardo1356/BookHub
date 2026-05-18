# Use the Microsoft's ASP.NET Core runtime base image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
VOLUME /app/data

# Use the SDK image to build the app and run EF migrations
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["WebAPI/WebAPI.csproj", "WebAPI/"]
COPY ["DAL/DAL.csproj", "DAL/"]
COPY ["BL/BL.csproj", "BL/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]
COPY ["DAL.API.Migrations/DAL.API.Migrations.csproj", "DAL.API.Migrations/"]
RUN dotnet restore "WebAPI/WebAPI.csproj"
COPY . .
WORKDIR "/src/WebAPI"
RUN dotnet build "WebAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "WebAPI.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
COPY --from=build /src/DAL /app/DAL
COPY --from=build /src/DAL.API.Migrations /app/DAL.API.Migrations
COPY --from=build /src/BL /app/BL
COPY --from=build /src/Infrastructure /app/Infrastructure

ENTRYPOINT ["dotnet", "WebAPI.dll"]
