# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 1. نسخ ملف الـ csproj فقط وعمل Restore للاعتماديات للاستفادة من الـ Layer Caching
COPY ["StudentsApp.csproj", "./"]
RUN dotnet restore "StudentsApp.csproj"

# 2. نسخ بقية كود المشروع وعمل Build
COPY . .
RUN dotnet build "StudentsApp.csproj" -c Release -o /app/build

# 3. عمل Publish للمشروع لإنتاج ملفات التشغيل النهائية
RUN dotnet publish "StudentsApp.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime Environment (حاوية التشغيل الصغيرة)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# .NET 8 يستمع افتراضياً على بورت 8080 داخل الحاوية
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "StudentsApp.dll"]