FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY PhotographyWeb/PhotographyWeb.csproj PhotographyWeb/
RUN dotnet restore PhotographyWeb/PhotographyWeb.csproj

COPY PhotographyWeb/ PhotographyWeb/
WORKDIR /src/PhotographyWeb

RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 10000

CMD ["sh", "-c", "exec dotnet PhotographyWeb.dll --urls http://0.0.0.0:${PORT:-10000}"]