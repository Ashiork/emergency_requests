INSERT INTO roles (code, name) VALUES
('Dispatcher',  'Диспетчер'),
('Brigadier',   'Бригадир'),
('ShiftChief',  'Начальник смены');

INSERT INTO statuses (code, name) VALUES
('New',         'Новая'),
('InProgress',  'В работе'),
('Closed',      'Закрыта'),
('Cancelled',   'Отменена');

INSERT INTO users (login, password, name, surname, patronymic, role_id) VALUES
('dispatcher', 'AQAAAAIAAYagAAAAENL9BrNHl4F4+gH8g4rQLkWkFwLWwwNDN7BLA7HSzW8SQNP6cXe5XJu0BzEkl1Upbw==', 'Анна', 'Иванова', 'Сергеевна', 1),
('brigadier',  'AQAAAAIAAYagAAAAEOx1SQEI9kPcdOznrgaOglMDP7BKsMJtGK4FrDBMGw+tkOCQKDVjKIyY+WFLe5E6tg==', 'Сергей', 'Петров', 'Иванович', 2);

INSERT INTO sites (name) VALUES
('Котельная №3, ул. Ленина 15'),
('Тепловой пункт ТП-12, пр. Победы 8');

INSERT INTO tickets (number, title, description, status_id, site_id, created_by_user_id, assignee_user_id) VALUES
('AVR-2026-0001', 'Нет горячей воды в доме', 'Отсутствие ГВС с утра', 1, 1, 1, NULL),
('AVR-2026-0002', 'Падение давления в сети', 'Давление ниже нормы', 2, 2, 1, 2),
('AVR-2026-0003', 'Прорыв трубы у котельной', 'Сильная течь', 3, 1, 1, 2),
('AVR-2026-0004', 'Ошибочная заявка', 'Дублирование', 4, 2, 1, NULL);