FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
VOLUME /app/data

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["WebMVC/WebMVC.csproj", "WebMVC/"]
COPY ["DAL/DAL.csproj", "DAL/"]
COPY ["BL/BL.csproj", "BL/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]
COPY ["DAL.MVC.Migrations/DAL.MVC.Migrations.csproj", "DAL.MVC.Migrations/"]
RUN dotnet restore "WebMVC/WebMVC.csproj"

COPY . .
WORKDIR "/src/WebMVC"
RUN dotnet build "WebMVC.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "WebMVC.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app

COPY --from=publish /app/publish .
COPY --from=build /src/DAL /app/DAL
COPY --from=build /src/BL /app/BL
COPY --from=build /src/Infrastructure /app/Infrastructure
COPY --from=build /src/DAL.MVC.Migrations /app/DAL.MVC.Migrations

ENTRYPOINT ["dotnet", "WebMVC.dll"]
