================================================================================
 ConferenceReg - модуль регистрации на конференцию
 Установка и запуск (macOS, JetBrains Rider)
================================================================================

О ПРОЕКТЕ
---------
Веб-приложение для регистрации участников научной конференции в роли докладчика
или слушателя. Докладчик указывает доклад и список содокладчиков; содокладчики
просматривают доклад только для чтения. Организатор управляет конференциями.

Состав решения (ConferenceReg.sln):

  ConferenceReg.Domain          классы предметной области
  ConferenceReg.Infrastructure  контекст базы данных (EF Core) и репозитории
  ConferenceReg.API             ASP.NET Core Web API (контроллеры CRUD, Swagger)
  ConferenceReg.Front           веб-интерфейс на Blazor WebAssembly

Технологии: C#, .NET 10, ASP.NET Core, Entity Framework Core, SQLite, Blazor
WebAssembly, Bootstrap 5.

Схема зависимостей: API -> Infrastructure -> Domain, API -> Domain.
Проект Front с остальными не связан и работает с API по HTTP.

База данных - SQLite: отдельный сервер не нужен, данные хранятся в одном файле
ConferenceReg.db, который создаётся автоматически при первом запуске API.


1. ЧТО НУЖНО УСТАНОВИТЬ
-----------------------
  - macOS (Intel или Apple Silicon);
  - .NET SDK 10.0;
  - JetBrains Rider (актуальная версия);
  - браузер Chrome, Edge или Safari;
  - подключение к интернету при первой сборке (загрузка пакетов NuGet).

1.1. Установка .NET SDK 10

  Вариант А - установщик: скачайте .NET SDK 10.0 для macOS (x64 или Arm64)
  с сайта https://dotnet.microsoft.com/download и запустите его.

  Вариант Б - Homebrew:

      brew install --cask dotnet-sdk

  Проверка (откройте новое окно Терминала):

      dotnet --version

  Должно быть выведено число, начинающееся с 10. (например, 10.0.100).
  Если установлено несколько версий SDK, проверьте полный список командой
  "dotnet --list-sdks": в нём должна быть версия 10.

1.2. Установка Rider

  Скачайте Rider с https://www.jetbrains.com/rider/ (или установите через
  JetBrains Toolbox). Rider сам находит установленный .NET SDK. Проверить это
  можно в Rider: Settings (Cmd+,) -> Build, Execution, Deployment ->
  Toolset and Build -> поле ".NET CLI executable path" должно быть заполнено
  (обычно /usr/local/share/dotnet/dotnet или /opt/homebrew/bin/dotnet).

1.3. Сертификат разработчика для HTTPS (один раз)

  Приложения работают по адресам https://localhost. Чтобы браузер им доверял,
  выполните в Терминале:

      dotnet dev-certs https --trust

  macOS покажет окно с запросом пароля - введите пароль пользователя.
  После этого перезапустите браузер.

  Примечание: Firefox использует собственное хранилище сертификатов, поэтому
  для проверки работы используйте Chrome, Edge или Safari.

1.4. Инструмент dotnet-ef (необязательно)

  Нужен только для создания миграций базы данных (раздел 8). Для обычного
  запуска проекта не требуется.

      dotnet tool install --global dotnet-ef --version "10.*"

  Если после установки команда "dotnet ef" не находится, добавьте каталог
  инструментов в PATH (для оболочки zsh):

      echo 'export PATH="$PATH:$HOME/.dotnet/tools"' >> ~/.zshrc
      source ~/.zshrc


2. ОТКРЫТИЕ ПРОЕКТА В RIDER
---------------------------
  1. Распакуйте архив. Получится папка ConferenceReg.
  2. Запустите Rider -> Open (или File -> Open) -> выберите файл
     ConferenceReg/ConferenceReg.sln.
  3. Дождитесь, пока Rider восстановит пакеты NuGet (индикатор прогресса
     внизу окна). При первом открытии это занимает 1-2 минуты.
  4. Если Rider спросит, доверять ли проекту ("Trust Project") - выберите
     Trust Solution.
  5. Выполните сборку: Build -> Build Solution (Cmd+F9). Сообщение
     "Build succeeded" означает, что проект готов к запуску.

  Сборка из Терминала (из папки ConferenceReg):

      dotnet build


3. ЗАПУСК В RIDER
-----------------
  Приложение состоит из двух частей, которые должны работать одновременно:
  API (сервер) и Front (интерфейс).

3.1. Одна конфигурация запуска для обоих проектов (рекомендуется)

  1. В правом верхнем углу Rider откройте список конфигураций запуска ->
     Edit Configurations...
  2. Нажмите "+" и выберите "Compound".
  3. Назовите конфигурацию, например, "API + Front".
  4. Нажмите "+" в списке Run configurations и добавьте две конфигурации:
       - "ConferenceReg.API: https"
       - "ConferenceReg.Front: https"
     (Rider создаёт их автоматически на основе файлов launchSettings.json.
      Если их нет в списке, нажмите "+" -> ".NET Launch Settings Profile"
      и выберите профиль https для каждого проекта.)
  5. Нажмите OK, выберите "API + Front" и нажмите Run (зелёный треугольник)
     или Debug (жук).

3.2. Запуск по очереди

  Выберите конфигурацию "ConferenceReg.API: https", нажмите Run и дождитесь
  запуска. Затем выберите "ConferenceReg.Front: https" и нажмите Run.

3.3. Запуск из Терминала (два окна)

  Окно 1 - API:

      cd ConferenceReg/ConferenceReg.API
      dotnet run --launch-profile https

  Окно 2 - интерфейс:

      cd ConferenceReg/ConferenceReg.Front
      dotnet run --launch-profile https

  Запускайте API именно из папки ConferenceReg.API: файл базы данных
  создаётся в папке проекта.

3.4. Адреса

  API со Swagger     https://localhost:7001/swagger
  Интерфейс          https://localhost:7002

  Во вкладке Run в Rider при запуске API выводится строка
  "База данных SQLite: <путь к файлу>" - это место, где лежат данные.

  Первый запуск Front занимает немного больше времени: браузер загружает
  среду выполнения .NET (WebAssembly).

3.5. Остановка

  В Rider нажмите Stop (красный квадрат) для обеих конфигураций. В Терминале -
  Ctrl+C в каждом окне.


4. ПРОВЕРКА РАБОТЫ
------------------
  1. Откройте https://localhost:7001/swagger - должны быть видны разделы
     Conferences, Participants, Registrations, Reports. Если страница
     открылась, API и база данных работают.

  2. Откройте https://localhost:7002.

  3. Страница "Конференции" -> "Добавить конференцию": укажите название,
     даты, место и статус "Регистрация открыта" -> "Сохранить".

  4. Страница "Участники" -> "Добавить участника": добавьте двух-трёх
     участников (ФИО и электронная почта обязательны).

  5. Страница "Регистрации" -> "Зарегистрировать участника":
       - выберите конференцию, участника и роль "Докладчик";
       - укажите название доклада и аннотацию;
       - добавьте содокладчика кнопкой "Добавить содокладчика";
       - нажмите "Сохранить".

  6. Зарегистрируйте другого участника с ролью "Слушатель".

  7. Страница "Доклады": выберите участника-содокладчика в списке - будут
     показаны доклады, где он указан содокладчиком. Нажмите "Открыть":
     доклад отображается только для чтения.

  8. Попробуйте зарегистрировать того же участника на ту же конференцию
     повторно - API вернёт сообщение "Участник уже зарегистрирован на эту
     конференцию".

  9. Проверьте изменение ("Изменить") и отмену ("Отменить") регистрации,
     редактирование и удаление конференций и участников.


5. БАЗА ДАННЫХ
--------------
5.1. Где находится

  Файл ConferenceReg.db в папке ConferenceReg.API. Строка подключения лежит в
  ConferenceReg.API/appsettings.json:

      "ConnectionStrings": { "Database": "Data Source=ConferenceReg.db" }

  Относительный путь считается от папки проекта ConferenceReg.API. Можно
  указать и полный путь, например:

      "Data Source=/Users/имя/Documents/ConferenceReg.db"

5.2. Как посмотреть содержимое

  - Rider: окно Database (справа) -> "+" -> Data Source -> SQLite -> укажите
    файл ConferenceReg.db -> Test Connection -> OK;
  - либо бесплатная программа DB Browser for SQLite;
  - либо Терминал: sqlite3 ConferenceReg.db ".tables"

5.3. Как сбросить данные

  Остановите API и удалите файлы ConferenceReg.db, ConferenceReg.db-shm и
  ConferenceReg.db-wal (если есть) из папки ConferenceReg.API. При следующем
  запуске будет создана новая пустая база данных.

5.4. Особенности SQLite

  - Сравнение строк учитывает регистр: «Иван@mail.ru» и «иван@mail.ru» -
    разные адреса электронной почты.
  - SQLite рассчитан на одного-нескольких пользователей, чего достаточно для
    учебного проекта.
  - Ограничения целостности (внешние ключи, каскадное удаление, уникальные
    индексы) работают в полном объёме.


6. СТРУКТУРА ПРОЕКТА
--------------------
  ConferenceReg/
  |-- ConferenceReg.sln
  |-- README.txt
  |-- .gitignore
  |-- ConferenceReg.Domain/
  |     Model/                  Conference, Participant, Registration,
  |                             Report, CoAuthor, ConferenceStatus,
  |                             RegistrationRole
  |-- ConferenceReg.Infrastructure/
  |     Data/Context.cs         контекст EF Core: таблицы, связи, ограничения
  |     Repository/             ConferenceRepository, ParticipantRepository,
  |                             RegistrationRepository, ReportRepository
  |-- ConferenceReg.API/
  |     Program.cs              настройка SQLite, CORS, Swagger, репозиториев
  |     appsettings.json        строка подключения
  |     Properties/launchSettings.json   адреса: https://localhost:7001
  |     Dto/                    объекты передачи данных
  |     Controllers/            Conferences, Participants, Registrations,
  |                             Reports
  |     example-registration-request.json   пример запроса для Swagger
  |-- ConferenceReg.Front/
        Program.cs              HttpClient и сервисы
        App.razor, _Imports.razor, Layout/MainLayout.razor   каркас
        Models/                 модели данных и проверка ввода
        Services/               обращения к API (по одному классу на контроллер)
        Pages/                  Index, Conferences, Participants,
                                Registrations, Reports, ReportView
        wwwroot/                index.html, стили, Bootstrap, appsettings.json
        Properties/launchSettings.json   адреса: https://localhost:7002


7. НАСТРОЙКА АДРЕСОВ
--------------------
  По умолчанию используются фиксированные порты:

      API    https://localhost:7001   (http://localhost:5001)
      Front  https://localhost:7002   (http://localhost:5002)

  Если какой-то порт занят ("Address already in use"):

  1. Измените порт в файле Properties/launchSettings.json нужного проекта
     (параметр applicationUrl).
  2. Если менялся порт API, укажите новый адрес в файле
     ConferenceReg.Front/wwwroot/appsettings.json (параметр ApiBaseAddress).
  3. Перезапустите оба проекта.

  Порт Front в настройках API указывать не нужно: API принимает запросы с
  любого адреса localhost (настройка CORS в ConferenceReg.API/Program.cs).
  Для размещения приложения в интернете этот список нужно ограничить.


8. МИГРАЦИИ БАЗЫ ДАННЫХ (необязательно)
---------------------------------------
  По умолчанию база данных создаётся автоматически по модели данных. Если
  нужно вести историю изменений структуры базы (миграции EF Core), выполните
  из папки ConferenceReg (нужен dotnet-ef, пункт 1.4):

      dotnet ef migrations add InitialCreate \
        --project ConferenceReg.Infrastructure \
        --startup-project ConferenceReg.API

  Будет создана папка ConferenceReg.Infrastructure/Migrations. Перед
  следующим запуском API удалите файл ConferenceReg.db (пункт 5.3) - после
  этого API применит миграции и создаст базу данных. Все последующие изменения
  модели оформляются новыми миграциями с другими именами:

      dotnet ef migrations add ИмяИзменения \
        --project ConferenceReg.Infrastructure \
        --startup-project ConferenceReg.API

  В Rider то же доступно через меню Tools -> Entity Framework Core.


9. ПРАВИЛА И API
----------------
Конечные точки:

  api/conferences     GET (список; ?openOnly=true - только с открытой
                      регистрацией), GET {id}, POST, PUT {id}, DELETE {id}
  api/participants    GET, GET {id}, POST, PUT {id}, DELETE {id}
  api/registrations   GET (фильтры ?conferenceId=, ?participantId=), GET {id},
                      POST, PUT {id}, DELETE {id}
  api/reports         только чтение: GET, GET {id},
                      GET by-coauthor/{participantId}

Правила при регистрации:

  - регистрация возможна только на конференцию со статусом
    "Регистрация открыта";
  - участник регистрируется на конференцию один раз;
  - у докладчика обязательно название доклада, у слушателя доклада нет;
  - содокладчики не повторяются, существуют как участники и не совпадают
    с самим докладчиком;
  - при изменении регистрации конференцию и участника изменить нельзя.

Коды ответов: 200 - данные получены, 201 - создано, 204 - выполнено без данных,
400 - некорректный запрос, 404 - не найдено, 409 - конфликт (дубликат).

Пример запроса из Терминала:

  curl -k -X POST https://localhost:7001/api/conferences \
    -H "Content-Type: application/json" \
    -d '{"name":"Научная конференция","startDate":"2027-04-10","endDate":"2027-04-12","place":"Санкт-Петербург","status":"RegistrationOpen"}'

Пример тела запроса для Swagger (POST /api/Registrations) находится в файле
ConferenceReg.API/example-registration-request.json. Идентификаторы берутся из
ответов на запросы создания конференции и участников.


10. ЧАСТЫЕ ПРОБЛЕМЫ
-------------------
  "dotnet: command not found"
      .NET SDK не установлен или Терминал не перезапущен после установки.

  Сборка не проходит, в сообщениях упоминается версия SDK или "net10.0"
      Установлен SDK младше 10 версии. Проверьте "dotnet --list-sdks" и
      установите .NET SDK 10.

  Не восстанавливаются пакеты NuGet ("Unable to load the service index")
      Нет подключения к интернету или доступ к nuget.org блокируется.
      Подключитесь к сети и выполните в Rider: Tools -> NuGet -> Restore,
      либо в Терминале: dotnet restore

  В интерфейсе: "Не удалось загрузить данные: TypeError: Failed to fetch"
      Возможные причины: API не запущен; не выполнена команда
      "dotnet dev-certs https --trust" (пункт 1.3); адрес API в
      wwwroot/appsettings.json не совпадает с портом API. Откройте в браузере
      https://localhost:7001/swagger - если страница не открывается, причина в API или сертификате.

  Браузер предупреждает о небезопасном соединении
      Выполните "dotnet dev-certs https --trust" и перезапустите браузер.

  Swagger не открывается (ошибка 404)
      API запущен не в режиме Development. Запускайте профиль https из
      launchSettings.json (в нём задано ASPNETCORE_ENVIRONMENT=Development).

  "Address already in use"
      Порт занят другой программой. См. раздел 7.

  "SQLite Error 1: no such table"
      Файл базы данных создан в одном из прошлых запусков со старой структурой.
      Остановите API, удалите файлы ConferenceReg.db* (пункт 5.3) и запустите
      заново.

  После добавления миграций API сообщает "table already exists"
      База создана до появления миграций. Удалите ConferenceReg.db (пункт 5.3).

  В интерфейсе не видны изменения после правки кода
      Остановите и заново запустите Front; в браузере выполните полное
      обновление страницы (Cmd+Shift+R).

  Rider не показывает конфигурации запуска
      Откройте Run -> Edit Configurations -> "+" -> ".NET Launch Settings
      Profile", выберите проект и профиль https.


11. РАЗРАБОТКА В ДРУГИХ СРЕДАХ
------------------------------
  Решение открывается также в Visual Studio 2022 (Windows) и Visual Studio Code
  (расширение C# Dev Kit). В Visual Studio запуск двух проектов задаётся так:
  Свойства решения -> Несколько запускаемых проектов -> для API и Front
  выбрать действие "Запуск".

  Проект хранится в Git: файл .gitignore исключает из репозитория папки bin и
  obj, служебные файлы IDE и файлы базы данных.
