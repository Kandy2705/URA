using UnityEngine;

[CreateAssetMenu(fileName = "Q_NpcSuggestion", menuName = "Survey/Questions/09 - Npc Suggestion")]
public class NpcSuggestionQuestionSO : DynamicQuestionSO
{
    public override string questionTemplate => "Nhân viên siêu thị đã gợi ý bạn mua món nào ?";
    public override string answerFormat => "{Value}";

    public override QuestionResult Generate(SurveyContextData context)
    {
        if (string.IsNullOrWhiteSpace(context.NpcSuggestedItem) || context.AllItems.Count <= 0)
            return null;

        return BuildOptions(questionTemplate, context.NpcSuggestedItem, context.AllItems, context.OptionNum, context.Log);
    }
}