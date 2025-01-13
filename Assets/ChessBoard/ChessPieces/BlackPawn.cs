using System.Collections;
using System.Collections.Generic;
using static ChessBoardUtils;
using static ChessMove;

public class BlackPawn : ChessPieceLogic
{
    public static readonly ulong PromotionMask = 0xff;
    public static readonly ulong StartingMask;
    public static readonly MaskMove[] AttackMoves;

    static BlackPawn()
    {
        StartingMask = ChessPosition.StartingPosition[11];

        AttackMoves = new MaskMove[2];
        AttackMoves[0] = new MaskMove(1, -1);
        AttackMoves[1] = new MaskMove(-1, -1);
    }

    public BlackPawn() : base(11, "Black Pawn")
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
            ulong captureMask = auxMask & board.WhiteMask;

            foreach (int square in Ones(captureMask & ~PromotionMask)) yield return GetCaptureMove(OccupancyMaskIndex, square - move.Offset, square);
            foreach (int square in Ones(captureMask & PromotionMask))
                foreach (ChessMove promotionMove in GetPromotionMoves(OccupancyMaskIndex, square - move.Offset, square, true)) yield return promotionMove;

            if (position.EnPassantSquare != -1 && (auxMask & ((ulong)1 << position.EnPassantSquare)) != 0)
                yield return GetCaptureMove(OccupancyMaskIndex, position.EnPassantSquare - move.Offset, position.EnPassantSquare, position.EnPassantSquare + 8);
        }

        ulong downMask = ShiftDown(mask);
        downMask &= ~board.AllMask;
        foreach (int square in Ones(downMask & ~PromotionMask)) yield return GetMove(OccupancyMaskIndex, square + 8, square);
        foreach (int square in Ones(downMask & PromotionMask))
            foreach (ChessMove promotionMove in GetPromotionMoves(OccupancyMaskIndex, square + 8, square, false)) yield return promotionMove;

        ulong downdownMask = ShiftDown(mask & StartingMask);
        downdownMask &= ~board.AllMask;
        downdownMask = ShiftDown(downdownMask);
        downdownMask &= ~board.AllMask;
        foreach (int square in Ones(downdownMask)) yield return GetMove(OccupancyMaskIndex, square + 16, square);

        /*ulong downRightMask = ShiftDown(mask);
        downRightMask = ShiftRight(downRightMask);
        if (position.EnPassantSquare != -1)
        {
            ulong enPassantMask = downRightMask & (ulong)(1 << position.EnPassantSquare);
            if (enPassantMask != 0)
                yield return GetCaptureMove(OccupancyMaskIndex, position.EnPassantSquare + 7, position.EnPassantSquare, position.EnPassantSquare + 8);
        }
        downRightMask &= board.WhiteMask;
        foreach (int square in Ones(downRightMask & ~PromotionMask)) yield return GetCaptureMove(OccupancyMaskIndex, square + 7, square);
        foreach (int square in Ones(downRightMask & PromotionMask))
            foreach (ChessMove promotionMove in GetPromotionMoves(OccupancyMaskIndex, square + 7, square, true)) yield return promotionMove;


        ulong downLeftMask = ShiftDown(mask);
        downLeftMask = ShiftLeft(downLeftMask);
        if (position.EnPassantSquare != -1)
        {
            ulong enPassantMask = downLeftMask & ((ulong)1 << position.EnPassantSquare);
            if (enPassantMask != 0)
                yield return GetCaptureMove(OccupancyMaskIndex, position.EnPassantSquare + 9, position.EnPassantSquare, position.EnPassantSquare + 8);
        }

        downLeftMask &= board.WhiteMask;
        foreach (int square in Ones(downLeftMask & ~PromotionMask)) yield return GetCaptureMove(OccupancyMaskIndex, square + 9, square);
        foreach (int square in Ones(downLeftMask & PromotionMask))
            foreach (ChessMove promotionMove in GetPromotionMoves(OccupancyMaskIndex, square + 9, square, true)) yield return promotionMove;
        */
    }
}