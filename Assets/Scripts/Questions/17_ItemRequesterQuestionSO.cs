using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_ItemRequester", menuName = "Survey/Questions/17 - Item Requester")]
public class ItemRequesterQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Ai là người đã nhờ bạn mua món {X} ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        if (context.ItemRequesters == null || context.ItemRequesters.Count <= 0)
            return null;

        var entries = context.ItemRequesters.ToList();
        var chosen = entries[UnityEngine.Random.Range(0, entries.Count)];
        string questionText = questionTemplate.Replace("{X}", chosen.Key);

        List<string> rolePool = new List<string>(context.ItemRequesters.Values)
        {
            "Con gái",
            "Con trai",
            "Cháu",
            "Vợ / Chồng",
            "Hàng xóm"
        };

        return BuildOptions(questionText, chosen.Value, rolePool, context.OptionNum, context.Log);
    }
}