FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY backend/AltLearning.Api/AltLearning.Api.csproj backend/AltLearning.Api/
RUN dotnet restore backend/AltLearning.Api/AltLearning.Api.csproj

COPY backend/AltLearning.Api/ backend/AltLearning.Api/
RUN dotnet publish backend/AltLearning.Api/AltLearning.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "AltLearning.Api.dll"]
