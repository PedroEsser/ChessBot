using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Magic;
using static ChessBoardUtils;

public class PreComputedMoves
{

    public static ulong[] KnightMoveMasks = new ulong[64];
    public static readonly MaskMove[] KnightMoves;
    static PreComputedMoves()
    {
        KnightMoves = new MaskMove[8];
        KnightMoves[0] = new MaskMove(1, 2);
        KnightMoves[1] = new MaskMove(2, 1);
        KnightMoves[2] = new MaskMove(1, -2);
        KnightMoves[3] = new MaskMove(2, -1);
        KnightMoves[4] = new MaskMove(-1, 2);
        KnightMoves[5] = new MaskMove(-2, 1);
        KnightMoves[6] = new MaskMove(-1, -2);
        KnightMoves[7] = new MaskMove(-2, -1);

        GenerateMoveMasks();
    }

    static void GenerateMoveMasks()
    {
        for (int i = 0; i < 64; i++)
        {
            ulong seed = (ulong)1 << i;
            foreach (MaskMove move in KnightMoves)
            {
                KnightMoveMasks[i] |= move.MovedMask(seed);
            }
            
        }
    }


    public static ulong GetRookMoves(int position, ulong occupancy) { return RookMoves(position, occupancy); }
    public static ulong GetBishopMoves(int position, ulong occupancy) { return BishopMoves(position, occupancy); }
    public static ulong GetQueenMoves(int position, ulong occupancy) { return RookMoves(position, occupancy) | BishopMoves(position, occupancy); }
    public static ulong GetKnightMoves(int position) { return KnightMoveMasks[position]; }
    public static ulong GetKingMoves(int position, BoardV2 board) { return KingPreComputedMoves.GetKingMoves(position, board); }
    public static ulong GetPawnMoves(int position, BoardV2 board) { return PawnPreComputedMoves.GetPawnMoves(position, board); }

}
