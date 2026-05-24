# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 1. نسخ وعمل Restore للمشروع الثاني
COPY ["GradesApp.csproj", "./"]
RUN dotnet restore "GradesApp.csproj"

# 2. نسخ كود مشروع الدرجات وعمل Build
COPY . .
RUN dotnet build "GradesApp.csproj" -c Release -o /app/build

# 3. عمل Publish
RUN dotnet publish "GradesApp.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime Environment
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# التوجيه لتشغيل كلاس مشروع الدرجات
ENTRYPOINT ["dotnet", "GradesApp.dll"]