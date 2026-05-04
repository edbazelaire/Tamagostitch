#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Tamagostitch.Tests.EditMode
{
    public class GameRoomControllerLifecycleTests
    {
        private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private const BindingFlags StaticFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        private readonly List<GameObject> _created = new();
        private object _previousManager;

        private Type GameRoomControllerType => Type.GetType("TamagoStitch.GameRoomController, Assembly-CSharp", true);
        private Type TamagotchiManagerType => Type.GetType("TamagoStitch.TamagotchiManager, Assembly-CSharp", true);
        private Type MiniGameType => Type.GetType("TamagoStitch.MiniGameType, Assembly-CSharp", true);

        [TearDown]
        public void TearDown()
        {
            for (int i = _created.Count - 1; i >= 0; i--)
            {
                if (_created[i] != null)
                    UnityEngine.Object.DestroyImmediate(_created[i]);
            }

            _created.Clear();
            SetManagerInstance(_previousManager);
            _previousManager = null;
        }

        [Test]
        public void StartBuildsPlayablePanelsWithoutComingSoonOverlay()
        {
            GameRoomHarness harness = CreateHarness();

            Assert.IsNotNull(harness.Canvas.transform.Find("MemoryPanel"));
            Assert.IsNotNull(harness.Canvas.transform.Find("MathPanel"));
            Assert.IsNotNull(harness.Canvas.transform.Find("SimonPanel"));
            Assert.IsNotNull(harness.Canvas.transform.Find("GuitarPanel"));
            Assert.IsNotNull(harness.Canvas.transform.Find("PuzzlePanel"));
            Assert.IsNull(harness.Canvas.transform.Find("ComingSoonOverlay"));
            Assert.IsFalse(harness.Canvas.transform.Find("BackButton").gameObject.activeSelf);
        }

        [Test]
        public void StartBuildsPolishedGameRoomChrome()
        {
            GameRoomHarness harness = CreateHarness();

            Assert.IsNotNull(harness.Games.Find("GameRoomMenuHeader"));
            AssertMenuCardHasChrome(harness.Games, "Memory");
            AssertMenuCardHasChrome(harness.Games, "Calcul");
            AssertMenuCardHasChrome(harness.Games, "Simon");
            AssertMenuCardHasChrome(harness.Games, "Puzzle");
            AssertMenuCardHasChrome(harness.Games, "Guitar");

            Assert.IsNotNull(harness.Canvas.transform.Find("MemoryPanel/MemoryTopBar"));
            Assert.IsNotNull(harness.Canvas.transform.Find("MemoryPanel/MemoryPlaySurface"));
            Assert.IsNotNull(harness.Canvas.transform.Find("MathPanel/MathTopBar"));
            Assert.IsNotNull(harness.Canvas.transform.Find("MathPanel/MathEquationBoard"));
            Assert.IsNotNull(harness.Canvas.transform.Find("SimonPanel/SimonTopBar"));
            Assert.IsNotNull(harness.Canvas.transform.Find("SimonPanel/SimonPlaySurface"));
            Assert.IsNotNull(harness.Canvas.transform.Find("PuzzlePanel/PuzzleTopBar"));
            Assert.IsNotNull(harness.Canvas.transform.Find("PuzzlePanel/PuzzlePlaySurface"));
            Assert.IsNotNull(harness.Canvas.transform.Find("GuitarPanel/GuitarTopBar"));
            Assert.IsNotNull(harness.Canvas.transform.Find("GuitarPanel/GuitarTrack/LaneGlow_0"));
        }

        [UnityTest]
        public IEnumerator OnlyOneMiniGameCanRunAtATimeAndExitRestoresMenu()
        {
            GameRoomHarness harness = CreateHarness();

            InvokePrivate(harness.Controller, "LaunchMemory");
            yield return null;

            Assert.IsTrue(IsPlaying(GetField(harness.Controller, "_memoryMiniGame")));
            Assert.IsFalse(harness.Games.gameObject.activeSelf);
            Assert.IsTrue(harness.Canvas.transform.Find("BackButton").gameObject.activeSelf);

            InvokePrivate(harness.Controller, "LaunchMath");
            yield return null;

            Assert.IsFalse(IsPlaying(GetField(harness.Controller, "_mathMiniGame")));
            Assert.IsTrue(IsPlaying(GetField(harness.Controller, "_memoryMiniGame")));

            ExitMiniGame(harness.Controller, "_memoryMiniGame");
            yield return null;

            Assert.IsTrue(harness.Games.gameObject.activeSelf);
            AssertAllMiniGamesStopped(harness.Controller);
        }

        [UnityTest]
        public IEnumerator WantedMiniGameIsConsumedOnlyByMatchingLaunch()
        {
            GameRoomHarness harness = CreateHarness();

            SetWantedMiniGame(harness.Manager, "Memory");
            InvokePrivate(harness.Controller, "LaunchPuzzle");
            yield return null;

            Assert.IsTrue((bool)GetProperty(harness.Manager, "HasWantedMiniGame"));
            Assert.AreEqual("Memory", GetProperty(harness.Manager, "WantedMiniGame").ToString());

            ExitMiniGame(harness.Controller, "_puzzleMiniGame");
            yield return null;

            InvokePrivate(harness.Controller, "LaunchMemory");
            yield return null;

            Assert.IsFalse((bool)GetProperty(harness.Manager, "HasWantedMiniGame"));
        }

        [UnityTest]
        public IEnumerator RepeatedMemoryLaunchExitDoesNotRetainGeneratedCards()
        {
            GameRoomHarness harness = CreateHarness();
            Transform memoryGrid = harness.Canvas.transform.Find("MemoryPanel/MemoryGrid");
            Assert.IsNotNull(memoryGrid);

            for (int i = 0; i < 3; i++)
            {
                InvokePrivate(harness.Controller, "LaunchMemory");
                yield return null;

                Assert.AreEqual(12, memoryGrid.childCount);

                ExitMiniGame(harness.Controller, "_memoryMiniGame");
                yield return null;

                Assert.AreEqual(0, memoryGrid.childCount);
                Assert.IsTrue(harness.Games.gameObject.activeSelf);
            }
        }

        [UnityTest]
        public IEnumerator MemoryBlocksAdditionalClicksDuringPairCheck()
        {
            GameRoomHarness harness = CreateHarness();

            InvokePrivate(harness.Controller, "LaunchMemory");
            yield return null;

            object memory = GetField(harness.Controller, "_memoryMiniGame");
            int[] cardValues = (int[])GetField(memory, "_cardValues");
            cardValues[0] = 0;
            cardValues[1] = 1;
            cardValues[2] = 0;

            Transform memoryGrid = harness.Canvas.transform.Find("MemoryPanel/MemoryGrid");
            Button first = memoryGrid.GetChild(0).GetComponent<Button>();
            Button second = memoryGrid.GetChild(1).GetComponent<Button>();
            Button third = memoryGrid.GetChild(2).GetComponent<Button>();

            first.onClick.Invoke();
            yield return null;
            second.onClick.Invoke();
            yield return null;

            Assert.IsTrue((bool)GetField(memory, "_checking"));
            Assert.IsFalse(third.interactable);

            third.onClick.Invoke();
            yield return null;

            Assert.AreEqual(0, (int)GetField(memory, "_firstFlipped"));
            Assert.AreEqual(1, (int)GetField(memory, "_secondFlipped"));

            ExitMiniGame(harness.Controller, "_memoryMiniGame");
            yield return null;
            Assert.AreEqual(0, memoryGrid.childCount);
        }

        [UnityTest]
        public IEnumerator MathCreatesTapFallbackAnswersAndCleansRoundObjects()
        {
            GameRoomHarness harness = CreateHarness();

            InvokePrivate(harness.Controller, "LaunchMath");
            yield return null;

            object math = GetField(harness.Controller, "_mathMiniGame");
            int correctAnswer = (int)GetField(math, "_correctAnswer");
            Transform answers = harness.Canvas.transform.Find("MathPanel/AnswersContent");
            Transform finalBoard = harness.Canvas.transform.Find("MathPanel/MathEquationBoard/EquationInnerBoard");
            RectTransform dropZone = harness.Canvas.transform.Find("MathPanel/DropZone").GetComponent<RectTransform>();

            Assert.IsNotNull(finalBoard);
            Assert.GreaterOrEqual(dropZone.sizeDelta.x, 100f);
            Assert.GreaterOrEqual(dropZone.sizeDelta.y, 100f);
            Assert.AreEqual(4, answers.childCount);
            AssertAnswerSetContainsTapFallback(answers, correctAnswer);
            AssertAnswerTilesAreThumbFriendly(answers);

            Button correctButton = FindAnswerButton(answers, correctAnswer);
            Assert.IsNotNull(correctButton);
            correctButton.onClick.Invoke();
            yield return null;

            Assert.AreEqual(1, (int)GetField(math, "_score"));
            Assert.AreEqual(1, (int)GetField(math, "_round"));
            Assert.IsTrue((bool)GetField(math, "_waitingForNext"));
            AssertAllAnswerButtonsInteractable(answers, false);

            InvokePrivate(math, "GenerateRound");
            yield return null;

            Assert.AreEqual(4, answers.childCount);
            Assert.AreEqual(1, (int)GetField(math, "_score"));
            Assert.IsFalse((bool)GetField(math, "_waitingForNext"));

            ExitMiniGame(harness.Controller, "_mathMiniGame");
            yield return null;

            Assert.AreEqual(0, answers.childCount);
            Assert.IsNull(harness.Canvas.transform.Find("MathPanel/EquationRow"));
            Assert.IsNull(harness.Canvas.transform.Find("MathPanel/MathEquationBoard/EquationInnerBoard"));
        }

        [UnityTest]
        public IEnumerator MemoryAndMathCompletionAwardsAreReservedOnce()
        {
            GameRoomHarness harness = CreateHarness();

            InvokePrivate(harness.Controller, "LaunchMemory");
            yield return null;
            object memory = GetField(harness.Controller, "_memoryMiniGame");
            Assert.IsTrue((bool)InvokePrivateResult(memory, "TryReserveCompletionAward"));
            Assert.IsFalse((bool)InvokePrivateResult(memory, "TryReserveCompletionAward"));
            ExitMiniGame(harness.Controller, "_memoryMiniGame");
            yield return null;

            InvokePrivate(harness.Controller, "LaunchMath");
            yield return null;
            object math = GetField(harness.Controller, "_mathMiniGame");
            Assert.IsTrue((bool)InvokePrivateResult(math, "TryReserveCompletionAward"));
            Assert.IsFalse((bool)InvokePrivateResult(math, "TryReserveCompletionAward"));
        }

        [UnityTest]
        public IEnumerator SimonBlocksPlaybackInputAndAcceptsOnlyDuringInputPhase()
        {
            GameRoomHarness harness = CreateHarness();

            InvokePrivate(harness.Controller, "LaunchSimon");
            yield return null;

            object simon = GetField(harness.Controller, "_simonMiniGame");
            Button firstPad = GetSimonPad(harness.Canvas, 0);

            Assert.IsFalse((bool)GetField(simon, "_acceptingInput"));
            AssertAllSimonPadsInteractable(harness.Canvas, false);

            firstPad.onClick.Invoke();
            yield return null;
            Assert.AreEqual(0, (int)GetField(simon, "_totalSteps"));

            ((MonoBehaviour)simon).StopAllCoroutines();
            SetSimonSequence(simon, 0);
            SetField(simon, "_stepIndex", 0);
            SetField(simon, "_acceptingInput", true);
            InvokePrivate(simon, "SetPadsInteractable", true);

            firstPad.onClick.Invoke();
            yield return null;

            Assert.AreEqual(1, (int)GetField(simon, "_correctSteps"));
            Assert.AreEqual(1, (int)GetField(simon, "_totalSteps"));
            Assert.AreEqual(1, (int)GetField(simon, "_round"));
            Assert.IsFalse((bool)GetField(simon, "_acceptingInput"));
            AssertAllSimonPadsInteractable(harness.Canvas, false);
        }

        [UnityTest]
        public IEnumerator SimonWrongInputAdvancesWithoutSoftLock()
        {
            GameRoomHarness harness = CreateHarness();

            InvokePrivate(harness.Controller, "LaunchSimon");
            yield return null;

            object simon = GetField(harness.Controller, "_simonMiniGame");
            ((MonoBehaviour)simon).StopAllCoroutines();
            SetSimonSequence(simon, 1);
            SetField(simon, "_stepIndex", 0);
            SetField(simon, "_round", 0);
            SetField(simon, "_acceptingInput", true);
            InvokePrivate(simon, "SetPadsInteractable", true);

            GetSimonPad(harness.Canvas, 0).onClick.Invoke();
            yield return null;

            Assert.AreEqual(0, (int)GetField(simon, "_correctSteps"));
            Assert.AreEqual(1, (int)GetField(simon, "_totalSteps"));
            Assert.AreEqual(1, (int)GetField(simon, "_round"));
            Assert.IsTrue(IsPlaying(simon));
            Assert.IsFalse((bool)GetField(simon, "_acceptingInput"));
            AssertAllSimonPadsInteractable(harness.Canvas, false);
        }

        [UnityTest]
        public IEnumerator SimonCompletionAwardIsReservedOnce()
        {
            GameRoomHarness harness = CreateHarness();

            InvokePrivate(harness.Controller, "LaunchSimon");
            yield return null;

            object simon = GetField(harness.Controller, "_simonMiniGame");
            Assert.IsTrue((bool)InvokePrivateResult(simon, "TryReserveCompletionAward"));
            Assert.IsFalse((bool)InvokePrivateResult(simon, "TryReserveCompletionAward"));
        }

        [UnityTest]
        public IEnumerator PuzzleStartsSolvableAndNotAlreadySolved()
        {
            GameRoomHarness harness = CreateHarness();

            InvokePrivate(harness.Controller, "LaunchPuzzle");
            yield return null;

            object puzzle = GetField(harness.Controller, "_puzzleMiniGame");
            int[] values = CopyIntArray((int[])GetField(puzzle, "_values"));

            Assert.IsTrue((bool)InvokePrivateResult(puzzle, "IsBoardValid"));
            Assert.IsTrue((bool)InvokeStaticPrivateResult(puzzle.GetType(), "IsSolvableBoard", (object)values));
            Assert.IsFalse((bool)InvokePrivateResult(puzzle, "IsSolved"));
        }

        [UnityTest]
        public IEnumerator PuzzleAcceptsOnlyAdjacentMovesAndResetsSessionState()
        {
            GameRoomHarness harness = CreateHarness();

            InvokePrivate(harness.Controller, "LaunchPuzzle");
            yield return null;

            object puzzle = GetField(harness.Controller, "_puzzleMiniGame");
            SetPuzzleBoard(puzzle, new[] { 1, 2, 3, 4, 0, 5, 6, 7, 8 }, 4);
            SetField(puzzle, "_moves", 0);

            GetPuzzleTile(harness.Canvas, 0).onClick.Invoke();
            yield return null;

            Assert.AreEqual(0, (int)GetField(puzzle, "_moves"));
            Assert.AreEqual(4, (int)GetField(puzzle, "_emptyIndex"));

            GetPuzzleTile(harness.Canvas, 5).onClick.Invoke();
            yield return null;

            int[] values = (int[])GetField(puzzle, "_values");
            Assert.AreEqual(1, (int)GetField(puzzle, "_moves"));
            Assert.AreEqual(5, (int)GetField(puzzle, "_emptyIndex"));
            Assert.AreEqual(5, values[4]);
            Assert.AreEqual(0, values[5]);

            ExitMiniGame(harness.Controller, "_puzzleMiniGame");
            yield return null;

            InvokePrivate(harness.Controller, "LaunchPuzzle");
            yield return null;

            Assert.AreEqual(0, (int)GetField(puzzle, "_moves"));
            Assert.IsFalse((bool)GetField(puzzle, "_finished"));
            Assert.IsFalse((bool)InvokePrivateResult(puzzle, "IsSolved"));
        }

        [UnityTest]
        public IEnumerator PuzzleSolvesWithBoundedQualityAndSingleCompletion()
        {
            GameRoomHarness harness = CreateHarness();

            InvokePrivate(harness.Controller, "LaunchPuzzle");
            yield return null;

            object puzzle = GetField(harness.Controller, "_puzzleMiniGame");
            SetManagerInstance(null);
            SetPuzzleBoard(puzzle, new[] { 1, 2, 3, 4, 5, 6, 7, 0, 8 }, 7);
            SetField(puzzle, "_moves", 0);

            GetPuzzleTile(harness.Canvas, 8).onClick.Invoke();
            yield return null;

            Assert.IsTrue((bool)InvokePrivateResult(puzzle, "IsSolved"));
            Assert.IsTrue((bool)GetField(puzzle, "_finished"));
            Assert.IsFalse((bool)InvokePrivateResult(puzzle, "TryReserveCompletionAward"));

            Assert.AreEqual(1f, (float)InvokeStaticPrivateResult(puzzle.GetType(), "CalculateQuality", 1));
            Assert.AreEqual(1f, (float)InvokeStaticPrivateResult(puzzle.GetType(), "CalculateQuality", 25));
            float longSolveQuality = (float)InvokeStaticPrivateResult(puzzle.GetType(), "CalculateQuality", 100);
            Assert.GreaterOrEqual(longSolveQuality, 0f);
            Assert.LessOrEqual(longSolveQuality, 1f);
        }

        [UnityTest]
        public IEnumerator GuitarHitResolvesOneNoteOnceAndCleansIt()
        {
            GameRoomHarness harness = CreateHarness();

            InvokePrivate(harness.Controller, "LaunchGuitar");
            yield return null;

            object guitar = GetField(harness.Controller, "_guitarMiniGame");
            SetField(guitar, "_startCountdown", 0f);
            RectTransform hitZone = (RectTransform)GetField(guitar, "hitZone");
            InvokePrivateResult(guitar, "CreateNote", 0, hitZone.anchoredPosition.y, "TestHitNote");

            Button lane = GetGuitarLane(harness.Canvas, 0);
            lane.onClick.Invoke();
            lane.onClick.Invoke();
            yield return null;

            Assert.AreEqual(1, (int)GetField(guitar, "_hits"));
            Assert.AreEqual(1, (int)GetField(guitar, "_resolved"));
            Assert.AreEqual(0, (int)InvokePrivateResult(guitar, "ActiveNoteCount"));

            yield return new WaitForSeconds(0.25f);
            Assert.AreEqual(0, GetListCount(GetField(guitar, "_notes")));
        }

        [UnityTest]
        public IEnumerator GuitarMissResolvesAndCleansConsumedNotes()
        {
            GameRoomHarness harness = CreateHarness();

            InvokePrivate(harness.Controller, "LaunchGuitar");
            yield return null;

            object guitar = GetField(harness.Controller, "_guitarMiniGame");
            SetField(guitar, "_startCountdown", 0f);
            SetField(guitar, "_spawned", 20);
            RectTransform hitZone = (RectTransform)GetField(guitar, "hitZone");
            InvokePrivateResult(guitar, "CreateNote", 1, hitZone.anchoredPosition.y - 120f, "TestMissNote");

            InvokePrivate(guitar, "Update");
            yield return null;

            Assert.AreEqual(0, (int)GetField(guitar, "_hits"));
            Assert.AreEqual(1, (int)GetField(guitar, "_resolved"));
            Assert.AreEqual(0, (int)InvokePrivateResult(guitar, "ActiveNoteCount"));

            yield return new WaitForSeconds(0.25f);
            Assert.AreEqual(0, GetListCount(GetField(guitar, "_notes")));
        }

        [UnityTest]
        public IEnumerator GuitarRepeatedSessionResetsNoteState()
        {
            GameRoomHarness harness = CreateHarness();

            InvokePrivate(harness.Controller, "LaunchGuitar");
            yield return null;

            object guitar = GetField(harness.Controller, "_guitarMiniGame");
            RectTransform hitZone = (RectTransform)GetField(guitar, "hitZone");
            InvokePrivateResult(guitar, "CreateNote", 2, hitZone.anchoredPosition.y, "ResetNote");
            Assert.AreEqual(1, GetListCount(GetField(guitar, "_notes")));

            ExitMiniGame(harness.Controller, "_guitarMiniGame");
            yield return null;
            Assert.AreEqual(0, GetListCount(GetField(guitar, "_notes")));

            InvokePrivate(harness.Controller, "LaunchGuitar");
            yield return null;

            Assert.AreEqual(0, (int)GetField(guitar, "_hits"));
            Assert.AreEqual(0, (int)GetField(guitar, "_resolved"));
            Assert.AreEqual(0, (int)GetField(guitar, "_spawned"));
            Assert.AreEqual(0, GetListCount(GetField(guitar, "_notes")));
        }

        private GameRoomHarness CreateHarness()
        {
            _previousManager = GetManagerInstance();
            SetManagerInstance(null);

            Component manager = CreateManager();
            GameObject eventSystem = null;
            if (EventSystem.current == null)
                eventSystem = CreateGameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            GameObject canvasGO = CreateGameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.GetComponent<RectTransform>().sizeDelta = new Vector2(1080f, 1920f);

            Image background = CreateImage("Background", canvasGO.transform);
            Stretch(background.rectTransform);

            RectTransform games = CreateRect("Games", canvasGO.transform);
            Stretch(games);
            CreateMenuButton(games, "Simon");
            CreateMenuButton(games, "Calcul");
            CreateMenuButton(games, "Memory");
            CreateMenuButton(games, "Puzzle");
            CreateMenuButton(games, "Guitar");

            CreateGameObject("Fluff", typeof(RectTransform)).transform.SetParent(canvasGO.transform, false);

            GameObject controllerGO = CreateGameObject("GameRoomController");
            Component controller = controllerGO.AddComponent(GameRoomControllerType);
            SetField(controller, "canvas", canvas);

            InvokePrivate(controller, "Start");
            return new GameRoomHarness(canvas, games, controller, manager, eventSystem);
        }

        private Component CreateManager()
        {
            GameObject managerGO = CreateGameObject("GameManager");
            Component manager = managerGO.AddComponent(TamagotchiManagerType);

            SetManagerInstance(manager);
            SetField(manager, "_sleeping", false);
            SetField(manager, "_actionTimer", 0f);
            SetField(manager, "hunger", 80f);
            SetField(manager, "happiness", 80f);
            SetField(manager, "energy", 80f);
            SetField(manager, "cleanliness", 80f);

            return manager;
        }

        private GameObject CreateGameObject(string name, params Type[] components)
        {
            GameObject go = components.Length > 0 ? new GameObject(name, components) : new GameObject(name);
            _created.Add(go);
            return go;
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            GameObject go = new(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        private static Image CreateImage(string name, Transform parent)
        {
            GameObject go = new(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.color = Color.white;
            return image;
        }

        private static Button CreateMenuButton(Transform parent, string name)
        {
            GameObject go = new(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            Button button = go.GetComponent<Button>();
            button.targetGraphic = go.GetComponent<Image>();
            return button;
        }

        private static void Stretch(RectTransform rectTransform)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }

        private void SetWantedMiniGame(object manager, string value)
        {
            SetField(manager, "_hasWantedMiniGame", true);
            SetField(manager, "_wantedMiniGame", Enum.Parse(MiniGameType, value));
        }

        private void AssertAllMiniGamesStopped(object controller)
        {
            Assert.IsFalse(IsPlaying(GetField(controller, "_memoryMiniGame")));
            Assert.IsFalse(IsPlaying(GetField(controller, "_mathMiniGame")));
            Assert.IsFalse(IsPlaying(GetField(controller, "_simonMiniGame")));
            Assert.IsFalse(IsPlaying(GetField(controller, "_guitarMiniGame")));
            Assert.IsFalse(IsPlaying(GetField(controller, "_puzzleMiniGame")));
        }

        private static void AssertAnswerSetContainsTapFallback(Transform answers, int correctAnswer)
        {
            HashSet<int> values = new();
            for (int i = 0; i < answers.childCount; i++)
            {
                Transform child = answers.GetChild(i);
                Assert.IsNotNull(child.GetComponent<Button>());
                Assert.IsTrue(TryReadAnswerValue(child.gameObject, out int value));
                Assert.GreaterOrEqual(value, 0);
                Assert.LessOrEqual(value, 20);
                values.Add(value);
            }

            Assert.AreEqual(4, values.Count);
            Assert.IsTrue(values.Contains(correctAnswer));
        }

        private static void AssertAnswerTilesAreThumbFriendly(Transform answers)
        {
            for (int i = 0; i < answers.childCount; i++)
            {
                LayoutElement layout = answers.GetChild(i).GetComponent<LayoutElement>();
                Assert.IsNotNull(layout);
                Assert.GreaterOrEqual(layout.preferredWidth, 100f);
                Assert.GreaterOrEqual(layout.preferredHeight, 100f);
            }
        }

        private static void AssertMenuCardHasChrome(Transform games, string name)
        {
            Transform card = games.Find(name);
            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Find("GameCardShine"));
            Assert.IsNotNull(card.Find("GameTitle"));
            Assert.IsNotNull(card.Find("GameBadge"));
            Assert.IsNotNull(card.Find("GameBadge/GameBadgeText"));
        }

        private static Button FindAnswerButton(Transform answers, int value)
        {
            for (int i = 0; i < answers.childCount; i++)
            {
                Transform child = answers.GetChild(i);
                if (TryReadAnswerValue(child.gameObject, out int childValue) && childValue == value)
                    return child.GetComponent<Button>();
            }

            return null;
        }

        private static void AssertAllAnswerButtonsInteractable(Transform answers, bool expected)
        {
            for (int i = 0; i < answers.childCount; i++)
            {
                Button button = answers.GetChild(i).GetComponent<Button>();
                Assert.IsNotNull(button);
                Assert.AreEqual(expected, button.interactable);
            }
        }

        private static bool TryReadAnswerValue(GameObject go, out int value)
        {
            value = 0;
            const string prefix = "Answer_";
            return go != null
                && go.name.StartsWith(prefix)
                && int.TryParse(go.name.Substring(prefix.Length), out value);
        }

        private static Button GetSimonPad(Canvas canvas, int index)
        {
            Transform padsRoot = canvas.transform.Find("SimonPanel/SimonPads");
            Assert.IsNotNull(padsRoot);
            Assert.Greater(padsRoot.childCount, index);
            return padsRoot.GetChild(index).GetComponent<Button>();
        }

        private static void AssertAllSimonPadsInteractable(Canvas canvas, bool expected)
        {
            Transform padsRoot = canvas.transform.Find("SimonPanel/SimonPads");
            Assert.IsNotNull(padsRoot);

            for (int i = 0; i < padsRoot.childCount; i++)
            {
                Button button = padsRoot.GetChild(i).GetComponent<Button>();
                Assert.IsNotNull(button);
                Assert.AreEqual(expected, button.interactable);
            }
        }

        private static void SetSimonSequence(object simon, params int[] values)
        {
            object sequence = GetField(simon, "_sequence");
            sequence.GetType().GetMethod("Clear", InstanceFlags).Invoke(sequence, null);
            MethodInfo add = sequence.GetType().GetMethod("Add", InstanceFlags);
            for (int i = 0; i < values.Length; i++)
                add.Invoke(sequence, new object[] { values[i] });
        }

        private static Button GetPuzzleTile(Canvas canvas, int index)
        {
            Transform grid = canvas.transform.Find("PuzzlePanel/PuzzleGrid");
            Assert.IsNotNull(grid);
            Assert.Greater(grid.childCount, index);
            return grid.GetChild(index).GetComponent<Button>();
        }

        private static void SetPuzzleBoard(object puzzle, int[] values, int emptyIndex)
        {
            int[] board = (int[])GetField(puzzle, "_values");
            Assert.AreEqual(board.Length, values.Length);
            Array.Copy(values, board, values.Length);
            SetField(puzzle, "_emptyIndex", emptyIndex);
            SetField(puzzle, "_finished", false);
            InvokePrivate(puzzle, "RefreshTiles");
        }

        private static int[] CopyIntArray(int[] values)
        {
            int[] copy = new int[values.Length];
            Array.Copy(values, copy, values.Length);
            return copy;
        }

        private static Button GetGuitarLane(Canvas canvas, int index)
        {
            Transform lanes = canvas.transform.Find("GuitarPanel/LaneButtons");
            Assert.IsNotNull(lanes);
            Assert.Greater(lanes.childCount, index);
            return lanes.GetChild(index).GetComponent<Button>();
        }

        private static int GetListCount(object list)
        {
            return (int)list.GetType().GetProperty("Count", InstanceFlags).GetValue(list);
        }

        private static bool IsPlaying(object miniGame)
        {
            Assert.IsNotNull(miniGame);
            return (bool)GetProperty(miniGame, "IsPlaying");
        }

        private static void ExitMiniGame(object controller, string fieldName)
        {
            object miniGame = GetField(controller, fieldName);
            miniGame.GetType().GetMethod("ExitPlay", InstanceFlags).Invoke(miniGame, null);
        }

        private object GetManagerInstance()
        {
            return TamagotchiManagerType.GetProperty("Instance", StaticFlags).GetValue(null);
        }

        private void SetManagerInstance(object value)
        {
            FieldInfo field = TamagotchiManagerType.GetField("<Instance>k__BackingField", StaticFlags);
            field.SetValue(null, value);
        }

        private static object GetProperty(object target, string property)
        {
            return target.GetType().GetProperty(property, InstanceFlags).GetValue(target);
        }

        private static object GetField(object target, string field)
        {
            return target.GetType().GetField(field, InstanceFlags).GetValue(target);
        }

        private static void SetField(object target, string field, object value)
        {
            target.GetType().GetField(field, InstanceFlags).SetValue(target, value);
        }

        private static void InvokePrivate(object target, string method, params object[] args)
        {
            target.GetType().GetMethod(method, InstanceFlags).Invoke(target, args);
        }

        private static object InvokePrivateResult(object target, string method, params object[] args)
        {
            return target.GetType().GetMethod(method, InstanceFlags).Invoke(target, args);
        }

        private static object InvokeStaticPrivateResult(Type type, string method, params object[] args)
        {
            return type.GetMethod(method, StaticFlags).Invoke(null, args);
        }

        private readonly struct GameRoomHarness
        {
            public GameRoomHarness(Canvas canvas, RectTransform games, object controller, object manager, GameObject eventSystem)
            {
                Canvas = canvas;
                Games = games;
                Controller = controller;
                Manager = manager;
                EventSystem = eventSystem;
            }

            public Canvas Canvas { get; }
            public RectTransform Games { get; }
            public object Controller { get; }
            public object Manager { get; }
            public GameObject EventSystem { get; }
        }
    }
}
#endif
