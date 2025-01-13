using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ChessPieceLogic;
using System.Numerics;

public class ChessBoard
{
    public ChessPosition Position;
    public Stack<ChessMove> History;
    public ulong WhiteMask, BlackMask, AllMask;
    public bool IsCheckmate { get => !GetAllLegalMoves().GetEnumerator().MoveNext() && 
            ((Position.WhitesTurn && Position.WhiteInCheck) || (!Position.WhitesTurn && Position.BlackInCheck)); 
    }
    public bool IsStalemate { get => !GetAllLegalMoves().GetEnumerator().MoveNext() && 
            ((Position.WhitesTurn && !Position.WhiteInCheck) || (!Position.WhitesTurn && !Position.BlackInCheck)); 
    }

    public ChessBoard() : this(new ChessPosition()) { }

    public ChessBoard(ChessPosition position)
    {
        Position = position;
        History = new Stack<ChessMove>();
        UpdateMasks();
        
    }

    private void UpdateMasks()
    {
        WhiteMask = Position.WhiteMask;
        BlackMask = Position.BlackMask;
        AllMask = WhiteMask | BlackMask;
    }

    public void DoMove(ChessMove move)
    {
        History.Push(move);
        move.DoMove(Position);
        UpdateMasks();
    }

    public void UndoMove()
    {
        History.Pop().UndoMove(Position);
        UpdateMasks();
    }

    public IEnumerable<ChessMove> GetAllLegalMoves()
    {
        int offset = Position.WhitesTurn ? 0 : 6;
        for(int i = offset; i < offset + 6; i++)
            foreach (ChessMove move in ChessPieces[i].LegalMoves(this)) yield return move;
    }

    public IEnumerable<ChessMove> GetLegalMovesAt(int index)
    {
        int piece = Position.GetPieceAt(index);
        ulong mask = (ulong)1 << index;
        if (piece != -1)
            foreach (ChessMove move in ChessPieces[piece].LegalMoves(this, mask))
                yield return move;
    }

    public ulong GetMoveMaskAt(int index)
    {
        ulong moveMask = 0;

        foreach (ChessMove move in GetLegalMovesAt(index))
            moveMask |= (ulong)1 << move.EndSquare;

        return moveMask;
    }

    public ChessBoard Clone()
    {
        return new ChessBoard(Position.Clone());
    }

}
