using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Slimey_Arcades
{
    class DebugScene : Scene
    {
        private DebugGrid Grid { get; set; }
        //private int Rows { get; set; } = 11;
        //private int Cols { get; set; } = 11;
        private int Rows { get => Grid.Rows; }
        private int Cols { get => Grid.Cols; }
        private Button ColDownButton { get; set; }
        private Button ColUpButton { get; set; }
        private Button RowUpButton { get; set; }
        private Button RowDownButton { get; set; }
        private SaveLoadWindow SaveLoadWindow { get; set; }
        private ScreenMover ScreenMover { get; set; }
        private DebugSaveData SaveData { get; set; }
        private DebugSelect DebugSelect { get; set; }
        //private int StartingLevel { get; init; }
        //private bool LoadLevel { get; init; } 
        //public DebugScene(bool LoadLevel0 = false) : base(Color.CornflowerBlue)
        public DebugScene(DebugSaveData NewSaveData) : base(Color.CornflowerBlue)
        {
            //LoadLevel = LoadLevel0;
            //make it so that you load the save data and also make it so the title screen loads in null data and switch when null data is read.
            SaveData = NewSaveData;
        }
        public override void Load()
        {
            //Grid = new DebugGrid(Cols, Rows);
            //if (LoadLevel) Grid.LoadLevel(0);
            int NewLevel = SaveData.SelectedLevel == -1 ? -1 : 0;
            Grid = new DebugGrid(NewLevel);
            Container.ObjectsToLoad.Add(Grid);

            //DebugSelect Test = new DebugSelect();
            //Container.ObjectsToLoad.Add(Test);
            DebugSelect = new DebugSelect(SaveData);
            Container.ObjectsToLoad.Add(DebugSelect);

            Transform ColButtonTransform = new Transform(Grid.Transform.X + Grid.Transform.Width + 10, (int)Grid.Transform.Center.Y - 10, 10, 20);
            ColDownButton = new Button(ColButtonTransform, Shapes.Square, Color.LightGray, "<", false);
            //ColDownButton.Function = () => ChangeGrid(-1, 0);
            ColDownButton.Function = () => 
            { 
                ChangeGrid(-1, 0); 
                Mouse.SetPosition((int)ColDownButton.Transform.Center.X, (int)ColDownButton.Transform.Center.Y);
            };
            ColUpButton = new Button(new Transform(ColButtonTransform.X + 15, ColButtonTransform.Y, ColButtonTransform.Width, ColButtonTransform.Height), Shapes.Square, Color.LightGray, ">", false);
            //ColUpButton.Function = () => ChangeGrid(1, 0);
            ColUpButton.Function = () =>
            {
                ChangeGrid(1, 0);
                Mouse.SetPosition((int)ColUpButton.Transform.Center.X, (int)ColUpButton.Transform.Center.Y);
            };
            Container.ObjectsToLoad.Add(ColDownButton);
            Container.ObjectsToLoad.Add(ColUpButton);

            Transform RowButtonTransform = new Transform((int)Grid.Transform.Center.X - 5, Grid.Transform.Y + Grid.Transform.Height + 10, 20, 10);
            RowDownButton = new Button(RowButtonTransform, Shapes.Square, Color.LightGray, "^");
            //RowDownButton.Function = () => ChangeGrid(0, -1);
            RowDownButton.Function = () =>
            {
                ChangeGrid(0, -1);
                Mouse.SetPosition((int)RowDownButton.Transform.Center.X, (int)RowDownButton.Transform.Center.Y);
            };
            RowUpButton = new Button(new Transform(RowButtonTransform.X, RowButtonTransform.Y + 15, RowButtonTransform.Width, RowButtonTransform.Height), Shapes.Square, Color.LightGray, "V");
            //RowUpButton.Function = () => ChangeGrid(0, 1);
            RowUpButton.Function = () =>
            {
                ChangeGrid(0, 1);
                Mouse.SetPosition((int)RowUpButton.Transform.Center.X, (int)RowUpButton.Transform.Center.Y);
            };
            Container.ObjectsToLoad.Add(RowDownButton);
            Container.ObjectsToLoad.Add(RowUpButton);

            ScreenMover = new ScreenMover(new Rectangle(0, 0, 1800, 1300));
            Container.ObjectsToLoad.Add(ScreenMover);

            //SaveLoadWindow = new SaveLoadWindow(new Vector2(175, 150));
            int DisplayLevel = SaveData.SelectedLevel < 0 ? 1 : SaveData.SelectedLevel;
            SaveLoadWindow = new SaveLoadWindow(new Vector2(175, 150), DisplayLevel);
            Container.ObjectsToLoad.Add(SaveLoadWindow);

            Button ReturnToTitle = new Button(175, 375, 200, 50, Shapes.Square, Color.DarkGray, "Return To Title");
            ReturnToTitle.Function = () => { NextScene = new TitleScene(); };
            Container.ObjectsToLoad.Add(ReturnToTitle);

            Button PlayLevel = new Button(175, 450, 200, 50, Shapes.Square, Color.DarkGray, "Play Level");
            PlayLevel.Function = () =>
            {
                Grid.SaveLevel(0);
                SaveData = DebugSelect.GetSaveData();
                SaveData.SelectedLevel = SaveLoadWindow.SelectedLevel;
                NextScene = new LevelScene(0, SaveData);
                //NextScene = new LevelScene(0) { Debug = true };
            };
            Container.ObjectsToLoad.Add(PlayLevel);

            Button ResetGridButton = new Button(new Transform(175, 525, 200, 50), Shapes.Square, Color.DarkGray, "Reset Grid");
            ResetGridButton.Function = () =>
            {
                //Grid.LoadLevel(-1);
                Notifier.SendNotification(new Notification(NOTTYPES.LOADLEVEL, -1));
            };
            Container.ObjectsToLoad.Add(ResetGridButton);
        }
        public override void ProcessNotifications(Notification Notification)
        {
            base.ProcessNotifications(Notification);
            if (Notification.Type == NOTTYPES.SAVELEVEL)
            {
                Grid.SaveLevel((int)Notification.Data);
            }
            if (Notification.Type == NOTTYPES.LOADLEVEL)
            {
                //int NewLevel = (int)Notification.Data;
                //Grid TempGrid = new Grid(0, 0, NewLevel: NewLevel);
                //int ColDiff = TempGrid.Cols - Grid.Cols;
                //int RowDiff = TempGrid.Rows - Grid.Rows;
                //ChangeGrid(ColDiff, RowDiff);
                //Grid.ResetGrid();
                //Grid.LoadLevel(NewLevel);
                Grid.Container.Destroy = true;
                Grid = new DebugGrid((int)Notification.Data);
                Container.ObjectsToLoad.Add(Grid);
                UpdateButtons();
            }
        }
        private void ChangeGrid(int ChangeCol, int ChangeRow)
        {
            Grid.SetBorders(false);
            Grid.SaveLevel(0);
            //Rows += ChangeRow;
            //Cols += ChangeCol;
            //UpdateButtons(ChangeCol, ChangeRow);
            Grid.Container.Destroy = true;
            //Grid = new DebugGrid(Cols, Rows);
            Grid = new DebugGrid(Cols + ChangeCol, Rows + ChangeRow);
            Grid.LoadLevel(0);
            Container.ObjectsToLoad.Add(Grid);
            UpdateButtons();
        }
        //private void UpdateButtons(int ChangeCol, int ChangeRow)
        private void UpdateButtons()
        {
            //Vector2 ChangePosition = new Vector2((ChangeCol * Grid.CellSize) + (ChangeCol * 3), (ChangeRow * Grid.CellSize) + (ChangeRow * 3));
            //Vector2 NewMousePos = Mouse.GetState().Position.ToVector2() + ChangePosition;
            //Mouse.SetPosition((int)NewMousePos.X, (int)NewMousePos.Y);

            int MaxRows = 20;
            int MaxCols = 20;
            int MinRows = 5;
            int MinCols = 5;

            //ColDownButton.Container.MoveAllChildren(ColDownButton, ColDownButton.Transform.Pos + ChangePosition);
            //ColUpButton.Container.MoveAllChildren(ColUpButton, ColUpButton.Transform.Pos + ChangePosition);
            Vector2 NewCDBPos = Grid.Transform.Center + new Vector2(10 + Grid.Transform.Width / 2, 0);
            Vector2 NewCUBPos = Grid.Transform.Center + new Vector2(25 + Grid.Transform.Width / 2, 0);
            ColDownButton.Container.MoveAllChildren(ColDownButton, NewCDBPos);
            ColUpButton.Container.MoveAllChildren(ColUpButton, NewCUBPos);
            if (Cols <= MinCols + 2) ColDownButton.IsActive = false;
            else ColDownButton.IsActive = true;
            if (Cols >= MaxCols + 2) ColUpButton.IsActive = false;
            else ColUpButton.IsActive = true;

            //RowDownButton.Container.MoveAllChildren(RowDownButton, RowDownButton.Transform.Pos + ChangePosition);
            //RowUpButton.Container.MoveAllChildren(RowUpButton, RowUpButton.Transform.Pos + ChangePosition);
            Vector2 NewRDBPos = Grid.Transform.Center + new Vector2(0, 10 + Grid.Transform.Height / 2);
            Vector2 NewRUBPos = Grid.Transform.Center + new Vector2(0, 25 + Grid.Transform.Height / 2);
            RowDownButton.Container.MoveAllChildren(RowDownButton, NewRDBPos);
            RowUpButton.Container.MoveAllChildren(RowUpButton, NewRUBPos);
            if (Rows <= MinRows + 2) RowDownButton.IsActive = false;
            else RowDownButton.IsActive = true;
            if (Rows >= MaxRows + 2) RowUpButton.IsActive = false;
            else RowUpButton.IsActive = true;
        }
    }
}
