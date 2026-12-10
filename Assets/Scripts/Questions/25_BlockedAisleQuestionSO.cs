using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_BlockedAisle", menuName = "Survey/Questions/25 - Blocked Aisle")]
public class BlockedAisleQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Lối đi đến khu vực nào đã bị chắn khiến bạn phải đổi đường đi ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        if (string.IsNullOrWhiteSpace(context.BlockedAisle))
            return null;

        List<string> aislePool = new List<string>(context.AllAisles)
        {
            "Rau củ quả",
            "Đồ uống",
            "Đồ khô / Đóng gói",
            "Đồ tươi sống",
            "Đồ gia dụng",
            "Quầy bánh kẹo"
        };

        return BuildOptions(questionTemplate, context.BlockedAisle, aislePool, context.OptionNum, context.Log);
    }
}