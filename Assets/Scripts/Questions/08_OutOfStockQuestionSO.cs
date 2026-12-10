using UnityEngine;

[CreateAssetMenu(fileName = "Q_OutOfStock", menuName = "Survey/Questions/08 - Out Of Stock")]
public class OutOfStockQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Món nào trong danh sách đã hết hàng ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        if (string.IsNullOrWhiteSpace(context.OutOfStockItem) || context.AllItems.Count <= 0)
            return null;

        return BuildOptions(questionTemplate, context.OutOfStockItem, context.AllItems, context.OptionNum, context.Log);
    }
}