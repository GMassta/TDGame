using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace _Content.Scripts.Settings
{
    [CreateAssetMenu(fileName = "LevelsSettings", menuName = "Settings/LevelsSettings", order = 0)]
    public class LevelsSettings : ScriptableObject
    {
        [Serializable]
        public struct Settings
        {
            public string name;
            public AssetReference levelFile;
        }

        public Settings[] settings;
    }
}