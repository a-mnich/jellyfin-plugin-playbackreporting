using Jellyfin.Plugin.PlaybackReporting.Data;
using MediaBrowser.Controller.Configuration;
using MediaBrowser.Model.IO;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.PlaybackReporting
{
    public static class ActivityRepositoryFactory
    {
        public static ActivityRepository Create(ILoggerFactory loggerFactory, IServerConfigurationManager config, IFileSystem fileSystem, bool initialize = true)
        {
            var repositoryLogger = loggerFactory.CreateLogger<ActivityRepository>();
            var repository = new ActivityRepository(repositoryLogger, config.ApplicationPaths, fileSystem);
            if (initialize)
            {
                repository.Initialize();
            }

            return repository;
        }
    }
}
