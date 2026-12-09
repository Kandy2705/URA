using System;
using System.Collections.Generic;
using UnityEngine;

public class SurveyContextData
{
    public List<string> AllItems = new List<string>();
    public List<string> ShoppingHistory = new List<string>();
    public string ReplacedItem;
    public int OptionNum;
    public Action<string> Log;
    public bool IsSideQuestCompleted;

    public int Level = 1;
    public List<string> InitialShoppingList = new List<string>();
    public string OutOfStockItem;
    public string ReplacementItem;
    public string NpcSuggestedItem;
    public Dictionary<string, string> ItemRequesters = new Dictionary<string, string>();
    public string EventOccasion;
    public string ChangeNotificationSource;
    public Dictionary<string, int> DiscountRates = new Dictionary<string, int>();
    public string ChosenPromotionDeal;
    public List<string> AvailablePromotionDeals = new List<string>();
    public Dictionary<string, string> ItemAisleLocations = new Dictionary<string, string>();
    public List<string> AllAisles = new List<string>();
    public List<string> VisitedAisles = new List<string>();
    public string SideQuestContent;
    public string SideQuestTriggerLocation;
    public string BlockedAisle;
    public int TotalBillAmount;
    public int ChangeReceivedAmount;
    public bool HasPaymentData;
}

public class QuestionResult
{
    public string QuestionText;
    public List<string> Answers; // Quy ước: Answers[0] luôn là đáp án đúng
}

public abstract class DynamicQuestionSO : ScriptableObject
{
    public abstract string questionTemplate { get; }
    [TextArea(2, 4)]
    public abstract string answerFormat { get; }

    public abstract QuestionResult Generate(SurveyContextData context);

    protected string FormatAnswer(string rawValue)
    {
        if (string.IsNullOrEmpty(answerFormat))
            return rawValue;

        return answerFormat.Replace("{Value}", rawValue);
    }

    protected QuestionResult BuildOptions(string questionText, string correctOption, List<string> optionSource, int optionNum, Action<string> log)
    {
        if (string.IsNullOrWhiteSpace(correctOption)) return null;

        string formattedCorrect = FormatAnswer(correctOption);
        List<string> answers = new List<string> { formattedCorrect };

        List<string> wrongOptions = optionSource != null
            ? new List<string>(optionSource)
            : new List<string>();

        wrongOptions.RemoveAll(item => string.IsNullOrWhiteSpace(item) || item == correctOption);
        wrongOptions = new List<string>(new HashSet<string>(wrongOptions));

        for (int i = 0; i < optionNum - 1 && wrongOptions.Count > 0; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, wrongOptions.Count);
            string formattedWrong = FormatAnswer(wrongOptions[randomIndex]);
            log?.Invoke($"Random distract ans: {formattedWrong}");
            answers.Add(formattedWrong);
            wrongOptions.RemoveAt(randomIndex);
        }

        log?.Invoke("KẾT THÚC gen Ans");
        return new QuestionResult
        {
            QuestionText = questionText,
            Answers = answers
        };
    }
}