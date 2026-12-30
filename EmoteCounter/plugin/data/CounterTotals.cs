using System.Linq;

namespace EmoteCounter
{
    internal static class CounterTotals
    {
        public static CharacterGroup? FindGroup(string groupId) => Service.pluginConfig.CharacterGroups.Find(x => x.Id == groupId);

        public static long Global(string counterName) => Service.pluginConfig.EmoteData
            .Sum(owner => ValueOf(owner, counterName));

        // -1 means the group doesn't exist
        public static long Group(string groupId, string counterName)
        {
            var group = FindGroup(groupId);
            if (group == null)
            {
                return -1;
            }

            return Service.pluginConfig.EmoteData
                .Where(owner => group.CharacterIds.Contains(owner.CID))
                .Sum(owner => ValueOf(owner, counterName));
        }

        // value shown in the counter window, falls back to the character if the group was deleted
        public static uint Displayed(EmoteCounter counter)
        {
            var total = Service.pluginConfig.counterScope switch
            {
                CounterScope.Global => Global(counter.Name),
                CounterScope.Group => Group(Service.pluginConfig.counterGroupId, counter.Name),
                _ => -1,
            };

            return total < 0 ? counter.Value : (uint)total;
        }

        private static long ValueOf(EmoteOwnerDB owner, string counterName) =>
            owner.Counters.Where(x => x.Name == counterName).Sum(x => (long)x.Value);
    }
}
