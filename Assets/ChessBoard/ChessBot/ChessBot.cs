using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ChessBoardUtils;
public abstract class ChessBot
{

    public static readonly float[] STATIC_PIECE_VALUES = new float[] { 0, 9, 3, 3, 5, 1 };

    public abstract float EvaluatePosition(ChessBoard board);

    public abstract ChessMove FindMove(ChessBoard board);

    public class SimpleBot : ChessBot
    {

        public const int MAX_DEPTH = 4;
        public static float MIDDLE_BONUS = .5f;
        public static float SEMI_MIDDLE_BONUS = .2f;
        public static ulong MIDDLE_SQUARES = 0x1818000000;
        public static ulong SEMI_MIDDLE_SQUARES = 0x3c24243c0000;

        public static float StaticEvaluation(ChessBoard board)
        {
            float eval = 0;
            for (int j = 0; j < 2; j++)
            {
                int sign = j == 0 ? 1 : -1;
                for (int i = 0; i < 6; i++)
                {
                    int p = j * 6 + i;
                    float val = STATIC_PIECE_VALUES[i] * sign;
                    eval += val * CountOnes(board.Position.OccupancyMasks[p]);
                }
            }
            eval += SEMI_MIDDLE_BONUS * CountOnes(board.WhiteMask & SEMI_MIDDLE_SQUARES);
            eval -= SEMI_MIDDLE_BONUS * CountOnes(board.BlackMask & SEMI_MIDDLE_SQUARES);
            eval += MIDDLE_BONUS * CountOnes(board.WhiteMask & MIDDLE_SQUARES);
            eval -= MIDDLE_BONUS * CountOnes(board.BlackMask & MIDDLE_SQUARES);
            return eval;
        }
        public override float EvaluatePosition(ChessBoard board)
        {
            return EvaluatePosition(board, MAX_DEPTH, float.NegativeInfinity, float.PositiveInfinity);
        }
        
        public float EvaluatePosition(ChessBoard board, int depth, float alpha, float beta)
        {
            if (depth == 0)
                return StaticEvaluation(board);

            if (board.IsCheckmate)
                return board.Position.WhitesTurn ? float.NegativeInfinity : float.PositiveInfinity;

            if (board.IsStalemate)
                return 0;

            if (board.Position.WhitesTurn)
            {
                float maxEval = float.NegativeInfinity;
                foreach(ChessMove move in board.GetAllLegalMoves())
                {
                    //ChessBoard clone = board.Clone();
                    board.DoMove(move);
                    float eval = EvaluatePosition(board, depth - 1, alpha, beta);
                    board.UndoMove();

                    maxEval = Mathf.Max(maxEval, eval);
                    alpha = Mathf.Max(eval, alpha);
                    if (beta <= alpha)
                        break;
                }
                return maxEval;
            }
            else
            {
                float minEval = float.PositiveInfinity;
                foreach (ChessMove move in board.GetAllLegalMoves())
                {
                    //ChessBoard clone = board.Clone();
                    board.DoMove(move);
                    float eval = EvaluatePosition(board, depth - 1, alpha, beta);
                    board.UndoMove();

                    minEval = Mathf.Min(minEval, eval);
                    beta = Mathf.Min(eval, beta);
                    if (beta <= alpha)
                        break;
                }
                return minEval;
            }
        }

        public override ChessMove FindMove(ChessBoard board)
        {
            ChessMove best = null;

            if (board.Position.WhitesTurn)
            {
                float maxEval = float.NegativeInfinity;
                foreach (ChessMove move in board.GetAllLegalMoves())
                {
                    //ChessBoard clone = board.Clone();
                    board.DoMove(move);
                    float eval = EvaluatePosition(board);
                    board.UndoMove();
                    if (eval >= maxEval)
                    {
                        best = move;
                        maxEval = eval;
                    }
                }
            }
            else
            {
                float minEval = float.PositiveInfinity;
                foreach (ChessMove move in board.GetAllLegalMoves())
                {
                    //ChessBoard clone = board.Clone();
                    board.DoMove(move);
                    float eval = EvaluatePosition(board);
                    board.UndoMove();
                    if (eval <= minEval)
                    {
                        best = move;
                        minEval = eval;
                    }
                }
            }

            return best;
        }


    }


}
