using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ChessBoardUtils;
using static ChessMove;

public abstract class StaticMovePiece : ChessPieceLogic
{

    public static readonly MaskMove[] KingMoves;
    public static readonly MaskMove[] KnightMoves;
    static StaticMovePiece()
    {
        KingMoves = new MaskMove[8];
        KingMoves[0] = new MaskMove(1, 0);
        KingMoves[1] = new MaskMove(0, 1);
        KingMoves[2] = new MaskMove(-1, 0);
        KingMoves[3] = new MaskMove(0, -1);
        KingMoves[4] = new MaskMove(1, 1);
        KingMoves[5] = new MaskMove(-1, 1);
        KingMoves[6] = new MaskMove(1, -1);
        KingMoves[7] = new MaskMove(-1, -1);

        KnightMoves = new MaskMove[8];
        KnightMoves[0] = new MaskMove(1, 2);
        KnightMoves[1] = new MaskMove(-1, 2);
        KnightMoves[2] = new MaskMove(1, -2);
        KnightMoves[3] = new MaskMove(-1, -2);
        KnightMoves[4] = new MaskMove(2, 1);
        KnightMoves[5] = new MaskMove(-2, 1);
        KnightMoves[6] = new MaskMove(2, -1);
        KnightMoves[7] = new MaskMove(-2, -1);
    }


    protected readonly MaskMove[] MaskMoves;

    public StaticMovePiece(int occupancyMaskIndex, string name, MaskMove[] maskMoves) : base(occupancyMaskIndex, name)
    {
        MaskMoves = maskMoves;
    }

    public override ulong AttackMask(ChessPosition position, ulong mask)
    {
        ulong attackMask = 0;

        foreach(MaskMove move in MaskMoves)
            attackMask |= move.MovedMask(mask);

        return attackMask;
    }

    public override IEnumerable<ChessMove> Moves(ChessBoard board, ulong mask)
    {
        ulong enemyMask = IsWhite ? board.BlackMask : board.WhiteMask;

        foreach (MaskMove move in MaskMoves)
        {
            ulong auxMask = move.MovedMask(mask);
            ulong captureMask = auxMask & enemyMask;
            foreach (int square in Ones(captureMask)) yield return GetCaptureMove(OccupancyMaskIndex, square - move.Offset, square);
            ulong moveMask = auxMask & ~board.AllMask;
            foreach (int square in Ones(moveMask)) yield return GetMove(OccupancyMaskIndex, square - move.Offset, square);
        }
    }

    public class WhiteKnight : StaticMovePiece
    {
        public WhiteKnight() : base(3, "White Knight", KnightMoves) { }
    }

    public class BlackKnight : StaticMovePiece
    {
        public BlackKnight() : base(9, "Black Knight", KnightMoves) { }
    }

}
