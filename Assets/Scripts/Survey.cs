using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Survey : MonoBehaviour
{
    private int currentQuestion = 0;

    public class Answers
    {
        public List<string> answers = new List<string>();
    }

    private List<Answers> answersList = new List<Answers>();
    private List<string> activeQuestions = new List<string>();
    private List<int> userChoices = new List<int>();

    [SerializeField] private TextMeshProUGUI QuestObject;
    [SerializeField] private List<TextMeshProUGUI> Options = new List<TextMeshProUGUI>();
    [SerializeField] private Button confirmButton;

    [Header("Question Pool (Kéo thả các Question SO vào đây)")]
    [SerializeField] private List<DynamicQuestionSO> questionPool = new List<DynamicQuestionSO>();

    private const int NUMBER_OF_OPTIONS = 4;

    public event Action OnCompleted;

    private List<string> allItems = new List<string>();
    private bool isShowing;

    public bool HasQuestions => answersList.Count > 0;

    // Dữ liệu phiên chơi (tương thích ngược với các hàm static cũ)
    private static List<string> shopping_history = new List<string>();
    private static string replacedItem = string.Empty;
    private static string outOfStockItem = string.Empty;
    private static string replacementItem = string.Empty;
    private static string npcSuggestedItem = string.Empty;
    private static List<string> initialShoppingList = new List<string>();
    private static Dictionary<string, string> itemRequesters = new Dictionary<string, string>();
    private static string eventOccasion = string.Empty;
    private static string changeNotificationSource = string.Empty;
    private static Dictionary<string, int> discountRates = new Dictionary<string, int>();
    private static string chosenPromotionDeal = string.Empty;
    private static List<string> availablePromotionDeals = new List<string>();
    private static Dictionary<string, string> itemAisleLocations = new Dictionary<string, string>();
    private static List<string> allAisles = new List<string>();
    private static List<string> visitedAisles = new List<string>();
    private static string sideQuestContent = string.Empty;
    private static string sideQuestTriggerLocation = string.Empty;
    private static string blockedAisle = string.Empty;
    private static bool isSideQuestCompleted = true;

    private void BuildAllValidQuestions()
    {
        activeQuestions.Clear();
        answersList.Clear();
        userChoices.Clear();
        currentQuestion = 0;

        allItems = ItemsManager.getItemList()
            .Where(item => item != null && !string.IsNullOrWhiteSpace(item.itemName))
            .Select(item => item.itemName)
            .Distinct()
            .ToList();

        int currentLevel = DetectCurrentLevel();
        ResolvePaymentSnapshot(out bool hasPayment, out int totalBill, out int changeReceived);

        string resolvedOutOfStock = !string.IsNullOrEmpty(outOfStockItem)
            ? outOfStockItem
            : FindOutOfStockItemFromScene();

        var mergedDiscountRates = ItemsManager.getDiscountRates();
        foreach (var kvp in discountRates)
        {
            mergedDiscountRates[kvp.Key] = kvp.Value;
        }
        var context = new SurveyContextData
        {
            AllItems = allItems,
            ShoppingHistory = new List<string>(shopping_history),
            ReplacedItem = replacedItem,
            OptionNum = NUMBER_OF_OPTIONS,
            Log = Logging,
            IsSideQuestCompleted = isSideQuestCompleted,

            Level = currentLevel,
            InitialShoppingList = getItemsFromListController(),
            OutOfStockItem = resolvedOutOfStock, // Xem xét thay thế bằng FindOutOfStockItemFromScene();
            ReplacementItem = replacementItem,
            NpcSuggestedItem = npcSuggestedItem,
            ItemRequesters = new Dictionary<string, string>(itemRequesters),
            EventOccasion = eventOccasion,
            ChangeNotificationSource = changeNotificationSource,
            DiscountRates = mergedDiscountRates,
            ChosenPromotionDeal = chosenPromotionDeal,
            AvailablePromotionDeals = new List<string>(availablePromotionDeals),
            ItemAisleLocations = new Dictionary<string, string>(itemAisleLocations),
            AllAisles = new List<string>(){"Fruits", "Drinks", "Snacks"},
            VisitedAisles = DataManager.Instance.getBoothPriority(),
            SideQuestContent = sideQuestContent,
            SideQuestTriggerLocation = sideQuestTriggerLocation,
            BlockedAisle = blockedAisle,
            TotalBillAmount = totalBill,
            ChangeReceivedAmount = changeReceived,
            HasPaymentData = hasPayment
        };

        var shuffledPool = questionPool
            .Where(q => q != null)
            .OrderBy(_ => UnityEngine.Random.value)
            .ToList();

        foreach (var questionSO in shuffledPool)
        {
            try
            {
                QuestionResult result = questionSO.Generate(context);
                if (result != null && result.Answers != null && result.Answers.Count > 0)
                {
                    activeQuestions.Add(result.QuestionText);
                    answersList.Add(new Answers { answers = result.Answers });
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Survey] Lỗi khi tạo câu hỏi từ SO '{questionSO.name}': {ex.Message}\n{ex.StackTrace}");
            }
        }

        Logging($"Đã sinh thành công {activeQuestions.Count}/{shuffledPool.Count} câu hỏi hợp lệ.");
    }
    private List<string> getItemsFromListController()
    {
        ListController targetController = null;
        foreach (ListController candidate in FindObjectsByType<ListController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (candidate != null && candidate.HasListContainer)
            {
                targetController = candidate;
                break;
            }
        }

        List<string> result = new List<string>();
        if (targetController == null || targetController.choicedItems == null)
            return result;

        foreach (GameObject item in targetController.choicedItems)
        {
            if (item == null) continue;
            TMP_Text nameText = item.transform.Find("Name")?.GetComponent<TMP_Text>();
            if (nameText != null && !string.IsNullOrWhiteSpace(nameText.text))
                result.Add(nameText.text);
        }

        return result;
    }
    private int DetectCurrentLevel()
    {
        string sceneName = SceneManager.GetActiveScene().name.ToLowerInvariant();
        if (sceneName.Contains("3")) return 3;
        if (sceneName.Contains("2")) return 2;
        return 1;
    }

    private void ResolvePaymentSnapshot(out bool hasPayment, out int totalBill, out int changeReceived)
    {
        if (PaymentManager.Instance != null && PaymentManager.Instance.LastPaymentSummary != null)
        {
            PaymentSummary summary = PaymentManager.Instance.LastPaymentSummary;
            hasPayment = true;
            totalBill = summary.requiredAmount;
            changeReceived = Mathf.Max(0, summary.differenceAmount);
            return;
        }

        if (CartManager.Instance != null && CartManager.Instance.TotalPaid > 0)
        {
            hasPayment = true;
            totalBill = CartManager.Instance.TotalPaid;
            changeReceived = 0;
            return;
        }

        hasPayment = false;
        totalBill = 0;
        changeReceived = 0;
    }

    private string FindOutOfStockItemFromScene()
    {
        if (PokeManager.Instance == null) return string.Empty;

        foreach (SelectableItem item in ItemsManager.getItemList())
        {
            if (item != null && !string.IsNullOrWhiteSpace(item.itemName) &&
                PokeManager.Instance.GetAvailableQuantity(item.itemName) <= 0)
            {
                return item.itemName;
            }
        }

        return string.Empty;
    }

    public void Show()
    {
        if (isShowing) return;
        isShowing = true;

        GameObject root = transform.root.gameObject;
        root.SetActive(true);

        Canvas canvas = root.GetComponent<Canvas>();
        if (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceCamera && canvas.worldCamera == null)
            canvas.worldCamera = Camera.main;

        CenterPanel();
        WireConfirmButton();
        BuildAllValidQuestions();

        if (answersList.Count == 0)
            Complete();
        else
            prepareQuestions();
    }

    public void prepareQuestions()
    {
        if (currentQuestion >= answersList.Count)
        {
            Complete();
            return;
        }

        QuestObject.text = activeQuestions[currentQuestion];

        List<string> shuffled = answersList[currentQuestion].answers
            .OrderBy(_ => UnityEngine.Random.value)
            .ToList();

        for (int i = 0; i < Options.Count; i++)
        {
            bool hasAnswer = i < shuffled.Count;
            Options[i].text = hasAnswer ? shuffled[i] : string.Empty;
            Button optionButton = Options[i].GetComponentInParent<Button>(true);
            if (optionButton != null)
                optionButton.gameObject.SetActive(hasAnswer);
        }

        Logging($"Kết thúc chuẩn bị câu hỏi: {activeQuestions[currentQuestion]}");
    }

    public void getAnswerInput(int index)
    {
        if (index < 0 || index >= Options.Count || answersList.Count <= currentQuestion) return;

        if (userChoices.Count <= currentQuestion)
            userChoices.Add(index);
        else
            userChoices[currentQuestion] = index;

        bool isCorrect = Options[index].text == answersList[currentQuestion].answers[0];
        Logging($"Câu {currentQuestion + 1} trả lời {(isCorrect ? "đúng" : "sai")}");
    }

    public void confirm()
    {
        Logging($"Bắt đầu Confirm câu hỏi {currentQuestion}");
        if (userChoices.Count <= currentQuestion)
        {
            Logging("Chưa chọn đáp án.");
            return;
        }

        currentQuestion++;
        prepareQuestions();
    }

    private void Complete()
    {
        Logging("Hoàn thành khảo sát.");
        isShowing = false;
        transform.root.gameObject.SetActive(false);
        OnCompleted?.Invoke();
    }

    private void CenterPanel()
    {
        Transform root = transform.root;
        Transform panel = transform;
        while (panel.parent != null && panel.parent != root)
            panel = panel.parent;

        if (panel == root || !(panel is RectTransform rect)) return;

        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition3D = Vector3.zero;
    }

    private void WireConfirmButton()
    {
        if (confirmButton == null)
        {
            Logging("Chưa gán Confirm Button trong Inspector!");
            return;
        }

        for (int i = 0; i < confirmButton.onClick.GetPersistentEventCount(); i++)
            confirmButton.onClick.SetPersistentListenerState(i, UnityEventCallState.Off);

        confirmButton.onClick.RemoveListener(confirm);
        confirmButton.onClick.AddListener(confirm);
    }

    public static void updateShoppingHist(List<string> list) => shopping_history = list ?? new List<string>();
    public static void updateReplacedItem(string item) => replacedItem = item;
    public static void updateOutOfStockItem(string item) => outOfStockItem = item;
    public static void updateReplacementItem(string item) => replacementItem = item;
    public static void updateNpcSuggestedItem(string item) => npcSuggestedItem = item;
    public static void updateItemRequesters(Dictionary<string, string> requesters) => itemRequesters = requesters ?? new Dictionary<string, string>();
    public static void updateEventOccasion(string occasion) => eventOccasion = occasion;
    public static void updateChangeNotificationSource(string source) => changeNotificationSource = source;
    public static void updateDiscountRates(Dictionary<string, int> rates) => discountRates = rates ?? new Dictionary<string, int>();
    public static void updateChosenPromotion(string chosenDeal, List<string> allDeals = null)
    {
        chosenPromotionDeal = chosenDeal;
        if (allDeals != null) availablePromotionDeals = allDeals;
    }
    public static void updateItemAisleLocations(Dictionary<string, string> locations, List<string> aisles = null)
    {
        itemAisleLocations = locations ?? new Dictionary<string, string>();
        if (aisles != null) allAisles = aisles;
    }
    public static void updateVisitedAisles(List<string> aisles) => visitedAisles = aisles ?? new List<string>();
    public static void updateSideQuest(string content, string triggerLocation, bool completed = true)
    {
        sideQuestContent = content;
        sideQuestTriggerLocation = triggerLocation;
        isSideQuestCompleted = completed;
    }
    public static void updateBlockedAisle(string aisle) => blockedAisle = aisle;

    public void Logging(string msg)
    {
        Debug.Log($"[Survey] {msg}");
    }
}