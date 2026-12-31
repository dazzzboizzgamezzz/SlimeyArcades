using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Xml.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Slimey_Arcades
{
    public class DebugSelect: IDraw, IUpdate, IContainer, INotifier
    {
        public Container Container { get; init; } = new();
        public Sprite Sprite { get; set; }
        public Transform Transform { get; set; }
        public Notifier Notifier { get; init; } = new();
        private Polygon Outline { get; init; }
        public List<LoopingButton> AllButtonList { get; init; } = new();
        private int SelectedButton { get; set; } = 0;
        private bool OnLoad { get; set; } = true;
        //public DebugSelect()
        //{
        //    Sprite = new Sprite(Shapes.Square, Color.Gray);
        //    Transform = new Transform(0, 0, 0, 0);
        //    Outline = new Polygon(new Transform(75, 45, 60, 60), Color.Gold);
        //    Outline.Sprite.Texture = Shapes.MakeOutline(Outline.Transform.Rect);
        //    Outline.Sprite.LayerData.LayerDepth = 2;
        //    Container.ObjectsToLoad.Add(Outline);

        //    for (int i = 0; i < 10; i++)
        //    {
        //        int X = 80;
        //        int Y = (i * 60) + 50;
        //        Transform ButtonTransform = new Transform(X, Y, 50, 50);
        //        List<Button> ButtonList = new();
        //        Button Button = null;
        //        Notification Notification = new Notification(NOTTYPES.PAINT);
        //        CELLOBJECTS Property = CELLOBJECTS.NONE;
        //        switch (i)
        //        {
        //            case 0:
        //                for (int j = 0; j < 5; j++)
        //                {
                            
        //                    Slime Slime = new Slime(new Cell(new Transform(0, 0, 0, 0), Color.White), j);
        //                    Button = new Button(ButtonTransform, BGColor: Slime.Sprite.Color);
        //                    Button.Function = () => 
        //                    { 
        //                        Notifier.SendNotification(new Notification(NOTTYPES.PAINT, Slime)); 
        //                        MoveOutline(); 
        //                    };
        //                    ButtonList.Add(Button);
        //                }
        //                break;
        //            case 1:
        //                for (int j = 0; j < 5; j++)
        //                {
        //                    switch (j)
        //                    {
        //                        case 0: 
        //                            Button = new Button(ButtonTransform, Shapes.MakeOutline(ButtonTransform.Rect), ColorHelp.GreenSlime, "Goal");
        //                            Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.GGOAL)); MoveOutline(); };
        //                            break;
        //                        case 1:
        //                            Button = new Button(ButtonTransform, Shapes.MakeOutline(ButtonTransform.Rect), ColorHelp.RedSlime, "Goal");
        //                            Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.RGOAL)); MoveOutline(); };
        //                            break;
        //                        case 2:
        //                            Button = new Button(ButtonTransform, Shapes.MakeOutline(ButtonTransform.Rect), ColorHelp.BlueSlime, "Goal");
        //                            Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.BGOAL)); MoveOutline(); };
        //                            break;
        //                        case 3:
        //                            Button = new Button(ButtonTransform, Shapes.MakeOutline(ButtonTransform.Rect), ColorHelp.YellowSlime, "Goal");
        //                            Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.YGOAL)); MoveOutline(); };
        //                            break;
        //                        case 4:
        //                            Button = new Button(ButtonTransform, Shapes.MakeOutline(ButtonTransform.Rect), ColorHelp.PinkSlime, "Goal");
        //                            Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.PGOAL)); MoveOutline(); };
        //                            break;
        //                    }
        //                    ButtonList.Add(Button);
        //                }
        //                break;
        //            case 2:
        //                Button = new Button(ButtonTransform, BGColor: ColorHelp.Wall);
        //                Property = CELLOBJECTS.WALL;
        //                Notification.Data = Property;
        //                Button.Function = () => { Notifier.SendNotification(Notification); MoveOutline(); };
        //                ButtonList.Add(Button);
        //                break;
        //            case 3:
        //                Button = new Button(ButtonTransform, BGColor: ColorHelp.Ice);
        //                Property = CELLOBJECTS.ICE;
        //                Notification.Data = Property;
        //                Button.Function = () => { Notifier.SendNotification(Notification); MoveOutline(); };
        //                ButtonList.Add(Button);
        //                break;
        //            case 4:
        //                Button = new Button(ButtonTransform, Shapes.BackedCircle, Color.White);
        //                Property = CELLOBJECTS.PIT;
        //                Notification.Data = Property;
        //                Button.Function = () => { Notifier.SendNotification(Notification); MoveOutline(); };
        //                ButtonList.Add(Button);
        //                break;
        //            case 5:
        //                for (int j = 0; j < 4; j++)
        //                {
        //                    Button = new Button(ButtonTransform, BGColor: Color.Gray);
        //                    Polygon Cross = new Polygon(Transform.None, Color.Black);
        //                    Cross.Sprite.Texture = Shapes.XCross;
        //                    switch (j)
        //                    {
        //                        case 0:
        //                            Cross.Transform = new Transform((int)ButtonTransform.Center.X + 5, (int)ButtonTransform.Center.Y - 15, 10, 25);
        //                            Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.RCUTTER)); MoveOutline(); };
        //                            break;
        //                        case 1:
        //                            Cross.Transform = new Transform((int)ButtonTransform.Center.X - 15, (int)ButtonTransform.Center.Y + 5, 25, 10);
        //                            Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.DCUTTER)); MoveOutline(); };
        //                            break;
        //                        case 2:
        //                            Cross.Transform = new Transform((int)ButtonTransform.Center.X - 15, (int)ButtonTransform.Center.Y - 15, 10, 25);
        //                            Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.LCUTTER)); MoveOutline(); };
        //                            break;
        //                        case 3:
        //                            Cross.Transform = new Transform((int)ButtonTransform.Center.X - 15, (int)ButtonTransform.Center.Y - 15, 25, 10);
        //                            Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.UCUTTER)); MoveOutline(); };
        //                            break;

        //                    }
        //                    Button.Container.ObjectsToLoad.Add(Cross);
        //                    ButtonList.Add(Button);
        //                }
        //                break;
        //            case 6:
        //                Button = new Button(ButtonTransform, BGColor: ColorHelp.Barrel);
        //                Property = CELLOBJECTS.BARREL;
        //                Notification.Data = Property;
        //                Button.Function = () => { Notifier.SendNotification(Notification); MoveOutline(); };
        //                ButtonList.Add(Button);
        //                break;
        //            case 7:
        //                Button = new Button(ButtonTransform, BGColor: Color.Gray);
        //                Polygon Circle = new Polygon(new Transform((int)ButtonTransform.Center.X - 8, (int)ButtonTransform.Center.Y - 8, 15, 15), ColorHelp.RedSwitch, "Circle");
        //                Button.Container.ObjectsToLoad.Add(Circle);
        //                Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.RSWITCH)); MoveOutline(); };
        //                ButtonList.Add(Button);
        //                Button = new Button(ButtonTransform, BGColor: Color.Gray);
        //                Circle = new Polygon(new Transform((int)ButtonTransform.Center.X - 8, (int)ButtonTransform.Center.Y - 8, 15, 15), ColorHelp.BlueSwitch, "Circle");
        //                Button.Container.ObjectsToLoad.Add(Circle);
        //                Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.BSWITCH)); MoveOutline(); };
        //                ButtonList.Add(Button);
        //                break;
        //            case 8:
        //                Button = new Button(ButtonTransform, BGColor: ColorHelp.RedSwitch);
        //                Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.RTINT)); MoveOutline(); };
        //                ButtonList.Add(Button);
        //                Button = new Button(ButtonTransform, BGColor: ColorHelp.BlueSwitch);
        //                Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.BTINT)); MoveOutline(); };
        //                ButtonList.Add(Button);
        //                break;
        //            case 9:
        //                Button = new Button(ButtonTransform, BGColor: Color.Gray);
        //                Notification.Data = Property;
        //                Button.Function = () => { Notifier.SendNotification(Notification); MoveOutline(); };
        //                ButtonList.Add(Button);
        //            break;
        //        }
        //        LoopingButton LoopingButton = new LoopingButton(ButtonList, Color.LightGray);
        //        AllButtonList.Add(LoopingButton);
        //        Container.ObjectsToLoad.Add(LoopingButton);
        //    }
        //}
        public DebugSelect(DebugSaveData SaveData)
        {
            List<LoopingButton> LoadedButtons = SaveData.AllButtons;
            SelectedButton = SaveData.SelectedButton;

            Sprite = new Sprite(Shapes.Square, Color.Gray);
            Transform = new Transform(0, 0, 0, 0);

            Outline = new Polygon(new Transform(75, 45 + (60 * SelectedButton), 60, 60), Color.Gold);
            Outline.Sprite.Texture = Shapes.MakeOutline(Outline.Transform.Rect);
            Outline.Sprite.LayerData.LayerDepth = 2;
            Container.ObjectsToLoad.Add(Outline);

            //if (LoadedButtons != null)
            //{
            //    AllButtonList = LoadedButtons;
            //    foreach (LoopingButton Buttons in AllButtonList)
            //    {
            //        Container.ObjectsToLoad.Add(Buttons);
            //    }
            //}
            //else
            //{
                MakeButtons();
            //}

            //AllButtonList[SelectedButton].Button.Function();
        }
        public void Update()
        {
            if (OnLoad) { AllButtonList[SelectedButton].Button.Function(); OnLoad = false; }
            int NumberKey = SelectedButton;
            if (int.TryParse(KeyControl.KeySetPressed(KeyManager.NumKeys), out NumberKey))
            {
                if (NumberKey == 0) NumberKey = 10;
                AllButtonList[NumberKey - 1].Button.Function(); 
            }
            if (AllButtonList[SelectedButton].ButtonCount > 1 && KeyControl.KeyPressed(Keys.Tab))
            {
                AllButtonList[SelectedButton].LoopButtons(1);
            }
        }
        public DebugSaveData GetSaveData()
        {
            return new DebugSaveData(
                NewSelectedLevel: -1, 
                NewAllButtons: AllButtonList, 
                NewSelectedButton: SelectedButton);
        }
        private void MakeButtons()
        {
            for (int i = 0; i < 10; i++)
            {
                int CurrentButton = i;
                int X = 80;
                int Y = (i * 60) + 50;
                Transform ButtonTransform = new Transform(X, Y, 50, 50);
                List<Button> ButtonList = new();
                Button Button = null;
                Notification Notification = new Notification(NOTTYPES.PAINT);
                CELLOBJECTS Property = CELLOBJECTS.NONE;
                switch (i)
                {
                    case 0:
                        for (int j = 0; j < 5; j++)
                        {
                            //Slime Slime = new Slime(new Cell(new Transform(0, 0, 0, 0), Color.White), j);
                            //Button = new Button(ButtonTransform, BGColor: Slime.Sprite.Color);
                            Slime Slime = new Slime(new Cell(ButtonTransform, Color.White), j);
                            Button = new Button(ButtonTransform, BGColor: ColorHelp.None);
                            Button.Container.ObjectsToLoad.Add(Slime);
                            //Button.Function = () =>
                            //{
                            //    Notifier.SendNotification(new Notification(NOTTYPES.PAINT, Slime));
                            //    MoveOutline();
                            //};
                            Button.Function = () => ButtonFunction(CurrentButton, Slime);
                            ButtonList.Add(Button);
                        }
                        break;
                    case 1:
                        for (int j = 0; j < 5; j++)
                        {
                            switch (j)
                            {
                                case 0:
                                    Button = new Button(ButtonTransform, Shapes.MakeOutline(ButtonTransform.Rect), ColorHelp.GreenSlime, "Goal");
                                    //Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.GGOAL)); MoveOutline(); };
                                    Button.Function = () => ButtonFunction(CurrentButton, CELLOBJECTS.GGOAL);
                                    break;
                                case 1:
                                    Button = new Button(ButtonTransform, Shapes.MakeOutline(ButtonTransform.Rect), ColorHelp.RedSlime, "Goal");
                                    //Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.RGOAL)); MoveOutline(); };
                                    Button.Function = () => ButtonFunction(CurrentButton, CELLOBJECTS.RGOAL);
                                    break;
                                case 2:
                                    Button = new Button(ButtonTransform, Shapes.MakeOutline(ButtonTransform.Rect), ColorHelp.BlueSlime, "Goal");
                                    //Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.BGOAL)); MoveOutline(); };
                                    Button.Function = () => ButtonFunction(CurrentButton, CELLOBJECTS.BGOAL);
                                    break;
                                case 3:
                                    Button = new Button(ButtonTransform, Shapes.MakeOutline(ButtonTransform.Rect), ColorHelp.YellowSlime, "Goal");
                                    //Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.YGOAL)); MoveOutline(); };
                                    Button.Function = () => ButtonFunction(CurrentButton, CELLOBJECTS.YGOAL);
                                    break;
                                case 4:
                                    Button = new Button(ButtonTransform, Shapes.MakeOutline(ButtonTransform.Rect), ColorHelp.PinkSlime, "Goal");
                                    //Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.PGOAL)); MoveOutline(); };
                                    Button.Function = () => ButtonFunction(CurrentButton, CELLOBJECTS.PGOAL);
                                    break;
                            }
                            ButtonList.Add(Button);
                        }
                        break;
                    case 2:
                        Button = new Button(ButtonTransform, BGColor: ColorHelp.Wall);
                        Property = CELLOBJECTS.WALL;
                        Notification.Data = Property;
                        //Button.Function = () => { Notifier.SendNotification(Notification); MoveOutline(); };
                        //Button.Function = () => ButtonFunction(CurrentButton, Property);
                        ButtonList.Add(Button);
                        break;
                    case 3:
                        Button = new Button(ButtonTransform, BGColor: ColorHelp.Ice);
                        Property = CELLOBJECTS.ICE;
                        Notification.Data = Property;
                        //Button.Function = () => { Notifier.SendNotification(Notification); MoveOutline(); };
                        //Button.Function = () => ButtonFunction(CurrentButton, Property);
                        ButtonList.Add(Button);
                        break;
                    case 4:
                        Button = new Button(ButtonTransform, Shapes.BackedCircle, Color.White);
                        Property = CELLOBJECTS.PIT;
                        Notification.Data = Property;
                        //Button.Function = () => { Notifier.SendNotification(Notification); MoveOutline(); };
                        //Button.Function = () => ButtonFunction(CurrentButton, Property);
                        ButtonList.Add(Button);
                        break;
                    case 5:
                        for (int j = 0; j < 4; j++)
                        {
                            Button = new Button(ButtonTransform, BGColor: Color.Gray);
                            Polygon Cross = new Polygon(Transform.None, Color.Black);
                            Cross.Sprite.Texture = Shapes.XCross;
                            switch (j)
                            {
                                case 0:
                                    Cross.Transform = new Transform((int)ButtonTransform.Center.X + 5, (int)ButtonTransform.Center.Y - 15, 10, 25);
                                    //Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.RCUTTER)); MoveOutline(); };
                                    Button.Function = () => ButtonFunction(CurrentButton, CELLOBJECTS.RCUTTER);
                                    break;
                                case 1:
                                    Cross.Transform = new Transform((int)ButtonTransform.Center.X - 15, (int)ButtonTransform.Center.Y + 5, 25, 10);
                                    //Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.DCUTTER)); MoveOutline(); };
                                    Button.Function = () => ButtonFunction(CurrentButton, CELLOBJECTS.DCUTTER);
                                    break;
                                case 2:
                                    Cross.Transform = new Transform((int)ButtonTransform.Center.X - 15, (int)ButtonTransform.Center.Y - 15, 10, 25);
                                    //Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.LCUTTER)); MoveOutline(); };
                                    Button.Function = () => ButtonFunction(CurrentButton, CELLOBJECTS.LCUTTER);
                                    break;
                                case 3:
                                    Cross.Transform = new Transform((int)ButtonTransform.Center.X - 15, (int)ButtonTransform.Center.Y - 15, 25, 10);
                                    //Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.UCUTTER)); MoveOutline(); };
                                    Button.Function = () => ButtonFunction(CurrentButton, CELLOBJECTS.UCUTTER);
                                    break;

                            }
                            Button.Container.ObjectsToLoad.Add(Cross);
                            ButtonList.Add(Button);
                        }
                        break;
                    case 6:
                        Button = new Button(ButtonTransform, BGColor: ColorHelp.Barrel);
                        Property = CELLOBJECTS.BARREL;
                        Notification.Data = Property;
                        //Button.Function = () => { Notifier.SendNotification(Notification); MoveOutline(); };
                        //Button.Function = () => ButtonFunction(CurrentButton, Property);
                        ButtonList.Add(Button);
                        break;
                    case 7:
                        Button = new Button(ButtonTransform, BGColor: Color.Gray);
                        Polygon Circle = new Polygon(new Transform((int)ButtonTransform.Center.X - 8, (int)ButtonTransform.Center.Y - 8, 15, 15), ColorHelp.RedSwitch, "Circle");
                        Button.Container.ObjectsToLoad.Add(Circle);
                        //Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.RSWITCH)); MoveOutline(); };
                        Button.Function = () => ButtonFunction(CurrentButton, CELLOBJECTS.RSWITCH);
                        ButtonList.Add(Button);
                        Button = new Button(ButtonTransform, BGColor: Color.Gray);
                        Circle = new Polygon(new Transform((int)ButtonTransform.Center.X - 8, (int)ButtonTransform.Center.Y - 8, 15, 15), ColorHelp.BlueSwitch, "Circle");
                        Button.Container.ObjectsToLoad.Add(Circle);
                        //Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.BSWITCH)); MoveOutline(); };
                        Button.Function = () => ButtonFunction(CurrentButton, CELLOBJECTS.BSWITCH);
                        ButtonList.Add(Button);
                        break;
                    case 8:
                        Button = new Button(ButtonTransform, BGColor: ColorHelp.RedSwitch);
                        //Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.RTINT)); MoveOutline(); };
                        Button.Function = () => ButtonFunction(CurrentButton, CELLOBJECTS.RTINT);
                        ButtonList.Add(Button);
                        Button = new Button(ButtonTransform, BGColor: ColorHelp.BlueSwitch);
                        //Button.Function = () => { Notifier.SendNotification(new Notification(NOTTYPES.PAINT, CELLOBJECTS.BTINT)); MoveOutline(); };
                        Button.Function = () => ButtonFunction(CurrentButton, CELLOBJECTS.BTINT);
                        ButtonList.Add(Button);
                        break;
                    case 9:
                        Button = new Button(ButtonTransform, BGColor: Color.Gray);
                        //Notification.Data = Property;
                        //Button.Function = () => { Notifier.SendNotification(Notification); MoveOutline(); };
                        //Button.Function = () => ButtonFunction(CurrentButton, Property);
                        ButtonList.Add(Button);
                        break;
                }
                if (ButtonList.Count == 1) { Button.Function = () => ButtonFunction(CurrentButton, Property); }
                LoopingButton LoopingButton = new LoopingButton(ButtonList, Color.LightGray);
                AllButtonList.Add(LoopingButton);
                Container.ObjectsToLoad.Add(LoopingButton);
            }
        }
        private void ButtonFunction(int CurrentButton, object NotData)
        {
            Notifier.SendNotification(new Notification(NOTTYPES.PAINT, NotData));
            SelectedButton = CurrentButton;
            MoveOutline();
        }
        private void MoveOutline()
        {
            //int MouseOffset = (int)MouseControl.MousePosition.Y - 50;
            //int Y = (MouseOffset - (MouseOffset % 60)) + 45;
            int Y = 45 + (60 * SelectedButton);
            Vector2 NewPos = new Vector2(75, Y);
            Outline.Transform.Pos = NewPos;
        }
    }
    public class DebugGrid : Grid
    {
        private CELLOBJECTS PaintProperty { get; set; } = (CELLOBJECTS)(-1);
        private int PaintSlime { get; set; } = 0;
        private Pointer Pointer { get; init; } = new();
        public DebugGrid(int NewCols, int NewRows) : base(450, 50, NewCols, NewRows, Color.DarkMagenta, 2)
        {
            Pointer.Sprite.LayerData.LayerDepth = 3;
            Container.ObjectsToLoad.Add(Pointer);
            Container.ObjectsToLoad.Add(PaintSlime);
            SetBorders(true);
        }
        public DebugGrid(int NewLevel) : base(450, 50, BGColor: Color.DarkMagenta, NewLevel: NewLevel)
        {
            Pointer.Sprite.LayerData.LayerDepth = 3;
            Container.ObjectsToLoad.Add(Pointer);
            Container.ObjectsToLoad.Add(PaintSlime);
            SetBorders(true);
        }
        public override void Update()
        {
            try {
                if ((int)PaintProperty >= 0)
                {
                    if (MouseControl.LeftHold(Transform))
                    {
                        Cell MouseCell = GetMouseCell();
                        if (MouseCell == null || MouseCell.Row == 0 || MouseCell.Row == Rows - 1 || MouseCell.Col == 0 || MouseCell.Col == Cols - 1) return;
                        if (PaintProperty == CELLOBJECTS.NONE)
                        {
                            MouseCell.Properties.Clear();
                            ClearSlime(MouseCell);
                        }
                        else
                        {
                            if ((int)PaintProperty >= (int)CELLOBJECTS.GGOAL && (int)PaintProperty <= (int)CELLOBJECTS.PGOAL)
                            {
                                foreach (Cell Cell in Cells)
                                {
                                    if (Cell.Properties.Contains(PaintProperty))
                                    {
                                        Cell.Properties.Remove(PaintProperty);
                                        Cell.ParseProperties();
                                        break;
                                    }
                                }
                            }
                            SetCutters();
                            MouseCell.Properties.Add(PaintProperty);
                        }
                        MouseCell.ParseProperties();
                    }
                }
                else
                {
                    if (MouseControl.LeftClick(Transform))
                    {
                        Cell MouseCell = GetMouseCell();
                        if (MouseCell == null || MouseCell.Row == 0 || MouseCell.Row == Rows - 1 || MouseCell.Col == 0 || MouseCell.Col == Cols - 1) return;
                        Slime CellSlime = GetCellSlime(MouseCell);
                        ClearSlime(MouseCell);
                        Slimes[PaintSlime].TargetCell = GetMouseCell();
                        Slimes[PaintSlime].MoveToTarget();

                        if (MouseCell.Properties.Contains(CELLOBJECTS.WALL)) MouseCell.Properties.Remove(CELLOBJECTS.WALL);
                        if (MouseCell.Properties.Contains(CELLOBJECTS.PIT)) MouseCell.Properties.Remove(CELLOBJECTS.PIT);
                        if (MouseCell.Properties.Contains(CELLOBJECTS.BSWITCH)) MouseCell.Properties.Remove(CELLOBJECTS.BSWITCH);
                        if (MouseCell.Properties.Contains(CELLOBJECTS.RSWITCH)) MouseCell.Properties.Remove(CELLOBJECTS.RSWITCH);
                        if (MouseCell.Properties.Contains(CELLOBJECTS.BARREL)) MouseCell.Properties.Remove(CELLOBJECTS.BARREL);
                        MouseCell.ParseProperties();
                    }
                }
            }
            catch
            {
                Container.ObjectsToLoad.Add(new ErrorMessage(this));
                Container.LoadObjects(this, 1);
            }
        }
        protected override void ProcessNotifications(Notification Notification)
        {
            if (Notification.Type == NOTTYPES.PAINT)
            {
                if (Notification.Data.GetType() == typeof(CELLOBJECTS))
                {
                    PaintProperty = (CELLOBJECTS)Notification.Data;
                    switch (Notification.Data)
                    {
                        case CELLOBJECTS.GGOAL: Pointer.Sprite.Color = ColorHelp.GreenSlime; break;
                        case CELLOBJECTS.RGOAL: Pointer.Sprite.Color = ColorHelp.RedSlime; break;
                        case CELLOBJECTS.BGOAL: Pointer.Sprite.Color = ColorHelp.BlueSlime; break;
                        case CELLOBJECTS.YGOAL: Pointer.Sprite.Color = ColorHelp.YellowSlime; break;
                        case CELLOBJECTS.PGOAL: Pointer.Sprite.Color = ColorHelp.PinkSlime; break;
                        case CELLOBJECTS.WALL: Pointer.Sprite.Color = ColorHelp.Wall; break;
                        case CELLOBJECTS.PIT: Pointer.Sprite.Color = ColorHelp.Wall; break;
                        case CELLOBJECTS.ICE: Pointer.Sprite.Color = ColorHelp.Ice; break;
                        case CELLOBJECTS.BARREL: Pointer.Sprite.Color = ColorHelp.Barrel; break;
                        case CELLOBJECTS.RCUTTER: Pointer.Sprite.Color = ColorHelp.Wall; break;
                        case CELLOBJECTS.LCUTTER: Pointer.Sprite.Color = ColorHelp.Wall; break;
                        case CELLOBJECTS.DCUTTER: Pointer.Sprite.Color = ColorHelp.Wall; break;
                        case CELLOBJECTS.UCUTTER: Pointer.Sprite.Color = ColorHelp.Wall; break;
                        case CELLOBJECTS.RSWITCH: Pointer.Sprite.Color = ColorHelp.RedSwitch; break;
                        case CELLOBJECTS.BSWITCH: Pointer.Sprite.Color = ColorHelp.BlueSwitch; break;
                        case CELLOBJECTS.RTINT: Pointer.Sprite.Color = ColorHelp.RedSwitch; break;
                        case CELLOBJECTS.BTINT: Pointer.Sprite.Color = ColorHelp.BlueSwitch; break;
                    }
                }
                else if (Notification.Data.GetType() == typeof(Slime))
                {
                    PaintProperty = (CELLOBJECTS)(-1);
                    Slime Slime = (Slime)Notification.Data;
                    PaintSlime = Slime.Type;
                    //PaintSlime = new Slime(Cells[0, 0], Slime.Type);
                    //Pointer.Sprite.Color = Slime.Sprite.Color;
                    switch (PaintSlime) 
                    {
                        case 0: Pointer.Sprite.Color = ColorHelp.GreenSlime; break; 
                        case 1: Pointer.Sprite.Color = ColorHelp.RedSlime; break; 
                        case 2: Pointer.Sprite.Color = ColorHelp.BlueSlime; break; 
                        case 3: Pointer.Sprite.Color = ColorHelp.YellowSlime; break; 
                        case 4: Pointer.Sprite.Color = ColorHelp.PinkSlime; break; 
                    }
                }
            }
        }
        private void ClearSlime(Cell Cell)
        {
            Slime CellSlime = GetCellSlime(Cell);
            if (CellSlime != null)
            {
                CellSlime.TargetCell = null;
                CellSlime.MoveToTarget();
            }
        }
        private void SetCutters()
        {
            Cell MouseCell = GetMouseCell();
            Cell AdjacentCell = null;
            switch (PaintProperty)
            {
                case CELLOBJECTS.RCUTTER:
                    AdjacentCell = GetCell(MouseCell.ColRowVec + Vector2.UnitX);
                    if (AdjacentCell != null)
                    {
                        AdjacentCell.Properties.Add(CELLOBJECTS.LCUTTER);
                    }
                    break;
                case CELLOBJECTS.LCUTTER:
                    AdjacentCell = GetCell(MouseCell.ColRowVec - Vector2.UnitX);
                    if (AdjacentCell != null)
                    {
                        AdjacentCell.Properties.Add(CELLOBJECTS.RCUTTER);
                    }
                    break;
                case CELLOBJECTS.DCUTTER:
                    AdjacentCell = GetCell(MouseCell.ColRowVec + Vector2.UnitY);
                    if (AdjacentCell != null)
                    {
                        AdjacentCell.Properties.Add(CELLOBJECTS.UCUTTER);
                    }
                    break;
                case CELLOBJECTS.UCUTTER:
                    AdjacentCell = GetCell(MouseCell.ColRowVec - Vector2.UnitY);
                    if (AdjacentCell != null)
                    {
                        AdjacentCell.Properties.Add(CELLOBJECTS.DCUTTER);
                    }
                    break;
            }
            if (AdjacentCell != null) AdjacentCell.ParseProperties();
        }
        public void SetBorders(bool SetBorders)
        {
            for (int i = 0; i < Rows; i++)
            {
                if (SetBorders)
                {
                    Cells[0, i].Properties.Add(CELLOBJECTS.WALL);
                    Cells[Cols - 1, i].Properties.Add(CELLOBJECTS.WALL);
                }
                else
                {
                    Cells[0, i].Properties.Remove(CELLOBJECTS.WALL);
                    Cells[Cols - 1, i].Properties.Remove(CELLOBJECTS.WALL);
                }
                Cells[0, i].ParseProperties();
                Cells[Cols - 1, i].ParseProperties();
            }
            for (int i = 0; i < Cols; i++)
            {
                if (SetBorders)
                {
                    Cells[i, 0].Properties.Add(CELLOBJECTS.WALL);
                    Cells[i, Rows - 1].Properties.Add(CELLOBJECTS.WALL);
                }
                else
                {
                    Cells[i, 0].Properties.Remove(CELLOBJECTS.WALL);
                    Cells[i, Rows - 1].Properties.Remove(CELLOBJECTS.WALL);
                }
                Cells[i, 0].ParseProperties();
                Cells[i, Rows - 1].ParseProperties();
            }
        }
        public void ResetGrid()
        {
            foreach (Cell Cell in Cells)
            {
                Cell.Properties.Clear();
                Cell.ParseProperties();
            }
            SetBorders(true);
        }
    }
    public class Pointer: Polygon, IUpdate
    {
        public Pointer() : base(new Transform(0, 0, 10, 10), ColorHelp.GreenSlime, "Circle")
        {

        }
        public void Update()
        {
            Transform.Pos = MouseControl.MousePosition;
        }
    }
    public class ScreenMover : IContainer, IDraw, IUpdate, INotifier
    {
        public Sprite Sprite { get; set; }
        public Transform Transform { get; set; }
        public Container Container { get; init; } = new();
        public Notifier Notifier { get; init; } = new();
        public Rectangle OuterScreen { get; init; }
        private Rectangle InnerScreen { get => Transform.Rect; }
        private Polygon LeftScroll { get; init; }
        private Polygon RightScroll { get; init; }
        private Polygon UpScroll { get; init; }
        private Polygon DownScroll { get; init; }
        private Vector2 OffSet { get; set; } = Vector2.Zero;
        private Color ActiveColor { get; init; } = new Color(0, 0, 0, 0.5f);
        public ScreenMover(Rectangle NewOuterScreen)
        {
            Sprite = new Sprite(Shapes.Square, ColorHelp.None);
            Transform = new Transform(0, 0, (int)SETTINGS.SCREENWIDTH, (int)SETTINGS.SCREENHEIGHT);
            OuterScreen = NewOuterScreen;

            LeftScroll = new Polygon(new Transform(0, -50, 100, (int)SETTINGS.SCREENHEIGHT + 100), ColorHelp.None);
            Container.ObjectsToLoad.Add(LeftScroll);
            RightScroll = new Polygon(new Transform((int)SETTINGS.SCREENWIDTH - 100, -50, 100, (int)SETTINGS.SCREENHEIGHT + 100), ColorHelp.None);
            Container.ObjectsToLoad.Add(RightScroll);
            UpScroll = new Polygon(new Transform(-50, 0, (int)SETTINGS.SCREENWIDTH + 100, 100), ColorHelp.None);
            Container.ObjectsToLoad.Add(UpScroll);
            DownScroll = new Polygon(new Transform(-50, (int)SETTINGS.SCREENHEIGHT - 100, (int)SETTINGS.SCREENWIDTH + 100, 100), ColorHelp.None);
            Container.ObjectsToLoad.Add(DownScroll);
        }
        public void Update()
        {
            if (KeyControl.KeyHeld(Keys.RightControl) || KeyControl.KeyHeld(Keys.LeftControl))
            {
                //RightScroll.Sprite.Color = Color.Lerp(RightScroll.Sprite.Color, ActiveColor, 0.1f);
                //LeftScroll.Sprite.Color = Color.Lerp(LeftScroll.Sprite.Color, ActiveColor, 0.1f);
                //DownScroll.Sprite.Color = Color.Lerp(DownScroll.Sprite.Color, ActiveColor, 0.1f);
                //UpScroll.Sprite.Color = Color.Lerp(UpScroll.Sprite.Color, ActiveColor, 0.1f);

                if (InnerScreen.X + InnerScreen.Width < OuterScreen.Width
                && (RightScroll.Transform.Rect.Contains(MouseControl.MousePosition)))
                {
                    RightScroll.Sprite.Color = new Color(0, 0, 0, 0.5f);
                    Notifier.SendNotification(new Notification(NOTTYPES.SCREENCHANGE, new Vector3(-5, 0, 0)));
                    OffSet += new Vector2(5, 0);
                    Container.MoveAllChildren(this, OffSet);
                }
                else
                {
                    RightScroll.Sprite.Color = Color.Lerp(RightScroll.Sprite.Color, ColorHelp.None, 0.1f);
                }

                if (InnerScreen.X > OuterScreen.X
                && (LeftScroll.Transform.Rect.Contains(MouseControl.MousePosition)))
                {
                    LeftScroll.Sprite.Color = new Color(0, 0, 0, 0.5f);
                    Notifier.SendNotification(new Notification(NOTTYPES.SCREENCHANGE, new Vector3(5, 0, 0)));
                    OffSet += new Vector2(-5, 0);
                    Container.MoveAllChildren(this, OffSet);
                }
                else
                {
                    LeftScroll.Sprite.Color = Color.Lerp(LeftScroll.Sprite.Color, ColorHelp.None, 0.1f);
                }

                if (InnerScreen.Y + InnerScreen.Height < OuterScreen.Height
                && (DownScroll.Transform.Rect.Contains(MouseControl.MousePosition)))
                {
                    DownScroll.Sprite.Color = new Color(0, 0, 0, 0.5f);
                    Notifier.SendNotification(new Notification(NOTTYPES.SCREENCHANGE, new Vector3(0, -5, 0)));
                    OffSet += new Vector2(0, 5);
                    Container.MoveAllChildren(this, OffSet);
                }
                else
                {
                    DownScroll.Sprite.Color = Color.Lerp(DownScroll.Sprite.Color, ColorHelp.None, 0.1f);
                }

                if (InnerScreen.Y > OuterScreen.Y
                && (UpScroll.Transform.Rect.Contains(MouseControl.MousePosition)))
                {
                    UpScroll.Sprite.Color = new Color(0, 0, 0, 0.5f);
                    Notifier.SendNotification(new Notification(NOTTYPES.SCREENCHANGE, new Vector3(0, 5, 0)));
                    OffSet += new Vector2(0, -5);
                    Container.MoveAllChildren(this, OffSet);
                }
                else
                {
                    UpScroll.Sprite.Color = Color.Lerp(UpScroll.Sprite.Color, ColorHelp.None, 0.1f);
                }
            }
            else
            {
                RightScroll.Sprite.Color = Color.Lerp(RightScroll.Sprite.Color, ColorHelp.None, 0.1f);
                LeftScroll.Sprite.Color = Color.Lerp(LeftScroll.Sprite.Color, ColorHelp.None, 0.1f);
                DownScroll.Sprite.Color = Color.Lerp(DownScroll.Sprite.Color, ColorHelp.None, 0.1f);
                UpScroll.Sprite.Color = Color.Lerp(UpScroll.Sprite.Color, ColorHelp.None, 0.1f);
            }
        }
    }
    public class DebugSaveData
    {
        public int SelectedLevel { get; set; }
        public List<LoopingButton> AllButtons { get; init; }
        public int SelectedButton { get; set; }
        public DebugSaveData(int NewSelectedLevel, List<LoopingButton> NewAllButtons, int NewSelectedButton)
        {
            SelectedLevel = NewSelectedLevel;
            AllButtons = NewAllButtons;
            SelectedButton = NewSelectedButton;
        }
    }
}
