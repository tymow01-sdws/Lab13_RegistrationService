Лабораторная работа №10. Вариант 1
Тема: Использование заглушек и mock-объектов.
Задание: сервис регистрации пользователей; зависимости IUserRepository и IEmailSender.

КАК ЗАПУСТИТЬ В VISUAL STUDIO:
1. Создайте решение Blank Solution с названием Lab10_Variant1.
2. Добавьте проект Class Library (.NET) с названием RegistrationService.
3. Добавьте в него файлы User.cs, IUserRepository.cs, IEmailSender.cs, UserRegistrationService.cs из папки RegistrationService.
4. Добавьте проект NUnit Test Project с названием RegistrationService.Tests.
5. В тестовом проекте откройте Manage NuGet Packages и установите NUnit, NUnit3TestAdapter, Microsoft.NET.Test.Sdk и Moq.
6. В тестовом проекте добавьте Project Reference на RegistrationService.
7. Замените содержимое тестового файла кодом из UserRegistrationServiceTests.cs.
8. Откройте Test > Test Explorer и нажмите Run All.

Если создаете проекты через терминал в папке Lab10_Variant1:
 dotnet new sln -n Lab10_Variant1
 dotnet sln add RegistrationService/RegistrationService.csproj
 dotnet sln add RegistrationService.Tests/RegistrationService.Tests.csproj
 dotnet test

ОСНОВНЫЕ МЕТОДЫ Moq:
Setup — задает поведение подменного объекта.
Returns — задает возвращаемое значение.
Throws — имитирует ошибку зависимости.
Verify — проверяет, вызывался ли метод.
Times.Once — вызов ровно один раз; Times.Never — ни разу.

ОТВЕТЫ НА КОНТРОЛЬНЫЕ ВОПРОСЫ:
1. Изоляция нужна, чтобы тестировать один модуль отдельно от базы данных, сети и других внешних компонентов. Это делает тесты быстрее и стабильнее.
2. Stub возвращает заранее заданный ответ. Mock также позволяет проверить, какие методы и сколько раз были вызваны.
3. Dependency Injection позволяет передавать зависимости через конструктор и заменять реальные объекты тестовыми.
4. Setup настраивает поведение, Returns задает результат, Throws имитирует исключение, Verify проверяет факт вызова метода.

ВЫВОД:
Разработан сервис регистрации пользователей с интерфейсами IUserRepository и IEmailSender. Зависимости передаются через конструктор. С помощью NUnit и Moq проверены успешная регистрация, повторная регистрация, пустой email и ошибка почтового сервиса. Дополнительно созданы Fake-объекты для хранения пользователей и регистрации отправленных писем.
