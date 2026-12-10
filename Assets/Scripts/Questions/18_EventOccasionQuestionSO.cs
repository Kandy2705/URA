using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Q_EventOccasion", menuName = "Survey/Questions/18 - Event Occasion")]
public class EventOccasionQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Bạn đi siêu thị lần này để chuẩn bị cho sự kiện gì ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        string occasion = context.EventOccasion;
        if (string.IsNullOrWhiteSpace(occasion))
        {
            occasion = context.Level switch
            {
                1 => "Bữa tiệc nhỏ tối nay",
                2 => "Buổi tiệc gia đình cuối tuần",
                3 => "Tiệc sinh nhật của cháu",
                _ => string.Empty
            };
        }

        if (string.IsNullOrWhiteSpace(occasion)) return null;

        List<string> distractors = new List<string>
        {
            "Bữa tiệc nhỏ tối nay",
            "Buổi tiệc gia đình cuối tuần",
            "Tiệc sinh nhật của cháu",
            "Chuyến dã ngoại cuối tuần",
            "Bữa cơm họp mặt đồng nghiệp"
        };

        return BuildOptions(questionTemplate, occasion, distractors, context.OptionNum, context.Log);
    }
}