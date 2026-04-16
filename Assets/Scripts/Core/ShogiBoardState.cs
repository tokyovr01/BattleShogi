using System.Collections.Generic;
using UnityEngine;

namespace BattleShogi.Core
{
    public class PieceData
    {
        public PieceType Type;
        public PieceColor Color;
        public int X; // 0 to 8 (0 is File 9, 8 is File 1)
        public int Y; // 0 to 8 (0 is Rank i, 8 is Rank a)
        public bool IsCaptured;
    }

    public class ShogiBoardState
    {
        public PieceData[,] Board = new PieceData[9, 9];
        public List<PieceData> CapturedWhite = new List<PieceData>();
        public List<PieceData> CapturedBlack = new List<PieceData>();

        public PieceColor CurrentTurn = PieceColor.Black;

        public void InitializeStandardBoard()
        {
            Board = new PieceData[9, 9];
            CapturedWhite.Clear();
            CapturedBlack.Clear();
            CurrentTurn = PieceColor.Black;

            // Pawns
            for (int x = 0; x < 9; x++)
            {
                AddPiece(PieceType.Pawn, PieceColor.White, x, 6);
                AddPiece(PieceType.Pawn, PieceColor.Black, x, 2);
            }

            // Lances
            AddPiece(PieceType.Lance, PieceColor.White, 0, 8);
            AddPiece(PieceType.Lance, PieceColor.White, 8, 8);
            AddPiece(PieceType.Lance, PieceColor.Black, 0, 0);
            AddPiece(PieceType.Lance, PieceColor.Black, 8, 0);

            // Knights
            AddPiece(PieceType.Knight, PieceColor.White, 1, 8);
            AddPiece(PieceType.Knight, PieceColor.White, 7, 8);
            AddPiece(PieceType.Knight, PieceColor.Black, 1, 0);
            AddPiece(PieceType.Knight, PieceColor.Black, 7, 0);

            // Silvers
            AddPiece(PieceType.Silver, PieceColor.White, 2, 8);
            AddPiece(PieceType.Silver, PieceColor.White, 6, 8);
            AddPiece(PieceType.Silver, PieceColor.Black, 2, 0);
            AddPiece(PieceType.Silver, PieceColor.Black, 6, 0);

            // Golds
            AddPiece(PieceType.Gold, PieceColor.White, 3, 8);
            AddPiece(PieceType.Gold, PieceColor.White, 5, 8);
            AddPiece(PieceType.Gold, PieceColor.Black, 3, 0);
            AddPiece(PieceType.Gold, PieceColor.Black, 5, 0);

            // Kings
            AddPiece(PieceType.King, PieceColor.White, 4, 8);
            AddPiece(PieceType.King, PieceColor.Black, 4, 0);

            // Rook and Bishop
            AddPiece(PieceType.Rook, PieceColor.White, 1, 7);
            AddPiece(PieceType.Bishop, PieceColor.White, 7, 7);
            AddPiece(PieceType.Rook, PieceColor.Black, 7, 1);
            AddPiece(PieceType.Bishop, PieceColor.Black, 1, 1);
        }

        private void AddPiece(PieceType type, PieceColor color, int x, int y)
        {
            var p = new PieceData { Type = type, Color = color, X = x, Y = y, IsCaptured = false };
            Board[x, y] = p;
        }

        public PieceData GetPieceAt(int x, int y)
        {
            if (x < 0 || x > 8 || y < 0 || y > 8) return null;
            return Board[x, y];
        }

        public void MovePiece(int fromX, int fromY, int toX, int toY, bool promote)
        {
            var p = Board[fromX, fromY];
            if (p == null) return;

            var target = Board[toX, toY];
            if (target != null)
            {
                CapturePiece(target);
            }

            Board[fromX, fromY] = null;
            Board[toX, toY] = p;
            p.X = toX;
            p.Y = toY;

            if (promote)
            {
                p.Type = ShogiRules.GetPromotedPiece(p.Type);
            }
        }

        public void DropPiece(PieceData p, int toX, int toY)
        {
            if (p.Color == PieceColor.Black) CapturedBlack.Remove(p);
            else CapturedWhite.Remove(p);

            p.IsCaptured = false;
            p.X = toX;
            p.Y = toY;
            Board[toX, toY] = p;
        }

        private void CapturePiece(PieceData p)
        {
            p.Type = ShogiRules.GetDemotedPiece(p.Type);
            p.Color = (p.Color == PieceColor.Black) ? PieceColor.White : PieceColor.Black;
            p.IsCaptured = true;
            p.X = -1;
            p.Y = -1;

            if (p.Color == PieceColor.Black) CapturedBlack.Add(p);
            else CapturedWhite.Add(p);
        }

        public bool IsValidCoord(int x, int y)
        {
            return x >= 0 && x < 9 && y >= 0 && y < 9;
        }

        public List<Vector2Int> GetValidMoves(PieceData piece)
        {
            var validMoves = new List<Vector2Int>();
            if (piece.IsCaptured)
            {
                // Drop logic
                for (int x = 0; x < 9; x++)
                {
                    for (int y = 0; y < 9; y++)
                    {
                        if (Board[x, y] == null)
                        {
                            // Nifu check
                            if (piece.Type == PieceType.Pawn)
                            {
                                bool hasPawn = false;
                                for (int rank = 0; rank < 9; rank++)
                                {
                                    var checkPiece = Board[x, rank];
                                    if (checkPiece != null && checkPiece.Type == PieceType.Pawn && checkPiece.Color == piece.Color)
                                    {
                                        hasPawn = true;
                                        break;
                                    }
                                }
                                if (hasPawn) continue;
                                
                                // Cannot drop where it has no moves left
                                if (piece.Color == PieceColor.Black && y == 8) continue;
                                if (piece.Color == PieceColor.White && y == 0) continue;
                            }
                            if (piece.Type == PieceType.Lance)
                            {
                                if (piece.Color == PieceColor.Black && y == 8) continue;
                                if (piece.Color == PieceColor.White && y == 0) continue;
                            }
                            if (piece.Type == PieceType.Knight)
                            {
                                if (piece.Color == PieceColor.Black && y >= 7) continue;
                                if (piece.Color == PieceColor.White && y <= 1) continue;
                            }

                            validMoves.Add(new Vector2Int(x, y));
                        }
                    }
                }
                return validMoves;
            }

            var rays = ShogiRules.GetMovePatterns(piece.Type);
            int dirY = (piece.Color == PieceColor.Black) ? 1 : -1;
            // Shogi x-axis moves reflect for pieces assuming they symmetric. 
            // Wait, Gold has diagonals forward-left and forward-right. In our setup, x doesn't need to be inverted based on color for symmetry because x is symmetric except for some pieces? Actually all pieces are symmetric on X.
            // dirX doesn't matter for symmetry if we just use the raw move vectors.
            
            foreach (var ray in rays)
            {
                foreach (var step in ray)
                {
                    int nx = piece.X + step.x; // +x is to the left from Black's view? Black is at y=0, looking at y=8. x=0 is file 9 (left). So x increases going right.
                    // Wait, file 9 is on the left when Sente looks at the board. So x=0 is left, x=8 is right.
                    // A step of (1, 1) means +1 x (right), +1 y (forward). Correct.
                    int ny = piece.Y + (step.y * dirY);

                    if (!IsValidCoord(nx, ny)) break;

                    var target = Board[nx, ny];
                    if (target == null)
                    {
                        validMoves.Add(new Vector2Int(nx, ny));
                    }
                    else
                    {
                        if (target.Color != piece.Color)
                        {
                            validMoves.Add(new Vector2Int(nx, ny));
                        }
                        break; // Blocked by piece (enemy or friendly) stop ray
                    }
                }
            }

            return validMoves;
        }

        // Generate an SFEN-like string for Gemini prompt
        public string GetBoardString()
        {
            string s = "Current Player: " + CurrentTurn.ToString() + "\n";
            s += "Board (9-1 from left to right, a-i from top to bottom. Sente is at bottom, Gote is at top)\n";
            for (int y = 8; y >= 0; y--)
            {
                s += $"Rank {(char)('a' + (8 - y))}: ";
                for (int x = 0; x < 9; x++)
                {
                    var p = Board[x, y];
                    if (p == null) s += ". ";
                    else
                    {
                        string mark = p.Color == PieceColor.Black ? "^" : "v";
                        s += mark + ShogiRules.GetKanji(p.Type) + " ";
                    }
                }
                s += "\n";
            }
            s += "Sente Hands (Black): ";
            foreach(var p in CapturedBlack) s += ShogiRules.GetKanji(p.Type) + " ";
            s += "\n";
            
            s += "Gote Hands (White): ";
            foreach(var p in CapturedWhite) s += ShogiRules.GetKanji(p.Type) + " ";
            s += "\n";

            return s;
        }
    }
}
