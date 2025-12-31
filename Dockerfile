FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

COPY ["BlazorApp.csproj", "./"]
COPY ["BlazorApp.Client/BlazorApp.Client.csproj", "BlazorApp.Client/"]
COPY ["BlazorApp.Shared/BlazorApp.Shared.csproj", "BlazorApp.Shared/"]
RUN dotnet restore "BlazorApp.csproj"

COPY . .
RUN dotnet build "BlazorApp.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "BlazorApp.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "BlazorApp.dll"]
