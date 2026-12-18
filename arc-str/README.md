# ARC-STR - תוסף Revit לתיאום אדריכלות / קונסטרוקציה

אפיון: [../docs/arc-str-coordination/SPEC.md](../docs/arc-str-coordination/SPEC.md) ·
תכנית עבודה: [../docs/arc-str-coordination/PLAN.md](../docs/arc-str-coordination/PLAN.md)

סטטוס: **שלב 0 (תשתית)**. התוסף נטען, מוסיף טאב ARC-STR ל-Ribbon, ויש בו שני כפתורים:
"בדיקת חיבור" ו"חבילת אבחון". עדיין אין בדיקות תיאום.

## מבנה

```
arc-str/
├── src/ArcStr.Core/          לוגיקה בלי תלות ב-Revit (net8.0)
├── src/ArcStr.Revit/         התוסף: build נפרד לכל גרסת Revit
├── tests/ArcStr.Core.Tests/  בדיקות אוטומטיות ל-Core (רצות גם ב-Linux)
└── deploy/                   manifest וסקריפטי התקנה
```

| גרסת Revit | .NET | פלט |
|---|---|---|
| 2026 | `net8.0-windows` | `src/ArcStr.Revit/bin/2026/Release/` |
| 2027 | `net10.0-windows` | `src/ArcStr.Revit/bin/2027/Release/` |

## התקנה

**אפשרות א - מחבילת ה-CI (לא צריך להתקין .NET):**
1. ב-GitHub, בלשונית Actions, פותחים את הריצה האחרונה של `arc-str` ומורידים את ה-artifact `ArcStr-...`.
2. מחלצים את ה-ZIP, סוגרים את Revit ומריצים ב-PowerShell מתוך התיקייה:

```powershell
powershell -ExecutionPolicy Bypass -File .\install.ps1
```

**אפשרות ב - build מקומי (צריך .NET 8 SDK ו-.NET 10 SDK):**

```powershell
powershell -ExecutionPolicy Bypass -File .\arc-str\deploy\install.ps1
```

הסקריפט מתקין ל-`%AppData%\Autodesk\Revit\Addins\<גרסה>\`, למשתמש הנוכחי בלבד.
הסרה: `deploy\uninstall.ps1`.

## בדיקת שלב 0 (ב-Revit 2026 וב-2027)

1. בפתיחת Revit מופיעה הודעה על תוסף לא חתום. לבחור "Always Load".
2. מופיע טאב **ARC-STR** עם הפאנל "תיאום".
3. פותחים מודל עם Links ולוחצים **בדיקת חיבור**. צריכים להופיע:
   גרסת Revit, גרסת התוסף, שם המודל, וכל Link עם המצב שלו (טעון או לא) ומספר המופעים.
4. לוחצים **חבילת אבחון**. על שולחן העבודה נוצר `ArcStr-diagnostics-....zip`.
5. הלוגים נמצאים ב-`%AppData%\ArcStr\logs`.

אם משהו נכשל, לשלוח את קובץ חבילת האבחון.

## פיתוח

```bash
dotnet test tests/ArcStr.Core.Tests
```

```bash
dotnet build src/ArcStr.Revit -c Release -p:RevitVersion=2026
```

```bash
dotnet build src/ArcStr.Revit -c Release -p:RevitVersion=2027
```

ה-API של Revit מגיע מחבילות NuGet `Nice3point.Revit.Api.*` ולא מועתק לפלט. בזמן ריצה
Revit מספק את `RevitAPI.dll` שלו. לכן אפשר לקמפל גם במחשב בלי Revit.
