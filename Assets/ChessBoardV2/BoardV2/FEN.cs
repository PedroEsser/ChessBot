using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PieceTypeUtils;

public static class FEN 
{
    public static string ToFen(BoardV2 board){
        return "";
    }

    public static BoardV2 FromFen(string fen){
        BoardV2 board = new BoardV2();
        string[] parts = fen.Split(' ');
        string boardInfo = parts[0];
        string turn = parts[1];
        string castling = parts[2];
        string enPassant = parts[3];
        string halfmove = parts[4];
        string fullmove = parts[5];

        string[] ranks = boardInfo.Split('/');
        for (int i = 0; i < 8; i++){
            string rank = ranks[i];
            int file = 0;
            foreach (char c in rank){
                if (char.IsDigit(c)){   
                    file += c - '0';
                } else {
                    board.SetPiece((7 - i) * 8 + file, GetPieceFromChar(c));
                    file++;
                }
            }
        }
        
        board.ColorToPlay = turn == "w" ? 0 : 1;

        if(castling.Contains("K")){
            board.GameState.CastlingRights |= (int)GameState.CastleType.WhiteKingSide;
        }
        if(castling.Contains("Q")){
            board.GameState.CastlingRights |= (int)GameState.CastleType.WhiteQueenSide;
        }   
        if(castling.Contains("k")){
            board.GameState.CastlingRights |= (int)GameState.CastleType.BlackKingSide;
        }
        if(castling.Contains("q")){
            board.GameState.CastlingRights |= (int)GameState.CastleType.BlackQueenSide;
        }

        if(enPassant != "-"){
            board.GameState.EnPassantSquare = GetSquareFromSquareNotation(enPassant);
        }

        board.GameState.FiftyMoveRule = int.Parse(halfmove);

        return board;
    }

    public static int GetPieceFromChar(char c){
        int color = char.IsUpper(c) ? 0 : 16;
        char piece = char.ToLower(c);
        switch (piece){
            case 'p': return color | (int)PieceType.WhitePawn;
            case 'n': return color | (int)PieceType.WhiteKnight;
            case 'b': return color | (int)PieceType.WhiteBishop;
            case 'r': return color | (int)PieceType.WhiteRook;
            case 'q': return color | (int)PieceType.WhiteQueen;
            case 'k': return color | (int)PieceType.WhiteKing;
            default: return 0;
        }
    }

    public static int GetSquareFromSquareNotation(string notation){
        int file = notation[0] - 'a';
        int rank = notation[1] - '1';
        return rank * 8 + file;
    }

}
