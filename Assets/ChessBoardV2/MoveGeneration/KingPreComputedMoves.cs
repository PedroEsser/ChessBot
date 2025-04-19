using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Magic;
using static ChessBoardUtils;

public class KingPreComputedMoves
{

    public static ulong[][] CastlingMasks = new ulong[2][];
    public static ulong[][] CastlingRelevancyMasks = new ulong[2][];
    public static ulong[][] CastlingTypes = new ulong[2][];
    public static ulong[] KingMoveMasks = new ulong[64];
    public static readonly MaskMove[] KingMoves;
    static KingPreComputedMoves()
    {
        KingMoves = new MaskMove[8];
        KingMoves[0] = new MaskMove(1, 0);
        KingMoves[1] = new MaskMove(0, 1);
        KingMoves[2] = new MaskMove(-1, 0);
        KingMoves[3] = new MaskMove(0, -1);
        KingMoves[4] = new MaskMove(1, 1);
        KingMoves[5] = new MaskMove(1, -1);
        KingMoves[6] = new MaskMove(-1, 1);
        KingMoves[7] = new MaskMove(-1, -1);

        CastlingMasks[0] = new ulong[2]{(ulong)0x11, (ulong)0x90};
        CastlingMasks[1] = new ulong[2]{(ulong)0x11 << 56, (ulong)0x90 << 56};

        CastlingRelevancyMasks[0] = new ulong[2]{(ulong)0x1f, (ulong)0xf0};
        CastlingRelevancyMasks[1] = new ulong[2]{(ulong)0x1f << 56, (ulong)0xf0 << 56};

        CastlingTypes[0] = new ulong[2]{(ulong)GameState.CastleType.WhiteQueenSide, (ulong)GameState.CastleType.WhiteKingSide};
        CastlingTypes[1] = new ulong[2]{(ulong)GameState.CastleType.BlackQueenSide, (ulong)GameState.CastleType.BlackKingSide};

        GenerateMoveMasks();
    }

    static void GenerateMoveMasks()
    {
        for (int i = 0; i < 64; i++)
        {
            ulong seed = (ulong)1 << i;
            foreach (MaskMove move in KingMoves)
            {
                KingMoveMasks[i] |= move.MovedMask(seed);
            }
            
        }
    }
    public static ulong GetKingMoves(int position, BoardV2 board) { 
        ulong kingMoves = KingMoveMasks[position];

        // queen side castle
        if(((ulong)board.GameState.CastlingRights & CastlingTypes[board.ColorToPlay][0]) != 0 && ((board.FullOccupancyMask & CastlingRelevancyMasks[board.ColorToPlay][0]) == CastlingMasks[board.ColorToPlay][0])){
            
        }
        

        return kingMoves; 
    }

}
