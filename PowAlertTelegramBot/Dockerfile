# https://hub.docker.com/_/microsoft-dotnet
FROM mcr.microsoft.com/dotnet/sdk:6.0@sha256:6e46140415bc763fe4dd78b0857f7f11a9503c64c68279a46186d0c6db5e6040 AS build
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
FROM mcr.microsoft.com/dotnet/aspnet:6.0.36@sha256:e70c493f8af7f95bf459cb2b15c7e7a6173228929c2b7a9a6836b19377890e78
WORKDIR /app
COPY --from=build /app ./
# Set the locale
ENV LANGUAGE en_RU.UTF-8
ENV LANG en_RU.UTF-8
ENV LC_ALL en_RU.UTF-8

ENV TZ Asia/Yekaterinburg
ENTRYPOINT ["dotnet", "PowAlertTelegramBot.dll"]
