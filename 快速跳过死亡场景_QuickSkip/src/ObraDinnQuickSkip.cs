using System;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace ObraDinnQuickSkip
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.custom.obradinn.quickskip";
        public const string PluginName = "Quick Skip (2nd Playthrough)";
        public const string PluginVersion = "1.0.0";

        internal static ManualLogSource Log;

        internal static ConfigEntry<bool> CfgEnabled;
        internal static ConfigEntry<bool> CfgAlwaysAllowSkipDialog;
        internal static ConfigEntry<bool> CfgAutoSkipDialog;
        internal static ConfigEntry<bool> CfgSkipWaitAndBookReveal;
        internal static ConfigEntry<bool> CfgPlayDoorOpenSound;

        private Harmony _harmony;

        private void Awake()
        {
            Log = Logger;

            CfgEnabled = Config.Bind("General", "Enabled", true,
                "是否启用二周目快速跳过 Mod / Enable Quick Skip mod.");

            CfgAlwaysAllowSkipDialog = Config.Bind("Dialog", "AlwaysAllowSkipDialog", true,
                "允许在任意一次（包括第一次）进入死亡场景时按跳过键跳过黑屏音频播放");

            CfgAutoSkipDialog = Config.Bind("Dialog", "AutoSkipDialog", false,
                "无需按键，进入死亡场景后自动跳过黑屏音频播放（默认关闭，设为 true 开启全自动跳过）");

            CfgSkipWaitAndBookReveal = Config.Bind("Memory", "SkipFirstVisitWaitAndBookReveal", true,
                "跳过首次进入死亡场景的强制等待时间与写日志动画：立即解锁日志页、立即开门回现实或允许怀表直接追踪下一个死者");

            CfgPlayDoorOpenSound = Config.Bind("Memory", "PlayDoorOpenSound", true,
                "立即开门时播放开门音效提示");

            _harmony = new Harmony(PluginGuid);
            _harmony.PatchAll(typeof(CanSkipDialogPatch));
            _harmony.PatchAll(typeof(CheckSkipDialogPatch));
            _harmony.PatchAll(typeof(MomentUpdatePatch));

            Log.LogInfo(PluginName + " " + PluginVersion + " loaded!");
        }

        private void OnDestroy()
        {
            if (_harmony != null)
            {
                _harmony.UnpatchSelf();
            }
        }

        /// <summary>
        /// Always allow skipping death scene dialog (even on the very first visit).
        /// Also causes the in-game "Skip" prompt to appear on first visit.
        /// </summary>
        [HarmonyPatch(typeof(MomentLogic), "get_canSkipDialog")]
        internal static class CanSkipDialogPatch
        {
            [HarmonyPostfix]
            private static void Postfix(ref bool __result)
            {
                if (CfgEnabled != null && CfgEnabled.Value &&
                    CfgAlwaysAllowSkipDialog != null && CfgAlwaysAllowSkipDialog.Value)
                {
                    __result = true;
                }
            }
        }

        /// <summary>
        /// Optional: automatically skip black-screen dialog without pressing any key.
        /// </summary>
        [HarmonyPatch(typeof(MomentLogic), "CheckSkipDialog")]
        internal static class CheckSkipDialogPatch
        {
            private static readonly FieldInfo WantSkipDialogField = AccessTools.Field(typeof(MomentLogic), "wantSkipDialog");

            [HarmonyPostfix]
            private static void Postfix(MomentLogic __instance, ref bool __result)
            {
                if (CfgEnabled == null || !CfgEnabled.Value ||
                    CfgAutoSkipDialog == null || !CfgAutoSkipDialog.Value)
                {
                    return;
                }

                if (__instance == null)
                {
                    return;
                }

                if (WantSkipDialogField != null)
                {
                    WantSkipDialogField.SetValue(__instance, true);
                }
                __result = true;
            }
        }

        /// <summary>
        /// On first visit to a memory, as soon as the 3D scene begins (State.Music = 10):
        /// 1. Properly record the visit & unlock the moment/chapter pages in SaveData (identical to Book.RevealNewPages).
        /// 2. Mark haveVisitedMoment = true so the forced ~60s wait and slow book-writing animation are skipped,
        ///    and pocket-watch corpse hunting (canHunt) becomes immediately available if a chained corpse exists.
        /// 3. If no chained corpse exists in this memory, open the exit door immediately.
        /// 4. Persist SaveData immediately so progress and achievements remain 100% intact.
        /// </summary>
        [HarmonyPatch(typeof(MomentLogic), "Update")]
        internal static class MomentUpdatePatch
        {
            private static readonly Type StateType = AccessTools.Inner(typeof(MomentLogic), "State");
            private static readonly object StateMusic = StateType != null ? Enum.ToObject(StateType, 10) : null;
            private static readonly MethodInfo IsInStateMethod = AccessTools.Method(typeof(MomentLogic), "IsInState", null, null);
            private static readonly FieldInfo HaveVisitedField = AccessTools.Field(typeof(MomentLogic), "haveVisitedMoment");
            private static readonly MethodInfo AddVisitCountMethod = AccessTools.Method(typeof(MomentLogic), "AddVisitCountToSaveData", null, null);

            [HarmonyPostfix]
            private static void Postfix(MomentLogic __instance)
            {
                if (CfgEnabled == null || !CfgEnabled.Value ||
                    CfgSkipWaitAndBookReveal == null || !CfgSkipWaitAndBookReveal.Value)
                {
                    return;
                }

                if (__instance == null || string.IsNullOrEmpty(__instance.id))
                {
                    return;
                }

                if (HaveVisitedField == null || IsInStateMethod == null || StateMusic == null)
                {
                    return;
                }

                try
                {
                    // Fast path: already visited or already instant-unlocked
                    if ((bool)HaveVisitedField.GetValue(__instance))
                    {
                        return;
                    }

                    // Wait until black-screen dialog finishes/skips and we enter State.Music (10)
                    bool inMusic = (bool)IsInStateMethod.Invoke(__instance, new object[] { StateMusic });
                    if (!inMusic)
                    {
                        return;
                    }

                    // 1. Record visitCount & update zone completion (exact same call as RevealingBookPages ENTER)
                    if (AddVisitCountMethod != null)
                    {
                        AddVisitCountMethod.Invoke(__instance, null);
                    }

                    // 2. Unlock the moment page & chapter chart in SaveData (exact same flags as Book.RevealNewPages)
                    SaveData save = SaveData.it;
                    Story story = Story.it;
                    if (save != null)
                    {
                        SaveData.MomentData momentData = save.moment[__instance.id];
                        if (momentData != null)
                        {
                            momentData.revealedPageInBook = true;
                        }

                        if (story != null)
                        {
                            Story.Moment storyMoment = story.GetMoment(__instance.id);
                            if (storyMoment != null && storyMoment.disaster != null)
                            {
                                SaveData.DisasterData disasterData = save.disaster[storyMoment.disaster.id];
                                if (disasterData != null)
                                {
                                    disasterData.revealedChartInBook = true;
                                }
                            }
                        }

                        if (save.general != null)
                        {
                            save.general.bookPageId = __instance.id;
                        }
                    }

                    // 3. Mark visited so music ending transitions to Wander (11) instead of book-writing (12->16->17),
                    //    and pocket watch hunting (canHunt) activates immediately when wantHunt == true.
                    HaveVisitedField.SetValue(__instance, true);

                    // 4. Open exit door immediately if this memory has no chained corpse to hunt
                    bool hasChainedCorpse = __instance.wantHunt;
                    if (!hasChainedCorpse && __instance.exitPortal != null)
                    {
                        __instance.exitPortal.mode = ExitPortal.Mode.Open;
                        if (CfgPlayDoorOpenSound != null && CfgPlayDoorOpenSound.Value)
                        {
                            __instance.exitPortal.PlayOpenAudio();
                        }
                    }

                    // 5. Save immediately so unlocked pages persist even if the player exits right away
                    Game.SaveActive(Game.SaveMilestone.Normal);

                    Log.LogInfo(string.Format("Instant-unlocked moment '{0}' (chainedCorpseHunt={1}, doorOpened={2}).",
                        __instance.id, hasChainedCorpse, !hasChainedCorpse));
                }
                catch (Exception ex)
                {
                    if (Log != null)
                    {
                        Log.LogError("Error in QuickSkip MomentUpdatePatch: " + ex);
                    }
                }
            }
        }
    }
}
