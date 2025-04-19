using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ChessBoardUtils;


public class PawnPreComputedMoves
{

    public static ulong[][] PawnMoveMasks = new ulong[2][];
    public static ulong[][] PawnDoubleMoveMasks = new ulong[2][];
    public static ulong[][] PawnAttackMoveMasks = new ulong[2][];
    public static ulong[] DoublePawnMoveMask = new ulong[2]{(ulong)0xff << 8, (ulong)0xff << 48};

    public static readonly MaskMove[][] PawnMoves;
    public static readonly MaskMove[][] PawnDoubleMoves;
    public static readonly MaskMove[][] PawnAttackMoves;
    static PawnPreComputedMoves()
    {
        PawnMoves = new MaskMove[2][];
        PawnMoves[0] = new MaskMove[1];
        PawnMoves[1] = new MaskMove[1];
        PawnMoves[0][0] = new MaskMove(0, 1);
        PawnMoves[1][0] = new MaskMove(0, -1);

        PawnDoubleMoves = new MaskMove[2][];
        PawnDoubleMoves[0] = new MaskMove[1];
        PawnDoubleMoves[1] = new MaskMove[1];
        PawnDoubleMoves[0][0] = new MaskMove(0, 2);
        PawnDoubleMoves[1][0] = new MaskMove(0, -2);

        PawnAttackMoves = new MaskMove[2][];
        PawnAttackMoves[0] = new MaskMove[2];
        PawnAttackMoves[1] = new MaskMove[2];
        PawnAttackMoves[0][0] = new MaskMove(1, 1);
        PawnAttackMoves[0][1] = new MaskMove(-1, 1);
        PawnAttackMoves[1][0] = new MaskMove(-1, -1);
        PawnAttackMoves[1][1] = new MaskMove(1, -1);

        PawnMoveMasks[0] = new ulong[64];
        PawnMoveMasks[1] = new ulong[64];
        PawnDoubleMoveMasks[0] = new ulong[64];
        PawnDoubleMoveMasks[1] = new ulong[64];
        PawnAttackMoveMasks[0] = new ulong[64];
        PawnAttackMoveMasks[1] = new ulong[64];

        GenerateMoveMasks();
    }

    static void GenerateMoveMasks()
    {
        for (int i = 0; i < 64; i++)
        {
            ulong seed = (ulong)1 << i;

            foreach (MaskMove move in PawnMoves[0])
            {
                PawnMoveMasks[0][i] |= move.MovedMask(seed);
            }

            foreach (MaskMove move in PawnMoves[1])
            {
                PawnMoveMasks[1][i] |= move.MovedMask(seed);
            }

            foreach (MaskMove move in PawnAttackMoves[0])
            {
                PawnAttackMoveMasks[0][i] |= move.MovedMask(seed);
            }

            foreach (MaskMove move in PawnAttackMoves[1])   
            {
                PawnAttackMoveMasks[1][i] |= move.MovedMask(seed);
            }

            if((seed & DoublePawnMoveMask[0]) != 0)
            {
                foreach (MaskMove move in PawnDoubleMoves[0])
                {
                    PawnDoubleMoveMasks[0][i] |= move.MovedMask(seed);
                }   
            }

            if((seed & DoublePawnMoveMask[1]) != 0)
            {
                foreach (MaskMove move in PawnDoubleMoves[1])
                {
                    PawnDoubleMoveMasks[1][i] |= move.MovedMask(seed);
                }
            }
            
            
        }
    }

    public static ulong GetPawnMoves(int position, BoardV2 board) {
        ulong moveMask = PawnMoveMasks[board.ColorToPlay][position] & ~board.FullOccupancyMask;
        ulong enemyOccupancy = board.ColorOccupancyMasks[1 - board.ColorToPlay] | board.GameState.EnPassantMask;
        ulong attackMask = PawnAttackMoveMasks[board.ColorToPlay][position] & enemyOccupancy;

        int shift = position + (8 - 16*board.ColorToPlay);
        moveMask |= (moveMask >> shift) * (PawnDoubleMoveMasks[board.ColorToPlay][position] & ~board.FullOccupancyMask);

        return moveMask | attackMask;
    }

}