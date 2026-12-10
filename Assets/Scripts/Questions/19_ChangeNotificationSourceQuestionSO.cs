using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_ChangeNotificationSource", menuName = "Survey/Questions/19 - Change Notification Source")]
public class ChangeNotificationSourceQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Bạn nhận được thông báo thay đổi món hàng thông qua hình thức nào ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        if (string.IsNullOrWhiteSpace(context.ChangeNotificationSource))
            return null;

        List<string> distractors = new List<string>
        {
            "Tin nhắn từ người thân",
            "Cuộc gọi / Giọng nói AI",
            "Loa phát thanh của siêu thị",
            "Nhân viên thu ngân báo trực tiếp",
            "Bảng thông báo trước cửa siêu thị"
        };

        return BuildOptions(questionTemplate, context.ChangeNotificationSource, distractors, context.OptionNum, context.Log);
    }
}