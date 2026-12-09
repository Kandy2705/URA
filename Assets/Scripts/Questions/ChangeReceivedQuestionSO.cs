using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_ChangeReceived", menuName = "Survey/Questions/27 - Change Received")]
public class ChangeReceivedQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Sau khi thanh toán ở quầy, bạn đã nhận lại bao nhiêu tiền thừa ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        if (!context.HasPaymentData)
            return null;

        int change = Mathf.Max(0, context.ChangeReceivedAmount);
        string correct = $"{change:N0}đ";

        List<string> distractorPool = new List<string>
        {
            "0đ",
            "5,000đ",
            "10,000đ",
            "20,000đ",
            "50,000đ",
            $"{change + 10000:N0}đ",
            $"{change + 20000:N0}đ"
        };

        return BuildOptions(questionTemplate, correct, distractorPool, context.OptionNum, context.Log);
    }
}