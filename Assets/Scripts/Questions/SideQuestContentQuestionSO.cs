using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_SideQuestContent", menuName = "Survey/Questions/07 - Side Quest Content")]
public class SideQuestContentQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Nhiệm vụ mà bạn được dặn thực hiện vào lúc kết thúc chuyến mua sắm ở Màn 3 là gì?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        string correct = !string.IsNullOrWhiteSpace(context.SideQuestContent)
            ? context.SideQuestContent
            : (context.Level == 3 ? "Ghé quầy dịch vụ để lấy quà miễn phí" : null);

        if (string.IsNullOrWhiteSpace(correct)) return null;

        List<string> distractors = new List<string>
        {
            "Ghé quầy dịch vụ để lấy quà miễn phí",
            "Quay lại quầy sữa để đổi hộp sữa khác",
            "Đổi hóa đơn lấy phiếu giảm giá ở quầy thu ngân",
            "Cân lại túi trái cây ở quầy rau củ",
            "Gặp nhân viên bảo vệ để xác nhận giỏ hàng"
        };

        return BuildOptions(questionTemplate, correct, distractors, context.OptionNum, context.Log);
    }
}