TripBnotMoshe – מערכת מעקב תלמידות בזמן אמת

# תיאור המערכת
מערכת TripBnotMoshe מדמה מערכת ניטור בזמן אמת עבור מורה ותלמידות
עם חיבור בין API ל־WPF ומפה אינטראקטיבית.
המערכת מאפשרת למורים לעקוב אחר מיקום התלמידות בזמן אמת,
לקבל התראות על חריגות ולנהל את המידע בצורה יעילה.

# פתיחת המערכת
יש להפעיל את:
- API שרת (TripWebAPI)
- WPF אפליקציית (TripBnotMoshe)

# הוספת משתמשים
דרך מסך "הוספת משתמש":
- הזנת ת"ז
- שם פרטי ומשפחה
- מספר כיתה
- סוג משתמש (Student / Teacher)

צילום מסך:
[User Window](Screenshots/UserWindow.png)

# רשימת משתמשים
מורה יכולה לצפות ברשימת משתמשי המערכת וברשימת תלמידות כיתתה

צילום מסך:
[GoToList Window](Screenshots/GoToListWindow.png)

# שליחת מיקום תלמידות
התלמידות שולחות מיקום אוטומטית לשרת הנשמר בטבלת Locations.
המיקום מתקבל כקובץ JSON.

# צפייה במפה
במסך המפה מוצגים:
- כל המשתמשים עם מיקום
- עדכון אוטומטי של נתונים

צילום מסך:
[Map Window](Screenshots/MapWindow.png)
[Map Window](Screenshots/Map_Window.png)

# בדיקת מרחקים למורה
המורה מזינה ת"ז בלבד ומקבלת:
רשימת תלמידות מהכיתה שלה שמרוחקות מעל 3 ק"מ

צילום מסך:
[Distance Window](Screenshots/DistanceWindow.png)

# דרישות מערכת
- Visual Studio 2022+
- .NET 6 / .NET 7
- SQL Server (LocalDB מספיק)
- Internet (Leaflet למפה)

# בסיס נתונים
יש להריץ את הסקריפט של:
- Users
- Locations

# תלויות חיצוניות

## צד שרת (TripWebAPI):
- ASP.NET Core Web API – בניית שירותי API
- Entity Framework Core – עבודה מול מסד הנתונים
- SQL Server / LocalDB – אחסון נתונים
- Swagger – בדיקה והרצת קריאות API

NuGet חבילות:
- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.EntityFrameworkCore.Tools
- Microsoft.EntityFrameworkCore.Design
- Swashbuckle.AspNetCore

## צד לקוח (TripBnotMoshe – WPF):
- WPF – בניית ממשק משתמש
- HttpClient – תקשורת עם שירותי ה־API
- Microsoft.Web.WebView2 – הצגת תוכן Web בתוך חלון WPF

## ספריות צד לקוח:
- Leaflet.js – ספריית JavaScript להצגת מפה אינטראקטיבית
(נטענת דרך CDN ללא התקנה מקומית)

# הנחות עבודה
- מיקום המורה נשמר כמו תלמידה בטבלת Locations
- אין אימות משתמשים (Login / Password)
- כל משתמש מזוהה לפי UserId
- בדיקת מרחק מתבצעת לפי נוסחת חישוב אווירי (Haversine)
- אין שמירת היסטוריית התראות