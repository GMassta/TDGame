using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.CustomUi
{
    [UxmlElement]
    public partial class IconWithNum: VisualElement
    {
        private const string BackgroundStyle = "iwt_background";
        private const string CaptionStyle = "iwt_caption";
        private const string IconStyle = "iwt_icon";

        [UxmlAttribute] 
        [SerializeField] private Sprite iconSprite;
        [UxmlAttribute]
        [SerializeField] private int currentValue;
        
        private VisualElement icon;
        private Label caption;
        
        public IconWithNum()
        {
            AddToClassList(BackgroundStyle);
            style.flexDirection = new StyleEnum<FlexDirection>(FlexDirection.Row);
            
            icon = new VisualElement();
            icon.style.backgroundImage = new StyleBackground(iconSprite);
            icon.style.width = 100;
            icon.AddToClassList(IconStyle);
            
            caption = new Label();
            caption.name = "Value";
            caption.text = $"{currentValue}";
            caption.AddToClassList(CaptionStyle);

            Add(icon);
            Add(caption);
        }

        public void SetValue(int value)
        {
            currentValue = value;
            caption.text = $"{currentValue}";
        }

        public void AddValue(int value) => SetValue(currentValue + value);

        public void RemoveValue(int value) => 
            SetValue(math.clamp(currentValue - value, 0, int.MaxValue));

        public bool HasValue(int value) => currentValue >= value;
    }
}