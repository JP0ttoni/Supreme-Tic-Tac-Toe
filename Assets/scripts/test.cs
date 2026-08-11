using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class test : MonoBehaviour
{
    private const int AnyBoard = -1;
    private const string Draw = "D";

    private readonly string[,] cells = new string[9, 9];
    private readonly string[] miniBoardResults = new string[9];
    private readonly Button[,] cellButtons = new Button[9, 9];
    private readonly Image[] miniBoardImages = new Image[9];
    private readonly Text[] miniBoardOverlays = new Text[9];

    private readonly Color normalBoardColor = new Color(0.11f, 0.15f, 0.23f);
    private readonly Color activeBoardColor = new Color(0.20f, 0.39f, 0.38f);
    private readonly Color inactiveCellColor = new Color(0.23f, 0.25f, 0.31f);

    private Text statusText;
    private string currentPlayer;
    private int activeMiniBoard;
    private bool gameOver;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateGame()
    {
        if (FindObjectOfType<test>() != null)
        {
            return;
        }

        new GameObject("Ultimate Tic Tac Toe").AddComponent<test>();
    }

    private void Start()
    {
        BuildInterface();
        ResetGame();
    }

    public void PlayCell(int miniBoard, int cell)
    {
        if (gameOver || !CanPlayInBoard(miniBoard) ||
            !string.IsNullOrEmpty(cells[miniBoard, cell]))
        {
            return;
        }

        cells[miniBoard, cell] = currentPlayer;
        Text mark = cellButtons[miniBoard, cell].GetComponentInChildren<Text>();
        mark.text = currentPlayer;
        mark.color = PlayerColor(currentPlayer);

        if (HasWinningLine(cells, miniBoard, currentPlayer))
        {
            WinMiniBoard(miniBoard, currentPlayer);
        }
        else if (MiniBoardIsFull(miniBoard))
        {
            DrawMiniBoard(miniBoard);
        }

        if (HasWinningLine(miniBoardResults, currentPlayer))
        {
            gameOver = true;
            activeMiniBoard = AnyBoard;
            statusText.text = "Jogador " + currentPlayer + " venceu a partida!";
            RefreshBoardInteraction();
            return;
        }

        if (AllMiniBoardsAreClosed())
        {
            gameOver = true;
            activeMiniBoard = AnyBoard;
            statusText.text = "A partida terminou em empate!";
            RefreshBoardInteraction();
            return;
        }

        currentPlayer = currentPlayer == "X" ? "O" : "X";

        // The chosen cell points to the next mini-board.
        if (MiniBoardIsOpen(cell))
        {
            activeMiniBoard = cell;
        }
        // Special rule requested: remain in the current board if the destination is closed.
        else if (MiniBoardIsOpen(miniBoard))
        {
            activeMiniBoard = miniBoard;
        }
        // If both are closed, any unfinished mini-board can be chosen.
        else
        {
            activeMiniBoard = AnyBoard;
        }

        RefreshBoardInteraction();
        UpdateStatus();
    }

    public void ResetGame()
    {
        currentPlayer = "X";
        activeMiniBoard = AnyBoard;
        gameOver = false;

        for (int board = 0; board < 9; board++)
        {
            miniBoardResults[board] = string.Empty;

            if (miniBoardOverlays[board] != null)
            {
                miniBoardOverlays[board].text = string.Empty;
            }

            for (int cell = 0; cell < 9; cell++)
            {
                cells[board, cell] = string.Empty;

                if (cellButtons[board, cell] != null)
                {
                    cellButtons[board, cell].GetComponentInChildren<Text>().text = string.Empty;
                }
            }
        }

        RefreshBoardInteraction();
        UpdateStatus();
    }

    private void WinMiniBoard(int miniBoard, string player)
    {
        miniBoardResults[miniBoard] = player;
        Text overlay = miniBoardOverlays[miniBoard];
        overlay.text = player;
        overlay.color = PlayerColor(player);
    }

    private void DrawMiniBoard(int miniBoard)
    {
        miniBoardResults[miniBoard] = Draw;
        miniBoardOverlays[miniBoard].text = "—";
        miniBoardOverlays[miniBoard].color = new Color(0.7f, 0.73f, 0.8f);
    }

    private bool CanPlayInBoard(int miniBoard)
    {
        return !gameOver && MiniBoardIsOpen(miniBoard) &&
               (activeMiniBoard == AnyBoard || activeMiniBoard == miniBoard);
    }

    private bool MiniBoardIsOpen(int miniBoard)
    {
        return miniBoard >= 0 && miniBoard < 9 &&
               string.IsNullOrEmpty(miniBoardResults[miniBoard]);
    }

    private bool MiniBoardIsFull(int miniBoard)
    {
        for (int cell = 0; cell < 9; cell++)
        {
            if (string.IsNullOrEmpty(cells[miniBoard, cell]))
            {
                return false;
            }
        }

        return true;
    }

    private bool AllMiniBoardsAreClosed()
    {
        for (int board = 0; board < 9; board++)
        {
            if (MiniBoardIsOpen(board))
            {
                return false;
            }
        }

        return true;
    }

    private static bool HasWinningLine(string[,] boardCells, int board, string player)
    {
        return HasWinningLine(new[]
        {
            boardCells[board, 0], boardCells[board, 1], boardCells[board, 2],
            boardCells[board, 3], boardCells[board, 4], boardCells[board, 5],
            boardCells[board, 6], boardCells[board, 7], boardCells[board, 8]
        }, player);
    }

    private static bool HasWinningLine(string[] values, string player)
    {
        int[,] lines =
        {
            { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 },
            { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 },
            { 0, 4, 8 }, { 2, 4, 6 }
        };

        for (int line = 0; line < lines.GetLength(0); line++)
        {
            if (values[lines[line, 0]] == player &&
                values[lines[line, 1]] == player &&
                values[lines[line, 2]] == player)
            {
                return true;
            }
        }

        return false;
    }

    private void RefreshBoardInteraction()
    {
        for (int board = 0; board < 9; board++)
        {
            bool boardAllowed = CanPlayInBoard(board);

            if (miniBoardImages[board] != null)
            {
                miniBoardImages[board].color = boardAllowed ? activeBoardColor : normalBoardColor;
            }

            for (int cell = 0; cell < 9; cell++)
            {
                Button button = cellButtons[board, cell];
                if (button == null)
                {
                    continue;
                }

                bool empty = string.IsNullOrEmpty(cells[board, cell]);
                button.interactable = boardAllowed && empty;

                ColorBlock colors = button.colors;
                colors.disabledColor = empty ? inactiveCellColor : Color.white;
                button.colors = colors;
            }
        }
    }

    private void UpdateStatus()
    {
        if (statusText == null || gameOver)
        {
            return;
        }

        statusText.text = activeMiniBoard == AnyBoard
            ? "Jogador " + currentPlayer + ": escolha qualquer tabuleiro destacado"
            : "Jogador " + currentPlayer + ": jogue no tabuleiro " + (activeMiniBoard + 1);
    }

    private void BuildInterface()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject canvasObject = new GameObject("Ultimate Tic Tac Toe Canvas", typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;

        Image background = CreateImage("Background", canvasObject.transform,
            new Color(0.035f, 0.05f, 0.085f));
        Stretch(background.rectTransform);

        Image panel = CreateImage("Game Panel", background.transform,
            new Color(0.07f, 0.095f, 0.15f, 0.98f));
        SetRect(panel.rectTransform, new Vector2(1010f, 1370f), Vector2.zero);

        Text title = CreateText("Title", panel.transform, font, "JOGO DA VELHA SUPREMO", 54,
            FontStyle.Bold, Color.white);
        SetRect(title.rectTransform, new Vector2(940f, 85f), new Vector2(0f, 615f));

        statusText = CreateText("Status", panel.transform, font, string.Empty, 31,
            FontStyle.Normal, new Color(0.8f, 0.87f, 0.97f));
        SetRect(statusText.rectTransform, new Vector2(940f, 70f), new Vector2(0f, 545f));

        GameObject outerGridObject = new GameObject("Main Board", typeof(RectTransform),
            typeof(GridLayoutGroup));
        outerGridObject.transform.SetParent(panel.transform, false);
        SetRect(outerGridObject.GetComponent<RectTransform>(), new Vector2(930f, 930f),
            new Vector2(0f, 15f));

        GridLayoutGroup outerGrid = outerGridObject.GetComponent<GridLayoutGroup>();
        outerGrid.cellSize = new Vector2(294f, 294f);
        outerGrid.spacing = new Vector2(12f, 12f);
        outerGrid.padding = new RectOffset(12, 12, 12, 12);
        outerGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        outerGrid.constraintCount = 3;

        for (int board = 0; board < 9; board++)
        {
            CreateMiniBoard(outerGridObject.transform, font, board);
        }

        Button resetButton = CreateButton("Restart Button", panel.transform, font, "REINICIAR PARTIDA", 29);
        SetRect(resetButton.GetComponent<RectTransform>(), new Vector2(340f, 78f),
            new Vector2(0f, -590f));
        resetButton.onClick.AddListener(ResetGame);

        EnsureEventSystem();
    }

    private void CreateMiniBoard(Transform parent, Font font, int boardIndex)
    {
        Image miniBoard = CreateImage("Mini Board " + (boardIndex + 1), parent, normalBoardColor);
        miniBoardImages[boardIndex] = miniBoard;

        GridLayoutGroup grid = miniBoard.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(89.33f, 89.33f);
        grid.spacing = new Vector2(5f, 5f);
        grid.padding = new RectOffset(8, 8, 8, 8);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 3;

        for (int cell = 0; cell < 9; cell++)
        {
            int capturedBoard = boardIndex;
            int capturedCell = cell;
            Button button = CreateButton("Cell " + (cell + 1), miniBoard.transform, font, string.Empty, 38);
            button.onClick.AddListener(() => PlayCell(capturedBoard, capturedCell));
            cellButtons[boardIndex, cell] = button;
        }

        Text overlay = CreateText("Board Result", miniBoard.transform, font, string.Empty, 210,
            FontStyle.Bold, Color.white);
        LayoutElement overlayLayout = overlay.gameObject.AddComponent<LayoutElement>();
        overlayLayout.ignoreLayout = true;
        Stretch(overlay.rectTransform);
        overlay.raycastTarget = false;
        miniBoardOverlays[boardIndex] = overlay;
    }

    private static Image CreateImage(string objectName, Transform parent, Color color)
    {
        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        Image image = imageObject.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private static Text CreateText(string objectName, Transform parent, Font font, string value,
        int size, FontStyle style, Color color)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);

        Text text = textObject.GetComponent<Text>();
        text.font = font;
        text.text = value;
        text.fontSize = size;
        text.fontStyle = style;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 10;
        text.resizeTextMaxSize = size;
        return text;
    }

    private static Button CreateButton(string objectName, Transform parent, Font font,
        string label, int fontSize)
    {
        Image image = CreateImage(objectName, parent, new Color(0.17f, 0.21f, 0.31f));
        Button button = image.gameObject.AddComponent<Button>();

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.8f, 0.9f, 1f);
        colors.pressedColor = new Color(0.62f, 0.76f, 0.91f);
        colors.disabledColor = new Color(0.23f, 0.25f, 0.31f);
        button.colors = colors;

        Text text = CreateText("Label", image.transform, font, label, fontSize,
            FontStyle.Bold, Color.white);
        Stretch(text.rectTransform);
        return button;
    }

    private static Color PlayerColor(string player)
    {
        return player == "X"
            ? new Color(0.20f, 0.66f, 1f)
            : new Color(1f, 0.38f, 0.44f);
    }

    private static void EnsureEventSystem()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }
    }

    private static void SetRect(RectTransform rect, Vector2 size, Vector2 position)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
