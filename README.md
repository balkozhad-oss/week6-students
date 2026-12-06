# 7-апта · Студенттерді басқару

6-аптадағы ASP.NET Core MVC жобасының жалғасы. SQLite студенттер жазбасын және Identity аккаунттарын екі бөлек дерекқорда сақтайды. Оқу жобасын тек үлгі деректермен тексеріңіз.

## Windows PowerShell арқылы іске қосу

.NET 8 және ASP.NET Core Runtime 8, жобаны құрастыруға .NET SDK (8 немесе 10), NuGet-ке интернет қажет. Архивті шығарып, `Week6.csproj` бар бумада PowerShell ашыңыз.

```powershell
dotnet dev-certs https --trust
dotnet restore
dotnet build
dotnet run --no-build -- --prepare-data
```

Соңғы команда студенттердің миграцияларын қолданады, аккаунттар кестесін дайындайды және екі рөлді тіркейді. Аккаунттар кестесі бөлек SQLite файлында бір рет жасалады. Болашақ схема өзгерісіне Identity миграцияларын бөлек қосу қажет.

### Тест аккаунттары

Әкімші үшін алдымен PowerShell-де тест электрондық поштасы мен уақытша құпиясөзді енгізіңіз. Identity құпиясөзі кемінде 6 таңбадан тұрады және бас әріп, кіші әріп, цифр мен арнайы таңба қамтуы керек.

```powershell
$env:WEEK7_ADMIN_EMAIL = Read-Host 'Admin тест поштасы'
$adminSecret = Read-Host 'Admin тест құпиясөзі' -AsSecureString
$env:WEEK7_ADMIN_PASSWORD = [System.Net.NetworkCredential]::new('', $adminSecret).Password
try {
    dotnet run --no-build -- --prepare-data
} finally {
    Remove-Item Env:WEEK7_ADMIN_PASSWORD -ErrorAction SilentlyContinue
    Remove-Item Env:WEEK7_ADMIN_EMAIL -ErrorAction SilentlyContinue
    Remove-Variable adminSecret
}
dotnet run --no-build --urls "https://localhost:7047;http://localhost:5047"
```

[Жобаны браузерде ашыңыз](https://localhost:7047). **Кіру** арқылы Admin аккаунтымен кіріңіз. **Тіркелу** арқылы екінші тест аккаунтын жасаңыз. Ол кіру кезінде Student рөлін алады. Тізім мен профильді көруге болады. Студент жазбасын қосу, өңдеу және өшіру Admin рөліне берілген.

### Конфигурация және резервтік көшірме

- `ConnectionStrings__School` және `ConnectionStrings__Accounts` орталық айнымалылары арқылы дерекқор жолын беруге болады. Жергілікті әдепкісі — `students.db` және `accounts.db`. Серверде қолданбаға ғана жазу рұқсаты бар тұрақты деректер бумасын көрсетіңіз.
- Admin құпиясөзі орта айнымалысы арқылы беріледі. Сертификат кілті мен сервердің құпия баптаулары репозиторийге түспейді.
- Жаңартуға дейін қосымшаны тоқтатып, екі SQLite дерекқорын және `wwwroot/uploads` бумасын көшіріп алыңыз. SQLite жанында WAL файлдары сақталса, оларды да резервке қосыңыз.
- Жаңа Release жинағын дайындап, `--prepare-data` командасын қызметті іске қоспай тұрып бір рет орындаңыз. Сәтсіз болса, қызметті тоқтатып, алдыңғы жинақ пен сол жинаққа сәйкес деректер көшірмесін қайтарыңыз.
- GitHub-та commit тарихын қарап шығыңыз. Бұрын жарияланған `students.db` файлын соңғы нұсқадан өшіру оның ескі коммитте сақталуына әсер етпейді. Егер шынайы деректер болса, репозиторийге қолжетімділікті шектеңіз.

## Release және жергілікті Kestrel

PowerShell-де сервер жүріп тұрса, Ctrl+C басыңыз. Содан соң:

```powershell
dotnet publish -c Release -o ./publish
Set-Location publish
$env:ASPNETCORE_ENVIRONMENT = 'Production'
dotnet .\Week7.dll --prepare-data
dotnet .\Week7.dll --urls "https://localhost:7047;http://localhost:5047"
```

[HTTPS мекенжайын ашып](https://localhost:7047), тізім мен іздеуді тексеріңіз. Жаңа publish бумасында бөлек SQLite файлдары жасалады. Release нұсқасында Admin қажет болса, жоғарыдағы тәсілмен айнымалыларды енгізіп, `dotnet .\Week7.dll --prepare-data` орындаңыз.

Production қате өңдеуін тек жергілікті тестте көрсету үшін серверді уақытша `$env:SmokeTest__EnableError = 'true'` айнымалысымен қайта іске қосыңыз. Admin болып кіріп, [тест маршрутын](https://localhost:7047/diagnostics/smoke-error) ашыңыз. Жалпы қате беті мен PowerShell журналын тексеріңіз. Тест біткенде серверді тоқтатып, `Remove-Item Env:SmokeTest__EnableError` орындаңыз.

Сыртқы серверге қажет болса, оқу орнынан берілген HTTPS конфигурациясын пайдаланыңыз. IIS үшін Hosting Bundle, No Managed Code App Pool және дерек пен аватар бумасына жазу рұқсаты қажет. Жергілікті Kestrel нұсқасына IIS керек болмайды.

## Тапсыру

- Жаңартылған файлдарды Week6 репозиторийіне жүктеңіз. GitHub бірдей атаудағы файлдарды жаңа нұсқамен ауыстырады.
- `TEST_ESEBI.md` файлына нақты тест нәтижелерін белгілеңіз. Release дәлелі үшін publish терминалының және ашылған HTTPS беттің скриншотын түсіріңіз.
- GitHub репозиторийінің сілтемесімен бірге соңғы commit идентификаторын тіркеңіз.
