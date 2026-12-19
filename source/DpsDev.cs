using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace GrabbySlappy;

// /slappy dps dev: the DPS tests, out of the settings - drips, floods, the stringy drip, a copy of you to aim at.
public sealed partial class Plugin {
    private DpsDevWindow dpsDevWindow = null!;

    private sealed class DpsDevWindow : Window {
        private readonly Plugin plugin;

        public DpsDevWindow(Plugin plugin) : base("DPS 开发###GrabbySlappyDpsDev", ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.AlwaysAutoResize) {
            this.plugin = plugin;
        }

        /// <summary>A fluid's aim (up / down) and power - under its row.</summary>
        private void FluidSliders(string id, ref float aim, ref float side, ref float power) {
            ImGui.SetCursorPosX(110);
            ImGui.SetNextItemWidth(110);
            var changed = ImGui.SliderFloat($"上 / 下##{id}aim", ref aim, -60f, 60f, "%.0f\u00b0");
            if(ImGui.IsItemClicked(ImGuiMouseButton.Right)) { aim = 0f; changed = true; }
            ImGui.SameLine();
            ImGui.SetNextItemWidth(110);
            changed |= ImGui.SliderFloat($"左 / 右##{id}side", ref side, -60f, 60f, "%.0f\u00b0");
            if(ImGui.IsItemClicked(ImGuiMouseButton.Right)) { side = 0f; changed = true; }
            ImGui.SameLine();
            ImGui.SetNextItemWidth(120);
            changed |= ImGui.SliderFloat($"力度##{id}power", ref power, 0.3f, 2.5f, "%.2f");
            if(ImGui.IsItemClicked(ImGuiMouseButton.Right)) { power = 1f; changed = true; }
            if(ImGui.IsItemDeactivatedAfterEdit() || changed && !ImGui.IsAnyItemActive()) plugin.Save();
        }

        public override void Draw() {
            var p = plugin;
            // (drips out of a spot - on your screen only)
            ImGui.AlignTextToFramePadding();
            ImGui.TextUnformatted("滴落");
            ImGui.SameLine(110);
            if(ImGui.Button("阴道##driptest")) p.DripTestStart(0);
            ImGui.SameLine();
            if(ImGui.Button("后穴##driptest")) p.DripTestStart(1);
            ImGui.SameLine();
            ImGui.Checkbox("保持滴落##driptest", ref p.dripLoop);
            if(p.DripTestBusy) { ImGui.SameLine(); if(ImGui.Button("停止##driptest")) p.DripTestStop(); }
            // (a flood: pushed out of a hole)
            ImGui.BeginDisabled(p.ClimaxOn);
            ImGui.AlignTextToFramePadding();
            ImGui.TextUnformatted("洪流");
            ImGui.SameLine(110);
            if(ImGui.Button("私处##flood") && !p.FloodStart(0)) Say("[Slappy & Grabby] 请先设置小穴的洞（配置洞）");
            ImGui.SameLine();
            if(ImGui.Button("臀部##flood") && !p.FloodStart(1)) Say("[Slappy & Grabby] 请先设置肛门的洞（配置洞）");
            ImGui.AlignTextToFramePadding();
            ImGui.TextUnformatted("极限喷涌");
            ImGui.SameLine(110);
            if(ImGui.Button("私处##floodx") && !p.FloodStart(0, true)) Say("[Slappy & Grabby] 请先设置小穴的洞（配置洞）");
            ImGui.SameLine();
            if(ImGui.Button("臀部##floodx") && !p.FloodStart(1, true)) Say("[Slappy & Grabby] 请先设置肛门的洞（配置洞）");
            ImGui.EndDisabled();
            // (the stringy drip)
            ImGui.AlignTextToFramePadding();
            ImGui.TextUnformatted("丝状滴落");
            ImGui.SameLine(110);
            if(ImGui.Button("阴道##stringdrip")) p.StringDripStart(0);
            ImGui.SameLine();
            if(ImGui.Button("后穴##stringdrip")) p.StringDripStart(1);
            ImGui.SameLine();
            ImGui.Checkbox("继续##stringdrip", ref p.stringLoop);
            if(p.StringDripOn) { ImGui.SameLine(); if(ImGui.Button("停止##stringdrip")) p.StringDripStop(); }
            // (the new fluids: squirting out of the pussy, milk out of both nipples)
            ImGui.AlignTextToFramePadding();
            ImGui.TextUnformatted("喷液");
            ImGui.SameLine(110);
            if(ImGui.Button("开始##squirt") && !p.SquirtStart()) Say("[Slappy & Grabby] 请先设置小穴的洞（配置洞）");
            ImGui.SameLine();
            ImGui.Checkbox("继续##squirt", ref p.squirtLoop);
            ImGui.SameLine();
            if(ImGui.Button(p.fluidPicking == 1 ? "选择中…##squirtpick" : "选择位置##squirtpick")) p.fluidPicking = p.fluidPicking == 1 ? 0 : 1;
            if(ImGui.IsItemHovered()) ImGui.SetTooltip("点击自己身上液体喷出的位置。未选择：私处的洞（配置洞）。");
            if(p.mainConfig.SquirtSpotSet) { ImGui.SameLine(); if(ImGui.Button("清除##squirtpick")) { p.mainConfig.SquirtSpotSet = false; p.Save(); } }
            FluidSliders("squirt", ref p.mainConfig.SquirtAim, ref p.mainConfig.SquirtAimSide, ref p.mainConfig.SquirtPower);
            ImGui.AlignTextToFramePadding();
            ImGui.TextUnformatted("泌乳");
            ImGui.SameLine(110);
            if(ImGui.Button("开始##milk")) p.MilkStart();
            ImGui.SameLine();
            ImGui.Checkbox("继续##milk", ref p.milkLoop);
            ImGui.SameLine();
            if(ImGui.Button(p.fluidPicking == 2 ? "选择中…##milkpick" : "选择位置##milkpick")) p.fluidPicking = p.fluidPicking == 2 ? 0 : 2;
            if(ImGui.IsItemHovered()) ImGui.SetTooltip("点击一个乳头 —— 另一侧胸部会使用相同位置。未选择：乳尖。");
            if(p.mainConfig.MilkSpotSet) { ImGui.SameLine(); if(ImGui.Button("清除##milkpick")) { p.mainConfig.MilkSpotSet = false; p.Save(); } }
            FluidSliders("milk", ref p.mainConfig.MilkAim, ref p.mainConfig.MilkAimSide, ref p.mainConfig.MilkPower);
            p.DrawFluidSpots();
            if(p.SquirtBusy || p.MilkBusy) { ImGui.SameLine(); if(ImGui.Button("停止##fluids")) p.FluidStop(); }
            ImGui.TextDisabled("仅在你的画面上。");
            // (a copy of you to aim at - standing, or lying on its back or front)
            ImGui.Separator();
            ImGui.AlignTextToFramePadding();
            ImGui.TextUnformatted("测试复制体");
            ImGui.SameLine(110);
            if(p.testClone == 0) { if(ImGui.Button("复制一个我##cumclone")) p.SpawnTestClone(); }
            else {
                if(ImGui.Button("再放一次在这里##cumclone")) p.PlaceTestClone();
                ImGui.SameLine();
                if(ImGui.Button("移除##cumclone")) p.RemoveTestClone();
            }
            ImGui.SetNextItemWidth(220);
            ImGui.Combo("躺姿##cumclone", ref p.TestCloneLying, TestCloneLyings, TestCloneLyings.Length);
            ImGui.SetNextItemWidth(220);
            if(ImGui.SliderFloat("多远##cumclone", ref p.TestCloneDistance, 0.3f, 2.5f, "%.1f m")) p.PlaceTestClone();
            ImGui.TextDisabled("仅在你的画面上。射出的东西会落在它身上，也落在你身上。");
        }
    }
}
