№1

a: метод должен принимать два int и возвращать void: void Method1(int oldScore, int newScore)

b: ?.Invoke вызывает делегат только если он не null. Без подписчиков ScoreChanged(old, score) вызовет NullReferenceException.

c: public-поле может вызвать или заменить любой внешний код. Ключевое слово event разрешает извне только подписку (+=) и отписку (-=); вызвать событие может сам ScoreManager.


№2

Action<string> notifyPlayer;
тк метод принимает string и возвращает void

Func<int, float, int> calculateDamage;
тк метод принимает int и float и возвращает int (последний тип в Func — тип результата)

Predicate<Enemy> isEnemyAlive;
тк метод принимает Enemy и возвращает bool (можно использовать и Func<Enemy, bool>)


№3

a:
Лог: подобран Меч
Звук: подбирание Меч

b: тогда не будет подписчиков и будет null

c: да, если сохранить лямбду в переменной и отписать тот же экземпляр делегата:

Action<string> handler = item => Console.WriteLine(item);
onItemPicked += handler;
onItemPicked -= handler;

Новая лямбда с таким же текстом обычно не совпадёт с ранее подписанным обработчиком.
