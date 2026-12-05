-- Создание таблицы roles
CREATE TABLE roles (
    id SERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE,
    description VARCHAR(255)
);

-- Создание таблицы departments
CREATE TABLE departments (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE,
    description VARCHAR(255)
);

-- Создание таблицы absence_types
CREATE TABLE absence_types (
    id SERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE
);

-- Создание таблицы users
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    login VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    role_id INTEGER NOT NULL,
    is_blocked BOOLEAN NOT NULL DEFAULT FALSE,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_users_role FOREIGN KEY (role_id) REFERENCES roles(id) ON DELETE RESTRICT
);

-- Создание таблицы employees
CREATE TABLE employees (
    id SERIAL PRIMARY KEY,
    last_name VARCHAR(50) NOT NULL,
    first_name VARCHAR(50) NOT NULL,
    middle_name VARCHAR(50),
    position VARCHAR(100) NOT NULL,
    user_id INTEGER NOT NULL UNIQUE,
    department_id INTEGER NOT NULL,
    CONSTRAINT fk_employees_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    CONSTRAINT fk_employees_department FOREIGN KEY (department_id) REFERENCES departments(id) ON DELETE RESTRICT
);

-- Создание таблицы attendances
CREATE TABLE attendances (
    id SERIAL PRIMARY KEY,
    employee_id INTEGER NOT NULL,
    date DATE NOT NULL,
    check_in_time TIMESTAMP,
    check_out_time TIMESTAMP,
    status VARCHAR(20) NOT NULL,
    CONSTRAINT fk_attendances_employee FOREIGN KEY (employee_id) REFERENCES employees(id) ON DELETE CASCADE
);

-- Создание таблицы absence_requests
CREATE TABLE absence_requests (
    id SERIAL PRIMARY KEY,
    employee_id INTEGER NOT NULL,
    absence_type_id INTEGER NOT NULL,
    start_date DATE NOT NULL,
    end_date DATE NOT NULL,
    status VARCHAR(20) NOT NULL,
    comment VARCHAR(255),
    approver_id INTEGER, 
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_absencerequests_employee FOREIGN KEY (employee_id) REFERENCES employees(id) ON DELETE CASCADE,
    CONSTRAINT fk_absencerequests_type FOREIGN KEY (absence_type_id) REFERENCES absence_types(id) ON DELETE RESTRICT,
    CONSTRAINT fk_absencerequests_approver FOREIGN KEY (approver_id) REFERENCES users(id) ON DELETE SET NULL
);

-- Создание таблицы timesheets
CREATE TABLE timesheets (
    id SERIAL PRIMARY KEY,
    department_id INTEGER NOT NULL,
    period_start DATE NOT NULL,
    period_end DATE NOT NULL,
    created_by INTEGER NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_timesheets_department FOREIGN KEY (department_id) REFERENCES departments(id) ON DELETE CASCADE,
    CONSTRAINT fk_timesheets_creator FOREIGN KEY (created_by) REFERENCES users(id) ON DELETE RESTRICT
);

-- Создание таблицы timesheet_entries
CREATE TABLE timesheet_entries (
    id SERIAL PRIMARY KEY,
    timesheet_id INTEGER NOT NULL,
    employee_id INTEGER NOT NULL,
    date DATE NOT NULL,
    hours_worked INTEGER NOT NULL,
    absence_mark VARCHAR(20),
    CONSTRAINT fk_timesheetentries_timesheet FOREIGN KEY (timesheet_id) REFERENCES timesheets(id) ON DELETE CASCADE,
    CONSTRAINT fk_timesheetentries_employee FOREIGN KEY (employee_id) REFERENCES employees(id) ON DELETE RESTRICT
);

-- Создание таблицы notifications
CREATE TABLE notifications (
    id SERIAL PRIMARY KEY,
    user_id INTEGER NOT NULL,
    text VARCHAR(500) NOT NULL,
    is_read BOOLEAN NOT NULL DEFAULT FALSE,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_notifications_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
);

-- Создание таблицы audit_logs
CREATE TABLE audit_logs (
    id SERIAL PRIMARY KEY,
    user_id INTEGER NOT NULL,
    action VARCHAR(255) NOT NULL,
    entity_name VARCHAR(50),
    entity_id INTEGER,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_auditlogs_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
);

-- Ввод данных в таблицу roles
INSERT INTO roles (name, description) VALUES 
('Администратор', 'Полный доступ к системе'),
('Сотрудник', 'Обычный пользователь'),
('Руководитель', 'Согласование заявлений и отчеты'),
('Кадровик', 'Формирование табелей');

-- Ввод данных в таблицу departments
INSERT INTO departments (name, description) VALUES 
('IT-отдел', 'Разработка ПО'),
('Бухгалтерия', 'Финансовый учет'),
('Отдел кадров', 'Управление персоналом'),
('Отдел продаж', 'Работа с клиентами');

-- Ввод данных в таблицу absence_types
INSERT INTO absence_types (name) VALUES 
('Отпуск'), 
('Больничный'), 
('Командировка'),
('Отгул');

-- Ввод данных в таблицу users
INSERT INTO users (login, password_hash, role_id, is_blocked) VALUES 
('admin', 'hash_1', 1, false),
('ivanov', 'hash_2', 2, false),
('petrov', 'hash_3', 3, false),
('sidorova', 'hash_4', 4, false),
('smirnov', 'hash_5', 2, false),
('kuznetsov', 'hash_6', 2, false),
('popova', 'hash_7', 2, false),
('vasiliev', 'hash_8', 3, false),
('mikhailova', 'hash_9', 2, false),
('novikov', 'hash_10', 2, false),
('fedorov', 'hash_11', 2, true),
('morozov', 'hash_12', 4, false);

-- Ввод данных в таблицу employees
INSERT INTO employees (last_name, first_name, middle_name, position, user_id, department_id) VALUES 
('Иванов', 'Иван', 'Иванович', 'Программист', 2, 1),
('Петров', 'Петр', 'Петрович', 'Ведущий программист', 3, 1),
('Сидорова', 'Анна', 'Сергеевна', 'Инспектор по кадрам', 4, 3),
('Смирнов', 'Алексей', 'Владимирович', 'Бухгалтер', 5, 2),
('Кузнецов', 'Дмитрий', 'Андреевич', 'Менеджер по продажам', 6, 4),
('Попова', 'Елена', 'Викторовна', 'Старший менеджер', 7, 4),
('Васильев', 'Олег', 'Игоревич', 'Руководитель IT-отдела', 8, 1),
('Михайлова', 'Ольга', 'Дмитриевна', 'Бухгалтер', 9, 2),
('Новиков', 'Сергей', 'Александрович', 'Системный администратор', 10, 1),
('Морозов', 'Павел', 'Сергеевич', 'Кадровик', 12, 3);

-- Ввод данных в таблицу attendances
INSERT INTO attendances (employee_id, date, check_in_time, check_out_time, status) VALUES 
(1, '2026-12-01', '2026-12-01 09:00:00', '2026-12-01 18:00:00', 'Вовремя'),
(1, '2026-12-02', '2026-12-02 08:55:00', '2026-12-02 18:05:00', 'Вовремя'),
(1, '2026-12-03', '2026-12-03 09:10:00', '2026-12-03 18:00:00', 'Опоздал'),
(2, '2026-12-01', '2026-12-01 09:00:00', '2026-12-01 18:00:00', 'Вовремя'),
(2, '2026-12-02', '2026-12-02 09:00:00', '2026-12-02 18:00:00', 'Вовремя'),
(2, '2026-12-03', '2026-12-03 08:50:00', '2026-12-03 18:10:00', 'Вовремя'),
(3, '2026-12-01', '2026-12-01 08:30:00', '2026-12-01 17:30:00', 'Вовремя'),
(3, '2026-12-02', '2026-12-02 08:35:00', '2026-12-02 17:30:00', 'Вовремя'),
(3, '2026-12-03', '2026-12-03 08:40:00', '2026-12-03 17:30:00', 'Вовремя'),
(4, '2026-12-01', '2026-12-01 09:00:00', '2026-12-01 18:00:00', 'Вовремя'),
(4, '2026-12-02', '2026-12-02 09:20:00', '2026-12-02 18:00:00', 'Опоздал'),
(4, '2026-12-03', '2026-12-03 09:00:00', '2026-12-03 18:00:00', 'Вовремя'),
(5, '2026-12-01', '2026-12-01 09:00:00', '2026-12-01 18:00:00', 'Вовремя'),
(5, '2026-12-02', '2026-12-02 09:00:00', '2026-12-02 18:00:00', 'Вовремя'),
(5, '2026-12-03', '2026-12-03 09:00:00', '2026-12-03 18:00:00', 'Вовремя'),
(6, '2026-12-01', '2026-12-01 08:45:00', '2026-12-01 17:45:00', 'Вовремя'),
(6, '2026-12-02', '2026-12-02 08:50:00', '2026-12-02 17:45:00', 'Вовремя'),
(6, '2026-12-03', '2026-12-03 08:40:00', '2026-12-03 17:45:00', 'Вовремя'),
(7, '2026-12-01', '2026-12-01 08:30:00', '2026-12-01 19:00:00', 'Вовремя'),
(7, '2026-12-02', '2026-12-02 08:30:00', '2026-12-02 19:00:00', 'Вовремя'),
(7, '2026-12-03', '2026-12-03 08:30:00', '2026-12-03 19:00:00', 'Вовремя'),
(8, '2026-12-01', '2026-12-01 09:00:00', '2026-12-01 18:00:00', 'Вовремя'),
(8, '2026-12-02', '2026-12-02 09:05:00', '2026-12-02 18:00:00', 'Опоздал'),
(8, '2026-12-03', '2026-12-03 09:00:00', '2026-12-03 18:00:00', 'Вовремя'),
(9, '2026-12-01', '2026-12-01 10:00:00', '2026-12-01 19:00:00', 'Вовремя'),
(9, '2026-12-02', '2026-12-02 10:00:00', '2026-12-02 19:00:00', 'Вовремя'),
(9, '2026-12-03', '2026-12-03 10:00:00', '2026-12-03 19:00:00', 'Вовремя'),
(10, '2026-12-01', '2026-12-01 08:00:00', '2026-12-01 17:00:00', 'Вовремя'),
(10, '2026-12-02', '2026-12-02 08:00:00', '2026-12-02 17:00:00', 'Вовремя'),
(10, '2026-12-03', '2026-12-03 08:00:00', '2026-12-03 17:00:00', 'Вовремя');

-- Ввод данных в таблицу absence_requests
INSERT INTO absence_requests (employee_id, absence_type_id, start_date, end_date, status, comment, approver_id) VALUES 
(1, 1, '2026-12-10', '2026-12-24', 'Одобрено', 'Плановый отпуск', 7),
(2, 2, '2026-12-05', '2026-12-07', 'Одобрено', 'Больничный', 7),
(4, 3, '2026-12-15', '2026-12-18', 'На согласовании', 'Командировка', NULL),
(5, 1, '2027-01-10', '2027-01-24', 'На согласовании', 'Отпуск', NULL),
(6, 4, '2026-12-12', '2026-12-12', 'Одобрено', 'Отгул за переработку', 7),
(9, 1, '2027-02-01', '2027-02-14', 'На согласовании', 'Отпуск', NULL),
(3, 2, '2026-11-20', '2026-11-25', 'Одобрено', 'Больничный', 12),
(8, 3, '2026-12-20', '2026-12-22', 'Отклонено', 'Командировка', 7),
(10, 4, '2026-12-28', '2026-12-29', 'На согласовании', 'Отгул', NULL),
(1, 2, '2026-10-05', '2026-10-10', 'Одобрено', 'Больничный', 7);

-- Ввод данных в таблицу notifications
INSERT INTO notifications (user_id, text, is_read) VALUES 
(2, 'Ваше заявление на отпуск одобрено.', true),
(3, 'Ваше заявление на больничный одобрено.', true),
(5, 'Новое заявление на командировку ожидает согласования.', false),
(6, 'Ваше заявление на отгул одобрено.', true),
(7, 'У вас 2 новых заявления на согласовании.', false),
(9, 'Ваше заявление на отпуск ожидает согласования.', false),
(4, 'Табель за ноябрь сформирован.', true),
(8, 'Ваше заявление на командировку отклонено.', true),
(10, 'Не забудьте сформировать табель за декабрь.', false),
(2, 'Добро пожаловать в систему!', true),
(1, 'Вы вошли как Администратор.', true),
(12, 'Табель за ноябрь успешно сохранен.', true);

-- Ввод данных в таблицу timesheets
INSERT INTO timesheets (department_id, period_start, period_end, created_by) VALUES 
(1, '2026-11-01', '2026-11-30', 4),
(2, '2026-11-01', '2026-11-30', 4),
(3, '2026-11-01', '2026-11-30', 4),
(4, '2026-11-01', '2026-11-30', 4),
(1, '2026-10-01', '2026-10-31', 12),
(2, '2026-10-01', '2026-10-31', 12),
(3, '2026-10-01', '2026-10-31', 12),
(4, '2026-10-01', '2026-10-31', 12),
(1, '2026-09-01', '2026-09-30', 4),
(2, '2026-09-01', '2026-09-30', 4);

-- Ввод данных в таблицу timesheet_entries
INSERT INTO timesheet_entries (timesheet_id, employee_id, date, hours_worked, absence_mark) VALUES 
(1, 1, '2026-11-01', 8, NULL),
(1, 2, '2026-11-01', 8, NULL),
(1, 7, '2026-11-01', 8, NULL),
(1, 9, '2026-11-01', 8, NULL),
(1, 1, '2026-11-02', 8, NULL),
(1, 2, '2026-11-02', 8, NULL),
(2, 4, '2026-11-01', 8, NULL),
(2, 8, '2026-11-01', 8, NULL),
(2, 4, '2026-11-02', 8, NULL),
(2, 8, '2026-11-02', 0, 'Б'),
(3, 3, '2026-11-01', 8, NULL),
(3, 10, '2026-11-01', 8, NULL),
(3, 3, '2026-11-02', 8, NULL),
(4, 5, '2026-11-01', 8, NULL),
(4, 6, '2026-11-01', 8, NULL),
(4, 5, '2026-11-02', 8, NULL),
(4, 6, '2026-11-02', 8, NULL),
(5, 1, '2026-10-01', 8, NULL),
(6, 4, '2026-10-01', 8, NULL),
(7, 3, '2026-10-01', 8, NULL);

-- Ввод данных в таблицу audit_logs
INSERT INTO audit_logs (user_id, action, entity_name, entity_id) VALUES 
(1, 'Вход в систему', 'users', 1),
(2, 'Отметка прихода', 'attendances', 1),
(4, 'Формирование табеля', 'timesheets', 1),
(3, 'Согласование заявления', 'absence_requests', 1),
(5, 'Создание заявления', 'absence_requests', 4),
(7, 'Согласование заявления', 'absence_requests', 2),
(8, 'Отметка ухода', 'attendances', 15),
(9, 'Вход в систему', 'users', 9),
(10, 'Формирование табеля', 'timesheets', 5),
(1, 'Блокировка пользователя', 'users', 11);