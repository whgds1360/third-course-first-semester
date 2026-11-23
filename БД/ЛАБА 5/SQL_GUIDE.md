# Шпаргалка по SQL для ЛР № 5

## 1. Простая выборка

```sql
SELECT airport_code, airport_name, city
FROM airports
WHERE city = 'Москва'
ORDER BY airport_name;
```

| Конструкция | Что делает |
|---|---|
| `SELECT` | Выбирает столбцы для вывода. `SELECT *` выводит все столбцы. |
| `FROM` | Указывает таблицу, из которой берём строки. |
| `WHERE` | Оставляет строки, для которых условие истинно. |
| `AS` | Даёт псевдоним. Например, `airports AS a` позволяет писать `a.city`. |
| `ORDER BY` | Сортирует результат. `ASC` — по возрастанию, `DESC` — по убыванию. По умолчанию используется `ASC`. |
| `LIMIT 5` | Оставляет до пяти строк результата. |
| `OFFSET 5` | Пропускает первые пять строк. С `ORDER BY price DESC LIMIT 5 OFFSET 5` получим строки с шестой по десятую по цене. |

### Условия в WHERE

| Конструкция | Пример и смысл |
|---|---|
| `=`, `>`, `<`, `>=`, `<=`, `<>` | `price > 20000` означает «цена строго выше 20 000». `<>` означает «не равно». |
| `AND`, `OR`, `NOT` | `AND` требует выполнения обоих условий, `OR` — хотя бы одного, `NOT` меняет результат условия на противоположный. Скобками можно явно задать порядок. |
| `IN` | `status IN ('Scheduled', 'On Time')` проверяет, входит ли статус в список. `NOT IN` проверяет, что значение вне списка. |
| `BETWEEN` | `price BETWEEN 10000 AND 20000` включает обе границы. |
| `LIKE` | `passenger_name LIKE 'И%'` ищет строки на «И». `%` заменяет любое число символов, `_` — ровно один символ. |
| `IS NULL` | `boarding_time IS NULL` проверяет, отсутствует ли значение. Для заполненного значения используйте `IS NOT NULL`. |

Например, пять самых дорогих перелётов:

```sql
SELECT *
FROM segments
ORDER BY price DESC
LIMIT 5;
```

## 2. DISTINCT, агрегаты, GROUP BY и HAVING

- `SELECT DISTINCT fare_conditions FROM segments` выводит каждый класс один раз.
- `SELECT DISTINCT city, country FROM airports` удаляет повторы **целой пары** «город + страна».
- `COUNT(*)` считает строки, `COUNT(столбец)` — строки с заполненным значением, `COUNT(DISTINCT столбец)` — разные заполненные значения.
- `SUM(price)` складывает цены, `AVG(price)` вычисляет среднюю, `MIN(price)` и `MAX(price)` ищут крайние значения. Эти функции пропускают `NULL`.

### Как написать GROUP BY

Задача: найти среднюю цену **по каждому классу**. Поле после слов «по каждому» подсказывает, по чему группировать.

```sql
SELECT fare_conditions, AVG(price) AS avg_price
FROM segments
GROUP BY fare_conditions;
```

Допустим, в Economy цены 10 000 и 14 000, а в Business — 50 000 и 60 000. `GROUP BY` собирает две группы, затем `AVG` выдаёт 12 000 и 55 000. В результате по одной строке на класс. Если нужно группировать по направлению, используйте оба города: `GROUP BY dep.city, arr.city`.

В простом запросе со сгруппированными данными каждый выводимый столбец добавляйте в `GROUP BY` или используйте внутри агрегата. Например, из группы с двумя ценами можно вывести их среднюю `AVG(price)`.

### Когда нужен HAVING

```sql
SELECT fare_conditions, AVG(price) AS avg_price
FROM segments
GROUP BY fare_conditions
HAVING AVG(price) > 15000;
```

На примере выше останется Business. `WHERE price > 15000` отобрал бы **отдельные перелёты** до расчёта. `HAVING AVG(price) > 15000` проверяет **среднюю цену класса** после расчёта. В `HAVING` пишите `AVG(price)`, в `ORDER BY` можно написать псевдоним `avg_price`.

Порядок чтения запроса: `FROM / JOIN` → `WHERE` → `GROUP BY` → `HAVING` → `SELECT / DISTINCT` → `ORDER BY` → `LIMIT / OFFSET`.

## 3. JOIN подробно

`JOIN` ставит рядом строки двух таблиц. В ЛР перелёт хранится в `segments`, а статус рейса — в `flights`. У обеих таблиц есть `flight_id`, поэтому статус можно присоединить по этому полю.

### Две таблицы для тренировки

Выполните этот блок один раз в редакторе SQL. Временные таблицы доступны в той же сессии.

```sql
CREATE TEMP TABLE demo_a (id integer, city text);
CREATE TEMP TABLE demo_b (id integer, route text);

INSERT INTO demo_a VALUES (1, 'Москва'), (2, 'Казань');
INSERT INTO demo_b VALUES (1, 'R1'), (1, 'R2'), (3, 'R3');
```

Ключ `1` слева совпадает с **двумя** строками справа. У ключа `2` совпадения справа нет, у ключа `3` совпадения слева нет.

### INNER JOIN — совпадения

```sql
SELECT a.id AS left_id, b.id AS right_id, a.city, b.route
FROM demo_a AS a
INNER JOIN demo_b AS b ON a.id = b.id;
```

Результат по ключам: `(1, 1)` и `(1, 1)`. Это строки «Москва, R1» и «Москва, R2». `JOIN` без уточнения означает `INNER JOIN`. Пример из ЛР — получить статус для каждого перелёта.

### LEFT JOIN — вся левая таблица

```sql
SELECT a.id AS left_id, b.id AS right_id, a.city, b.route
FROM demo_a AS a
LEFT JOIN demo_b AS b ON a.id = b.id;
```

Результат: `(1, 1)`, `(1, 1)`, `(2, NULL)`. Казань сохраняется, столбцы маршрута пустые. Подходит, когда нужно оставить все строки первой таблицы.

### RIGHT JOIN — вся правая таблица

```sql
SELECT a.id AS left_id, b.id AS right_id, a.city, b.route
FROM demo_a AS a
RIGHT JOIN demo_b AS b ON a.id = b.id;
```

Результат: `(1, 1)`, `(1, 1)`, `(NULL, 3)`. Маршрут R3 сохраняется, столбцы города пустые. Тот же набор пар даёт `demo_b AS b LEFT JOIN demo_a AS a ON b.id = a.id`.

### FULL JOIN — обе таблицы

```sql
SELECT a.id AS left_id, b.id AS right_id, a.city, b.route
FROM demo_a AS a
FULL JOIN demo_b AS b ON a.id = b.id;
```

Результат: `(1, 1)`, `(1, 1)`, `(2, NULL)`, `(NULL, 3)`. Подходит, если нужно увидеть и совпадения, и пропуски с обеих сторон. Названия `LEFT OUTER JOIN`, `RIGHT OUTER JOIN`, `FULL OUTER JOIN` равнозначны коротким вариантам.

### CROSS JOIN — все сочетания

```sql
SELECT a.city, b.route
FROM demo_a AS a
CROSS JOIN demo_b AS b;
```

Получится 6 строк: каждый из двух городов соединяется с каждым из трёх маршрутов. Условие `ON` здесь отсутствует. Например, так можно составить все пары «модель самолёта + аэропорт».

### NATURAL JOIN — общие столбцы выбирает PostgreSQL

```sql
SELECT *
FROM demo_a
NATURAL JOIN demo_b;
```

В примере общий столбец один, `id`. Получатся строки `(1, 'Москва', 'R1')` и `(1, 'Москва', 'R2')`. Добавление ещё одного одноимённого столбца изменит условие сравнения. Если общих имён нет, обычный `NATURAL JOIN` даёт все пары. Также существуют `NATURAL LEFT JOIN`, `NATURAL RIGHT JOIN` и `NATURAL FULL JOIN`.

### ON и USING

```sql
SELECT s.ticket_no, s.flight_id, f.status
FROM segments AS s
JOIN flights AS f ON s.flight_id = f.flight_id;
```

Условие выше можно сократить до `JOIN flights AS f USING (flight_id)`, потому что имя `flight_id` одинаковое в двух таблицах. При `SELECT *` общий столбец выводится один раз.

`USING (ticket_no, flight_id)` требует совпадения обоих полей. Для связи рейса с маршрутом в ЛР нужно `USING (route_no, validity)`, чтобы найти маршрут именно в нужном периоде. Когда имена разные, используйте `ON`: `dep.airport_code = r.departure_airport`.

### Как найти перелёты без посадочного талона

```sql
SELECT s.ticket_no, s.flight_id
FROM segments AS s
LEFT JOIN boarding_passes AS b USING (ticket_no, flight_id)
WHERE b.ticket_no IS NULL;
```

Левая таблица сохраняет каждый перелёт. При отсутствии талона в полях `b` будет `NULL`. Проверяется именно `b.ticket_no`: у существующего талона этот столбец заполнен.

### Где ставить условие ON, а где WHERE

Посчитаем бизнес-перелёты для **всех** рейсов, включая рейсы с нулём:

```sql
SELECT f.flight_id, COUNT(s.ticket_no) AS business_count
FROM flights AS f
LEFT JOIN segments AS s
    ON f.flight_id = s.flight_id AND s.fare_conditions = 'Business'
GROUP BY f.flight_id;
```

Фильтр в `ON` определяет, какие строки справа присоединять. Если совпадений нет, `COUNT(s.ticket_no)` вернёт 0, потому что поле справа пустое. `COUNT(*)` в этом случае вернёт 1, поскольку строка с рейсом остаётся. Фильтр по классу в `WHERE` обработает уже соединённый результат и уберёт рейсы с пустым классом.

### Почему airports присоединяется дважды

```sql
SELECT dep.city, arr.city, COUNT(*) AS sold
FROM segments AS s
JOIN flights AS f USING (flight_id)
JOIN routes AS r USING (route_no, validity)
JOIN airports AS dep ON dep.airport_code = r.departure_airport
JOIN airports AS arr ON arr.airport_code = r.arrival_airport
GROUP BY dep.city, arr.city;
```

`dep` нужен для города вылета, `arr` — для города прибытия. Сначала собираем строки с двумя городами, затем считаем перелёты для каждой пары городов.

## 4. Дата и время

| Конструкция | Пример и смысл |
|---|---|
| `date`, `time`, `timestamp`, `interval` | Дата, время суток, дата с временем, длительность соответственно. |
| `NOW()` | Текущие дата и время. `NOW()::date` возвращает только дату. |
| `NOW() - INTERVAL '7 days'` | Момент семь дней назад. В ЛР служит нижней границей для недавних бронирований. |
| `actual_departure - scheduled_departure` | Длительность задержки. Вычитание двух дат типа `date` возвращает число дней. |
| `EXTRACT(isodow FROM scheduled_departure)` | Номер дня недели от 1 (понедельник) до 7 (воскресенье). |
| `date_trunc('month', scheduled_departure)` | Приводит время к началу месяца. Для начала дня используется `'day'`. |
| `date_part('year', scheduled_departure)` | Извлекает номер года, как `EXTRACT(year FROM scheduled_departure)`. |

Чтобы взять весь ноябрь, включая вечер 30 ноября:

```sql
WHERE book_date >= '2026-11-01' AND book_date < '2026-12-01'
```

В PostgreSQL `'today'::date`, `'yesterday'::date` и `'tomorrow'::date` дают дату сегодня, вчера и завтра.

## 5. Создание и заполнение таблиц

| Конструкция | Что делает |
|---|---|
| `CREATE TABLE` | Создаёт таблицу. В скобках перечисляются столбцы, типы и ограничения. |
| `PRIMARY KEY` | Однозначно определяет строку. В `segments` ключ состоит из номера билета и рейса. |
| `FOREIGN KEY ... REFERENCES` | Проверяет, что указанная строка есть в связанной таблице. Сначала создают и заполняют родительскую таблицу. |
| `NOT NULL` | Требует указать значение. |
| `UNIQUE` | Запрещает повторы указанного значения или комбинации столбцов. |
| `CHECK` | Проверяет условие, например `CHECK (price >= 0)`. В кодах `~` проверяет формат по шаблону. |
| `daterange` | Период действия маршрута. В записи `[2026-11-01,2026-12-01)` первая дата входит в диапазон, последняя — вне его. Оператор `@>` проверяет, входит ли дата в период. `isempty`, `lower_inf` и `upper_inf` помогают отклонять пустые периоды и периоды без границ. |
| `smallint[]` | Массив небольших целых чисел. В `routes` хранит дни недели. `cardinality` считает элементы, `<@` проверяет, что все значения входят в список разрешённых. |
| `EXCLUDE` и `btree_gist` | Ограничение в структуре базы. Одинаковые номера маршрутов (`=`) не могут иметь пересекающиеся периоды (`&&`). |
| `INSERT INTO ... VALUES` | Добавляет строки. Порядок значений соответствует перечисленным столбцам. |
| `UPDATE ... SET ... WHERE` | Меняет значения выбранных строк. При отсутствии `WHERE` обновляются все строки. |
| `DELETE FROM ... WHERE` | Удаляет выбранные строки. При отсутствии `WHERE` удаляются все строки таблицы. |

Перед `UPDATE` или `DELETE` запустите `SELECT` с тем же `WHERE`, чтобы увидеть строки, которые будут изменены.
