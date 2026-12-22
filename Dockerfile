# Build stage: restore, compile, and publish the web project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY MaddysStore.Web/MaddysStore.Web.csproj MaddysStore.Web/
RUN dotnet restore MaddysStore.Web/MaddysStore.Web.csproj
COPY MaddysStore.Web/ MaddysStore.Web/
RUN dotnet publish MaddysStore.Web/MaddysStore.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage: small image with only the ASP.NET Core runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["dotnet", "MaddysStore.Web.dll"]
