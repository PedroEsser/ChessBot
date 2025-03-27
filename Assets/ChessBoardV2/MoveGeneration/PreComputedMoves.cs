using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Magic;
using static ChessBoardUtils;

public class PreComputedMoves
{

    public static ulong[] KnightMoveMasks = new ulong[64];
    public static ulong[] KingMoveMasks = new ulong[64];
    public static ulong[][] PawnMoveMasks = new ulong[2][];

    public static readonly MaskMove[] KnightMoves;
    public static readonly MaskMove[] KingMoves;
    public static readonly MaskMove[][] PawnMoves;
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

        KingMoves = new MaskMove[8];
        KingMoves[0] = new MaskMove(1, 0);
        KingMoves[1] = new MaskMove(0, 1);
        KingMoves[2] = new MaskMove(-1, 0);
        KingMoves[3] = new MaskMove(0, -1);
        KingMoves[4] = new MaskMove(1, 1);
        KingMoves[5] = new MaskMove(1, -1);
        KingMoves[6] = new MaskMove(-1, 1);
        KingMoves[7] = new MaskMove(-1, -1);

        PawnMoves = new MaskMove[2][];
        PawnMoves[0] = new MaskMove[3];
        PawnMoves[1] = new MaskMove[3];
        PawnMoves[0][0] = new MaskMove(1, 1);
        PawnMoves[0][1] = new MaskMove(0, 1);
        PawnMoves[0][2] = new MaskMove(-1, 1);
        PawnMoves[1][0] = new MaskMove(-1, -1);
        PawnMoves[1][1] = new MaskMove(0, -1);
        PawnMoves[1][2] = new MaskMove(1, -1);

        PawnMoveMasks[0] = new ulong[64];
        PawnMoveMasks[1] = new ulong[64];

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

            foreach (MaskMove move in KingMoves)
            {
                KingMoveMasks[i] |= move.MovedMask(seed);
            }

            foreach (MaskMove move in PawnMoves[0])
            {
                PawnMoveMasks[0][i] |= move.MovedMask(seed);
            }


            foreach (MaskMove move in PawnMoves[1])
            {
                PawnMoveMasks[1][i] |= move.MovedMask(seed);
            }
            
        }
    }


    public static ulong GetRookMoves(int position, ulong occupancy) { return RookMoves(position, occupancy); }
    public static ulong GetBishopMoves(int position, ulong occupancy) { return BishopMoves(position, occupancy); }
    public static ulong GetQueenMoves(int position, ulong occupancy) { return RookMoves(position, occupancy) | BishopMoves(position, occupancy); }
    public static ulong GetKnightMoves(int position) { return KnightMoveMasks[position]; }
    public static ulong GetKingMoves(int position) { return KingMoveMasks[position]; }
    public static ulong GetPawnMoves(int position, BoardV2 board) { 
        


        return PawnMoveMasks[board.ColorToPlay][position];
    }

}
