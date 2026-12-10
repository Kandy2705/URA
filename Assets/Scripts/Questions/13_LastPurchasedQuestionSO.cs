using UnityEngine;

[CreateAssetMenu(fileName = "Q_LastPurchased", menuName = "Survey/Questions/13 - Last Purchased Item")]
public class LastPurchasedQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Món hàng cuối cùng bạn bỏ vào giỏ trước khi thanh toán là gì ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        if (context.ShoppingHistory == null || context.ShoppingHistory.Count < 2)
            return null;

        string lastItem = context.ShoppingHistory[context.ShoppingHistory.Count - 1];
        return BuildOptions(questionTemplate, lastItem, context.AllItems, context.OptionNum, context.Log);
    }
}