using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using JBOBYH_ItemPreviewQoL.Patches;
using System;

namespace JBOBYH_ItemPreviewQoL
{
    [BepInDependency("com.tyfon.uifixes", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    public class Plugin : BasePlugin
    {
        public static ConfigEntry<bool> EnablePlugin;
        public static ConfigEntry<bool> ShowScreenshotButton;
        public static ManualLogSource LogSource;
        public override void Load()
        {
            LogSource = Log;

            EnablePlugin = Config.Bind(
                "General",
                "Enable Plugin",
                true,
                "Enables or disables all features of this plugin."
            );
            ShowScreenshotButton = Config.Bind(
                "General",
                "Show Screenshot Button",
                true,
                "Enables or disables the screenshot button in the item preview window."
            );

            EnablePlugin.SettingChanged += OnEnablePluginChanged;

            try
            {
                new WeaponPreview_Zoom_Patch().Enable();//улучшаем зум в превью оружия
                new ItemInfoWindowLabels_method_4_Patch().Enable();//отключаем оригинальное вращение
                new ItemInfoWindowLabels_Show_Patch().Enable();//показываем превью по двойному клику
                new InfoWindow_OnPointerClick_Patch().Enable();
                new InfoWindow_Close_Patch().Enable();
                DragTrigger_Patch.Enable();
                new StretchArea_OnDrag_Patch().Enable();
                new ItemSpecifications_Show_Patch().Enable();

                LogSource.LogInfo("[Item Preview QoL] Plugin loaded!");
            }
            catch (Exception e)
            {
                LogSource.LogError($"[Item Preview QoL] Loading error: {e.Message}");
                LogSource.LogError(e.StackTrace);
            }
        }

        private void OnEnablePluginChanged(object sender, EventArgs e)
        {
            // Вызываем метод в менеджере, чтобы он обновил все кнопки
            ItemPreviewInteractionManager.UpdateButtonsVisibility(EnablePlugin.Value);
        }

        private void OnDestroy()
        {
            // Отписываемся от события при выгрузке плагина
            EnablePlugin.SettingChanged -= OnEnablePluginChanged;
        }


        private static bool? IsTyfonPresent;

        public static bool TyfonPresent()
        {
            if (!IsTyfonPresent.HasValue)
            {
                IsTyfonPresent = IL2CPPChainloader.Instance.Plugins.ContainsKey("com.tyfon.uifixes");
            }

            return IsTyfonPresent.Value;
        }

    }
}
