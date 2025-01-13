using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ChessPieceLogic;
public class ChessMove
{
    private int Move;
    private int UndoInfo;
    
    public const int CAPTURE_FLAG = 0x40000000;
    public const int PROMOTION_FLAG = (CAPTURE_FLAG << 1);
    public const int PROMOTION_MASK = 0x3c000000;
    public const int NO_EN_PASSANT_FLAG = 0x1000;

    public ChessMove()
    {
        Move = 0;
    }

    public int StartSquare { get => Move & 0x3f; set => Move |= value; }
    public int EndSquare { get => (Move >> 6) & 0x3f; set => Move |= value << 6; }
    public int CaptureSquare { get => (Move >> 12) & 0x3f; set => Move |= value << 12; }
    public int StartPiece { get => (Move >> 18) & 0xf; set => Move |= value << 18; }
    public int EndPiece { get => (Move >> 22) & 0xf; set => Move |= value << 22; }
    public int PromotionPiece { get => (Move >> 26) & 0xf; set => Move = (Move & ~PROMOTION_MASK) | (value << 26); }
    public bool IsCapture { get => (Move & CAPTURE_FLAG) != 0; set {
            if (value)  Move |= CAPTURE_FLAG;
            else        Move &= ~CAPTURE_FLAG;
        } 
    }
    public bool IsPromotion { get => (Move & PROMOTION_FLAG) != 0; set
        {
            if (value)  Move |= PROMOTION_FLAG;
            else        Move &= ~PROMOTION_FLAG;
        }
    }
    public bool IsEnPassant { get => EndSquare != CaptureSquare; }

    public int EnPassantInfo { get => (UndoInfo & NO_EN_PASSANT_FLAG) == 1 ? -1 : (UndoInfo >> 4); 
                                set => UndoInfo |= (value == -1) ? NO_EN_PASSANT_FLAG : (value << 4); }
    public int CastlingRightsInfo { get => UndoInfo & 0xf; set => UndoInfo |= value; }

    public static ChessMove GetMove(int startPiece, int startSquare, int endSquare) 
    {
        ChessMove move = new ChessMove();
        move.StartPiece = startPiece;
        move.StartSquare = startSquare;
        move.EndSquare = endSquare;
        return move; 
    }
    public static ChessMove GetCaptureMove(int startPiece, int startSquare, int endSquare, int captureSquare) 
    {
        ChessMove move = GetMove(startPiece, startSquare, endSquare);
        move.CaptureSquare = captureSquare;
        move.IsCapture = true;
        return move;
    }

    public static ChessMove GetCaptureMove(int startPiece, int startSquare, int endSquare) { return GetCaptureMove(startPiece, startSquare, endSquare, endSquare); }

    public static IEnumerable<ChessMove> GetPromotionMoves(int startPiece, int startSquare, int endSquare, bool capture = false) {
        int offset = startPiece < 6 ? 0 : 6;
        for(int i = 1 + offset; i < (5 + offset) ; i++)
        {
            ChessMove move = GetMove(startPiece, startSquare, endSquare);
            move.IsPromotion = true;
            move.IsCapture = capture;
            move.CaptureSquare = endSquare;
            move.PromotionPiece = i;
            yield return move;
        }
    }

    public void DoMove(ChessPosition pos)
    {
        ulong mask = (ulong)1 << CaptureSquare;
        EnPassantInfo = pos.EnPassantSquare;
        CastlingRightsInfo = pos.CastlingRights;
        if (IsCapture)
        {
            EndPiece = pos.GetPieceAt(CaptureSquare);
            pos.OccupancyMasks[EndPiece] ^= mask;
        }
        mask = (ulong)1 << StartSquare;

        if (IsPromotion)
            pos.OccupancyMasks[PromotionPiece] |= (ulong)1 << EndSquare;
        else
            mask |= (ulong)1 << EndSquare;

        pos.OccupancyMasks[StartPiece] ^= mask;
        pos.EnPassantSquare = -1;

        if (pos.WhitesTurn)
        {
            int diff = (EndSquare - StartSquare);
            if (StartPiece == WhiteKing.OccupancyMaskIndex)
            {
                pos.WhiteLongCastle = false;
                pos.WhiteShortCastle = false;
                if (Mathf.Abs(diff) == 2)       //Castle
                {
                    if (EndSquare == 2)
                        mask = 0x9;
                    else
                        mask = 0xa0;

                    pos.OccupancyMasks[WhiteRook.OccupancyMaskIndex] ^= mask;
                }
            }
            else if(StartPiece == WhiteRook.OccupancyMaskIndex)
            {
                if (StartSquare == 0)
                    pos.WhiteLongCastle = false;
                if (StartSquare == 7)
                    pos.WhiteShortCastle = false;
            }

            if (StartPiece == ChessPieceLogic.WhitePawn.OccupancyMaskIndex && diff == 16)
                pos.EnPassantSquare = (EndSquare + StartSquare) / 2;
        }
        else
        {
            int diff = (StartSquare - EndSquare);
            if (StartPiece == BlackKing.OccupancyMaskIndex)
            {
                pos.BlackLongCastle = false;
                pos.BlackShortCastle = false;
                if (Mathf.Abs(diff) == 2)       //Castle
                {
                    if (EndSquare == 58)
                        mask = (ulong)0x9 << 56;
                    else
                        mask = (ulong)0xa0 << 56;

                    pos.OccupancyMasks[BlackRook.OccupancyMaskIndex] ^= mask;
                }
            }
            else if (StartPiece == BlackRook.OccupancyMaskIndex)
            {
                if (StartSquare == 56)
                    pos.BlackLongCastle = false;
                if (StartSquare == 63)
                    pos.BlackShortCastle = false;
            }

            if (StartPiece == ChessPieceLogic.BlackPawn.OccupancyMaskIndex && diff == 16)
                pos.EnPassantSquare = (EndSquare + StartSquare) / 2;
        }
        pos.WhitesTurn = !pos.WhitesTurn;
    }



    public void UndoMove(ChessPosition pos)
    {
        ulong mask = (ulong)1 << CaptureSquare;

        if (IsCapture)
            pos.OccupancyMasks[EndPiece] ^= mask;
        
        mask = (ulong)1 << StartSquare;

        if (IsPromotion)
            pos.OccupancyMasks[PromotionPiece] ^= (ulong)1 << EndSquare;
        else
            mask |= (ulong)1 << EndSquare;

        pos.OccupancyMasks[StartPiece] ^= mask;

        if (!pos.WhitesTurn)
        {
            int diff = (EndSquare - StartSquare);
            if (StartPiece == WhiteKing.OccupancyMaskIndex && Mathf.Abs(diff) == 2)
            {
                if (EndSquare == 2)
                    mask = 0x9;
                else
                    mask = 0xa0;

                pos.OccupancyMasks[WhiteRook.OccupancyMaskIndex] ^= mask;
            }
        }
        else
        {
            int diff = (StartSquare - EndSquare);
            if (StartPiece == BlackKing.OccupancyMaskIndex && Mathf.Abs(diff) == 2)
            {
                if (EndSquare == 58)
                    mask = (ulong)0x9 << 56;
                else
                    mask = (ulong)0xa0 << 56;

                pos.OccupancyMasks[BlackRook.OccupancyMaskIndex] ^= mask;
            }
        }
        pos.WhitesTurn = !pos.WhitesTurn;
        pos.CastlingRights = CastlingRightsInfo;
        pos.EnPassantSquare = EnPassantInfo;
    }


    public override string ToString()
    {
        return $"{ChessPieces[StartPiece].Name} Move: from {StartSquare} to {EndSquare}, endpiece {EndPiece}, capture {CaptureSquare}";
    }

}
