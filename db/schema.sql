DROP TABLE IF EXISTS tickets CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS sites CASCADE;
DROP TABLE IF EXISTS statuses CASCADE;
DROP TABLE IF EXISTS roles CASCADE;

CREATE TABLE roles (
    id    SERIAL PRIMARY KEY,
    code  VARCHAR(20)  NOT NULL UNIQUE,
    name  VARCHAR(100) NOT NULL
);

CREATE TABLE statuses (
    id    SERIAL PRIMARY KEY,
    code  VARCHAR(20)  NOT NULL UNIQUE,
    name  VARCHAR(100) NOT NULL
);

CREATE TABLE sites (
    id    SERIAL PRIMARY KEY,
    name  VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE users (
    id          SERIAL PRIMARY KEY,
    login       VARCHAR(50)  NOT NULL UNIQUE,
    password    VARCHAR(255) NOT NULL,
    name        VARCHAR(100) NOT NULL,
    surname     VARCHAR(100) NOT NULL,
    patronymic  VARCHAR(100),
    role_id     INTEGER NOT NULL REFERENCES roles(id)
);

CREATE TABLE tickets (
    id                  SERIAL PRIMARY KEY,
    number              VARCHAR(20)  NOT NULL UNIQUE,
    title               VARCHAR(80)  NOT NULL,
    description         VARCHAR(500) NOT NULL,
    status_id           INTEGER NOT NULL REFERENCES statuses(id),
    site_id             INTEGER NOT NULL REFERENCES sites(id),
    created_by_user_id  INTEGER NOT NULL REFERENCES users(id),
    assignee_user_id    INTEGER NULL REFERENCES users(id),
    created_at          TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at          TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE INDEX tickets_status_id_idx ON tickets (status_id);
CREATE INDEX tickets_site_id_idx ON tickets (site_id);