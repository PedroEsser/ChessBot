using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ChessBoardUtils;
using static ChessMove;

public abstract class SlidingPiece : StaticMovePiece
{

    public static readonly MaskMove[] BishopMoves;
    public static readonly MaskMove[] RookMoves;
    public static readonly MaskMove[] QueenMoves;
    static SlidingPiece()
    {
        BishopMoves = new MaskMove[4];
        BishopMoves[0] = new MaskMove(1, 1);
        BishopMoves[1] = new MaskMove(1, -1);
        BishopMoves[2] = new MaskMove(-1, 1);
        BishopMoves[3] = new MaskMove(-1, -1);

        RookMoves = new MaskMove[4];
        RookMoves[0] = new MaskMove(1, 0);
        RookMoves[1] = new MaskMove(0, 1);
        RookMoves[2] = new MaskMove(-1, 0);
        RookMoves[3] = new MaskMove(0, -1);

        QueenMoves = new MaskMove[8];
        QueenMoves[0] = new MaskMove(1, 1);
        QueenMoves[1] = new MaskMove(1, -1);
        QueenMoves[2] = new MaskMove(-1, 1);
        QueenMoves[3] = new MaskMove(-1, -1);
        QueenMoves[4] = new MaskMove(1, 0);
        QueenMoves[5] = new MaskMove(0, 1);
        QueenMoves[6] = new MaskMove(-1, 0);
        QueenMoves[7] = new MaskMove(0, -1);
    }

    protected SlidingPiece(int occupancyMaskIndex, string name, MaskMove[] maskMoves) : base(occupancyMaskIndex, name, maskMoves) { }

    public override ulong AttackMask(ChessPosition position, ulong mask)
    {
        ulong attackMask = 0;
        ulong notAllMask = ~position.AllMask;

        foreach (MaskMove move in MaskMoves)
        {
            ulong slidingMask = mask;
            while(slidingMask != 0)
            {
                slidingMask = move.MovedMask(slidingMask);
                attackMask |= slidingMask;
                slidingMask &= notAllMask;
            }
        }

        return attackMask;
    }

    public override IEnumerable<ChessMove> Moves(ChessBoard board, ulong mask)
    {
        ulong enemyMask = IsWhite ? board.BlackMask : board.WhiteMask;

        foreach (MaskMove move in MaskMoves)
        {
            ulong slidingMask = mask;
            int slidingOffset = 0;
            while (slidingMask != 0)
            {
                slidingMask = move.MovedMask(slidingMask);
                slidingOffset += move.Offset;
                ulong captureMask = slidingMask & enemyMask;
                foreach (int square in Ones(captureMask)) yield return GetCaptureMove(OccupancyMaskIndex, square - slidingOffset, square);
                slidingMask &= ~board.AllMask;
                foreach (int square in Ones(slidingMask)) yield return GetMove(OccupancyMaskIndex, square - slidingOffset, square);
            }
        }
    }

    public class WhiteQueen : SlidingPiece
    {
        public WhiteQueen() : base(1, "White Queen", QueenMoves) { }
    }
    public class WhiteBishop : SlidingPiece
    {
        public WhiteBishop() : base(2, "White Bishop", BishopMoves) { }
    }
    public class WhiteRook : SlidingPiece
    {
        public WhiteRook() : base(4, "White Rook", RookMoves) { }
    }
    public class BlackQueen : SlidingPiece
    {
        public BlackQueen() : base(7, "Black Queen", QueenMoves) { }
    }
    public class BlackBishop : SlidingPiece
    {
        public BlackBishop() : base(8, "Black Bishop", BishopMoves) { }
    }
    public class BlackRook : SlidingPiece
    {
        public BlackRook() : base(10, "Black Rook", RookMoves) { }
    }

}
