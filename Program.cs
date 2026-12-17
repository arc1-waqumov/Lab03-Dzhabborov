Console.WriteLine("Банковский счёт");

double balance = 1000;
Console.WriteLine($"Начальный баланс: {balance}");

balance += 500; // пополнение
Console.WriteLine($"После пополнения на 500: {balance}");

balance -= 200; // покупка
Console.WriteLine($"После покупки на 200: {balance}");

balance *= 1.05; // начисление 5% процентов
Console.WriteLine($"После начисления 5%: {balance}");

balance /= 2; // разделили счёт пополам с партнёром
Console.WriteLine($"После деления пополам: {balance}");

Console.WriteLine();
Console.WriteLine("Постфикс vs префикс");

int lessonNumber = 1;
Console.WriteLine($"lessonNumber++  выводит: {lessonNumber++}");
Console.WriteLine($"После этого lessonNumber = {lessonNumber}");

int weekNumber = 1;
Console.WriteLine($"++weekNumber  выводит: {++weekNumber}");
Console.WriteLine($"После этого weekNumber = {weekNumber}");

Console.WriteLine();
Console.WriteLine("Практическая ловушка");

int attempts = 0;
Console.WriteLine($"Попытка №{++attempts}");
Console.WriteLine($"Попытка №{++attempts}");
Console.WriteLine($"Всего попыток: {attempts}");

Console.WriteLine();
Console.WriteLine("Операторы сравнения");

double myGrade = 4.6;
double passingGrade = 4.0;
int myAge = 20;
int votingAge = 18;

bool isPassing = myGrade >= passingGrade;
bool isExactAge = myAge == votingAge;
bool canVote = myAge >= votingAge;
bool isNotFailing = myGrade != 2.0;

Console.WriteLine($"Балл {myGrade} >= {passingGrade}: {isPassing}");
Console.WriteLine($"Возраст {myAge} == {votingAge}: {isExactAge}");
Console.WriteLine($"Возраст {myAge} >= {votingAge} (может голосовать): {canVote}");
Console.WriteLine($"Балл {myGrade} != 2.0 (не двойка): {isNotFailing}");

Console.WriteLine();
Console.WriteLine("Логические операторы");

bool hasPassingGrade = true;
bool hasAttendance = false;
bool hasDebt = true;

bool canGetScholarship = hasPassingGrade && hasAttendance;
bool canRetakeExam = hasPassingGrade || hasAttendance;
bool isDebtFree = !hasDebt;
Console.WriteLine($"Может получить стипендию (оценка И посещаемость): {canGetScholarship}");
Console.WriteLine($"Может пересдать (оценка ИЛИ посещаемость): {canRetakeExam}");
Console.WriteLine($"Нет долгов: {isDebtFree}");

Console.WriteLine();
Console.WriteLine("Короткое замыкание");

bool CheckAndPrint(string label, bool value)
{
    Console.WriteLine($"   Вычисляется: {label}");
    return value;
}

Console.WriteLine("Проверяем && (первый операнд false):");
bool resultAnd = CheckAndPrint("A", false) && CheckAndPrint("B", true);
Console.WriteLine($"Результат: {resultAnd}");

Console.WriteLine();
Console.WriteLine("Проверяем || (первый операнд true):");
bool resultOr = CheckAndPrint("C", true) || CheckAndPrint("D", false);
Console.WriteLine($"Результат: {resultOr}");

Console.WriteLine();
Console.WriteLine("Приоритет операций");

int resultNoParens = 2 + 3 * 4;
int resultWithParens = (2 + 3) * 4;
Console.WriteLine($"2 + 3 * 4        = {resultNoParens}");
Console.WriteLine($"(2 + 3) * 4      = {resultWithParens}");

bool logicResult = 5 > 3 && 2 < 4 || false;
bool logicResultParens = (5 > 3 && 2 < 4) || false;
Console.WriteLine($"5>3 && 2<4 || false     = {logicResult}");
Console.WriteLine($"(5>3 && 2<4) || false   = {logicResultParens}");

Console.WriteLine();
Console.WriteLine("Приёмная комиссия");

Console.Write("Введите средний балл аттестата: ");
double averageGrade = double.Parse(Console.ReadLine());

Console.Write("Введите баллы за экзамен (0-100): ");
int examScore = int.Parse(Console.ReadLine());

Console.Write("Есть льгота? (1 - да, 0 - нет): ");
int benefitInput = int.Parse(Console.ReadLine());
bool hasBenefit = (benefitInput == 1);

// TODO 1: hasGoodCertificate = true, если averageGrade >= 4.0
bool hasGoodCertificate = averageGrade >= 4.0;

// TODO 2: hasGoodExam = true, если examScore >= 60
bool hasGoodExam = examScore >= 60;

// TODO 3: isEligibleByRules = true, если
// (hasGoodCertificate И hasGoodExam) ИЛИ hasBenefit
bool isEligibleByRules = (hasGoodCertificate && hasGoodExam) || hasBenefit;

// TODO 4: итоговый балл = средний балл * 10, а затем прибавьте баллы
// экзамена. Используйте составной оператор += для второго шага
double totalScore = averageGrade * 10;
totalScore += examScore;
Console.WriteLine();
Console.WriteLine("Результат");
Console.WriteLine($"Хороший аттестат (>= 4.0): {hasGoodCertificate}");
Console.WriteLine($"Хороший экзамен (>= 60): {hasGoodExam}");
Console.WriteLine($"Льгота: {hasBenefit}");
Console.WriteLine($"Проходит по правилам: {isEligibleByRules}");
Console.WriteLine($"Итоговый балл: {totalScore}");

// Задание 1. Чётное или нечётное — без if

Console.WriteLine();
Console.WriteLine("Задание 1: чётное или нечётное");

Console.Write("Введите целое число: ");
int number = int.Parse(Console.ReadLine());

bool isEven = number % 2 == 0;
Console.WriteLine($"Число {number} чётное: {isEven}");

// Задание 2. Инкремент в выражении

Console.WriteLine();
Console.WriteLine("Задание 2: инкремент в выражениях");

// Место 1: постфиксный инкремент в выражении.
// x++ сначала отдаёт СТАРОЕ значение (5), и только потом увеличивает x до 6.
int x = 5;
int a = x++ * 10;
Console.WriteLine($"x = {x}, a = {a}"); // x = 6, a = 50 (умножалось старое значение 5)

// Место 2: префиксный инкремент в выражении.
// ++x сначала увеличивает x до 11, и в выражение попадает уже НОВОЕ значение (11).
x = 10;
int b = ++x * 10;
Console.WriteLine($"x = {x}, b = {b}"); // x = 11, b = 110 (умножалось уже новое значение 11)

// Место 3: постфиксный инкремент в сравнении с интерполяцией.
// В строке {n++} выводится старое значение (1), а к следующей строке n уже равно 2.
int n = 1;
Console.WriteLine($"Первый вывод: {n++}");
Console.WriteLine($"Второй вывод: {n}"); // n = 2, хотя в предыдущей строке печаталась 1

// Задание 3. Калькулятор скидки с несколькими условиями

Console.WriteLine();
Console.WriteLine("Задание 3: калькулятор скидки");

Console.Write("Введите сумму покупки: ");
double purchaseAmount = double.Parse(Console.ReadLine());

Console.Write("Есть карта постоянного клиента? (1 - да, 0 - нет): ");
int cardInput = int.Parse(Console.ReadLine());
bool hasLoyaltyCard = (cardInput == 1);

Console.Write("Введите количество товаров в чеке: ");
int itemCount = int.Parse(Console.ReadLine());

// Промежуточные условия
bool bigPurchase = purchaseAmount >= 3000;      // сумма покупки >= 3000
bool manyItems = itemCount >= 3;                // товаров в чеке >= 3

// Итог: (большая покупка И много товаров) ИЛИ есть карта
bool eligibleForDiscount = (bigPurchase && manyItems) || hasLoyaltyCard;

Console.WriteLine();
Console.WriteLine("Результат");
Console.WriteLine($"Сумма >= 3000: {bigPurchase}");
Console.WriteLine($"Товаров >= 3: {manyItems}");
Console.WriteLine($"Есть карта постоянного клиента: {hasLoyaltyCard}");
Console.WriteLine($"Скидка положена: {eligibleForDiscount}");
