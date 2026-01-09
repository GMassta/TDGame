using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.CustomUi
{
    [UxmlElement]
    public partial class LevelButton: VisualElement
    {
        private const string BackgroundStyle = "lb_background";
        private const string CaptionStyle = "lb_caption";
        private const string IconStyle = "lb_icon";

        [UxmlAttribute] 
        private Sprite iconSprite
        {
            set => SetIcon(value);
            get => GetIcon();
        }

        [UxmlAttribute]
        private string currentValue
        {
            set => caption.text = $"{value}";
            get => caption.text;
        }
        
        private VisualElement icon;
        private Label caption;
        
        public LevelButton()
        {
            AddToClassList(BackgroundStyle);
            style.flexDirection = new StyleEnum<FlexDirection>(FlexDirection.Row);
            
            icon = new VisualElement();
            icon.style.backgroundImage = new StyleBackground(iconSprite);
            icon.style.width = 100;
            icon.AddToClassList(IconStyle);
            
            caption = new Label();
            caption.name = "Caption";
            caption.text = $"{currentValue}";
            caption.AddToClassList(CaptionStyle);

            Add(icon);
            Add(caption);
        }

        public void SetValue(string value)
        {
            currentValue = value;
            caption.text = $"{currentValue}";
        }

        private Sprite GetIcon() => icon.style.backgroundImage.value.sprite;

        private void SetIcon(Sprite value) => icon.style.backgroundImage = new StyleBackground(value);
    }
}