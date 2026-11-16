using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Reflection;

namespace Slimey_Arcades
{
    public class LevelGrid : Grid
    {
        private List<Keys> PressedKeys { get; set; } = new();
        private List<Slime> ActiveSlimes { get; set; } = new();
        private Slime Player { get; set; }
        private Polygon WallOutline { get; set; }
        private int Timer { get; set; } = 0;
        private bool Paused { get; set; } = false;
        private Stack<MoveData> MoveList { get; init; } = new();
        public LevelGrid(int X, int Y, int Level) : base(X, Y, NewLevel: Level, BGColor: Color.DarkMagenta, NewCellGap: 2)
        {
            LoadLevel(Level);

            Player = Slimes[0];
            ActiveSlimes.Add(Player);
            MoveSlimesToTargets();

            WallOutline = new Polygon(new Transform(-300, -200, 50, 50), Color.Red);
            WallOutline.Sprite.Texture = Shapes.MakeOutline(Cells[0, 0].Transform.Rect);
            WallOutline.Sprite.LayerData.LayerDepth += 2;
            Container.ObjectsToLoad.Add(WallOutline);
        }
        public override void Update()
        {
            try
            {
                if (!Paused)
                {
                    List<Keys> CurrentKeys = Keyboard.GetState().GetPressedKeys().ToList();
                    foreach (Keys Key in CurrentKeys) 
                    { 
                        if (KeyManager.ArrowKeys.ContainsKey(Key) && !PressedKeys.Contains(Key))
                        {
                            PressedKeys.Add(Key);
                            Move(KeyManager.ArrowKeys[Key]);
                        }
                        bool CanRotate = true;
                        foreach (Keys OtherKey in PressedKeys) 
                        {
                            if (KeyManager.ArrowKeys.ContainsKey(OtherKey)) { CanRotate = false; break; }
                        }
                        if (CanRotate && !PressedKeys.Contains(Key))
                        {
                            if (Key == Keys.Q) { Rotate("CounterClockwise"); PressedKeys.Add(Key); }
                            if (Key == Keys.E) { Rotate("Clockwise"); PressedKeys.Add(Key); }
                        }
                        if (Key == Keys.Z && !PressedKeys.Contains(Keys.Z) && MoveList.Count > 0 )
                        {
                            UndoMove();
                            PressedKeys.Add(Keys.Z);
                        }
                    }
                    //Prevents the key buttons from being held down
                    for (int i = 0; i < PressedKeys.Count; i++)
                    {
                        Keys Key = PressedKeys[i];
                        if (Keyboard.GetState().IsKeyUp(Key)) { PressedKeys.Remove(Key); i--; }
                    }
                }
                //Reset the wall outline after a certain time, which is set in the rotation function
                if (Timer >= 0)
                {
                    Timer--;
                    if (Timer == 0) WallOutline.Transform.Pos = new Vector2(-100, -100);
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
            switch (Notification.Type)
            {
                case NOTTYPES.PAUSED:
                    Paused = Paused ? false : true;
                    break;
            }
        }
        private void Move(string Direction)
        {
            List<Cell> TargetCells = new();

            foreach (Slime Slime in ActiveSlimes)
            {
                Slime.TargetCell = GetTargetCell(Slime.TargetCell, Direction);
            }

            if (GetCellCount(CELLOBJECTS.WALL) > 0)
            {
                foreach(Slime Slime in ActiveSlimes)
                {
                    Slime.TargetCell = GetCell(Slime.Col, Slime.Row);
                }
                return;
            }

            foreach (Slime Slime in ActiveSlimes)
            {
                if (Slime.TargetCell.Properties.Contains(CELLOBJECTS.RSWITCH)) { SwitchRedBlue(CELLOBJECTS.RSWITCH); break; }
                else if (Slime.TargetCell.Properties.Contains(CELLOBJECTS.BSWITCH)) { SwitchRedBlue(CELLOBJECTS.BSWITCH); break; }
            }

            BarrelCollision(Direction);

            CutSlimes();

            if (PitCheck()) return;

            StoreMoveData();

            MoveSlimesToTargets();
            
            if (GetCellCount(CELLOBJECTS.ICE) > 0)
            {
                Move(Direction);
            }
        }
        private int GetCellCount(CELLOBJECTS CellType)
        {
            int CellCount = 0;

            foreach(Slime Slime in ActiveSlimes)
            {
                if (Slime.TargetCell.Properties.Contains(CellType))
                {
                    CellCount++;
                }
            }

            return CellCount;
        }
        private bool PitCheck()
        {
            bool HitPit = false;
            if (GetCellCount(CELLOBJECTS.PIT) == ActiveSlimes.Count)
            {
                foreach (Slime Slime in ActiveSlimes)
                {
                    Slime.TargetCell = null;
                    Slime.MoveToTarget();
                }
                Notification Notification = new Notification(NOTTYPES.LOSE);
                Notifier.SendNotification(Notification);
                HitPit = true;
            }
            return HitPit;
        }
        private void MoveSlimesToTargets()
        {
            for (int i = 0; i < ActiveSlimes.Count; i++)
            {
                Slime Slime = ActiveSlimes[i];
                Slime.MoveToTarget();
                Fusion(Slime);
            }
            foreach (Slime Slime in Slimes) { Slime.WasCut = false; }
            ActiveSlimes = ActiveSlimes.OrderBy(Slime => Slime.DistanceToCenter).ToList();
            StretchSlimes();
            CheckWin();
        }
        private void StoreMoveData()
        {
            //Slime[] ActiveSlimeCopy = new Slime[ActiveSlimes.Count];
            //ActiveSlimes.CopyTo(ActiveSlimeCopy);
            List<Slime> ActiveSlimesCopy = new();
            foreach (Slime Slime in ActiveSlimes) ActiveSlimesCopy.Add(Slime.Clone());
            MoveData LastMove = new MoveData(ActiveSlimesCopy, GridState);
            MoveList.Push(LastMove);
        }
        private void StretchSlimes()
        {
            foreach (Slime Slime in ActiveSlimes)
            {
                Slime.Transform.Width = 40;
                Slime.Transform.Height = 40;
            }
            
            List<Slime> SlimesToSort;
            SlimesToSort = new(ActiveSlimes.OrderBy(o => o.Col).ThenBy(o => o.Row));
            for (int i = 0; i < SlimesToSort.Count; i++)
            {
                Slime Slime = SlimesToSort[i];
                for (int j = i + 1; j < SlimesToSort.Count; j++)
                {
                    Slime OtherSlime = SlimesToSort[j];
                    Vector2 RelativePos = new Vector2(OtherSlime.Col - Slime.Col, OtherSlime.Row - Slime.Row);
                    if (RelativePos == new Vector2(1, 0))
                    {
                        Slime.Transform.Width += 6;
                        OtherSlime.Transform.Width += 6;
                        OtherSlime.Transform.X += -6;
                    }
                    if (RelativePos == new Vector2(0, 1))
                    {
                        Slime.Transform.Height += 6;
                        OtherSlime.Transform.Height += 6;
                        OtherSlime.Transform.Y += -6;
                    }
                }
            }
        }
        private Cell GetTargetCell(Cell StartingCell, string Direction)
        {
            if (StartingCell == null) return null;
            Cell TargetCell;
            int ColOffset = 0;
            int RowOffset = 0;
            switch (Direction)
            {
                case "Down": RowOffset = 1; break;
                case "Up": RowOffset = -1; break;
                case "Right": ColOffset = 1; break;
                case "Left": ColOffset = -1; break;
            }
            TargetCell = GetCell(StartingCell.Col + ColOffset, StartingCell.Row + RowOffset);
            return TargetCell;
        }
        private void CutSlimes()
        {
            if (ActiveSlimes.Count == 1) return;

            HashSet<Slime> SlimesToCheck = new();
            SlimesToCheck.Add(Player);

            Dictionary<Vector2, Slime> SlimeTargetCells = new();
            foreach (Slime Slime in ActiveSlimes) SlimeTargetCells.Add(Slime.TargetCell.ColRowVec, Slime);

            for (int i = 0; i < SlimesToCheck.Count; i++)
            {
                Slime Slime = SlimesToCheck.Take(i + 1).Last();
                foreach (Cell Neighbor in GetNeighbors(Slime.TargetCell))
                {
                    if (SlimeTargetCells.Keys.Contains(Neighbor.ColRowVec))
                    {
                        Slime NeighborSlime = SlimeTargetCells[Neighbor.ColRowVec];
                        if (!CompareCutters(Slime.TargetCell, Neighbor))
                        {
                            SlimesToCheck.Add(NeighborSlime);
                        }
                        else if (!SlimesToCheck.Contains(SlimeTargetCells[Neighbor.ColRowVec]))
                        {
                            NeighborSlime.WasCut = true;
                            SlimeTargetCells.Remove(NeighborSlime.TargetCell.ColRowVec);
                            NeighborSlime.MoveToTarget();
                            i--;
                        }
                    }
                }
            }

            if (SlimesToCheck.Count != ActiveSlimes.Count)
            {
                //foreach(Slime Slime in ActiveSlimes)
                //{
                //    Slime.MoveToTarget();
                //    if (Slime.IsBarrel)
                //    {
                //        Slime.TargetCell.Barrel = Slime;
                //    }
                //}
                ActiveSlimes = SlimesToCheck.ToList();
            }
        }
        private bool CompareCutters(Cell StartCell, Cell Neighbor)
        {
            foreach(CELLOBJECTS Cutter in StartCell.GetCutters())
            {
                foreach (CELLOBJECTS NeighborCutter in Neighbor.GetCutters())
                {
                    if (Cutter == CELLOBJECTS.RCUTTER && NeighborCutter == CELLOBJECTS.LCUTTER
                     || Cutter == CELLOBJECTS.LCUTTER && NeighborCutter == CELLOBJECTS.RCUTTER
                     || Cutter == CELLOBJECTS.UCUTTER && NeighborCutter == CELLOBJECTS.DCUTTER
                     || Cutter == CELLOBJECTS.DCUTTER && NeighborCutter == CELLOBJECTS.UCUTTER)
                        return true;
                }
            }
            return false;
        }
        private void BarrelCollision(string Direction)
        {
            foreach (Slime Slime in ActiveSlimes)
            {
                if (!Slime.IsBarrel) continue;

                if (Slime.TargetCell.Barrel != null)
                {
                    Slime TargetBarrel = Slime.TargetCell.Barrel;
                    TargetBarrel.TargetCell.Barrel = null;
                    Cell BarrelTarget = GetTargetCell(TargetBarrel, Direction);
                    TargetBarrel.TargetCell = BarrelTarget;
                    TargetBarrel.MoveToTarget();
                    BarrelTarget.Barrel = TargetBarrel;
                }
            }
        }
        private void Fusion(Slime StartingSlime)
        {
            //bool IsSlime = StartingSlime.IsBarrel;
            bool WasCut = StartingSlime.WasCut;
            Cell StartingCell = StartingSlime.TargetCell;
            List<Cell> Neighbors = new()
            {
                GetTargetCell(StartingCell, "Up"),
                GetTargetCell(StartingCell, "Down"),
                GetTargetCell(StartingCell, "Left"),
                GetTargetCell(StartingCell, "Right"),
            };
            foreach(Cell Neighbor in Neighbors)
            {
                //if (WasCut && StartingCell.HasCutter() && Neighbor.HasCutter())
                if (Neighbor == null || (WasCut && StartingCell.HasCutter() && Neighbor.HasCutter()))
                {
                    continue;
                }
                //if (Neighbor.Barrel != null && IsSlime)
                if (Neighbor.Barrel != null && !StartingSlime.IsBarrel)
                {
                    if (Neighbor.Barrel.WasCut)
                    {
                        Neighbor.Barrel.WasCut = false;
                    }
                    else
                    {
                        ActiveSlimes.Add(Neighbor.Barrel);
                        Neighbor.Barrel = null;
                    }
                }
                foreach(Slime Slime in Slimes)
                {
                    if (ActiveSlimes.Contains(Slime) || Slime.ColRowVec == new Vector2(-1, -1) || Slime.WasCut) continue;
                    if (Slime.ColRowVec == Neighbor.ColRowVec)
                    {
                        Slime.LastCell = Neighbor;
                        Slime.DistanceToCenter = StartingSlime.DistanceToCenter + 1;
                        ActiveSlimes.Add(Slime);
                    }
                }
            }
        }
        private void CheckWin()
        {
            bool Winning = false;
            foreach (Slime Slime in Slimes)
            {
                if (Slime.ColRowVec != new Vector2(-1, -1))
                {
                    if (!ActiveSlimes.Contains(Slime)) { Winning = false; break; }
                    
                    Cell SlimeCell = GetCell(Slime.Col, Slime.Row);
                    if (SlimeCell.Properties.Count == 0) { Winning = false; break; }

                    CELLOBJECTS SlimeType = (CELLOBJECTS)(-1);
                    switch (Slime.Type)
                    {
                        case 0: SlimeType = CELLOBJECTS.GGOAL; break;
                        case 1: SlimeType = CELLOBJECTS.RGOAL; break;
                        case 2: SlimeType = CELLOBJECTS.BGOAL; break;
                        case 3: SlimeType = CELLOBJECTS.YGOAL; break;
                        case 4: SlimeType = CELLOBJECTS.PGOAL; break;
                    }

                    foreach(CELLOBJECTS Property in SlimeCell.Properties)
                    {
                        if (Property == SlimeType) Winning = true;
                        else Winning = false;
                    }

                    if (!Winning) break;
                }
            }
            if (Winning)
            {
                Notification Notification = new Notification(NOTTYPES.WIN);
                Notifier.SendNotification(Notification);
            }
        }
        private Slime CheckForSlimes(Cell TargetCell)
        {
            Slime FoundSlime = null;

            if (TargetCell.Barrel != null)
            {
                FoundSlime = TargetCell.Barrel;
            }
            else
            {
                foreach (Slime Slime in Slimes)
                {
                    if (Slime.ColRowVec == TargetCell.ColRowVec)
                    {
                        FoundSlime = Slime;
                        break;
                    }
                }
            }
            return FoundSlime;
        }
        private void Rotate(string Direction)
        {
            //if (ActiveSlimes.Count == 1) return;
            if (ActiveSlimes.Count > 1)
            {

            List<Slime> SlimesToRotate = new(ActiveSlimes);

            for (int i = 1; i < SlimesToRotate.Count; i++)
            {
                Slime Slime = SlimesToRotate[i];

                Vector2 RelPos = Slime.ColRowVec - Player.ColRowVec;
                Vector2 TargetPos = Vector2.Zero;

                if (Direction == "Clockwise") TargetPos = new Vector2(-RelPos.Y, RelPos.X);
                if (Direction == "CounterClockwise") TargetPos = new Vector2(RelPos.Y, -RelPos.X);

                Vector2 NextPos = RelPos;
                Vector2 MovePos = (Math.Abs(RelPos.X) < Math.Abs(NextPos.Y)) ?
                    MovePos = (NextPos.X < TargetPos.X) ? new Vector2(1, 0) : new Vector2(-1, 0) :
                    MovePos = (NextPos.Y < TargetPos.Y) ? new Vector2(0, 1) : new Vector2(0, -1);

                //bool FoundSlime = false;
                Vector2 FusionTarget = MovePos;

                while (NextPos != TargetPos)
                {
                    if (Math.Abs(MovePos.X) == 1 && NextPos.X == TargetPos.X)
                    {
                        MovePos = (NextPos.Y < TargetPos.Y) ? new Vector2(0, 1) : new Vector2(0, -1);
                    }
                    if (Math.Abs(MovePos.Y) == 1 && NextPos.Y == TargetPos.Y)
                    {
                        MovePos = (NextPos.X < TargetPos.X) ? new Vector2(1, 0) : new Vector2(-1, 0);
                    }
                        //MovePos = GetRotateMoveDirection(MovePos, NextPos, TargetPos);

                    NextPos += MovePos;

                    Cell NextCell = GetCell(Player.ColRowVec + NextPos);

                    if (NextCell.Properties.Contains(CELLOBJECTS.WALL)) { StopRotating(NextCell); return; }
                    //there is a bug if you collide with two slimes before hitting a wall, only one slime will fuse, fix when adding in barrel on barrel collisions.
                    //if (!FoundSlime)
                    //{
                    Slime NeighborSlime = CheckForSlimes(NextCell);
                    if (NeighborSlime == null) continue;
                    if (Slime.IsBarrel && NeighborSlime.IsBarrel)
                    {
                        //MovePos = GetRotateMoveDirection(MovePos, NextPos, TargetPos);
                        GetCell(NeighborSlime.Col, NeighborSlime.Row).Barrel = null;
                        NeighborSlime.TargetCell = GetCell(NextCell.ColRowVec + MovePos);
                        NeighborSlime.MoveToTarget();
                        NeighborSlime.TargetCell.Barrel = NeighborSlime;
                    }
                    else if (!SlimesToRotate.Contains(NeighborSlime))
                    //if (NeighborSlime != null && !SlimesToRotate.Contains(NeighborSlime))
                    {
                        //FoundSlime = true;
                        NeighborSlime.DistanceToCenter = Slime.DistanceToCenter + 1;
                        ActiveSlimes.Add(NeighborSlime);
                        SlimesToRotate.Add(NeighborSlime);
                        //NeighborSlime.TargetCell = GetCell(Slime.ColRowVec + MovePos);
                        NeighborSlime.TargetCell = GetCell(Slime.ColRowVec + FusionTarget);
                        NeighborSlime.MoveToTarget();

                        if (FusionTarget.X > 0) FusionTarget += Vector2.UnitX;    
                        if (FusionTarget.X < 0) FusionTarget -= Vector2.UnitX;    
                        if (FusionTarget.Y > 0) FusionTarget += Vector2.UnitY;    
                        if (FusionTarget.Y < 0) FusionTarget -= Vector2.UnitY;    
                    }
                    //}
                }
                Slime.TargetCell = GetCell(TargetPos + Player.ColRowVec);
            }

            ActiveSlimes = SlimesToRotate;

            foreach (Slime Slime in ActiveSlimes)
            {
                if (Slime.TargetCell.Properties.Contains(CELLOBJECTS.RSWITCH)) { SwitchRedBlue(CELLOBJECTS.RSWITCH); break; }
                else if (Slime.TargetCell.Properties.Contains(CELLOBJECTS.BSWITCH)) { SwitchRedBlue(CELLOBJECTS.BSWITCH); break; }
            }

            }

            if (PitCheck()) return;

            CutSlimes();

            MoveSlimesToTargets();
        }

        //private Vector2 GetRotateMoveDirection(Vector2 MovePos, Vector2 NextPos, Vector2 TargetPos)
        //{
        //    Vector2 NewMovePos = MovePos;
        //    if (Math.Abs(MovePos.X) == 1 && NextPos.X == TargetPos.X)
        //    {
        //        NewMovePos = (NextPos.Y < TargetPos.Y) ? new Vector2(0, 1) : new Vector2(0, -1);
        //    }
        //    if (Math.Abs(MovePos.Y) == 1 && NextPos.Y == TargetPos.Y)
        //    {
        //        NewMovePos = (NextPos.X < TargetPos.X) ? new Vector2(1, 0) : new Vector2(-1, 0);
        //    }
        //    return NewMovePos;
        //}
        private void StopRotating(Cell TargetCell) 
        {
            WallOutline.Transform.Pos = new Vector2(TargetCell.Transform.Pos.X, TargetCell.Transform.Pos.Y);
            Timer = 60;
            foreach (Slime Slime in ActiveSlimes)
            {
                Slime.TargetCell = GetCell(Slime.Col, Slime.Row);
            }
        }
        private void UndoMove()
        {
            //undoing the move after a fused slime has been cut on ice will not return the cut slime to its original position. Fix later.
            MoveData LastMove = MoveList.Pop();
            //List<Slime> LastSlimes = LastMove.ActiveSlimes;
            List<Guid> LastSlimeIDs = LastMove.ActiveSlimes.Select(Slime => Slime.ID).ToList();
            if (LastMove.GridState != GridState) SwitchRedBlue(LastMove.GridState);
            List<Guid> ActiveSlimeIDs = ActiveSlimes.Select(Slime => Slime.ID).ToList();

            //foreach (Slime OldSlime in LastSlimes)
            foreach (Guid OldSlimeID in LastSlimeIDs)
            {
                Slime OldSlime = LastMove.ActiveSlimes.Find(Slime => Slime.ID == OldSlimeID);
                Cell OldCell = GetCell(OldSlime.ColRowVec);
                //if (!ActiveSlimes.Contains(OldSlime))
                if (!ActiveSlimeIDs.Contains(OldSlimeID))
                {
                    Slime SlimeToAdd = GetCellSlime(OldSlime.TargetCell);
                    if (SlimeToAdd != null)
                    {
                        //SlimeToAdd = OldSlime;
                        //SlimeToAdd.CopyProperties(OldSlime);
                        //if (SlimeToAdd.IsBarrel) GetCell(SlimeToAdd.ColRowVec).Barrel = null;
                        SlimeToAdd.TargetCell = OldCell;
                        if (SlimeToAdd.IsBarrel) OldCell.Barrel = null;
                        ActiveSlimes.Add(SlimeToAdd);
                        SlimeToAdd.MoveToTarget();
                    }
                }

                for (int i = 0; i < ActiveSlimes.Count; i++)
                {
                    Slime Slime = ActiveSlimes[i];
                    //if (!LastSlimes.Contains(Slime))
                    if (!LastSlimeIDs.Contains(Slime.ID))
                    {
                        ActiveSlimes.Remove(Slime);
                        ActiveSlimeIDs.Remove(Slime.ID);
                        Slime.TargetCell = Slime.LastCell;
                        //Slime.MoveToTarget();
                        if (Slime.IsBarrel) GetCell(Slime.TargetCell.ColRowVec).Barrel = Slime;
                        i--;
                    }
                    else if (Slime.ID == OldSlime.ID)
                    {
                        //Slime = OldSlime;
                        //Slime.CopyProperties(OldSlime);
                        //Slime.MoveToTarget();
                        Slime.TargetCell = OldCell;
                    }
                    Slime.MoveToTarget();
                }
            }

            if (GetCellCount(CELLOBJECTS.ICE) > 0)
            {
                UndoMove();
            }
        }
    }
    public class MoveData
    {
        public List<Slime> ActiveSlimes { get; init; }
        public CELLOBJECTS GridState { get; init; }
        public MoveData(List<Slime> NewActiveSlimes, CELLOBJECTS NewGridState)
        {
            ActiveSlimes = NewActiveSlimes;
            GridState = NewGridState;
        }
    }
    
}
