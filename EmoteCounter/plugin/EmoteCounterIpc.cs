using Dalamud.Plugin.Ipc;
using Newtonsoft.Json;
using System;
using System.Linq;

namespace EmoteCounter
{
    // Lets other plugins (EmoteCounterHonorific) read groups and totals
    internal class EmoteCounterIpc : IDisposable
    {
        private readonly ICallGateProvider<string> getGroups;
        private readonly ICallGateProvider<string, long> getGlobalTotal;
        private readonly ICallGateProvider<string, string, long> getGroupTotal;

        public EmoteCounterIpc()
        {
            getGroups = Service.pluginInterface.GetIpcProvider<string>("EmoteCounter.GetGroups");
            getGroups.RegisterFunc(() => JsonConvert.SerializeObject(Service.pluginConfig.CharacterGroups.Select(x => new { x.Id, x.Name })));

            getGlobalTotal = Service.pluginInterface.GetIpcProvider<string, long>("EmoteCounter.GetGlobalTotal");
            getGlobalTotal.RegisterFunc(CounterTotals.Global);

            getGroupTotal = Service.pluginInterface.GetIpcProvider<string, string, long>("EmoteCounter.GetGroupTotal");
            getGroupTotal.RegisterFunc(CounterTotals.Group);
        }

        public void Dispose()
        {
            getGroups.UnregisterFunc();
            getGlobalTotal.UnregisterFunc();
            getGroupTotal.UnregisterFunc();
        }
    }
}
