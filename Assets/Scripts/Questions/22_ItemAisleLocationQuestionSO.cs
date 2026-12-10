using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_ItemAisleLocation", menuName = "Survey/Questions/22 - Item Aisle Location")]
public class ItemAisleLocationQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Bạn đã tìm thấy món {X} ở gian hàng nào ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        if (context.ItemAisleLocations == null || context.ItemAisleLocations.Count <= 0)
            return null;

        var candidates = context.ItemAisleLocations
            .Where(kvp => context.ShoppingHistory != null && context.ShoppingHistory.Contains(kvp.Key))
            .ToList();

        if (candidates.Count <= 0)
            candidates = context.ItemAisleLocations.ToList();

        var chosen = candidates[UnityEngine.Random.Range(0, candidates.Count)];
        string questionText = questionTemplate.Replace("{X}", chosen.Key);

        List<string> aislePool = new List<string>(context.AllAisles)
        {
            "Rau củ quả",
            "Đồ uống",
            "Đồ khô / Đóng gói",
            "Đồ tươi sống",
            "Đồ gia dụng",
            "Bánh kẹo"
        };

        return BuildOptions(questionText, chosen.Value, aislePool, context.OptionNum, context.Log);
    }
}