# Mvc-05 - Gym Management (مشروع جاهز يتشغل)

المشروع فيه كود سيشن 03 اللي كان عندك وشغال، وكود سيشن 04 و 05 مدموج معاه في مشروع واحد.

## طريقة التشغيل

1. افتحي `Mvc-05.sln` من Visual Studio (Open a project or solution، مش Folder View).
2. استني الـ Restore يخلص.
3. من Package Manager Console اكتبي: `Update-Database`
   الـ migration اسمها InitialCreate وموجودة جوه المشروع، فمش محتاجة Add-Migration.
4. دوسي F5.

لو عايزة تغيري اسم الداتابيز، عدلي `GymManagement/appsettings.json` في `DefaultConnection`.

## اللي جوه

- Members: Index / Details / Create / Edit / Delete
- Plans: Index / Edit / ToggleStatus
- Memberships: Index
- AutoMapper في `Profiles/MappingProfile.cs`
- Generic Repository في `Repositories/Classes/GenericRepository.cs`
- Seeding من `SeedData/plans.json` (بيشتغل أول مرة بس، لما جدول الـ Plans يبقى فاضي)

## حاجات لازم تعرفيها

- `app.MapStaticAssets()` دي بتاعة .NET 9، والمشروع net8، فاتحولت لـ `app.UseStaticFiles()`.
- الـ Seeding ملفوف في try/catch: لو الداتابيز لسه مش متعملها Update-Database، البرنامج بيفتح عادي بدل ما يقفل.
- jQuery والـ validation موجودين محليًا في `wwwroot/lib`، مش محتاجة libman restore.
- اللي مكانش ظاهر في الفيديو (Index / Details / Create في MemberController، وخرايط AutoMapper بتاعة Member، و GetByIdAsync بالـ Include) كمّلته على نفس نمط الكود.
- تكليف الـ Trainer بتاع سيشن 05 مش موجود، لأن الفيديو مفيهوش كود مكتوب.
- الكود من غير كومنتات.
