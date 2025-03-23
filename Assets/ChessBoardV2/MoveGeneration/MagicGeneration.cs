using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ChessBoardUtils;

public class MagicGeneration
{
    public static ulong[] RookMoveMasks = new ulong[64];
    public static ulong[] BishopMoveMasks = new ulong[64];

    public static readonly MaskMove[] BishopMoves;
    public static readonly MaskMove[] RookMoves;
    static MagicGeneration()
    {
        BishopMoves = new MaskMove[4];
        BishopMoves[0] = new MaskMove(1, 1);
        BishopMoves[1] = new MaskMove(1, -1);
        BishopMoves[2] = new MaskMove(-1, 1);
        BishopMoves[3] = new MaskMove(-1, -1);

        RookMoves = new MaskMove[4];
        RookMoves[0] = new MaskMove(1, 0);
        RookMoves[1] = new MaskMove(0, 1);
        RookMoves[2] = new MaskMove(-1, 0);
        RookMoves[3] = new MaskMove(0, -1);

        GenerateMoveMasks();
    }

    static void GenerateMoveMasks()
    {
        for (int i = 0; i < 64; i++)
        {
            ulong seed = (ulong)1 << i;
            foreach (MaskMove move in RookMoves)
            {
                ulong rookSlider = move.MovedMask(seed);
                while (move.MovedMask(rookSlider) != 0)
                {
                    RookMoveMasks[i] |= rookSlider;
                    rookSlider = move.MovedMask(rookSlider);
                }
            }

            foreach (MaskMove move in BishopMoves)
            {
                ulong bishopSlider = move.MovedMask(seed);
                while (move.MovedMask(bishopSlider) != 0)
                {
                    BishopMoveMasks[i] |= bishopSlider;
                    bishopSlider = move.MovedMask(bishopSlider);
                }
            }
        }
    }

    public static ulong RelevantRookMoves(int position) { return RookMoveMasks[position]; }
    public static ulong RookBlockerMask(int position, ulong occupancy) { return RookMoveMasks[position] & occupancy; }

    public static ulong RelevantBishopMoves(int position) { return BishopMoveMasks[position]; }
    public static ulong BishopBlockerMask(int position, ulong occupancy) { return BishopMoveMasks[position] & occupancy; }


    public static ulong ManualRookAttackMask(int position, ulong occupancy)
    {
        ulong attacks = 0;
        ulong notOccupancy = ~occupancy;

        ulong seed = (ulong)1 << position;
        foreach (MaskMove move in RookMoves)
        {
            ulong rookSlider = move.MovedMask(seed);
            while (rookSlider != 0)
            {
                attacks |= rookSlider;
                rookSlider &= notOccupancy;
                rookSlider = move.MovedMask(rookSlider);
            }
        }

        return attacks;
    }
    
    public static ulong ManualBishopAttackMask(int position, ulong occupancy)
    {
        ulong attacks = 0;
        ulong notOccupancy = ~occupancy;

        ulong seed = (ulong)1 << position;
        foreach (MaskMove move in BishopMoves)
        {
            ulong bishopSlider = move.MovedMask(seed);
            while (bishopSlider != 0)
            {
                attacks |= bishopSlider;
                bishopSlider &= notOccupancy;
                bishopSlider = move.MovedMask(bishopSlider);
            }
        }

        return attacks;
    }

    public static ulong[] GetRookAttacksFromMagic(int position, ulong magic, int shift)
    {
        ulong moveMask = RelevantRookMoves(position);
        ulong[] attackMasks = new ulong[1 << (64 - shift)];
        foreach (ulong subset in MaskSubsets(moveMask))
        {
            ulong key = (subset * magic) >> shift;
            ulong attackMask = ManualRookAttackMask(position, subset);
            if (attackMasks[key] != 0 && attackMasks[key] != attackMask)
            {
                return null;
            }
            attackMasks[key] = attackMask;
        }
        return attackMasks;
    }

    public static ulong[] GetBishopAttacksFromMagic(int position, ulong magic, int shift)
    {
        ulong moveMask = RelevantBishopMoves(position);
        ulong[] attackMasks = new ulong[1 << (64 - shift)];
        foreach (ulong subset in MaskSubsets(moveMask))
        {
            ulong key = (subset * magic) >> shift;
            ulong attackMask = ManualBishopAttackMask(position, subset);
            if (attackMasks[key] != 0 && attackMasks[key] != attackMask)
            {
                return null;
            }
            attackMasks[key] = attackMask;
        }
        return attackMasks;
    }


    public static IEnumerable<ulong> MaskSubsets(ulong mask)
    {
        ulong current = 0;
        ulong notMask = ~mask;

        do
        {
            yield return current;
            current |= notMask;
            current++;
            current &= mask;
        } while (current != 0);
    }
}
