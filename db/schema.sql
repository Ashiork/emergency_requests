DROP TABLE IF EXISTS tickets CASCADE;
DROP TABLE IF EXISTS sites CASCADE;
DROP TABLE IF EXISTS users CASCADE;

-- Справочник объектов сети
CREATE TABLE sites (
    id      SERIAL PRIMARY KEY,
    name    VARCHAR(100) NOT NULL UNIQUE
);

-- Пользователи
CREATE TABLE users (
    id          SERIAL PRIMARY KEY,
    login       VARCHAR(50) NOT NULL UNIQUE,
    password    TEXT NOT NULL,
    name        VARCHAR(100) NOT NULL,
    surname     VARCHAR(100) NOT NULL,
    patronymic  VARCHAR(100),
    role        VARCHAR(20) NOT NULL 
                    CHECK (role IN ('Dispatcher', 'Brigadier', 'ShiftChief'))
);

-- Аварийные заявки
CREATE TABLE tickets (
    id                  SERIAL PRIMARY KEY,
    number              VARCHAR(20) NOT NULL UNIQUE,
    title               VARCHAR(80) NOT NULL,
    description         VARCHAR(500) NOT NULL,
    status              VARCHAR(20) NOT NULL 
                            CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    site_id             INTEGER NOT NULL REFERENCES sites(id),
    created_by_user_id  INTEGER NOT NULL REFERENCES users(id),
    assignee_user_id    INTEGER NULL REFERENCES users(id),
    created_at          TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at          TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- Индексы
CREATE INDEX tickets_status_idx ON tickets (status);
CREATE INDEX tickets_site_id_idx ON tickets (site_id);