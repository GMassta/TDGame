using System;
using System.Collections.Generic;
using _Content.Scripts.Ui.CustomUi;
using UnityEngine;
using UnityEngine.Localization;

namespace _Content.Scripts.Settings
{
    [CreateAssetMenu(fileName = "Dialog", menuName = "Settings/Dialog", order = 0)]
    public class DialogSettings : ScriptableObject
    {
        [Serializable]
        public struct DialogPart
        {
            public Dialog.Side Side;
            public Sprite Character;
            public LocalizedString Caption;
            public LocalizedString Message;
        }

        public List<DialogPart> Parts;
    }
}