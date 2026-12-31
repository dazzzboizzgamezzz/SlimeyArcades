using Microsoft.Xna.Framework;
using Slimey_Arcades.Scenes;
//using System.Collections.Generic;

namespace Slimey_Arcades
{
    public class TitleScene :Scene
    {
        public TitleScene() : base (Color.CornflowerBlue)
        {

        }
        public override void Load()
        {
            Text Title = new Text(new Transform(400, 100, 300, 100), "Slimey Arcades", NewScale: 0.5f);
            Container.ObjectsToLoad.Add(Title);

            Button LevelSelect = new Button(new Transform(500, 400, 200, 50), Shapes.Square, Color.Gray, "Level Select", true);
            LevelSelect.Function = () => { NextScene = new LevelSelectScene(); };
            Container.ObjectsToLoad.Add(LevelSelect);

            Button Debug = new Button(new Transform(200, 400, 200, 50), Shapes.Square, Color.Gray, "Debug", true);
            //Debug.Function = () => { NextScene = new DebugScene(); };
            DebugSaveData DefaultDebug = new DebugSaveData(-1, null, 0);
            Debug.Function = () => { NextScene = new DebugScene(DefaultDebug); };
            Container.ObjectsToLoad.Add(Debug);

            //Button Options = new Button(new Transform(800, 400, 200, 50), Shapes.Square, Color.Gray, "Options", true);
            //Options.Function = () => { };
            //Container.ObjectsToLoad.Add(Options);
        }
    }
}
