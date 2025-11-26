# multi-stage build
# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

# restore
WORKDIR /src
COPY ["ubisoft.web.api.csproj", "ubisoft.web.api/"]
RUN dotnet restore "ubisoft.web.api/ubisoft.web.api.csproj"
COPY . "ubisoft.web.api/"

# build
WORKDIR "/src/ubisoft.web.api"
RUN dotnet build "ubisoft.web.api.csproj" -c Release -o /app/build

# Stage 2: Publish the application
FROM build AS publish
RUN dotnet publish "ubisoft.web.api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Create the final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Copy the certificate
RUN mkdir -p /app/certificates
COPY ["Certificates/aspnetapp.pfx", "/app/certificates/"]

ENTRYPOINT ["dotnet", "ubisoft.web.api.dll"]