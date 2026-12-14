# syntax=docker/dockerfile:experimental

# https://www.youtube.com/watch?v=yQtgY4VG3kM

# Giai đoạn 1: Build project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src
COPY WebApplication1/WebApplication1.csproj ./WebApplication1/
RUN dotnet restore WebApplication1/WebApplication1.csproj

# Đưa mã nguồn vào container để biên dịch
WORKDIR /src/WebApplication1
COPY WebApplication1/ ./
RUN dotnet build WebApplication1.csproj -c Release -o /app/build

# stage 2: Publish Stage
FROM build as publish
RUN dotnet publish 'WebApplication1.csproj' -c Release -o /app/publish

# Giai đoạn 2: Chạy ứng dụng
FROM mcr.microsoft.com/dotnet/aspnet:10.0
ENV ASPNETCORE_HTTP_PORTS=5001
EXPOSE 5001
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WebApplication1.dll"]
