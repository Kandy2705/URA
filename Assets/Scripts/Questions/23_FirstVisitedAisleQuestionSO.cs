using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_FirstVisitedAisle", menuName = "Survey/Questions/23 - First Visited Aisle")]
public class FirstVisitedAisleQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Gian hàng đầu tiên bạn ghé qua khi bắt đầu mua sắm là khu vực nào ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        if (context.VisitedAisles == null || context.VisitedAisles.Count <= 0)
            return null;

        string firstAisle = context.VisitedAisles[0];
        List<string> aislePool = new List<string>(context.AllAisles);
        // {
        //     "Rau củ quả",
        //     "Đồ uống",
        //     "Đồ khô / Đóng gói",
        //     "Đồ tươi sống",
        //     "Đồ gia dụng",
        //     "Bánh kẹo"
        // };

        return BuildOptions(questionTemplate, firstAisle, aislePool, context.OptionNum, context.Log);
    }
}