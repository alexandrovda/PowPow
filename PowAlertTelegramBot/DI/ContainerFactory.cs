using Autofac;
using Core.Domain;
using Core.Storage;
using Infrastructure;
using log4net;
using PowAlertTelegramBot.Handlers;
using PowAlertTelegramBot.Providers;
using PowAlertTelegramBot.Services;
using Telegram.Bot;

namespace PowAlertTelegramBot.DI
{
    public static class ContainerFactory //todo unit test
    {
        private static readonly ILog Log = LogManager.GetLogger("PowAlertTelegramBot");
        public static IContainer ConfigureContainer()
        {
            var builder = new ContainerBuilder();
            
            var settingsProvider = new SettingsProvider("settings.json", "secrets.json");
            var secrets = settingsProvider.GetSecrets();
            var settings = settingsProvider.GetSettings();

            builder.RegisterInstance(secrets);
            builder.RegisterInstance(settings);

            builder.RegisterInstance(Log);

            builder.RegisterInstance(new TelegramBotClient(secrets.Telegram!.Token!)).As<ITelegramBotClient>();

            builder.RegisterInstance<IWeatherStorage>(new MongoWeatherStorage(secrets.Mongo.ConnectionString, settings.Mongo.DataBaseName));
            builder.RegisterInstance(new MongoStorage<Location>(secrets.Mongo.ConnectionString, settings.Mongo.DataBaseName));
            builder.RegisterInstance(new MongoStorage<User>(secrets.Mongo.ConnectionString, settings.Mongo.DataBaseName));
            builder.RegisterInstance(new MongoStorage<ForecastUrlTemplate>(secrets.Mongo.ConnectionString, settings.Mongo.DataBaseName));
            builder.RegisterType<PowderDayMessageProvider>().As<IPowderDayMessageProvider>();
            builder.RegisterType<LocationDescriptionProvider>();
            builder.RegisterType<ForecastSiteLinkProvider>();
            builder.RegisterType<UserManager>();

            builder.RegisterType<UpdateHandler>();
            builder.RegisterType<ErrorHandler>();
           
            builder.RegisterType<MessageService>();
            builder.RegisterType<NotificationService>();
            
            builder.RegisterType<PowderBotService>();
            
            return builder.Build();
        }
    }
}