# Estágio de build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["LMOrders.Api/*.csproj", "LMOrders.Api/"]
COPY ["LMOrders.Application/*.csproj", "LMOrders.Application/"]
COPY ["LMOrders.Domain/*.csproj", "LMOrders.Domain/"]
COPY ["LMOrders.Infrastructure/*.csproj", "LMOrders.Infrastructure/"]
RUN dotnet restore "LMOrders.Api/LMOrders.Api.csproj"

COPY . .
WORKDIR "/src/LMOrders.Api"
RUN dotnet build "LMOrders.Api.csproj" -c Release -o /app/build

# Estágio de publicação
FROM build AS publish
RUN dotnet publish "LMOrders.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Estágio final
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "LMOrders.Api.dll"]