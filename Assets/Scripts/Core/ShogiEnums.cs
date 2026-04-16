using UnityEngine;

namespace BattleShogi.Core
{
    public enum PieceType
    {
        Empty = 0,
        Pawn = 1,      // 歩兵
        Lance = 2,     // 香車
        Knight = 3,    // 桂馬
        Silver = 4,    // 銀将
        Gold = 5,      // 金将
        Bishop = 6,    // 角行
        Rook = 7,      // 飛車
        King = 8,      // 王将 / 玉将
        
        // Promoted versions
        PromotedPawn = 11,   // と金
        PromotedLance = 12,  // 成香
        PromotedKnight = 13, // 成桂
        PromotedSilver = 14, // 成銀
        PromotedBishop = 16, // 馬
        PromotedRook = 17    // 龍
    }

    public enum PieceColor
    {
        None = 0,
        Black = 1, // 先手 (Sente) - points Up (positive Y/Z)
        White = 2  // 後手 (Gote) - points Down (negative Y/Z)
    }

    public enum PlayerType
    {
        Human,
        GeminiAI
    }
}
