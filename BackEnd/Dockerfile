FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY BackEnd/BackEnd.csproj BackEnd/
RUN dotnet restore BackEnd/BackEnd.csproj

COPY BackEnd/ BackEnd/
WORKDIR /src/BackEnd
RUN dotnet publish BackEnd.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BackEnd.dll"]
