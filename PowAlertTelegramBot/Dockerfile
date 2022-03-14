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
RUN apt-get -y install locales
RUN sed -i '/en_RU.UTF-8/s/^# //g' /etc/locale.gen && \
    locale-gen
ENV LANG en_RU.UTF-8  
ENV LANGUAGE en_RU:en  
ENV LC_ALL en_RU.UTF-8  

ENV TZ Asia/Yekaterinburg
ENTRYPOINT ["dotnet", "PowAlertTelegramBot.dll"]
