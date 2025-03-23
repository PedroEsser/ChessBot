using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveV2 : MonoBehaviour
{

    public const ushort PROMOTION_FLAG = 0x8000;

    ushort move;

    public int Start { get => move & 0x3f; set => move |= (ushort)value; }
    public int End { get => (move >> 6) & 0x3f; set => move |= (ushort)(value << 6); }
    public int Promotion { get => (move >> 12) & 0x7; set => move |= (ushort)(value << 12 | PROMOTION_FLAG); }
    public bool IsPromotion { get => (move & PROMOTION_FLAG) == 0; }
    

    public MoveV2() { }
    public MoveV2(int start, int end)
    {
        move = (ushort)(start | (end << 6));
    }
    public MoveV2(int start, int end, int promotion)
    {
        move = (ushort)(start | (end << 6) | (promotion << 12) | PROMOTION_FLAG);
    }



}
