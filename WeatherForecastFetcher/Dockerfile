# https://hub.docker.com/_/microsoft-dotnet
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /source

# copy csproj and restore as distinct layers
COPY *.sln .
COPY Domain/*.csproj ./Domain/
RUN dotnet restore ./Domain/Domain.csproj
COPY Infrastructure/*.csproj ./Infrastructure/
RUN dotnet restore ./Infrastructure/Infrastructure.csproj

COPY WeatherForecastFetcher/*.csproj ./WeatherForecastFetcher/
RUN dotnet restore ./WeatherForecastFetcher/WeatherForecastFetcher.csproj

# copy everything else and build app
COPY ./ .
RUN echo "{}" > secrets.json
WORKDIR /source/WeatherForecastFetcher
RUN dotnet publish --runtime=linux-x64 -c release -o /app --no-restore

# final stage/image
FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
COPY --from=build /app ./
ENV TZ Asia/Yekaterinburg
ENTRYPOINT ["dotnet", "WeatherForecastFetcher.dll"]
