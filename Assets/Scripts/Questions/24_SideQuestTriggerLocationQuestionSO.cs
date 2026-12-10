using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_SideQuestTriggerLocation", menuName = "Survey/Questions/24 - Side Quest Trigger Location")]
public class SideQuestTriggerLocationQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Bạn được dặn thực hiện nhiệm vụ phụ khi đi ngang qua khu vực nào ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        string triggerLocation = context.SideQuestTriggerLocation;
        if (string.IsNullOrWhiteSpace(triggerLocation))
        {
            triggerLocation = context.Level switch
            {
                2 => "Gian đồ gia dụng",
                3 => "Quầy dịch vụ",
                _ => string.Empty
            };
        }

        if (string.IsNullOrWhiteSpace(triggerLocation)) return null;

        List<string> distractors = new List<string>
        {
            "Gian đồ gia dụng",
            "Quầy dịch vụ",
            "Quầy rau củ quả",
            "Quầy đồ tươi sống",
            "Quầy bánh kẹo"
        };

        return BuildOptions(questionTemplate, triggerLocation, distractors, context.OptionNum, context.Log);
    }
}