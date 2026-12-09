using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_TotalBillAmount", menuName = "Survey/Questions/26 - Total Bill Amount")]
public class TotalBillAmountQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Tổng số tiền hóa đơn cho các món hàng bạn đã mua là bao nhiêu ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        if (!context.HasPaymentData || context.TotalBillAmount <= 0)
            return null;

        int total = context.TotalBillAmount;
        string correct = $"{total:N0}đ";

        int[] offsets = { -20000, -10000, 10000, 20000, 30000, 50000 };
        List<string> distractorPool = new List<string>();
        foreach (int offset in offsets)
        {
            int fakeAmount = total + offset;
            if (fakeAmount > 0 && fakeAmount != total)
                distractorPool.Add($"{fakeAmount:N0}đ");
        }

        return BuildOptions(questionTemplate, correct, distractorPool, context.OptionNum, context.Log);
    }
}