using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameState
{
    
    public ulong EnPassantMask = 0;
    public int CastlingRights = 0;
    public int FiftyMoveRule = 0;

    public GameState(){
    }

    public enum CastleType{
        None = 0b0000,
        WhiteQueenSide = 0b0001,
        WhiteKingSide = 0b0010,
        BlackQueenSide = 0b0100,
        BlackKingSide = 0b1000,
    }

}
