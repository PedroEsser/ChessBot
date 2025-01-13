using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public abstract class ChessPieceLogic
{

    public readonly string Name;
    public static readonly ChessPieceLogic[] ChessPieces;

    static ChessPieceLogic()
    {
        ChessPieces = new ChessPieceLogic[12];
        WhiteKing = new King.WhiteKing();
        WhiteQueen = new SlidingPiece.WhiteQueen();
        WhiteBishop = new SlidingPiece.WhiteBishop();
        WhiteKnight = new StaticMovePiece.WhiteKnight();
        WhiteRook = new SlidingPiece.WhiteRook();
        WhitePawn = new WhitePawn();

        BlackKing = new King.BlackKing();
        BlackQueen = new SlidingPiece.BlackQueen();
        BlackBishop = new SlidingPiece.BlackBishop();
        BlackKnight = new StaticMovePiece.BlackKnight();
        BlackRook = new SlidingPiece.BlackRook();
        BlackPawn = new BlackPawn();
    }

    public static ChessPieceLogic WhiteKing { get => ChessPieces[0]; set => ChessPieces[0] = value; }
    public static ChessPieceLogic WhiteQueen { get => ChessPieces[1]; set => ChessPieces[1] = value; }
    public static ChessPieceLogic WhiteBishop { get => ChessPieces[2]; set => ChessPieces[2] = value; }
    public static ChessPieceLogic WhiteKnight { get => ChessPieces[3]; set => ChessPieces[3] = value; }
    public static ChessPieceLogic WhiteRook { get => ChessPieces[4]; set => ChessPieces[4] = value; }
    public static ChessPieceLogic WhitePawn { get => ChessPieces[5]; set => ChessPieces[5] = value; }
    public static ChessPieceLogic BlackKing { get => ChessPieces[6]; set => ChessPieces[6] = value; }
    public static ChessPieceLogic BlackQueen { get => ChessPieces[7]; set => ChessPieces[7] = value; }
    public static ChessPieceLogic BlackBishop { get => ChessPieces[8]; set => ChessPieces[8] = value; }
    public static ChessPieceLogic BlackKnight { get => ChessPieces[9]; set => ChessPieces[9] = value; }
    public static ChessPieceLogic BlackRook { get => ChessPieces[10]; set => ChessPieces[10] = value; }
    public static ChessPieceLogic BlackPawn { get => ChessPieces[11]; set => ChessPieces[11] = value; }

    public readonly int OccupancyMaskIndex;
    public bool IsWhite { get => OccupancyMaskIndex < 6; }

    public ChessPieceLogic(int occupancyMaskIndex, string name)
    {
        OccupancyMaskIndex = occupancyMaskIndex;
        Name = name;
    }

    public IEnumerable<ChessMove> LegalMoves(ChessBoard board) { return LegalMoves(board, board.Position.OccupancyMasks[OccupancyMaskIndex]); }
    public IEnumerable<ChessMove> LegalMoves(ChessBoard board, ulong mask)
    {
        ChessPosition pos = board.Position;
        foreach(ChessMove move in Moves(board, mask))
        {
            board.DoMove(move);
            bool legal = (pos.WhitesTurn && !pos.BlackInCheck) || (!pos.WhitesTurn && !pos.WhiteInCheck);
            board.UndoMove();
            if (legal)
                yield return move;
        }
    }

    public IEnumerable<ChessMove> Moves(ChessBoard board)
    {
        return Moves(board, board.Position.OccupancyMasks[OccupancyMaskIndex]);
    }
    public abstract IEnumerable<ChessMove> Moves(ChessBoard board, ulong mask);

    public ulong AttackMask(ChessPosition position) { return AttackMask(position, position.OccupancyMasks[OccupancyMaskIndex]); }
    public abstract ulong AttackMask(ChessPosition position, ulong mask);

}
