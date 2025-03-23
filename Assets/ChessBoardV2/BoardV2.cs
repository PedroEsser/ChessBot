using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PieceTypeUtils;

public class BoardV2
{
    public int ColorToPlay = 0;

    public readonly ulong[] OccupancyMasks;
    public ulong[] OrthogonalSliders;
    public ulong[] DiagonalSliders;

    public int[] squares = new int[64];

    public BoardV2()
    {
        OccupancyMasks = new ulong[12];
        OrthogonalSliders = new ulong[2];
        DiagonalSliders = new ulong[2];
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
