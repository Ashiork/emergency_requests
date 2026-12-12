-- Пользователи
INSERT INTO users (login, password, name, surname, patronymic, role) VALUES
('dispatcher1', 'pass123', 'Анна', 'Иванова', 'Сергеевна', 'Dispatcher'),
('brigadier1',  'pass123', 'Сергей', 'Петров', 'Иванович', 'Brigadier'),
('chief1',      'pass123', 'Мария', 'Сидорова', 'Петровна', 'ShiftChief');

-- Объекты сети
INSERT INTO sites (name) VALUES
('Котельная №3, ул. Ленина 15'),
('Тепловой пункт ТП-12, пр. Победы 8');

-- Заявки
INSERT INTO tickets 
    (number, title, description, status, site_id, created_by_user_id, assignee_user_id) 
VALUES
('AVR-2026-0001', 'Нет горячей воды в доме', 
 'Жители сообщают об отсутствии ГВС с утра', 
 'New', 1, 1, NULL),

('AVR-2026-0002', 'Падение давления в сети', 
 'Давление упало ниже нормы на участке', 
 'InProgress', 2, 1, 2),

('AVR-2026-0003', 'Прорыв трубы у котельной', 
 'Сильная течь, требуется срочный выезд', 
 'Closed', 1, 1, 2),

('AVR-2026-0004', 'Ошибочная заявка', 
 'Дублирование обращения, отменена начальником смены', 
 'Cancelled', 2, 1, NULL);