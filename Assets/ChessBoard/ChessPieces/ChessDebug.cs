using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChessDebug : MonoBehaviour
{
    public ChessBoardUI UI;
    public Text text;
    public int index = -1;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void DebugCLicked()
    {
        index++;
        index %= 12;
        UI.HighlightedMask = UI.Board.Position.OccupancyMasks[index];
        text.text = "Highlighting " + ChessPieceLogic.ChessPieces[index].Name;
    }
    
    public void WhiteCLicked()
    {
        UI.HighlightedMask = UI.Board.WhiteMask;
        text.text = "Highlighting White";
    }
    
    public void BlackCLicked()
    {
        UI.HighlightedMask = UI.Board.BlackMask;
        text.text = "Highlighting Black";
    }

}
