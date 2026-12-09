using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_DiscountRate", menuName = "Survey/Questions/20 - Discount Rate")]
public class DiscountRateQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Món {X} được áp dụng mức giảm giá bao nhiêu phần trăm ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        if (context.DiscountRates == null || context.DiscountRates.Count <= 0)
            return null;

        var entries = context.DiscountRates.ToList();
        var chosen = entries[UnityEngine.Random.Range(0, entries.Count)];
        string questionText = questionTemplate.Replace("{X}", chosen.Key);
        string correct = $"{chosen.Value}%";

        List<string> ratePool = new List<string>
        {
            "10%", "15%", "20%", "25%", "30%", "40%", "50%", "60%"
        };
        foreach (int rate in context.DiscountRates.Values)
            ratePool.Add($"{rate}%");

        return BuildOptions(questionText, correct, ratePool, context.OptionNum, context.Log);
    }
}