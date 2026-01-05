# Build stage
FROM mcr.microsoft.com/dotnet/nightly/sdk:10.0-preview AS build
WORKDIR /src

# Copy solution file
COPY StrukPaymentGateway/StrukPaymentGateway.sln ./

# Copy project files
COPY StrukPaymentGateway/src/StrukPaymentGateway/StrukPaymentGateway.API/*.csproj ./src/StrukPaymentGateway/StrukPaymentGateway.API/
COPY StrukPaymentGateway/src/StrukPaymentGateway/StrukPaymentGateway.Application/*.csproj ./src/StrukPaymentGateway/StrukPaymentGateway.Application/
COPY StrukPaymentGateway/src/StrukPaymentGateway/StrukPaymentGateway.Domain/*.csproj ./src/StrukPaymentGateway/StrukPaymentGateway.Domain/

# Restore dependencies
RUN dotnet restore

# Copy everything else
COPY StrukPaymentGateway/src/StrukPaymentGateway/ ./src/StrukPaymentGateway/

# Build
WORKDIR /src/src/StrukPaymentGateway/StrukPaymentGateway.API
RUN dotnet build -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/nightly/aspnet:10.0-preview AS final
WORKDIR /app

# Create logs directory
RUN mkdir -p logs

COPY --from=publish /app/publish .

# Expose ports
EXPOSE 7222 7223

# Set environment variables
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "StrukPaymentGateway.API.dll"]
