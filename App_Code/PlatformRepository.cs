using System;
using System.IO;
using System.Web;
using System.Web.Hosting;

namespace VirtualTvPlatform
{
    public static class PlatformRepository
    {
        private static readonly object SyncRoot = new object();
        private static PlatformState _state;

        public static void Initialize()
        {
            lock (SyncRoot)
            {
                EnsureLoaded();
            }
        }

        public static PlatformState GetStateClone()
        {
            lock (SyncRoot)
            {
                EnsureLoaded();
                return Clone(_state);
            }
        }

        public static T Update<T>(Func<PlatformState, T> updateAction)
        {
            lock (SyncRoot)
            {
                EnsureLoaded();
                var result = updateAction(_state);
                _state.LastUpdatedUtc = DateTime.UtcNow;
                SaveLocked();
                return result;
            }
        }

        public static void Update(Action<PlatformState> updateAction)
        {
            Update(delegate(PlatformState state)
            {
                updateAction(state);
                return true;
            });
        }

        private static void EnsureLoaded()
        {
            if (_state != null)
            {
                return;
            }

            var path = GetStatePath();
            if (File.Exists(path))
            {
                var json = File.ReadAllText(path);
                _state = JsonUtil.Deserialize<PlatformState>(json);
            }
            else
            {
                _state = SeedData.Create();
                SaveLocked();
            }
        }

        private static void SaveLocked()
        {
            var path = GetStatePath();
            var directory = Path.GetDirectoryName(path);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(path, JsonUtil.Serialize(_state));
        }

        private static PlatformState Clone(PlatformState state)
        {
            return JsonUtil.Deserialize<PlatformState>(JsonUtil.Serialize(state));
        }

        private static string GetStatePath()
        {
            if (HttpContext.Current != null)
            {
                return HttpContext.Current.Server.MapPath("~/App_Data/platform-state.json");
            }

            var path = HostingEnvironment.MapPath("~/App_Data/platform-state.json");
            if (String.IsNullOrEmpty(path))
            {
                throw new InvalidOperationException("Unable to resolve App_Data path.");
            }

            return path;
        }
    }
}
