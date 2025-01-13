using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ChessMove;

public abstract class King : StaticMovePiece
{

    public King(int occupancyMaskIndex, string name) : base(occupancyMaskIndex, name, KingMoves) { }

    public class WhiteKing : King
    {
        public WhiteKing() : base(0, "White King") { }

        public override IEnumerable<ChessMove> Moves(ChessBoard board, ulong mask)
        {
            foreach (ChessMove move in base.Moves(board, mask)) yield return move;
            if (board.Position.WhiteShortCastle)
            {
                ulong rankMask = board.AllMask & 0xf0;
                if (rankMask == 0x90)
                    yield return GetMove(OccupancyMaskIndex, 4, 6);
            }
            if (board.Position.WhiteLongCastle)
            {
                ulong rankMask = board.AllMask & 0x1f;
                if (rankMask == 0x11)
                    yield return GetMove(OccupancyMaskIndex, 4, 2);
            }
        }
    }

    public class BlackKing : King
    {
        public BlackKing() : base(6, "Black King") { }
        public override IEnumerable<ChessMove> Moves(ChessBoard board, ulong mask)
        {
            foreach (ChessMove move in base.Moves(board, mask)) yield return move;
            if (board.Position.BlackShortCastle)
            {
                ulong rankMask = (board.AllMask >> 56) & 0xf0;
                if (rankMask == 0x90)
                    yield return GetMove(OccupancyMaskIndex, 60, 62);
            }
            if (board.Position.BlackLongCastle)
            {
                ulong rankMask = (board.AllMask >> 56) & 0x1f;
                if (rankMask == 0x11)
                    yield return GetMove(OccupancyMaskIndex, 60, 58);
            }
        }
    }
}
