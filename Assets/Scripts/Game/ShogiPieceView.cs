using UnityEngine;
using TMPro;
using BattleShogi.Core;

namespace BattleShogi.Game
{
    public class ShogiPieceView : MonoBehaviour
    {
        public PieceData Data { get; private set; }
        
        [SerializeField] private TMP_Text kanjiText;
        [SerializeField] private Transform highlightQuad; // Optional glow for selection
        
        private Vector3 targetPosition;
        private Quaternion targetRotation;

        public void Initialize(PieceData data)
        {
            Data = data;
            UpdateVisuals();
        }

        public void UpdateVisuals()
        {
            if (Data == null || Data.IsCaptured)
            {
                // In hand, we'll handle positioning differently, maybe scale it down
                if (Data != null)
                {
                    kanjiText.text = ShogiRules.GetKanji(Data.Type);
                    var capturedColor = Data.Color == PieceColor.Black ? Color.white : Color.white;
                    kanjiText.color = Data.Type > PieceType.King ? Color.red : capturedColor; // Promoted are red
                }
                return;
            }

            kanjiText.text = ShogiRules.GetKanji(Data.Type);
            kanjiText.color = Data.Type > PieceType.King ? Color.red : Color.black; 
            // Standard Shogi: black text, red if promoted. 

            // Calculate target position based on 9x9 board (assuming 1 unit apart, centered on 0,0)
            targetPosition = new Vector3(Data.X - 4f, 0, Data.Y - 4f);
            
            // Rotation based on Sente/Gote
            // Sente faces forward (+z). Gote faces backward (-z).
            // Assuming piece flat on ground, text faces UP (+y).
            if (Data.Color == PieceColor.Black)
            {
                targetRotation = Quaternion.Euler(0, 0, 0);
            }
            else
            {
                targetRotation = Quaternion.Euler(0, 180, 0);
            }

            // Immediately snap for start, lerp later if needed
            transform.position = targetPosition;
            transform.rotation = targetRotation;
        }

        public void SetHighlight(bool active)
        {
            if (highlightQuad != null)
            {
                highlightQuad.gameObject.SetActive(active);
            }
        }

        public void MoveTo(int toX, int toY)
        {
            targetPosition = new Vector3(toX - 4f, 0, toY - 4f);
            // We can add Coroutine/DOTween later for smooth movement
            transform.position = targetPosition;
            UpdateVisuals();
        }

        public void SetCaptured(int index)
        {
            SetHighlight(false);
            // Move to "Stand" (Mochigoma) area based on owner config
            float offset = Data.Color == PieceColor.Black ? -6f : 6f; // y/z axis?
            float xPos = 5f + (index % 3);
            float zPos = offset + (index / 3);
            targetPosition = new Vector3(Data.Color == PieceColor.Black ? xPos : -xPos, 0, zPos);
            
            if (Data.Color == PieceColor.Black)
                targetRotation = Quaternion.Euler(0, 0, 0);
            else
                targetRotation = Quaternion.Euler(0, 180, 0);

            transform.position = targetPosition;
            transform.rotation = targetRotation;
            UpdateVisuals();
        }
    }
}
