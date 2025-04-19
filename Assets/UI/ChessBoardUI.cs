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

        if(Input.GetKeyDown("b")){
            BitBenchmark.Benchmark();
        }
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

        if((MoveMask & ((ulong)1 << index)) != 0){
            BoardV2.DoMove(new MoveV2(SelectedPieceIndex, index));
            MoveMask = 0;
            SelectedPieceIndex = -1;
            return;
        }

        if(BoardV2.squares[index] == 0){
            MoveMask = 0;
            SelectedPieceIndex = -1;
            return;
        }

        if(BoardV2.squares[index] != 0 && GetPieceColor(BoardV2.squares[index]) == BoardV2.ColorToPlay){
            MoveMask = BoardV2.GetAttackMask(index);
            SelectedPieceIndex = index;
        }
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
            piecePositions[i] = pieceTypeToUIType(BoardV2.squares[i]);
        }
        return piecePositions;
    }


    public int pieceTypeToUIType(int piece)
    {
        int uiType;
        switch(GetPieceType(piece))
            {
                case (int)Piece.WhiteKing:
                    uiType = 0;
                    break;
                case (int)Piece.WhiteQueen:
                    uiType = 1;
                    break;
                case (int)Piece.WhiteBishop:
                    uiType = 2;
                    break;
                case (int)Piece.WhiteKnight:
                    uiType = 3;
                    break;  
                case (int)Piece.WhiteRook:
                    uiType = 4;
                    break;
                case (int)Piece.WhitePawn:
                    uiType = 5;
                    break;
                default:
                    uiType = -1;
                    break;
            }
            return uiType + GetPieceColor(piece) * 6;
    }
}
