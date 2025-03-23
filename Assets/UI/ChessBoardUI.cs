using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using static PieceTypeUtils;

public class ChessBoardUI : MonoBehaviour
{

    public Material ChessBoardMaterial;
    public ChessBoard Board;
    public BoardV2 BoardV2;
    public PromotionUI PromoUI;
    public ulong HighlightedMask = 0;
    public ulong MoveMask = 0;
    public int SelectedPieceIndex = -1;

    public ChessBot Bot = new ChessBot.SimpleBot();

    public Vector2 BoardSize { get => GetComponent<RectTransform>().sizeDelta; }
    public float SquareSize { get => BoardSize.x / 8; }

    void Start()
    {
        Board = new ChessBoard();
        BoardV2 = BoardV2.StartingPosition();
    }

    void Update()
    {
        float[] highlightedSquares = new float[64];
        foreach (int square in ChessBoardUtils.Ones(HighlightedMask))
            highlightedSquares[square] = 1;
        float[] legalMoves = new float[64];
        foreach (int square in ChessBoardUtils.Ones(MoveMask))
            legalMoves[square] = 1;

        ChessBoardMaterial.SetFloatArray("_HighlightedSquares", highlightedSquares);
        ChessBoardMaterial.SetFloatArray("_LegalMoves", legalMoves);
        //ChessBoardMaterial.SetFloatArray("_PiecePositions", GetPiecePositions());
        ChessBoardMaterial.SetFloatArray("_PiecePositions", GetPiecePositionsV2());
    }

    public void OnClick(BaseEventData evt)
    {
        PointerEventData e = (PointerEventData)evt;
        int x = (int)Mathf.Floor((e.position.x - 15) / BoardSize.x * 8);
        int y = (int)Mathf.Floor((e.position.y - 15) / BoardSize.y * 8);
        int index = x + y * 8;

        if (e.button == PointerEventData.InputButton.Right)
            ToggleSelectSquare(index);

        if (e.button == PointerEventData.InputButton.Left)
            HandleLeftClick(index);
                
    }

    public void ToggleSelectSquare(int index)
    {
        HighlightedMask ^= (ulong)1 << index;
    }

    public void HandleLeftClick(int index)
    {
        HighlightedMask = 0;
        if (PromoUI.IsOpen)
            PromoUI.CloseUI();

        /*if(MoveMask != 0)
        {
            MoveMask = 0;
            foreach (ChessMove move in Board.GetLegalMovesAt(SelectedPieceIndex))
            {
                if(move.EndSquare == index)
                {
                    if (move.IsPromotion)
                    {
                        PromoUI.OpenUI(move);
                        return;
                    }
                    DoMove(move);
                    return;
                }
            }
        }*/

        ulong attackMask = PreComputedMoves.GetKingMoves(index);
        MoveMask = attackMask;

        //int piece = Board.Position.GetPieceAt(index);
        //MoveMask = Magic.ManualRookAttackMask(index, Board.AllMask);
        /*
        if ((Board.Position.WhitesTurn && piece < 6) || (!Board.Position.WhitesTurn && piece > 5))
        {
            SelectedPieceIndex = index;
            MoveMask = Board.GetMoveMaskAt(index);
        }*/
    }

    public float[] GetPiecePositions()
    {
        float[] piecePositions = new float[64];

        for(int i = 0; i < 64; i++)
        {
            ulong mask = ((ulong)1 << i);
            piecePositions[i] = -1;
            for (int j = 0; j < 12; j++)
            {
                if((mask & Board.Position.OccupancyMasks[j]) != 0)
                {
                    piecePositions[i] = j;
                    break;
                }
            }
        }

        return piecePositions;
    }

    public float[] GetPiecePositionsV2()
    {
        float[] piecePositions = new float[64];
        for(int i = 0; i < 64; i++)
        {
            int piece = BoardV2.squares[i];

            switch(GetPieceType(piece))
            {
                case 0:
                    piecePositions[i] = -1;
                    break;
                case (int)PieceType.WhiteKing:
                    piecePositions[i] = 0;
                    break;
                case (int)PieceType.WhiteQueen:
                    piecePositions[i] = 1;
                    break;
                case (int)PieceType.WhiteBishop:
                    piecePositions[i] = 2;
                    break;
                case (int)PieceType.WhiteKnight:
                    piecePositions[i] = 3;
                    break;  
                case (int)PieceType.WhiteRook:
                    piecePositions[i] = 4;
                    break;
                case (int)PieceType.WhitePawn:
                    piecePositions[i] = 5;
                    break;
                    
            }
            piecePositions[i] += GetPieceColor(piece) * 6;
        }
        return piecePositions;
    }

    public void Undo()
    {
        Board.UndoMove();
    }

    public IEnumerator BotPlay()
    {
        yield return new WaitForSeconds(.1f);
        Board.DoMove(Bot.FindMove(Board));
        //StartCoroutine("BotPlay");
    }

    public void DoMove(ChessMove move)
    {
        Board.DoMove(move);
        //StartCoroutine("BotPlay");
    }

}
