using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_DiscountedAmount", menuName = "Survey/Questions/12 - Discounted Amount")]
public class DiscountedAmountQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Có tổng cộng bao nhiêu món hàng được giảm giá trong hôm nay ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        int discountedCount = ItemsManager.getDiscountedList()
            .Where(item => item != null && !string.IsNullOrWhiteSpace(item.itemName))
            .Select(item => item.itemName)
            .Distinct()
            .Count();

        if (discountedCount <= 0) return null;

        int maxCandidate = Mathf.Max(discountedCount + 3, 5);
        List<string> amountOptions = Enumerable.Range(0, maxCandidate + 1)
            .Select(n => n.ToString())
            .ToList();

        return BuildOptions(questionTemplate, discountedCount.ToString(), amountOptions, context.OptionNum, context.Log);
    }
}