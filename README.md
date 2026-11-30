# №13 зертханалық жұмыс — регрессиялық тестілеу және CI

№10 зертханалық жұмыстың RegistrationService жобасы қолданылды. Solution файлын Visual Studio 2022-де .NET 8 SDK көмегімен ашуға болады.

## Жергілікті іске қосу

```powershell
dotnet restore RegistrationService.sln
dotnet build RegistrationService.sln -c Release --no-restore
dotnet test RegistrationService.sln -c Release --no-build --filter "TestCategory=Smoke"
dotnet test RegistrationService.sln -c Release --no-build --filter "TestCategory=Regression" --collect "XPlat Code Coverage"
```

Smoke — 2 негізгі сценарий. Regression — сол екеуін қоса есептегендегі толық жинақ. Бастапқы және ақаулы нұсқаларда 5, түзетілген нұсқада 6 тест бар.

## GitHub Actions-та екі нәтижені көрсету

1. Архивті ашыңыз. PowerShell-ді `Lab13_RegistrationService.bundle` файлы тұрған жерде ашыңыз. Git орнатылған болуы керек.
2. GitHub-та бос жеке репозиторий жасаңыз. Бастапқы README және .gitignore қоспаңыз.
3. Төмендегі командалардағы URL-ді өз репозиторийіңіздің HTTPS URL-імен алмастырыңыз. Git сұраса, GitHub аккаунтымен кіріңіз.

```powershell
git clone .\Lab13_RegistrationService.bundle Lab13_GitHub
cd Lab13_GitHub
git remote set-url origin https://github.com/USERNAME/Lab13_RegistrationService.git
git push -u origin main
git push origin lab13-regression:refs/heads/regression-demo
```

4. GitHub → Actions → RegistrationService CI. `regression-demo` тармағындағы сәтсіз іске қосуды ашыңыз. **Regression tests and code coverage** қадамында `Register_ExistingUser_ReturnsFalseAndDoesNotSendEmail` тесті үшін күтілген `False` және алынған `True` мәндерін көрсететін скриншот алыңыз.
5. Сол тармақты түзетілген коммитке дейін жаңартыңыз:

```powershell
git push origin main:refs/heads/regression-demo
```

6. Actions-та `regression-demo` тармағының жаңа сәтті іске қосуын ашып, скриншот алыңыз. **Artifacts** бөлімінен `test-results-and-coverage` архивін жүктей аласыз.
7. Pull request триггерін тексеру үшін `git switch -c pr-demo` командасымен жаңа тармақ ашып, README-ге шағын өзгерісті коммиттеңіз. `git push -u origin pr-demo` орындап, GitHub-та `pr-demo → main` pull request ашыңыз. Actions тізімінен `pull_request` оқиғасымен іске қосылған тексеруді табыңыз.

Git тарихында `lab13-baseline`, `lab13-regression` және `lab13-fixed` тегтері бар.
