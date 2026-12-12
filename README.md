**Тема:** Система обработки аварийных заявок коммунальной диспетчерской службы

**Студент:** Пономарева Елизавета Ивановна

**Группа:** ТРИС-3-23

**Стек:** Vue 3 + ASP.NET Core + PostgreSQL

**Статус темы:** Утверждено

**Документы:**

*   [Заявка на тему](docs/project-proposal.md)
*   [ЛР1. Требования](docs/lab-01-requirements.md)
*   [ЛР2. Архитектура](docs/architecture.md)
*   [ЛР2. Модель данных](docs/data-model.md)
*   [ЛР2. Контракт API](docs/api-contract.md)
*   [ЛР2. Матрица требований](docs/requirements-matrix.md)

**Запуск frontend**

1.  Установить Node.js
2.  В терминале из корня проекта выполнить:  
    cd frontend  
    npm install  
    npm run dev
3.  Открыть адрес Vite [http://localhost:5173](http://localhost:5173)

**Запуск backend**

1.  Установить .NET
2.  В терминале из корня проекта выполнить:  
    cd backend  
    dotnet restore  
    dotnet run

Swagger: [http://localhost:5000/swagger](http://localhost:5000/swagger)  
Health: [http://localhost:5000/health](http://localhost:5000/health)  
Info: [http://localhost:5000/info](http://localhost:5000/info)

**Коллекция запросов**

Файл: [docs/api-collection/tickets.postman\_collection.json](docs/api-collection/tickets.postman_collection.json)

Базовый URL: [http://localhost:5000](http://localhost:5000)

Файл можно импортировать в Postman.

**База данных**

Скрипты находятся в папке `db/`:
- `schema.sql` - таблицы, ключи, CHECK, индексы
- `seed.sql` - учебные данные
- `queries.sql` - примеры запросов