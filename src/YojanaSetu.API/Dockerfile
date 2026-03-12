FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/YojanaSetu.API/YojanaSetu.API.csproj", "src/YojanaSetu.API/"]
COPY ["src/YojanaSetu.Application/YojanaSetu.Application.csproj", "src/YojanaSetu.Application/"]
COPY ["src/YojanaSetu.Domain/YojanaSetu.Domain.csproj", "src/YojanaSetu.Domain/"]
COPY ["src/YojanaSetu.Infrastructure/YojanaSetu.Infrastructure.csproj", "src/YojanaSetu.Infrastructure/"]
COPY ["src/YojanaSetu.Persistence/YojanaSetu.Persistence.csproj", "src/YojanaSetu.Persistence/"]
RUN dotnet restore "src/YojanaSetu.API/YojanaSetu.API.csproj"

COPY . .
WORKDIR "/src/src/YojanaSetu.API"
RUN dotnet publish "YojanaSetu.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "YojanaSetu.API.dll"]
