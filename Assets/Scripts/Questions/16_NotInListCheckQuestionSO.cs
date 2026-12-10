using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_NotInListCheck", menuName = "Survey/Questions/16 - Not In List Check")]
public class NotInListCheckQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Món nào sau đây KHÔNG nằm trong danh sách cần mua của bạn ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        if (context.InitialShoppingList == null || context.InitialShoppingList.Count <= 0)
            return null;

        List<string> notInList = context.AllItems
            .Except(context.InitialShoppingList)
            .ToList();

        if (notInList.Count <= 0) return null;

        string correct = notInList[UnityEngine.Random.Range(0, notInList.Count)];
        return BuildOptions(questionTemplate, correct, context.InitialShoppingList, context.OptionNum, context.Log);
    }
}