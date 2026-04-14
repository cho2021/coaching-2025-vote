// Copyright 2022 ReWaffle LLC. All rights reserved.

using System.Collections.Generic;
using UnityEngine;

namespace Naninovel.UI
{
    public class GameSettingsPlayerSpeechModeDropdown : ScriptableDropdown
    {
        [ManagedText("DefaultUI")]
        protected static string SpeechOn = "•\Ž¦‚·‚é";

        [ManagedText("DefaultUI")]
        protected static string SpeechOff = "•\Ž¦‚µ‚È‚¢";

        private IScriptPlayer player;

        protected override void Awake ()
        {
            base.Awake();

            player = Engine.GetService<IScriptPlayer>();
        }

        protected override void OnEnable ()
        {
            base.OnEnable();

            InitializeOptions();
            
            if (Engine.TryGetService<ILocalizationManager>(out var localeManager))
                localeManager.OnLocaleChanged += HandleLocaleChanged;
        }

        protected override void OnDisable ()
        {
            base.OnDisable();
            
            if (Engine.TryGetService<ILocalizationManager>(out var localeManager))
                localeManager.OnLocaleChanged -= HandleLocaleChanged;
        }

        protected override void OnValueChanged (int value)
        {
            Debug.Log($"value:{value}");
            bool on = (value == 0);
            Engine.GetService<ICustomVariableManager>().TrySetVariableValue<bool>("G_flag_speech_on", on);
            player.PlayerSpeechMode = on;
        }

        private void InitializeOptions ()
        {
            Debug.Log($"player.PlayerSpeechMode:{player.PlayerSpeechMode}");
            var options = new List<string> { SpeechOn, SpeechOff };
            UIComponent.ClearOptions();
            UIComponent.AddOptions(options);
            UIComponent.value = (player.PlayerSpeechMode ? 0 : 1);
            UIComponent.RefreshShownValue();
        }
        
        private void HandleLocaleChanged (string locale) => InitializeOptions();
    }
}
