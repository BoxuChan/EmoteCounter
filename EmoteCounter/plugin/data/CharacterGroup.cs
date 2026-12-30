using System;
using System.Collections.Generic;

namespace EmoteCounter
{
    public enum CounterScope
    {
        Character,
        Group,
        Global
    }

    [Serializable]
    public class CharacterGroup
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public HashSet<ulong> CharacterIds { get; set; } = new();
    }
}
