using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ChessBoardUtils;
using static ChessMove;

public class WhitePawn : ChessPieceLogic
{
    public static readonly ulong PromotionMask = 0xff00000000000000;
    public static readonly ulong StartingMask;
    public static readonly MaskMove[] AttackMoves;

    static WhitePawn()
    {
        StartingMask = ChessPosition.StartingPosition[5];

        AttackMoves = new MaskMove[2];
        AttackMoves[0] = new MaskMove(1, 1);
        AttackMoves[1] = new MaskMove(-1, 1);
    }


    public WhitePawn() : base(5, "White Pawn")
    {
    }

    public override ulong AttackMask(ChessPosition position, ulong mask)
    {
        ulong attackMask = 0;

        attackMask |= AttackMoves[0].MovedMask(mask);
        attackMask |= AttackMoves[1].MovedMask(mask);

        return attackMask;
    }

    public override IEnumerable<ChessMove> Moves(ChessBoard board, ulong mask)
    {
        ChessPosition position = board.Position;

        foreach (MaskMove move in AttackMoves)
        {
            ulong auxMask = move.MovedMask(mask);
            ulong captureMask = auxMask & board.BlackMask;

            foreach (int square in Ones(captureMask & ~PromotionMask)) yield return GetCaptureMove(OccupancyMaskIndex, square - move.Offset, square);
            foreach (int square in Ones(captureMask & PromotionMask))
                foreach (ChessMove promotionMove in GetPromotionMoves(OccupancyMaskIndex, square - move.Offset, square, true)) yield return promotionMove;

            if (position.EnPassantSquare != -1 && (auxMask & ((ulong)1 << position.EnPassantSquare)) != 0)
                yield return GetCaptureMove(OccupancyMaskIndex, position.EnPassantSquare - move.Offset, position.EnPassantSquare, position.EnPassantSquare - 8);
        }

        ulong upMask = ShiftUp(mask);
        upMask &= ~board.AllMask;
        foreach (int square in Ones(upMask & ~PromotionMask)) yield return GetMove(OccupancyMaskIndex, square - 8, square);
        foreach (int square in Ones(upMask & PromotionMask))
            foreach (ChessMove promotionMove in GetPromotionMoves(OccupancyMaskIndex, square - 8, square, false)) yield return promotionMove;

        ulong upupMask = ShiftUp(mask & StartingMask);
        upupMask &= ~board.AllMask;
        upupMask = ShiftUp(upupMask);
        upupMask &= ~board.AllMask;
        foreach (int square in Ones(upupMask)) yield return GetMove(OccupancyMaskIndex, square - 16, square);

        /*ulong upRightMask = ShiftUp(mask);
        upRightMask = ShiftRight(upRightMask);
        if(position.EnPassantSquare != -1)
        {
            ulong enPassantMask = upRightMask & ((ulong)1 << position.EnPassantSquare);
            if (enPassantMask != 0)
                yield return GetCaptureMove(OccupancyMaskIndex, position.EnPassantSquare - 9, position.EnPassantSquare, position.EnPassantSquare - 8);
        }
        upRightMask &= board.BlackMask;
        foreach (int square in Ones(upRightMask & ~PromotionMask)) yield return GetCaptureMove(OccupancyMaskIndex, square - 9, square);
        foreach (int square in Ones(upRightMask & PromotionMask))
            foreach (ChessMove promotionMove in GetPromotionMoves(OccupancyMaskIndex, square - 9, square, true)) yield return promotionMove;

        ulong upLeftMask = ShiftUp(mask);
        upLeftMask = ShiftLeft(upLeftMask);
        if(position.EnPassantSquare != -1)
        {
            ulong enPassantMask = upLeftMask & ((ulong)1 << position.EnPassantSquare);
            if (enPassantMask != 0)
                yield return GetCaptureMove(OccupancyMaskIndex, position.EnPassantSquare - 7, position.EnPassantSquare, position.EnPassantSquare - 8);
        }
        
        upLeftMask &= board.BlackMask;
        foreach (int square in Ones(upLeftMask & ~PromotionMask)) yield return GetCaptureMove(OccupancyMaskIndex, square - 7, square);
        foreach (int square in Ones(upLeftMask & PromotionMask))
            foreach (ChessMove promotionMove in GetPromotionMoves(OccupancyMaskIndex, square - 7, square, true)) yield return promotionMove;
        */
    }
}
