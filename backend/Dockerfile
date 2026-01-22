# Stage 1: Build using .NET 10 SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj และ restore
COPY *.csproj ./
RUN dotnet restore

# Copy source code และ Publish
COPY . .
RUN dotnet publish -c Release -o /app/publish

# Stage 2: Runtime using .NET 10 ASP.NET Core Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "YourProjectName.dll"]
# ⚠️ อย่าลืมแก้ "YourProjectName.dll" เป็นชื่อไฟล์ dll ของคุณนะครับ