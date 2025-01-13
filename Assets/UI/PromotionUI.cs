using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PromotionUI : MonoBehaviour
{

    public Image Queen, Bishop, Knight, Rook;
    public Sprite ChessPieces;
    public ChessBoardUI BoardUI;
    public ChessMove Move;

    private void Start()
    {
        Queen.material = new Material(Queen.material);
        Bishop.material = new Material(Bishop.material);
        Knight.material = new Material(Knight.material);
        Rook.material = new Material(Rook.material);
        Queen.material.mainTextureScale = new Vector2(1f / 6, .5f);
        Bishop.material.mainTextureScale = new Vector2(1f / 6, .5f);
        Knight.material.mainTextureScale = new Vector2(1f / 6, .5f);
        Rook.material.mainTextureScale = new Vector2(1f / 6, .5f);
        CloseUI();
    }

    public bool IsOpen { get => gameObject.activeInHierarchy; }
    public Vector2 UISize { get => GetComponent<RectTransform>().sizeDelta; }
    private int ColorOffset { get => BoardUI.Board.Position.WhitesTurn ? 0 : 6; }

    public void OpenUI(ChessMove move)
    {
        Move = move;
        float x = (move.EndSquare % 8 + .5f) * BoardUI.SquareSize;
        float y = (move.EndSquare / 8 + .5f) * BoardUI.SquareSize;
        x = Mathf.Clamp(x, UISize.x/2, BoardUI.BoardSize.x - UISize.x/2 - 15);
        y = Mathf.Clamp(y, UISize.y/2, BoardUI.BoardSize.y - UISize.y/2 - 15);
        transform.position = new Vector3(x, y, 0);

        float yOffset = BoardUI.Board.Position.WhitesTurn ? 0.5f : 0;

        Queen.material.mainTextureOffset = new Vector2(1f / 6, yOffset);
        Bishop.material.mainTextureOffset = new Vector2(2f / 6, yOffset);
        Knight.material.mainTextureOffset = new Vector2(3f / 6, yOffset);
        Rook.material.mainTextureOffset = new Vector2(4f / 6, yOffset);

        gameObject.SetActive(true);
    }
    
    public void CloseUI()
    {
        gameObject.SetActive(false);
    }

    private void MoveAndClose()
    {
        BoardUI.DoMove(Move);
        CloseUI();
    }

    public void QueenClicked()
    {
        Move.PromotionPiece = ColorOffset + 1;
        MoveAndClose();
    }
    public void BishopClicked()
    {
        Move.PromotionPiece = ColorOffset + 2;
        MoveAndClose();
    }
    public void KnighClicked()
    {
        Move.PromotionPiece = ColorOffset + 3;
        MoveAndClose();
    }
    public void RookClicked()
    {
        Move.PromotionPiece = ColorOffset + 4;
        MoveAndClose();
    }

}
