using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace VelikiyMagerico
{
    internal class AnswersRandom
    {
        public static string GetRandomAnswer(string questionType)
        {
            Random rnd = new Random();
            switch (questionType)
            {
                case "Where":
                    return Answers.answersWhere[rnd.Next(Answers.answersWhere.Length)];
                case "When":
                    return Answers.answersWhen[rnd.Next(Answers.answersWhen.Length)];
                case "Why":
                    return Answers.answersWhy[rnd.Next(Answers.answersWhy.Length)];
                case "Yes":
                    return Answers.answersYes[rnd.Next(Answers.answersYes.Length)];
                case "No":
                    return Answers.answersNo[rnd.Next(Answers.answersNo.Length)];
                case "Maybe":
                    return Answers.answersMaybe[rnd.Next(Answers.answersMaybe.Length)];
                case "Who":
                    return Answers.answersWho[rnd.Next(Answers.answersWho.Length)];
                case "What":
                    return Answers.answersWhat[rnd.Next(Answers.answersWhat.Length)];
                case "HowMany":
                    return Answers.answersHowMany[rnd.Next(Answers.answersHowMany.Length)];
                case "WhereWay":
                    return Answers.answersWhereWay[rnd.Next(Answers.answersWhereWay.Length)];
                case "Or":
                    return Answers.answersOr[rnd.Next(Answers.answersOr.Length)];
                case "EmptyStr":
                    return Answers.answersEmptyStr[rnd.Next(Answers.answersEmptyStr.Length)];
                case "ShortStr":
                    return Answers.answersShortStr[rnd.Next(Answers.answersShortStr.Length)];
                case "NumStr":
                    return Answers.answersNumStr[rnd.Next(Answers.answersNumStr.Length)];
                case "SpecCharStr":
                    return Answers.answersSpecCharStr[rnd.Next(Answers.answersSpecCharStr.Length)];
                case "EngStr":
                    return Answers.answersEngStr[rnd.Next(Answers.answersEngStr.Length)];
                case "Repeat":
                    return Answers.answersRepeat[rnd.Next(Answers.answersRepeat.Length)];
                default:
                    return "Ответ не найден. Попробуй другой вопрос.";
            }
        }
    }
}
