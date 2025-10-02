# ===== Build =====
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 1) Copiar SOLO los csproj (cache eficiente) usando rutas reales
COPY Api/Api/Api.csproj Api/Api/
COPY Api/Api_Bi/Api_Bi.csproj Api/Api_Bi/
COPY Api/Core/Core.csproj Api/Core/

# 2) Restaurar dependencias
RUN dotnet restore Api/Api/Api.csproj

# 3) Copiar el resto del repo
COPY . .

# 4) Publicar la API
WORKDIR /src/Api/Api
RUN dotnet publish Api.csproj -c Release -o /app /p:UseAppHost=false

# ===== Runtime =====
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# La DLL se llama como tu csproj: Api.dll
ENTRYPOINT ["dotnet", "Api.dll"]

