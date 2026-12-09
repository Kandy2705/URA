using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_ReplacementItem", menuName = "Survey/Questions/11 - Replacement Item")]
public class ReplacementItemQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Bạn đã chọn mua món nào để thay thế cho món {X} ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        string targetItem = !string.IsNullOrWhiteSpace(context.ReplacedItem)
            ? context.ReplacedItem
            : context.OutOfStockItem;

        if (string.IsNullOrWhiteSpace(targetItem) || string.IsNullOrWhiteSpace(context.ReplacementItem))
            return null;

        string questionText = questionTemplate.Replace("{X}", targetItem);
        List<string> distractorPool = context.AllItems
            .Where(item => item != targetItem && item != context.ReplacementItem)
            .ToList();

        return BuildOptions(questionText, context.ReplacementItem, distractorPool, context.OptionNum, context.Log);
    }
}