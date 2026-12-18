using ArcStr.Core;

namespace ArcStr.Core.Tests;

public class LocalizerTests
{
    [Fact]
    public void EveryKeyExistsInBothLanguages()
    {
        var missingInEnglish = Localizer.HebrewKeys.Except(Localizer.EnglishKeys).ToList();
        var missingInHebrew = Localizer.EnglishKeys.Except(Localizer.HebrewKeys).ToList();

        Assert.Empty(missingInEnglish);
        Assert.Empty(missingInHebrew);
    }

    [Fact]
    public void HebrewIsTheDefault() => Assert.Equal(Language.Hebrew, Localizer.Current);

    [Fact]
    public void UnknownKeyReturnsTheKey() => Assert.Equal("No.Such.Key", Localizer.Get("No.Such.Key", Language.English));
}
