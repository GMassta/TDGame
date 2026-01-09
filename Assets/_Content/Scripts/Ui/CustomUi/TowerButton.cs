using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.CustomUi
{
    [UxmlElement]
    public partial class TowerButton: VisualElement
    {
        private const string BackgroundStyle = "tb_background";
        private const string CaptionStyle = "tb_caption";
        private const string Disabled = "tb_disable";
        private const string IconStyle = "tb_icon";

        [UxmlAttribute] 
        private Sprite iconSprite
        {
            set => SetIcon(value);
            get => GetIcon();
        }

        [UxmlAttribute]
        private int currentValue
        {
            set => caption.text = $"{value}";
            get => (int.TryParse(caption.text, out var value)) 
                    ? value: 0;
        }
        
        [UxmlAttribute] private int towerIndex = 0;
        public int TowerType => towerIndex;
        public bool IsDisabled => disabled;
        public int Cost => currentValue;

        private Sprite _iconSprite;
        private VisualElement icon;
        private Label caption;
        private bool disabled;
        
        public TowerButton()
        {
            AddToClassList(BackgroundStyle);
            style.alignItems = new StyleEnum<Align>(Align.FlexEnd);
            style.marginBottom = new StyleLength(10);
            
            icon = new VisualElement();
            icon.style.backgroundImage = new StyleBackground(iconSprite);
            icon.AddToClassList(IconStyle);
            
            caption = new Label();
            caption.name = "Value";
            caption.text = $"{currentValue}";
            caption.AddToClassList(CaptionStyle);

            Add(icon);
            Add(caption);
            
            Disable(true);
        }

        public bool CheckValue(int value) => value >= currentValue;

        public void SetValue(int value)
        {
            currentValue = value;
            caption.text = $"{currentValue}";
        }

        public void Disable(bool disable)
        {
            if (disable)
            {
                AddToClassList(Disabled);
                icon.AddToClassList(Disabled);
                caption.AddToClassList(Disabled);
                disabled = true;
            }
            else
            {
                RemoveFromClassList(Disabled);
                icon.RemoveFromClassList(Disabled);
                caption.RemoveFromClassList(Disabled);
                disabled = false;
            }
        }

        private Sprite GetIcon() => icon.style.backgroundImage.value.sprite;

        private void SetIcon(Sprite value) => icon.style.backgroundImage = new StyleBackground(value);
    }
}