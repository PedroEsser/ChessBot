using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PieceTypeUtils
{
    public enum Piece : int
    {
        Empty = 0b00000,
        WhiteKing = 0b00001, WhitePawn = 0b00010, WhiteKnight = 0b00011, WhiteBishop = 0b00100, WhiteRook = 0b01000, WhiteQueen = 0b01100,
        BlackKing = 0b10001, BlackPawn = 0b10010, BlackKnight = 0b10011, BlackBishop = 0b10100, BlackRook = 0b11000, BlackQueen = 0b11100,

    }

    public enum PieceType : int
    {
        King = 0b00001,
        Pawn = 0b00010,
        Knight = 0b00011,
        Bishop = 0b00100,   
        Rook = 0b01000,
        Queen = 0b01100,
    }

    public static int[] pieceToIndex = new int[32];
    public static int[] indexToPiece = new int[13];

    static PieceTypeUtils(){
        
        pieceToIndex[(int)Piece.WhiteKing] = 0;
        pieceToIndex[(int)Piece.WhitePawn] = 1;
        pieceToIndex[(int)Piece.WhiteKnight] = 2;
        pieceToIndex[(int)Piece.WhiteBishop] = 3;
        pieceToIndex[(int)Piece.WhiteRook] = 4;
        pieceToIndex[(int)Piece.WhiteQueen] = 5;

        pieceToIndex[(int)Piece.BlackKing] = 6;
        pieceToIndex[(int)Piece.BlackPawn] = 7;
        pieceToIndex[(int)Piece.BlackKnight] = 8;
        pieceToIndex[(int)Piece.BlackBishop] = 9;
        pieceToIndex[(int)Piece.BlackRook] = 10;
        pieceToIndex[(int)Piece.BlackQueen] = 11;

        
        indexToPiece[0] = (int)Piece.WhiteKing;
        indexToPiece[1] = (int)Piece.WhitePawn;
        indexToPiece[2] = (int)Piece.WhiteKnight;
        indexToPiece[3] = (int)Piece.WhiteBishop;
        indexToPiece[4] = (int)Piece.WhiteRook;
        indexToPiece[5] = (int)Piece.WhiteQueen;

        indexToPiece[6] = (int)Piece.BlackKing;
        indexToPiece[7] = (int)Piece.BlackPawn;
        indexToPiece[8] = (int)Piece.BlackKnight;
        indexToPiece[9] = (int)Piece.BlackBishop;
        indexToPiece[10] = (int)Piece.BlackRook;
        indexToPiece[11] = (int)Piece.BlackQueen;
        
    }

    public static int GetPieceIndex(int piece){
        return pieceToIndex[piece];
    }

    public static int GetPieceTypeFromIndex(int index){
        return indexToPiece[index];
    }

    public static int GetPieceColor(int piece){
        return piece >> 4;
    }

    public static int SetColor(int piece, int color){
        return piece | (color << 4);
    }

    public static bool IsWhite(int piece)
    {
        return (piece & 0b10000) == 0;
    }
    
    public static bool IsSlidingPiece(int piece){
        return (piece & 0b1100) == 0;
    }

    public static bool IsOrthogonalSlider(int piece){
        return (piece & 0b1000) == 0;
    }

    public static bool IsDiagonalSlider(int piece){
        return (piece & 0b100) == 0;
    }
    
    public static int GetPieceType(int piece){
        return piece & 0b1111;
    }
    

}
