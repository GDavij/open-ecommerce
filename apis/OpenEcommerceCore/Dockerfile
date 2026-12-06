# Build stage using .NET 10 SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0@sha256:cf3f65c82e25016f002204a1940137934f5a368b4fa7084b6b744b08a4832eff AS build
WORKDIR /src

# Copy solution and project files for layer caching
COPY ["OpenEcommerceCore.sln", "./"]
COPY ["Core.API/Core.API.csproj", "Core.API/"]

# Copy module project files
COPY ["modules/Core.Modules.Shared/Core.Modules.Shared.csproj", "modules/Core.Modules.Shared/"]
COPY ["modules/Core.Modules.UserAccess/Core.Modules.UserAccess.csproj", "modules/Core.Modules.UserAccess/"]
COPY ["modules/Core.Modules.Stock/Core.Modules.Stock.csproj", "modules/Core.Modules.Stock/"]
COPY ["modules/Core.Modules.HumanResources/Core.Modules.HumanResources.csproj", "modules/Core.Modules.HumanResources/"]
COPY ["modules/Core.Modules.Customers/Core.Modules.Customers.csproj", "modules/Core.Modules.Customers/"]
COPY ["modules/Core.Modules.Ordering/Core.Modules.Ordering.csproj", "modules/Core.Modules.Ordering/"]
COPY ["modules/Core.Modules.Finance/Core.Modules.Finance.csproj", "modules/Core.Modules.Finance/"]
COPY ["modules/Core.Modules.Audit/Core.Modules.Audit.csproj", "modules/Core.Modules.Audit/"]
COPY ["modules/Core.Modules.Shipping/Core.Modules.Shipping.csproj", "modules/Core.Modules.Shipping/"]
COPY ["modules/Core.Modules.Invoicing/Core.Modules.Invoicing.csproj", "modules/Core.Modules.Invoicing/"]

# Copy test project files
COPY ["tests/Core.Architecture.Tests/Core.Architecture.Tests.csproj", "tests/Core.Architecture.Tests/"]
COPY ["tests/Core.Integration.Tests/Core.Integration.Tests.csproj", "tests/Core.Integration.Tests/"]
COPY ["tests/Core.Persistence.IntegrationTests/Core.Persistence.IntegrationTests.csproj", "tests/Core.Persistence.IntegrationTests/"]
COPY ["tests/Core.Modules.UserAccess.Tests/Core.Modules.UserAccess.Tests.csproj", "tests/Core.Modules.UserAccess.Tests/"]
COPY ["tests/Core.Modules.Stock.Tests/Core.Modules.Stock.Tests.csproj", "tests/Core.Modules.Stock.Tests/"]
COPY ["tests/Core.Modules.HumanResources.Tests/Core.Modules.HumanResources.Tests.csproj", "tests/Core.Modules.HumanResources.Tests/"]
COPY ["tests/Core.Modules.Customers.Tests/Core.Modules.Customers.Tests.csproj", "tests/Core.Modules.Customers.Tests/"]
COPY ["tests/Core.Modules.Ordering.Tests/Core.Modules.Ordering.Tests.csproj", "tests/Core.Modules.Ordering.Tests/"]
COPY ["tests/Core.Modules.Finance.Tests/Core.Modules.Finance.Tests.csproj", "tests/Core.Modules.Finance.Tests/"]
COPY ["tests/Core.Modules.Audit.Tests/Core.Modules.Audit.Tests.csproj", "tests/Core.Modules.Audit.Tests/"]
COPY ["tests/Core.Modules.Shipping.Tests/Core.Modules.Shipping.Tests.csproj", "tests/Core.Modules.Shipping.Tests/"]
COPY ["tests/Core.Modules.Invoicing.Tests/Core.Modules.Invoicing.Tests.csproj", "tests/Core.Modules.Invoicing.Tests/"]

RUN dotnet restore

# Copy all source files and publish
COPY . .
RUN dotnet publish "Core.API/Core.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage using ASP.NET Core 10
FROM mcr.microsoft.com/dotnet/aspnet:10.0@sha256:446dbac5f41166b69462c29c109999b5bfc893993c4fe112cfe4a25e953272c5 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT="Development"
ENV ASPNETCORE_HTTP_PORTS="8080"
EXPOSE 8080

ENTRYPOINT ["dotnet", "Core.API.dll"]
