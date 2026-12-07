# Хрестики-нулики (C#, ООП)

Запуск: `dotnet run` (потрібен .NET 10 SDK).

## Рівні
| Рівень | Папка | Відповідальність |
|---|---|---|
| Комунікація з користувачем | `UI/` | меню, читання вводу, малювання поля, історія, рейтинг |
| Основна логіка | `Logic/` | правила гри, гравці, бот, реєстрація/вхід, нарахування рейтингу |
| Робота з даними (імітація БД) | `Data/` | `FakeDatabase` (JSON-файл `database.json`) + репозиторії |
| Моделі | `Models/` | `User`, `GameRecord`, `Position`, enum-и |

## Принципи ООП
- **Наслідування:** `Player` → `HumanPlayer`, `BotPlayer` → `RandomBot`, `SmartBot`.
- **Поліморфізм:** `TicTacToeGame` викликає `Player.ChooseMove()` і не знає, людина це чи бот; `IRatingStrategy`, `IPasswordHasher`, `IUserInterface` можна підмінити іншою реалізацією.
- **Інкапсуляція:** `User.Rating` змінюється лише через `ApplyRatingChange`; стан `Board` — лише через `Place`.
- **Інтерфейси:** `IUserRepository`, `IGameHistoryRepository`, `IMoveProvider`, `IUserInterface`, `IRatingStrategy`, `IPasswordHasher`.
- **Розподіл відповідальності:** `AuthService` (акаунти), `GameService` (партії + збереження результатів), `StatisticsService` (історія, лідери), `MenuController` (тільки меню).

## Функціонал
Реєстрація / вхід, перевірка рейтингу, гра з комп'ютером (легкий / складний), оновлення рейтингу після гри, історія ігор, таблиця лідерів.
Рейтинг: легкий бот — перемога +10, нічия +2, поразка −10; складний — +30 / +10 / −5.
