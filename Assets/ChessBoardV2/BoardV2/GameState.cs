using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameState
{
    
    public int EnPassantSquare = -1;
    public int CastlingRights = 0;
    public int FiftyMoveRule = 0;

    public GameState(){
    }

    public enum CastleType{
        None = 0b0000,
        WhiteKingSide = 0b0001,
        WhiteQueenSide = 0b0010,
        BlackKingSide = 0b0100,
        BlackQueenSide = 0b1000,
    }

}
