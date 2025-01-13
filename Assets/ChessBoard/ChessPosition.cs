using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ChessPieceLogic;

public class ChessPosition
{

    public readonly ulong[] OccupancyMasks;
    public bool WhitesTurn;
    public int EnPassantSquare;
    public int CastlingRights;

    public const int WhiteShortCastleFlag = 1;
    public const int WhiteLongCastleFlag = 2;
    public const int BlackShortCastleFlag = 4;
    public const int BlackLongCastleFlag = 8;
    
    public bool WhiteShortCastle 
    { 
        get => (CastlingRights & WhiteShortCastleFlag) != 0; 
        set => CastlingRights =  value ? CastlingRights | WhiteShortCastleFlag : CastlingRights & ~WhiteShortCastleFlag; 
    }
    public bool WhiteLongCastle
    {
        get => (CastlingRights & WhiteLongCastleFlag) != 0;
        set => CastlingRights = value ? CastlingRights | WhiteLongCastleFlag : CastlingRights & ~WhiteLongCastleFlag;
    }
    public bool BlackShortCastle
    {
        get => (CastlingRights & BlackShortCastleFlag) != 0;
        set => CastlingRights = value ? CastlingRights | BlackShortCastleFlag : CastlingRights & ~BlackShortCastleFlag;
    }
    public bool BlackLongCastle
    {
        get => (CastlingRights & BlackLongCastleFlag) != 0;
        set => CastlingRights = value ? CastlingRights | BlackLongCastleFlag : CastlingRights & ~BlackLongCastleFlag;
    }

    public static readonly ulong[] StartingPosition = new ulong[] {0x10, 0x8, 0x24, 0x42, 0x81, 0xff00,
            0x10L << 56, 0x8L << 56, 0x24L << 56, 0x42L << 56, (ulong)0x81 << 56, 0xff00L << 40};

    public ChessPosition(ulong[] pieceMasks, bool whitesTurn, int enPassantSquare, int castlingRights)
    {
        OccupancyMasks = pieceMasks;
        WhitesTurn = whitesTurn;
        EnPassantSquare = enPassantSquare;
        CastlingRights = castlingRights;
    }

    public ChessPosition() : this((ulong[])StartingPosition.Clone(), true, -1, 0xf) { }


    public bool WhiteInCheck { get => (BlackAttackMask & OccupancyMasks[WhiteKing.OccupancyMaskIndex]) != 0; }
    public bool BlackInCheck { get => (WhiteAttackMask & OccupancyMasks[BlackKing.OccupancyMaskIndex]) != 0; }

    public ulong AllMask { get => WhiteMask | BlackMask; }

    public ulong WhiteMask
    {
        get {
            return OccupancyMasks[0] | OccupancyMasks[1] | OccupancyMasks[2] | OccupancyMasks[3] | OccupancyMasks[4] | OccupancyMasks[5];
        }
    }
    public ulong BlackMask
    {
        get {
            return OccupancyMasks[6] | OccupancyMasks[7] | OccupancyMasks[8] | OccupancyMasks[9] | OccupancyMasks[10] | OccupancyMasks[11];
        }
    }
    public ulong WhiteAttackMask
    {
        get
        {
            return ChessPieces[0].AttackMask(this) | ChessPieces[1].AttackMask(this) |
                ChessPieces[2].AttackMask(this) | ChessPieces[3].AttackMask(this) |
                ChessPieces[4].AttackMask(this) | ChessPieces[5].AttackMask(this);
        }
    }
    public ulong BlackAttackMask
    {
        get
        {
            return ChessPieces[6].AttackMask(this) | ChessPieces[7].AttackMask(this) |
                ChessPieces[8].AttackMask(this) | ChessPieces[9].AttackMask(this) |
                ChessPieces[10].AttackMask(this) | ChessPieces[11].AttackMask(this);
        }
    }

    public int GetPieceAt(int index)
    {
        ulong mask = (ulong)1 << index;
        for (int i = 0; i < OccupancyMasks.Length; i++)
            if ((mask & OccupancyMasks[i]) != 0)
                return i;

        return -1;
    }

    public ChessPosition Clone()
    {
        return new ChessPosition((ulong[])OccupancyMasks.Clone(), WhitesTurn, EnPassantSquare, CastlingRights);
    }

}
