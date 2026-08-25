FROM mcr.microsoft.com/dotnet/sdk:10.0 AS compilacion
WORKDIR /codigo

COPY ["TaskManager.Domain/TaskManager.Domain.csproj", "TaskManager.Domain/"]
COPY ["TaskManager.Application/TaskManager.Application.csproj", "TaskManager.Application/"]
COPY ["TaskManager.Infrastructure/TaskManager.Infrastructure.csproj", "TaskManager.Infrastructure/"]
COPY ["TaskManager.Api/TaskManager.Api.csproj", "TaskManager.Api/"]

RUN dotnet restore "TaskManager.Api/TaskManager.Api.csproj"

COPY . .

WORKDIR "/codigo/TaskManager.Api"

RUN dotnet publish "TaskManager.Api.csproj" \
    --configuration Release \
    --output /aplicacion/publicacion \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /aplicacion

COPY --from=compilacion /aplicacion/publicacion .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

USER app

ENTRYPOINT ["dotnet", "TaskManager.Api.dll"]