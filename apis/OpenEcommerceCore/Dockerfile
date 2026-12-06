# Build stage using .NET 10 SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0@sha256:cf3f65c82e25016f002204a1940137934f5a368b4fa7084b6b744b08a4832eff AS build
WORKDIR /src

# Copy project files for layer caching (repo root build context)
COPY ["apis/OpenEcommerceCore/Core.API/Core.API.csproj", "apis/OpenEcommerceCore/Core.API/"]
COPY ["apis/OpenEcommerceCore/modules/Core.Modules.Shared/Core.Modules.Shared.csproj", "apis/OpenEcommerceCore/modules/Core.Modules.Shared/"]
COPY ["apis/OpenEcommerceCore/modules/Core.Modules.UserAccess/Core.Modules.UserAccess.csproj", "apis/OpenEcommerceCore/modules/Core.Modules.UserAccess/"]
COPY ["apis/OpenEcommerceCore/modules/Core.Modules.Stock/Core.Modules.Stock.csproj", "apis/OpenEcommerceCore/modules/Core.Modules.Stock/"]
COPY ["apis/OpenEcommerceCore/modules/Core.Modules.HumanResources/Core.Modules.HumanResources.csproj", "apis/OpenEcommerceCore/modules/Core.Modules.HumanResources/"]
COPY ["apis/OpenEcommerceCore/modules/Core.Modules.Customers/Core.Modules.Customers.csproj", "apis/OpenEcommerceCore/modules/Core.Modules.Customers/"]
COPY ["apis/OpenEcommerceCore/modules/Core.Modules.Ordering/Core.Modules.Ordering.csproj", "apis/OpenEcommerceCore/modules/Core.Modules.Ordering/"]
COPY ["apis/OpenEcommerceCore/modules/Core.Modules.Finance/Core.Modules.Finance.csproj", "apis/OpenEcommerceCore/modules/Core.Modules.Finance/"]
COPY ["apis/OpenEcommerceCore/modules/Core.Modules.Audit/Core.Modules.Audit.csproj", "apis/OpenEcommerceCore/modules/Core.Modules.Audit/"]
COPY ["apis/OpenEcommerceCore/modules/Core.Modules.Shipping/Core.Modules.Shipping.csproj", "apis/OpenEcommerceCore/modules/Core.Modules.Shipping/"]
COPY ["apis/OpenEcommerceCore/modules/Core.Modules.Invoicing/Core.Modules.Invoicing.csproj", "apis/OpenEcommerceCore/modules/Core.Modules.Invoicing/"]
COPY ["services/scenario-doubles/ScenarioControl/ScenarioControl.csproj", "services/scenario-doubles/ScenarioControl/"]

RUN dotnet restore "apis/OpenEcommerceCore/Core.API/Core.API.csproj"

# Copy source files and publish
COPY apis/OpenEcommerceCore/ apis/OpenEcommerceCore/
COPY services/scenario-doubles/ScenarioControl/ services/scenario-doubles/ScenarioControl/
RUN dotnet publish "apis/OpenEcommerceCore/Core.API/Core.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage using ASP.NET Core 10
FROM mcr.microsoft.com/dotnet/aspnet:10.0@sha256:446dbac5f41166b69462c29c109999b5bfc893993c4fe112cfe4a25e953272c5 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT="Development"
ENV ASPNETCORE_HTTP_PORTS="8080"
EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "Core.API.dll"]
