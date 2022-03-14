# https://hub.docker.com/_/microsoft-dotnet
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /source

# copy csproj and restore as distinct layers
COPY *.sln .
COPY Core/*.csproj ./Core/
RUN dotnet restore ./Core/Core.csproj
COPY Infrastructure/*.csproj ./Infrastructure/
RUN dotnet restore ./Infrastructure/Infrastructure.csproj

COPY PowAlertTelegramBot/*.csproj ./PowAlertTelegramBot/
RUN dotnet restore ./PowAlertTelegramBot/PowAlertTelegramBot.csproj

# copy everything else and build app
COPY ./ .
RUN echo "{}" > secrets.json
WORKDIR /source/PowAlertTelegramBot
RUN dotnet publish --runtime=linux-x64 -c release -o /app --no-restore

# final stage/image
FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
COPY --from=build /app ./
# Set the locale
RUN apt-get update
RUN apt-get upgrade -y
RUN apt-get install -y language-pack-ru
ENV LANGUAGE ru_RU.UTF-8
ENV LANG ru_RU.UTF-8
ENV LC_ALL ru_RU.UTF-8
RUN locale-gen ru_RU.UTF-8 && dpkg-reconfigure locales

ENV TZ Asia/Yekaterinburg
ENTRYPOINT ["dotnet", "PowAlertTelegramBot.dll"]
