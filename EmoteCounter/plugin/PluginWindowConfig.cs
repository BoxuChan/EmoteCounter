using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using System;
using System.Linq;
using System.Numerics;

namespace EmoteCounter
{
    public class PluginWindowConfig : Window, IDisposable
    {
        private string newGroupName = string.Empty;

        public PluginWindowConfig() : base("Emote Config")
        {
            IsOpen = false;

            SizeConstraints = new WindowSizeConstraints() { MinimumSize = new Vector2(100, 0), MaximumSize = new Vector2(400, 3000) };
            Flags = ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoScrollbar;
        }

        public void Dispose()
        {
        }

        private void DrawGroups() {
            var config = Service.pluginConfig;
            Service.emoteDataManager.ConditionalInitialize();

            ImGui.Separator();
            ImGui.Text("Counter Window Shows:");

            var labels = new[] { "Current Character", "Global (All Characters)" }.Concat(config.CharacterGroups.Select(x => $"Group: {x.Name}")).ToArray();
            
            var selected = config.counterScope switch {
                CounterScope.Global => 1,
                CounterScope.Group => config.CharacterGroups.FindIndex(x => x.Id == config.counterGroupId) is var i && i >= 0 ? i + 2 : 0,
                _ => 0,
            };

            if (ImGui.Combo("##counterScope", ref selected, labels, labels.Length)) {
                config.counterScope = selected == 0 ? CounterScope.Character : selected == 1 ? CounterScope.Global : CounterScope.Group;
                config.counterGroupId = selected >= 2 ? config.CharacterGroups[selected - 2].Id : string.Empty;
                config.Save();
            }

            ImGui.Separator();
            ImGui.Text("Character Groups:");
            ImGui.InputText("##newGroupName", ref newGroupName, 64);
            ImGui.SameLine();
            
            if (ImGui.Button("Add Group") && !string.IsNullOrWhiteSpace(newGroupName)) {
                config.CharacterGroups.Add(new CharacterGroup() { Name = newGroupName.Trim() });
                newGroupName = string.Empty;
                config.Save();
            }

            CharacterGroup? toDelete = null;
            foreach (var group in config.CharacterGroups) {
                ImGui.PushID(group.Id);
                if (ImGui.TreeNode($"{group.Name}###group")) {
                    var name = group.Name;
                    if (ImGui.InputText("Name", ref name, 64)) {
                        group.Name = name;
                        config.Save();
                    }

                    foreach (var owner in config.EmoteData.Where(x => x.CID != 0)) {
                        var isMember = group.CharacterIds.Contains(owner.CID);
                        if (ImGui.Checkbox($"{owner.Name}##{owner.CID}", ref isMember)) {
                            if (isMember) {
                                group.CharacterIds.Add(owner.CID);
                            } else {
                                group.CharacterIds.Remove(owner.CID);
                            }
                            config.Save();
                        }
                    }

                    if (ImGui.Button("Delete Group (Hold Ctrl)") && ImGui.GetIO().KeyCtrl) {
                        toDelete = group;
                    }

                    ImGui.TreePop();
                }
                ImGui.PopID();
            }

            if (toDelete != null)
            {
                config.CharacterGroups.Remove(toDelete);
                config.Save();
            }
        }

        public override void Draw()
        {
            bool showCounterUI = Service.pluginConfig.showCounterUI;
            bool lockCounterUI = Service.pluginConfig.lockCounterUI;
            bool collapseCounterUI = Service.pluginConfig.collapseCounterUI;
            bool hasChangesCounterUI = false;

            ImGui.Text("Counter UI:");
            hasChangesCounterUI = ImGui.Checkbox("Show emote counter on screen", ref showCounterUI) || hasChangesCounterUI;
            hasChangesCounterUI = ImGui.Checkbox("Lock counter position", ref lockCounterUI) || hasChangesCounterUI;
            hasChangesCounterUI = ImGui.Checkbox("Auto collapse counter", ref collapseCounterUI) || hasChangesCounterUI;

            if (hasChangesCounterUI)
            {
                Service.pluginConfig.showCounterUI = showCounterUI;
                Service.pluginConfig.lockCounterUI = lockCounterUI;
                Service.pluginConfig.collapseCounterUI = collapseCounterUI;

                Service.plugin.OnCounterWindowConfigChanged();
            }

            DrawGroups();

            bool showSpecialPats = Service.pluginConfig.showSpecialPats;
            bool showProgressNotify = Service.pluginConfig.showProgressNotify;
            bool showFlyText = Service.pluginConfig.showFlyText;
            bool showFlyTextNames = Service.pluginConfig.showFlyTextNames;
            bool bHasChangesRewards = false;

            ImGui.Separator();
            ImGui.Text("Rewards:");
            bHasChangesRewards = ImGui.Checkbox("Use splash screen", ref showSpecialPats) || bHasChangesRewards;
            bHasChangesRewards = ImGui.Checkbox("Use progress notify", ref showProgressNotify) || bHasChangesRewards;
            bHasChangesRewards = ImGui.Checkbox("Use fly text", ref showFlyText) || bHasChangesRewards;
            bHasChangesRewards = ImGui.Checkbox("Include names in fly text", ref showFlyTextNames) || bHasChangesRewards;

            if (bHasChangesRewards)
            {
                Service.pluginConfig.showSpecialPats = showSpecialPats;
                Service.pluginConfig.showProgressNotify = showProgressNotify;
                Service.pluginConfig.showFlyText = showFlyText;
                Service.pluginConfig.showFlyTextNames = showFlyTextNames;
            }

            bool canTrackDotes = Service.pluginConfig.canTrackDotes;
            bool canTrackHugs = Service.pluginConfig.canTrackHugs;
            bool canTrackHearts = Service.pluginConfig.canTrackHearts;
            bool canTrackFlowers = Service.pluginConfig.canTrackFlowers;
            bool bHasChangesEmotes = false;

            ImGui.Separator();
            ImGui.Text("Emotes:");
            bHasChangesEmotes = ImGui.Checkbox("Track: dote", ref canTrackDotes) || bHasChangesEmotes;
            bHasChangesEmotes = ImGui.Checkbox("Track: hug & embrace", ref canTrackHugs) || bHasChangesEmotes;
            bHasChangesEmotes = ImGui.Checkbox("Track: heart", ref canTrackHearts) || bHasChangesEmotes;
            bHasChangesEmotes = ImGui.Checkbox("Track: petals", ref canTrackFlowers) || bHasChangesEmotes;

            if (bHasChangesEmotes)
            {
                Service.pluginConfig.canTrackDotes = canTrackDotes;
                Service.pluginConfig.canTrackHugs = canTrackHugs;
                Service.pluginConfig.canTrackHearts = canTrackHearts;
                Service.pluginConfig.canTrackFlowers = canTrackFlowers;

                var doteCounter = Service.emoteCounters.Find(x => x.Name == EmoteConstants.DoteName);
                if (doteCounter != null)
                {
                    doteCounter.isActive = canTrackDotes;
                }

                var hugCounter = Service.emoteCounters.Find(x => x.Name == EmoteConstants.HugName);
                if (hugCounter != null)
                {
                    hugCounter.isActive = canTrackHugs;
                }
                
                var heartCounter = Service.emoteCounters.Find(x => x.Name == EmoteConstants.HeartName);
                if (heartCounter != null)
                {
                    heartCounter.isActive = canTrackHearts;
                }
                
                var flowerCounter = Service.emoteCounters.Find(x => x.Name == EmoteConstants.FlowerName);
                if (flowerCounter != null)
                {
                    flowerCounter.isActive = canTrackFlowers;
                }
            }

            if (hasChangesCounterUI || bHasChangesRewards || bHasChangesEmotes)
            {
                Service.pluginConfig.Save();
            }
        }
    }
}
