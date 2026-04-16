using UnityEngine;
using BattleShogi.Core;
using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace BattleShogi.Game
{
    public class HumanPlayer : MonoBehaviour
    {
        private bool isMyTurn = false;
        private PieceColor myColor;

        private PieceData selectedPiece;
        private List<Vector2Int> currentValidMoves = new List<Vector2Int>();

        public void BeginTurn(PieceColor color)
        {
            myColor = color;
            isMyTurn = true;
            selectedPiece = null;
        }

        private void Update()
        {
            if (!isMyTurn) return;

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                HandleClick();
            }
        }

        private void HandleClick()
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                var pieceView = hit.collider.GetComponentInParent<ShogiPieceView>();
                var boardView = hit.collider.GetComponentInParent<ShogiBoardView>();

                if (pieceView != null)
                {
                    var clickedPiece = pieceView.Data;
                    if (clickedPiece.Color == myColor)
                    {
                        SelectPiece(clickedPiece);
                    }
                    else if (selectedPiece != null)
                    {
                        // Try to capture
                        TryMoveTo(clickedPiece.X, clickedPiece.Y);
                    }
                }
                else if (selectedPiece != null) // Clicked empty board maybe?
                {
                    // Check if clicked the board grid
                    Vector3 point = hit.point;
                    Vector2Int boardPos = ShogiGameManager.Instance.GetBoardView().GetBoardPosFromWorld(point);
                    if (ShogiGameManager.Instance.State.IsValidCoord(boardPos.x, boardPos.y))
                    {
                        TryMoveTo(boardPos.x, boardPos.y);
                    }
                }
            }
        }

        private void SelectPiece(PieceData piece)
        {
            // Clear previous highlight
            if (selectedPiece != null)
            {
                ShogiGameManager.Instance.GetViewForData(selectedPiece)?.SetHighlight(false);
            }

            selectedPiece = piece;
            ShogiGameManager.Instance.GetViewForData(selectedPiece)?.SetHighlight(true);

            currentValidMoves = ShogiGameManager.Instance.State.GetValidMoves(selectedPiece);
            ShogiGameManager.Instance.GetBoardView().ShowHighlights(currentValidMoves);
        }

        private void TryMoveTo(int x, int y)
        {
            if (currentValidMoves.Contains(new Vector2Int(x, y)))
            {
                bool promote = false;
                if (!selectedPiece.IsCaptured && ShogiRules.IsPromotable(selectedPiece.Type))
                {
                    // Basic prompt logic: if moved into or out of promotion zone, auto promote for now
                    if (ShogiRules.IsInPromotionZone(selectedPiece.Y, selectedPiece.Color) ||
                        ShogiRules.IsInPromotionZone(y, selectedPiece.Color))
                    {
                        promote = true; 
                        // Note: In real Shogi, some promotions are optional, some are forced (Pawn entering rank 1).
                        // For simplicity, we auto-promote.
                    }
                }

                ShogiGameManager.Instance.GetViewForData(selectedPiece)?.SetHighlight(false);
                isMyTurn = false;
                ShogiGameManager.Instance.ExecuteMove(selectedPiece, x, y, promote);
            }
            else
            {
                // Invalid move, clear selection
                ShogiGameManager.Instance.GetViewForData(selectedPiece)?.SetHighlight(false);
                selectedPiece = null;
                ShogiGameManager.Instance.GetBoardView().ClearHighlights();
            }
        }
    }
}
