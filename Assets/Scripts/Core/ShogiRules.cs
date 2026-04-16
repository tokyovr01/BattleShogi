using System.Collections.Generic;
using UnityEngine;

namespace BattleShogi.Core
{
    public static class ShogiRules
    {
        // 0,0 is bottom left (Sente's view).
        // x goes right, y goes up.
        // Sente (Black) moves UP (+y). Gote (White) moves DOWN (-y).
        
        public static bool IsPromotable(PieceType type)
        {
            return type == PieceType.Pawn || type == PieceType.Lance || 
                   type == PieceType.Knight || type == PieceType.Silver || 
                   type == PieceType.Bishop || type == PieceType.Rook;
        }

        public static PieceType GetPromotedPiece(PieceType type)
        {
            switch (type)
            {
                case PieceType.Pawn: return PieceType.PromotedPawn;
                case PieceType.Lance: return PieceType.PromotedLance;
                case PieceType.Knight: return PieceType.PromotedKnight;
                case PieceType.Silver: return PieceType.PromotedSilver;
                case PieceType.Bishop: return PieceType.PromotedBishop;
                case PieceType.Rook: return PieceType.PromotedRook;
                default: return type;
            }
        }

        public static PieceType GetDemotedPiece(PieceType type)
        {
            switch (type)
            {
                case PieceType.PromotedPawn: return PieceType.Pawn;
                case PieceType.PromotedLance: return PieceType.Lance;
                case PieceType.PromotedKnight: return PieceType.Knight;
                case PieceType.PromotedSilver: return PieceType.Silver;
                case PieceType.PromotedBishop: return PieceType.Bishop;
                case PieceType.PromotedRook: return PieceType.Rook;
                default: return type;
            }
        }

        // Returns true if the piece is in the promotion zone for the given color
        public static bool IsInPromotionZone(int y, PieceColor color)
        {
            if (color == PieceColor.Black) return y >= 6; // Sente: ranks 7,8,9 (index 6,7,8)
            else if (color == PieceColor.White) return y <= 2; // Gote: ranks 1,2,3 (index 0,1,2)
            return false;
        }

        // Returns lists of valid vector directions. Each list is a "ray" of movement.
        // E.g., Rook has 4 rays, each with multiple positions. King has 8 rays, each with 1 position.
        // Positions are relative, assuming Black's perspective (Forward is +y).
        public static List<List<Vector2Int>> GetMovePatterns(PieceType type)
        {
            var rays = new List<List<Vector2Int>>();

            switch (type)
            {
                case PieceType.Pawn:
                    rays.Add(new List<Vector2Int> { new Vector2Int(0, 1) });
                    break;
                case PieceType.Lance:
                    var lanceRay = new List<Vector2Int>();
                    for (int i = 1; i <= 8; i++) lanceRay.Add(new Vector2Int(0, i));
                    rays.Add(lanceRay);
                    break;
                case PieceType.Knight:
                    rays.Add(new List<Vector2Int> { new Vector2Int(-1, 2) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(1, 2) });
                    break;
                case PieceType.Silver:
                    rays.Add(new List<Vector2Int> { new Vector2Int(0, 1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(-1, 1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(1, 1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(-1, -1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(1, -1) });
                    break;
                case PieceType.Gold:
                case PieceType.PromotedPawn:
                case PieceType.PromotedLance:
                case PieceType.PromotedKnight:
                case PieceType.PromotedSilver:
                    // Gold general movement
                    rays.Add(new List<Vector2Int> { new Vector2Int(0, 1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(-1, 1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(1, 1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(-1, 0) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(1, 0) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(0, -1) });
                    break;
                case PieceType.King:
                    rays.Add(new List<Vector2Int> { new Vector2Int(0, 1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(-1, 1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(1, 1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(-1, 0) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(1, 0) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(-1, -1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(0, -1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(1, -1) });
                    break;
                case PieceType.Bishop:
                    rays.AddRange(GetDiagonalRays());
                    break;
                case PieceType.PromotedBishop:
                    rays.AddRange(GetDiagonalRays());
                    // Plus 1 step in cross directions
                    rays.Add(new List<Vector2Int> { new Vector2Int(0, 1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(-1, 0) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(1, 0) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(0, -1) });
                    break;
                case PieceType.Rook:
                    rays.AddRange(GetCrossRays());
                    break;
                case PieceType.PromotedRook:
                    rays.AddRange(GetCrossRays());
                    // Plus 1 step in diagonal directions
                    rays.Add(new List<Vector2Int> { new Vector2Int(-1, 1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(1, 1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(-1, -1) });
                    rays.Add(new List<Vector2Int> { new Vector2Int(1, -1) });
                    break;
            }

            return rays;
        }

        private static List<List<Vector2Int>> GetCrossRays()
        {
            var rays = new List<List<Vector2Int>>();
            var up = new List<Vector2Int>();
            var down = new List<Vector2Int>();
            var left = new List<Vector2Int>();
            var right = new List<Vector2Int>();
            for (int i = 1; i <= 8; i++)
            {
                up.Add(new Vector2Int(0, i));
                down.Add(new Vector2Int(0, -i));
                left.Add(new Vector2Int(-i, 0));
                right.Add(new Vector2Int(i, 0));
            }
            rays.Add(up); rays.Add(down); rays.Add(left); rays.Add(right);
            return rays;
        }

        private static List<List<Vector2Int>> GetDiagonalRays()
        {
            var rays = new List<List<Vector2Int>>();
            var ul = new List<Vector2Int>();
            var ur = new List<Vector2Int>();
            var dl = new List<Vector2Int>();
            var dr = new List<Vector2Int>();
            for (int i = 1; i <= 8; i++)
            {
                ul.Add(new Vector2Int(-i, i));
                ur.Add(new Vector2Int(i, i));
                dl.Add(new Vector2Int(-i, -i));
                dr.Add(new Vector2Int(i, -i));
            }
            rays.Add(ul); rays.Add(ur); rays.Add(dl); rays.Add(dr);
            return rays;
        }
        
        public static string GetKanji(PieceType type)
        {
            switch (type)
            {
                case PieceType.Pawn: return "歩";
                case PieceType.Lance: return "香";
                case PieceType.Knight: return "桂";
                case PieceType.Silver: return "銀";
                case PieceType.Gold: return "金";
                case PieceType.Bishop: return "角";
                case PieceType.Rook: return "飛";
                case PieceType.King: return "王";
                case PieceType.PromotedPawn: return "と";
                case PieceType.PromotedLance: return "杏";
                case PieceType.PromotedKnight: return "圭";
                case PieceType.PromotedSilver: return "全";
                case PieceType.PromotedBishop: return "馬";
                case PieceType.PromotedRook: return "竜";
                default: return "";
            }
        }
    }
}
