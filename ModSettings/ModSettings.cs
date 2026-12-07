using Colossal.IO.AssetDatabase;
using Game.Input;
using Game.Modding;
using Game.Settings;
using Unity.Entities;

namespace PerformanceMonitor
{
    /// <summary>
    /// Settings for this mod.
    /// </summary>
    [FileLocation("ModsSettings/" + nameof(PerformanceMonitor) + "/" + nameof(PerformanceMonitor))]
    [SettingsUIGroupOrder(GroupGeneral, GroupAbout)]
    [SettingsUIShowGroupName(GroupGeneral, GroupAbout)]
    [SettingsUIKeyboardAction(ActivationKeyActionName, modifierOptions: ModifierOptions.Allow)]
    public class ModSettings : ModSetting
    {
        // Group constants.
        public const string GroupGeneral = "General";
        public const string GroupAbout = "About";

        // Activation key binding action name.
        public const string ActivationKeyActionName = "ActivationKeyBinding";

        // Other systems.
        private readonly UISystem _uiSystem;

        // Whether or not settings are loaded.
        private bool _loaded;
        public void Loaded()
        {
            _loaded = true;
        }

        public ModSettings(IMod mod) : base(mod)
        {
            Mod.log.Info($"{nameof(ModSettings)}.{nameof(ModSettings)}");

            // Get other systems.
            _uiSystem = World.DefaultGameObjectInjectionWorld.GetOrCreateSystemManaged<UISystem>();

            // Set defaults.
            SetDefaults();
        }
        
        /// <summary>
        /// Set a default value for every setting that has a value that can change.
        /// </summary>
        public override void SetDefaults()
        {
            // It is important to set a default for every value.
            MainPanelVisible     = ModSettingsDefaults.MainPanelVisible;
            MainPanelPositionX   = ModSettingsDefaults.MainPanelPositionX;
            MainPanelPositionY   = ModSettingsDefaults.MainPanelPositionY;
            HideActivationButton = false;
        }

        // Normally, settings are saved only when the game exits normally.
        // If the game crashes, then changed settings are not saved.
        // To prevent this, every setting has a set accessor that saves all settings when the setting is changed.

        // Main panel visibility.
        private bool _mainPanelVisible;
        [SettingsUIHidden] public bool MainPanelVisible { get => _mainPanelVisible; set { _mainPanelVisible = value; Save(); } }

        // Main panel position (in pixels).
        private int _mainPanelPositionX;
        private int _mainPanelPositionY;
        [SettingsUIHidden] public int MainPanelPositionX { get => _mainPanelPositionX; set { _mainPanelPositionX = value; Save(); } }
        [SettingsUIHidden] public int MainPanelPositionY { get => _mainPanelPositionY; set { _mainPanelPositionY = value; Save(); } }

        // Whether or not to hide the activation button.
        private bool _hideActivationButton;
        [SettingsUISection(GroupGeneral)]
        public bool HideActivationButton
        {
            get => _hideActivationButton;
            set { _hideActivationButton = value; UpdateMainPanelUISettingsIfLoaded(); Save(); }
        }

        // Activation key binding.  Default is Ctrl+Shift+P.
        private ProxyBinding _activationKeyBinding;
        [SettingsUIKeyboardBinding(BindingKeyboard.P, ActivationKeyActionName, ctrl: true, shift: true)]
        [SettingsUISection(GroupGeneral)]
        public ProxyBinding ActivationKeyBinding
        {
            get => _activationKeyBinding;
            set { _activationKeyBinding = value; UpdateMainPanelUISettingsIfLoaded(); Save(); }
        }

        // Button to reset main panel position.
        [SettingsUIButton()]
        [SettingsUISection(GroupGeneral)]
        public bool ResetMainPanelPosition
        {
            set
            {
                // Set default position.
                MainPanelPositionX = ModSettingsDefaults.MainPanelPositionX;
                MainPanelPositionY = ModSettingsDefaults.MainPanelPositionY;

                // Update main panel UI settings.
                UpdateMainPanelUISettingsIfLoaded();
            }
        }

        // Display mod version in settings.
        [SettingsUISection(GroupAbout)]
        public string ModVersion => ModAssemblyInfo.Version;

        /// <summary>
        /// Update main panel settings in UI if settings are loaded.
        /// </summary>
        private void UpdateMainPanelUISettingsIfLoaded()
        {
            // Settings must be loaded.
            // This prevents updating UI while initial defaults are being set and while settings are loading.
            if (_loaded)
            {
                _uiSystem.UpdateMainPanelUISettings();
            }
        }

        /// <summary>
        /// Save settings.
        /// </summary>
        private void Save()
        {
            // Settings must be loaded.
            // This prevents saving while settings are being initialized.
            if (_loaded)
            {
                // For unknown reasons, calling ApplyAndSave here does not immediately write settings to the file for this mod.
                // So save settings for the game and all mods.
                // Unfortunately, this causes a very brief pause in the game.
                AssetDatabase.global.SaveSettings();
            }
        }
    }
}
