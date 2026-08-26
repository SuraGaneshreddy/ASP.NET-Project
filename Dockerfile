FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore SkillBridge.sln && dotnet publish SkillBridge.Web/SkillBridge.Web.csproj -c Release -o /app --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
RUN adduser --disabled-password --gecos "" appuser && mkdir -p /app/App_Data/resumes && chown -R appuser /app
COPY --from=build /app .
USER appuser
ENV ASPNETCORE_URLS=http://+:8080 ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["dotnet","SkillBridge.Web.dll"]