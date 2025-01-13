using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ChessBoardUtils
{

    public static int CountOnes(ulong i)
    {
        i -= ((i >> 1) & 0x5555555555555555UL);
        i = (i & 0x3333333333333333UL) + ((i >> 2) & 0x3333333333333333UL);
        return (int)(unchecked(((i + (i >> 4)) & 0xF0F0F0F0F0F0F0FUL) * 0x101010101010101UL) >> 56);
    }
    public static IEnumerable<int> Ones(ulong bits)
    {
        for(int i = 0; i < 64; i++)
            if ((bits & ((ulong)1 << i)) != 0)
                yield return i;
    }

    public static ulong ShiftUp(ulong mask) { return mask << 8; }
    public static ulong ShiftDown(ulong mask) { return mask >> 8; }
    public static ulong ShiftLeft(ulong mask) { return (mask >> 1) & (ulong)0x7f7f7f7f7f7f7f7f; }
    public static ulong ShiftRight(ulong mask) { return (mask << 1) & (ulong)0xfefefefefefefefe; }

    public class MaskMove
    {
        public readonly int Offset;
        public readonly ulong Padding;
        public MaskMove(int dx, int dy)
        {
            Offset = dx + 8 * dy;
            Padding = ComputePaddingMask(dx, dy);
        }

        public static ulong ComputePaddingMask(int dx, int dy)
        {
            ulong padding = 0xffffffffffffffff;
            if(dx < 0)
            {
                for (int i = 0; i < -dx; i++)
                    padding = ShiftLeft(padding);
            }
            else
            {
                for (int i = 0; i < dx; i++)
                    padding = ShiftRight(padding);
            }
            if (dy < 0)
            {
                for (int i = 0; i < -dy; i++)
                    padding = ShiftDown(padding);
            }
            else
            {
                for (int i = 0; i < dy; i++)
                    padding = ShiftUp(padding);
            }
            //Debug.Log("dx: " + dx + ", dy: " + dy + ", padding: " + padding.ToString("x"));
            return padding;
        }

        public ulong MovedMask(ulong mask)
        {
            if (Offset < 0)
                return (mask >> -Offset) & Padding;

            return (mask << Offset) & Padding;
        }
    }

}
