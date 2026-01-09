using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.CustomUi
{
    [UxmlElement]
    public partial class Dialog: VisualElement
    {
        public enum Side
        {
            Left, Right
        }
        
        private const string BackgroundStyle = "dg_background";
        private const string CharacterStyle = "dg_character";
        private const string CaptionStyle = "dg_caption";
        private const string MessageStyle = "dg_message";
        private const string CloudStyle = "dg_cloud";
        private const string SkipStyle = "dg_skip";
        
        private const string ShowBackground = "dg_background--show";
        private const string HideBackground = "dg_background--hide";
        private const string ShowCharacter = "dg_character--show";
        private const string HideCharacter = "dg_character--hide";
        private const string ShowCloud = "dg_cloud--show";
        private const string HideCloud = "dg_cloud--hide";

        private const int CharacterShowPosition = 800;
        private const int CharacterHidePosition = 1800;
        private const int CloudShowPosition = 400;
        private const int CloudHidePosition = 500;
        
        private VisualElement character;
        private VisualElement cloud;
        private VisualElement skip;
        private Label caption;
        private Label message;

        private Tween printTween;
        
        private string printedMessage;
        private bool isShow;

        [UxmlAttribute] private float TextPrintSpeed = 1f;
        [UxmlAttribute] private float TextPrintSkipSpeed = 1f;

        [UxmlAttribute]
        private string Caption
        {
            get => caption.text;
            set => caption.text = value;
        }
        
        [UxmlAttribute]
        private string Message
        {
            get => message.text;
            set => message.text = value;
        }

        [UxmlAttribute] private Side testSide;

        [UxmlAttribute]
        private bool Show
        {
            get => isShow;
            set => ShowDialog(value, testSide);
        }

        public void SetCharacter(Sprite sprite)
        {
            character.style.backgroundImage = new StyleBackground(sprite);
        }

        public void SetCaption(string cap)
        {
            caption.text = cap;
        }

        public void PrintText(string msg)
        {
            printTween.Kill();
            printedMessage = msg;
            var speed = printedMessage.Length * TextPrintSpeed;
            printTween = DOTween.To(() => message.text, x => message.text = x, printedMessage, speed);
        }

        public void ShowDialog(bool show, Side side)
        {
            isShow = show;
            
            if (show)
            {
                RemoveFromClassList(HideBackground);
                character.RemoveFromClassList(HideCharacter);
                cloud.RemoveFromClassList(HideCloud);
                var characterX = side == Side.Left ? -CharacterShowPosition : CharacterShowPosition;
                var cloudX = side == Side.Left ? CloudShowPosition : -CloudShowPosition;
                character.RegisterCallbackOnce<TransitionStartEvent>(evt =>
                {
                    character.style.translate = new StyleTranslate(new Translate(characterX, 0));
                });
                
                cloud.RegisterCallbackOnce<TransitionRunEvent>(evt =>
                {
                    cloud.style.translate = new StyleTranslate(new Translate(cloudX, 0));
                });
            }
            else
            {
                AddToClassList(HideBackground);
                character.AddToClassList(HideCharacter);
                cloud.AddToClassList(HideCloud);
                var characterX = side == Side.Left ? -CharacterHidePosition : CharacterHidePosition;
                var cloudX = side == Side.Left ? -CloudHidePosition : CloudHidePosition;
                
                character.style.translate = new StyleTranslate(new Translate(characterX, 0));
                cloud.RegisterCallbackOnce<TransitionRunEvent>(evt =>
                {
                    cloud.style.translate = new StyleTranslate(new Translate(cloudX, 0));
                });
            }
        }

        private void ClearCharacterStyle()
        {
            character.ClearClassList();
            character.AddToClassList(CharacterStyle);
        }

        public Dialog()
        {
            AddToClassList(BackgroundStyle);
            AddToClassList(ShowBackground);
            AddToClassList(HideBackground);
            style.flexDirection = new StyleEnum<FlexDirection>(FlexDirection.Row);
            style.position = new StyleEnum<Position>(Position.Absolute);
            style.top = 0;
            style.left = 0;
            style.bottom = 0;
            style.right = 0;

            character = new VisualElement();
            character.name = "Dialog_Character";
            character.AddToClassList(CharacterStyle);
            character.AddToClassList(ShowCharacter);
            character.AddToClassList(HideCharacter);
            
            skip = new VisualElement();
            skip.name = "Dialog_Skip";
            skip.AddToClassList(SkipStyle);
            
            cloud = new VisualElement();
            cloud.name = "Dialog_Cloud";
            cloud.AddToClassList(CloudStyle);
            cloud.AddToClassList(ShowCloud);
            cloud.AddToClassList(HideCloud);

            caption = new Label();
            caption.name = "Dialog_Caption";
            caption.AddToClassList(CaptionStyle);

            message = new Label();
            message.name = "Dialog_Message";
            message.AddToClassList(MessageStyle);

            cloud.Add(caption);
            cloud.Add(message);
            cloud.Add(skip);

            Add(cloud);
            Add(character);
        }
    }
}