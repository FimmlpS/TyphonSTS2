using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace Typhon.Scripts.Enums;

public class TyphonKeywords
{
    [CustomEnum("HUNT")]
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Hunt;

    [CustomEnum("CONTINUE")]
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Continue;

    [CustomEnum("ALTERNATE")]
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Alternate;

    [CustomEnum("STARISH")]
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Starish;

    [CustomEnum("CHASE")]
    [KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Chase;
}