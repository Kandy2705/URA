using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_ChosenPromotionDeal", menuName = "Survey/Questions/21 - Chosen Promotion Deal")]
public class ChosenPromotionDealQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Trong tình huống khuyến mãi ở siêu thị, bạn đã chọn gói ưu đãi nào ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        if (string.IsNullOrWhiteSpace(context.ChosenPromotionDeal))
            return null;

        List<string> dealPool = new List<string>(context.AvailablePromotionDeals)
        {
            "Mua 3 tặng 1",
            "Mua 4 giảm 40%",
            "Giảm giá theo từng món",
            "Giảm giá trên tổng hóa đơn",
            "Mua 4 giảm giá 1 món"
        };

        return BuildOptions(questionTemplate, context.ChosenPromotionDeal, dealPool, context.OptionNum, context.Log);
    }
}