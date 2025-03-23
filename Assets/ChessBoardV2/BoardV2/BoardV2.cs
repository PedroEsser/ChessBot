using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PieceTypeUtils;

public class BoardV2
{
    public int ColorToPlay = 0;

    public readonly ulong[] OccupancyMasks = new ulong[12];
    public ulong[] OrthogonalSliders = new ulong[2];
    public ulong[] DiagonalSliders = new ulong[2];

    public int[] squares = new int[64];

    public GameState GameState;

    public BoardV2(){
        GameState = new GameState();
    }

    public static BoardV2 StartingPosition(){
        return FEN.FromFen("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1");
    }

    public void SetPiece(int square, int piece){
        squares[square] = piece;
        OccupancyMasks[GetPieceIndex(piece)] |= 1UL << square;

        int color = GetPieceColor(piece);
        if (IsOrthogonalSlider(piece)){
            OrthogonalSliders[color] |= 1UL << square;
        }
        if (IsDiagonalSlider(piece)){
            DiagonalSliders[color] |= 1UL << square;
        }
    }

    public void RemovePiece(int square){
        int piece = squares[square];
        squares[square] = 0;
        OccupancyMasks[GetPieceIndex(piece)] &= ~(1UL << square);

        int color = GetPieceColor(piece);
        if (IsOrthogonalSlider(piece)){ 
            OrthogonalSliders[color] &= ~(1UL << square);
        }
        if (IsDiagonalSlider(piece)){
            DiagonalSliders[color] &= ~(1UL << square);
        }
    }
    
    public void DoMove(MoveV2 move){
        int start = move.Start;
        int end = move.End;
        int promotion = move.Promotion;

        int piece = squares[start];
        int capturedPiece = squares[end];

        squares[start] = 0;
        squares[end] = piece;

        ColorToPlay = 1 - ColorToPlay;
    }

}
