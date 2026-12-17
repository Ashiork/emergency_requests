# Матрица ролей (ЛР11)

## Учебные учётки

| Логин | Роль | Пароль (учебный) |
| --- | --- | --- |
| dispatcher | Dispatcher | Passw0rd! |
| brigadier | Brigadier | Passw0rd! |

Пароли в PostgreSQL хранятся в виде hash (ASP.NET Identity PasswordHasher).

## Матрица «роль × действие»

| Действие | Dispatcher | Brigadier | Гость |
| --- | --- | --- | --- |
| POST /api/tickets (создать) | да → 201 | нет → 403 | нет → 401 |
| PATCH .../assignee (назначить) | да → 200 | нет → 403 | нет → 401 |
| PATCH .../status (своя заявка) | нет → 403\* | да → 200 | нет → 401 |
| PATCH .../status (чужая заявка) | — | нет → 403 | нет → 401 |
| GET список / одна заявка | да | да | нет → 401 |

## Способ входа

JWT (токен в заголовке `Authorization: Bearer ...`).