using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_InitialListCheck", menuName = "Survey/Questions/15 - Initial List Check")]
public class InitialListCheckQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Món nào sau đây CÓ nằm trong danh sách mua sắm ban đầu ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        if (context.InitialShoppingList == null || context.InitialShoppingList.Count <= 0)
            return null;

        List<string> notInList = context.AllItems
            .Except(context.InitialShoppingList)
            .ToList();

        if (notInList.Count <= 0) return null;

        string correct = context.InitialShoppingList[UnityEngine.Random.Range(0, context.InitialShoppingList.Count)];
        return BuildOptions(questionTemplate, correct, notInList, context.OptionNum, context.Log);
    }
}