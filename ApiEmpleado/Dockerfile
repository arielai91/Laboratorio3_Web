FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 5001
ENV ASPNETCORE_URLS=http://0.0.0.0:5001

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ApiEmpleado/ApiEmpleado.csproj ApiEmpleado/
RUN dotnet restore ApiEmpleado/ApiEmpleado.csproj
COPY ApiEmpleado/. ApiEmpleado/
WORKDIR /src/ApiEmpleado
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ApiEmpleado.dll"]
