# arrival_rate показывает сколько заявок прихдит за час
# service_rate показывает сколько заявок обслживает один канал за час
# steps задаёт число событий моделированя
# channels задаёт число каналов обслуживния
# requests хранит число заявок сейчс в системе
# completed хранит число уже обслуженных заявк
# state_times хранит время в кажом состоянии
# event_rate хранит общую частоту событй
# total_time хранит общее время наблюденя
# throughput показывает сколько заявок обслужно за час
# state это число заявок в текуей строке
# probability это доля времени в даном состоянии
# average_busy это среднее число занятых канлов
# average_queue это среднее число ожидающих заявк

from random import expovariate, random, seed

arrival_rate = 40
service_rate = 2
steps = 100000

for channels in (2, 1):
    seed(18)
    requests = completed = 0
    state_times = [0] * (steps + 1)  # сколько часов в системе бло заданное число заявок

    for _ in range(steps):  # разыгрываем по одному событию з шаг
        event_rate = arrival_rate + min(requests, channels) * service_rate  # общая частота приходов и уходв
        state_times[requests] += expovariate(event_rate)  # случайное время до следующего событя

        if random() < arrival_rate / event_rate:  # с заданной вероятностью приходит заявк
            requests += 1  # добавляем заявку
        else:  # иначе обслуживание одной заявки закончлось
            requests -= 1  # убираем заявку из системы
            completed += 1  # считаем завершённое обслуживание

    total_time = sum(state_times)  # общее время наблюдения в часх
    throughput = completed / total_time  # сколько заявок обслужено за чс
    average_busy = average_queue = 0  # среднее число занятых каналов и длину очереди посчитаем ниж

    print("\nКаналов:", channels)
    print("Заявок  Вероятность")  # заголовок таблицы состояний

    for state in range(len(state_times)):  # перебираем числа заявок
        if state_times[state] > 0:  # показываем состояния которые встретились
            probability = state_times[state] / total_time  # доля времени в этом состояии
            average_busy += min(state, channels) * probability  # учитываем занятые каналы
            average_queue += max(0, state - channels) * probability  # учитываем заявки в очереди
            print(state, round(probability, 6))  # выводим число заявок и ег вероятность

    print("Вероятность отказа: 0")  # место в очереди есть всегд
    print("Коэффициент простоя:", round(state_times[0] / total_time, 4))  # доля времени без заявок
    print("Коэффициент загрузки:", round(average_busy / channels, 4))  # средняя доля занятых каналов
    print("Пропускная способность:", round(throughput, 4))  # обслужено заявок за час
    print("Заявок в системе в среднем:", round(average_busy + average_queue, 4))  # в очереди и на обслужвании
    print("Длина очереди в среднем:", round(average_queue, 4))  # заявки которые ждут
    print("Занятых каналов в среднем:", round(average_busy, 4))  # заявки на обслуживании

    if arrival_rate < channels * service_rate and throughput > 0:
        print("Время в системе, мин:", round(60 * (average_busy + average_queue) / throughput, 2))  # всё время заявки
        print("Время в очереди, мин:", round(60 * average_queue / throughput, 2))  # только ожидание
    else:  # для среднего времени нужна усточивая работа и завершённые заявки
        print("Среднее время по закону Литтла для этого прогона не оценено.")  # сообщение о режиме

    print("--------------------------------------")
    print("Число каналов:", channels)
    print("--------------------------------------")