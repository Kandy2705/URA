using UnityEngine;

[CreateAssetMenu(fileName = "Q_PurchasedBefore", menuName = "Survey/Questions/14 - Purchased Before Item")]
public class PurchasedBeforeQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Món {X} được mua ngay trước món nào ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        if (context.ShoppingHistory == null || context.ShoppingHistory.Count < 2)
            return null;

        int randomIndex = UnityEngine.Random.Range(0, context.ShoppingHistory.Count - 1);
        string chosenItem = context.ShoppingHistory[randomIndex];
        string nextItem = context.ShoppingHistory[randomIndex + 1];
        string questionText = questionTemplate.Replace("{X}", chosenItem);

        return BuildOptions(questionText, nextItem, context.AllItems, context.OptionNum, context.Log);
    }
}