# Лабораторная работа №6 — модульное тестирование

Решение `GamesLab6.sln` содержит библиотеку с функциями и `BigNumber`, консольное приложение и проект тестов NUnit. `BigNumber` перенесён из предыдущей лабораторной.

Для запуска нужен .NET 8 SDK. Выполняйте команды из папки с файлом `GamesLab6.sln`:

```powershell
dotnet test GamesLab6.sln -c Release
dotnet run --project src/GamesLab6.App -c Release
```

В Visual Studio откройте решение, затем **Тест → Обозреватель тестов → Запустить все тесты**. NUnit, NUnit3TestAdapter и Microsoft.NET.Test.Sdk подключены в проекте `GamesLab6.Tests` и скачиваются при восстановлении пакетов NuGet.
