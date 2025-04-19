using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PieceTypeUtils;
using static PreComputedMoves;

public class BoardV2
{
    public int ColorToPlay = 0;

    public readonly ulong[] OccupancyMasks = new ulong[12];
    public ulong[] ColorOccupancyMasks = new ulong[2];
    public ulong FullOccupancyMask = 0;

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
        ulong setMask = 1UL << square;
        int color = GetPieceColor(piece);

        squares[square] = piece;

        OccupancyMasks[GetPieceIndex(piece)] |= setMask;
        if (IsOrthogonalSlider(piece)){
            OrthogonalSliders[color] |= setMask;
        }
        if (IsDiagonalSlider(piece)){
            DiagonalSliders[color] |= setMask;
        }
        ColorOccupancyMasks[color] |= setMask;
        FullOccupancyMask |= setMask;
    }

    public void RemovePiece(int square){
        ulong removeMask = 1UL << square;
        int piece = squares[square];
        int color = GetPieceColor(piece);

        squares[square] = 0;

        OccupancyMasks[GetPieceIndex(piece)] &= ~removeMask;
        if (IsOrthogonalSlider(piece)){ 
            OrthogonalSliders[color] &= ~removeMask;
        }
        if (IsDiagonalSlider(piece)){
            DiagonalSliders[color] &= ~removeMask;
        }
        ColorOccupancyMasks[color] &= ~removeMask;
        FullOccupancyMask &= ~removeMask;
    }

    public void MovePiece(int start, int end){
        ulong moveMask = 1UL << start | 1UL << end;
        int piece = squares[start];
        int color = GetPieceColor(piece);

        squares[start] = 0;
        squares[end] = piece;

        OccupancyMasks[GetPieceIndex(piece)] ^= moveMask;
        if (IsOrthogonalSlider(piece)){
            OrthogonalSliders[color] ^= moveMask;
        }
        if (IsDiagonalSlider(piece)){
            DiagonalSliders[color] ^= moveMask;
        }
        ColorOccupancyMasks[color] ^= moveMask;
        FullOccupancyMask ^= moveMask;
    }

    public ulong GetAttackMask(int position){
        int piece = squares[position];
        int color = GetPieceColor(piece);

        ulong attackMask;
        switch(GetPieceType(piece)){
            case (int)PieceType.King:
                attackMask = GetKingMoves(position, this);
                break;
            case (int)PieceType.Queen:
                attackMask = GetQueenMoves(position, FullOccupancyMask);
                break;
            case (int)PieceType.Rook:
                attackMask = GetRookMoves(position, FullOccupancyMask);
                break;
            case (int)PieceType.Bishop:
                attackMask = GetBishopMoves(position, FullOccupancyMask);
                break;
            case (int)PieceType.Knight:
                attackMask = GetKnightMoves(position);
                break;
            case (int)PieceType.Pawn:
                attackMask = GetPawnMoves(position, this);
                break;
            default:
                return 0;
        }
        return attackMask & ~ColorOccupancyMasks[ColorToPlay];
    }

    public void DoMove(MoveV2 move){
        int start = move.Start;
        int end = move.End;

        int piece = squares[start];
        int pieceType = GetPieceType(piece);

        ulong enPassantMask = 0;

        if(pieceType == (int)PieceType.Pawn){
            int diff = end - start;
            int pawnShift = 8 - ColorToPlay * 16;
            if(diff == pawnShift * 2){  //double pawn push
                enPassantMask = (ulong)1 << ((start + end) / 2);
            }else if(diff != pawnShift){    //capture
                RemovePiece(end - pawnShift);
            }
        }

        if(squares[end] != 0){  //capture
            RemovePiece(end);
        }
        MovePiece(start, end);

        GameState.EnPassantMask = enPassantMask;

        ColorToPlay = 1 - ColorToPlay;
    }

}
