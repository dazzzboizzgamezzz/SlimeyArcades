using Microsoft.Xna.Framework;
using Slimey_Arcades.Scenes;

namespace Slimey_Arcades
{
    public class LevelScene : Scene
    {
        public int Level { get; set; }
        private PauseWindow PauseWindow { get; set; }
        private Button MenuButton { get; set; }
        private LevelGrid LevelGrid { get; set; } = null;
        //public bool Debug { get; init; } = false;
        private DebugSaveData SaveData { get; init; }
        //public LevelScene(int NewLevel) : base (Color.CornflowerBlue)
        public LevelScene(int NewLevel, DebugSaveData NewSaveData = null) : base (Color.CornflowerBlue)
        {
            Level = NewLevel;
            SaveData = NewSaveData;
        }
        public override void Load()
        {
            Container.LoadObjects(this);
            PauseWindow = new PauseWindow(new Vector2(400, 300), Level);
            Container.ObjectsToLoad.Add(PauseWindow);
            Container.LoadObjects(this, 3);

            //LevelGrid = new LevelGrid(200, 100, Level);
            LevelGrid = new LevelGrid(200, 50, Level);
            Container.ObjectsToLoad.Add(LevelGrid);

            Transform MenuButtonTransform = new Transform(900, 300, 200, 50);

            //if (!Debug)
            if (SaveData == null)
            {
                //MenuButton = new Button(new Transform(800, 300, 200, 50), Shapes.Square, Color.Gray, "Return to level select");
                MenuButton = new Button(MenuButtonTransform, Shapes.Square, Color.Gray, "Return to level select");
                MenuButton.Function = () =>
                {
                    LevelSelectScene NewScene = new LevelSelectScene();
                    NextScene = NewScene;
                };
            }
            else
            {
                //MenuButton = new Button(new Transform(800, 300, 200, 50), Shapes.Square, Color.Gray, "Return to debug");
                MenuButton = new Button(MenuButtonTransform, Shapes.Square, Color.Gray, "Return to debug");
                MenuButton.Function = () =>
                {
                    //NextScene = new DebugScene(true);
                    NextScene = new DebugScene(SaveData);
                };
            }
            Container.ObjectsToLoad.Add(MenuButton);
        }
    }
}
