using Autofac;
using Domain.Storage;
using Infrastructure;
using log4net;
using PowAlertTelegramBot.Handlers;
using PowAlertTelegramBot.Services;

namespace PowAlertTelegramBot.DI
{
    public class ContainerFactory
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

            builder.RegisterInstance<IWeatherStorage>(new MongoWeatherStorage(secrets.Mongo.ConnectionString, settings.Mongo.DataBaseName));
            builder.RegisterType<PowderDayMessageProvider>();
            builder.RegisterType<LocationDescriptionProvider>();

            builder.RegisterType<UpdateHandler>();
            builder.RegisterType<ErrorHandler>();
            
            return builder.Build();
        }
    }
}