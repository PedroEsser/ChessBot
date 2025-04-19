using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class BitUtility 
{

    enum BitBoolean : ulong
    {
        FALSE = (ulong)0x0000000000000000,
        TRUE = (ulong)0xFFFFFFFFFFFFFFFF
    }

    public static ulong BranchlessIf(ulong branchA, ulong branchB, ulong condition){
        return (branchA & condition) | (branchB & ~condition);
    }

    public static ulong Minus(ulong mask){
        return ~mask + 1;
    }

    public static ulong ToBitBoolean(ulong mask){
        return ~((mask & (~mask + 1)) >> 63) + 1;
    }

    public static ulong To01(ulong mask){
        return (mask & (~mask + 1)) >> 63;
    }
    
    
}
