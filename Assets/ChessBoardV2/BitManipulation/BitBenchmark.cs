using System;
using System.Diagnostics;
using UnityEngine;
using static BitUtility;
static class BitBenchmark
{
    const int Iterations = 400000000;
    static ulong ComputeA(int i) => (ulong)(123456789 >> i) & 0x0f0f0f0f0f0f0f0f;
    static ulong ComputeB(int i) => (ulong)(987654321 << i) & 0x0f0f0f0f0f0f0f0f;

    public static long branchingTime = 0;
    public static long branchingTimef = 0;
    public static long multiplicationTime = 0;
    public static long multiplicationTimet = 0;
    public static long multiplicationTimef = 0;
    public static long bitwiseTime = 0;
    public static long bitwiseTimet = 0;
    public static long bitwiseTimef = 0;

    static ulong If(ulong branchA, ulong branchB, ulong condition){
        return condition != 0 ? branchA : branchB;
    }

    static ulong BranchlessIfMultiplication(ulong branchA, ulong branchB, ulong condition){
        condition = To01(condition);
        return (branchA * condition) + (branchB * (1 - condition));
    }

    static ulong BranchlessIfBitwise(ulong branchA, ulong branchB, ulong condition){
        condition = ToBitBoolean(condition);
        return (branchA & condition) | (branchB & ~condition);
    }

    public static void Benchmark(){
        System.Random rand = new System.Random();
        ulong[] flags = new ulong[Iterations];
        for (int i = 0; i < Iterations; i++)
            flags[i] = (ulong)rand.Next(0, i % 2 == 0 ? 2 : int.MaxValue);
        
        for(int i = 0; i < 30; i++)
            BenchmarkAllApproaches(flags);


        UnityEngine.Debug.Log($"Branching: {branchingTime} ticks");
        UnityEngine.Debug.Log($"Branching(function call): {branchingTimef} ticks");
        UnityEngine.Debug.Log($"Multiplication: {multiplicationTime} ticks");
        UnityEngine.Debug.Log($"Multiplication(To01): {multiplicationTimet} ticks");
        UnityEngine.Debug.Log($"Multiplication(function call): {multiplicationTimef} ticks");
        UnityEngine.Debug.Log($"Bitwise: {bitwiseTime} ticks");
        UnityEngine.Debug.Log($"Bitwise(ToBitBoolean): {bitwiseTimet} ticks");
        UnityEngine.Debug.Log($"Bitwise(function call): {bitwiseTimef} ticks");
    }
    
    public static void BenchmarkAllApproaches(ulong[] flags){
        ulong result = 0;
        // Measure Branching Approach
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < Iterations; i++)
            result = flags[i] != 0 ? ComputeA(i) : ComputeB(i);
        sw.Stop();
        branchingTime += sw.ElapsedTicks;

        sw.Restart();
        for (int i = 0; i < Iterations; i++)
            result = If(ComputeA(i), ComputeB(i), flags[i]);
        sw.Stop();
        branchingTimef += sw.ElapsedTicks;

        // Measure Multiplication Approach
        sw.Restart();
        for (int i = 0; i < Iterations; i++){
            ulong condition = (flags[i] & (~flags[i] + 1)) >> 63;
            result = (condition * ComputeA(i)) + ((1 - condition) * ComputeB(i));
        }
        sw.Stop();
        multiplicationTime += sw.ElapsedTicks;

        sw.Restart();
        for (int i = 0; i < Iterations; i++){
            ulong condition = To01(flags[i]);
            result = (condition * ComputeA(i)) + ((1 - condition) * ComputeB(i));
        }
        sw.Stop();
        multiplicationTimet += sw.ElapsedTicks;

        sw.Restart();
        for (int i = 0; i < Iterations; i++)
            result = BranchlessIfMultiplication(ComputeA(i), ComputeB(i), flags[i]);
        sw.Stop();
        multiplicationTimef += sw.ElapsedTicks;

        // Measure Bitwise Approach
        sw.Restart();
        for (int i = 0; i < Iterations; i++){ 
            ulong condition = ~((flags[i] & (~flags[i] + 1)) >> 63) + 1;
            result = (condition & ComputeA(i)) | (~condition & ComputeB(i));
        }
        sw.Stop();
        bitwiseTime += sw.ElapsedTicks;

        sw.Restart();
        for (int i = 0; i < Iterations; i++){ 
            ulong condition = ToBitBoolean(flags[i]);
            result = (condition & ComputeA(i)) | (~condition & ComputeB(i));
        }
        sw.Stop();
        bitwiseTimet += sw.ElapsedTicks;

        sw.Restart();
        for (int i = 0; i < Iterations; i++)
            result = BranchlessIfBitwise(ComputeA(i), ComputeB(i), flags[i]);
        sw.Stop();
        bitwiseTimef += sw.ElapsedTicks;
    }
}