FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080


FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["TaskManagement.API/TaskManagement.API.csproj", "TaskManagement.API/"]
COPY ["TaskManagement.Domain/TaskManagement.Domain.csproj", "TaskManagement.Domain/"]
COPY ["TaskManagement.Infrastructure/TaskManagement.Infrastructure.csproj", "TaskManagement.Infrastructure/"]
RUN dotnet restore "./TaskManagement.API/TaskManagement.API.csproj"

COPY TaskManagement.API/ TaskManagement.API/
COPY TaskManagement.Domain/ TaskManagement.Domain/
COPY TaskManagement.Infrastructure/ TaskManagement.Infrastructure/
WORKDIR "/src/TaskManagement.API"
RUN dotnet build "./TaskManagement.API.csproj" -c $BUILD_CONFIGURATION -o /app/build


FROM build as test
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["TaskManagement.sln", "./"]
COPY ["TaskManagement.API.Tests/TaskManagement.API.Tests.csproj", "TaskManagement.API.Tests/"]
COPY ["TaskManagement.Domain.Tests/TaskManagement.Domain.Tests.csproj", "TaskManagement.Domain.Tests/"]
COPY ["TaskManagement.Infrastructure.Tests/TaskManagement.Infrastructure.Tests.csproj", "TaskManagement.Infrastructure.Tests/"]
RUN dotnet restore "TaskManagement.API.Tests/TaskManagement.API.Tests.csproj" && \
    dotnet restore "TaskManagement.Domain.Tests/TaskManagement.Domain.Tests.csproj" && \
    dotnet restore "TaskManagement.Infrastructure.Tests/TaskManagement.Infrastructure.Tests.csproj"

COPY TaskManagement.API.Tests/ TaskManagement.API.Tests/
COPY TaskManagement.Domain.Tests/ TaskManagement.Domain.Tests/
COPY TaskManagement.Infrastructure.Tests/ TaskManagement.Infrastructure.Tests/
RUN dotnet test "./TaskManagement.sln" -c $BUILD_CONFIGURATION


FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TaskManagement.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false


FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TaskManagement.API.dll"]