-- Запуск через psql от администратора в отдельном учебном экземпляре.
\set ON_ERROR_STOP on
CREATE DATABASE library_lab;
\connect library_lab

BEGIN;
CREATE TABLE readers (
 reader_id INTEGER PRIMARY KEY,
 full_name TEXT NOT NULL,
 phone TEXT,
 group_name TEXT
);
CREATE TABLE books (
 book_id INTEGER PRIMARY KEY,
 title TEXT NOT NULL,
 author TEXT
);
CREATE TABLE loans (
 loan_id INTEGER PRIMARY KEY,
 reader_id INTEGER NOT NULL REFERENCES readers(reader_id),
 book_id INTEGER NOT NULL REFERENCES books(book_id),
 issue_date DATE NOT NULL,
 return_date DATE,
 CONSTRAINT loan_dates CHECK (return_date >= issue_date)
);
INSERT INTO readers VALUES
 (1,'Иванов Иван','+79000000001','ИСПк-303'),
 (2,'Петрова Анна','+79000000002','ИСПк-303'),
 (3,'Сидоров Петр','+79000000003','ИСПк-302'),
 (4,'Козлова Мария','+79000000004','ИСПк-301'),
 (5,'Орлов Максим','+79000000005','ИСПк-303'),
 (6,'Смирнова Елена','+79000000006','ИСПк-302');
INSERT INTO books VALUES
 (1,'Мастер и Маргарита','М. Булгаков'),
 (2,'Капитанская дочка','А. Пушкин'),
 (3,'Война и мир','Л. Толстой'),
 (4,'Преступление и наказание','Ф. Достоевский'),
 (5,'Отцы и дети','И. Тургенев'),
 (6,'Герой нашего времени','М. Лермонтов');
INSERT INTO loans VALUES
 (1,1,1,'2026-09-02','2026-09-16'),
 (2,2,2,'2026-09-03',NULL),
 (3,3,3,'2026-09-04','2026-09-18'),
 (4,4,4,'2026-09-05',NULL),
 (5,5,5,'2026-09-06','2026-09-20'),
 (6,6,6,'2026-09-07',NULL);
COMMIT;

SELECT 'readers' AS table_name, count(*) FROM readers
UNION ALL SELECT 'books', count(*) FROM books
UNION ALL SELECT 'loans', count(*) FROM loans;
