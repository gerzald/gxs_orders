FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY gxs.core/ gxs.core/
COPY gxs_orders.Api/ gxs_orders.Api/
RUN dotnet publish gxs_orders.Api/gxs_orders.Api.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "gxs_orders.Api.dll"]
