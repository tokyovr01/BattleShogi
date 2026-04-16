using UnityEngine;
using BattleShogi.Core;
using System.Collections.Generic;

namespace BattleShogi.Game
{
    public class ShogiGameManager : MonoBehaviour
    {
        public static ShogiGameManager Instance { get; private set; }

        [SerializeField] private ShogiBoardView boardView;
        [SerializeField] private GameObject piecePrefab;
        [SerializeField] private PlayerType senteType = PlayerType.Human;
        [SerializeField] private PlayerType goteType = PlayerType.GeminiAI;
        
        public ShogiBoardState State { get; private set; }
        private Dictionary<PieceData, ShogiPieceView> pieceViews = new Dictionary<PieceData, ShogiPieceView>();
        
        // References to players will be handled via interface/events, or direct calls.
        private HumanPlayer humanPlayer;
        private GeminiAIPlayer aiPlayer;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        private void Start()
        {
            humanPlayer = gameObject.AddComponent<HumanPlayer>();
            aiPlayer = gameObject.AddComponent<GeminiAIPlayer>();

            InitializeGame();
        }

        public void InitializeGame()
        {
            State = new ShogiBoardState();
            State.InitializeStandardBoard();

            // Spawn pieces
            for(int x=0; x<9; x++)
            {
                for(int y=0; y<9; y++)
                {
                    var p = State.Board[x,y];
                    if(p != null)
                    {
                        SpawnPieceView(p);
                    }
                }
            }

            StartTurn();
        }

        private void SpawnPieceView(PieceData data)
        {
            var go = Instantiate(piecePrefab, transform);
            var view = go.GetComponent<ShogiPieceView>();
            view.Initialize(data);
            pieceViews[data] = view;
        }

        public void StartTurn()
        {
            boardView.ClearHighlights();
            Debug.Log($"Turn: {State.CurrentTurn}");

            bool isHuman = (State.CurrentTurn == PieceColor.Black && senteType == PlayerType.Human) || 
                           (State.CurrentTurn == PieceColor.White && goteType == PlayerType.Human);

            if (isHuman)
            {
                humanPlayer.BeginTurn(State.CurrentTurn);
            }
            else
            {
                aiPlayer.BeginTurn(State.CurrentTurn);
            }
        }

        public void ExecuteMove(PieceData piece, int toX, int toY, bool promote)
        {
            if(piece.IsCaptured)
            {
                State.DropPiece(piece, toX, toY);
            }
            else
            {
                State.MovePiece(piece.X, piece.Y, toX, toY, promote);
            }

            UpdateAllPieceViews();

            // Next turn
            State.CurrentTurn = State.CurrentTurn == PieceColor.Black ? PieceColor.White : PieceColor.Black;
            StartTurn();
        }

        private void UpdateAllPieceViews()
        {
            int blackCapCount = 0;
            int whiteCapCount = 0;

            foreach(var kvp in pieceViews)
            {
                var data = kvp.Key;
                var view = kvp.Value;

                if (data.IsCaptured)
                {
                    if (data.Color == PieceColor.Black)
                    {
                        view.SetCaptured(blackCapCount++);
                    }
                    else
                    {
                        view.SetCaptured(whiteCapCount++);
                    }
                }
                else
                {
                    view.MoveTo(data.X, data.Y);
                }
            }
        }

        public ShogiPieceView GetViewForData(PieceData data)
        {
            if (pieceViews.TryGetValue(data, out ShogiPieceView view)) return view;
            return null;
        }

        public ShogiBoardView GetBoardView() => boardView;
    }
}
