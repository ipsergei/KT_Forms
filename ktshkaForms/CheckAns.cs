namespace ktshkaForms
{
public class CheckAns
{
public int correctAnswers = 0;
public void CheckAnsQuestion1(string answer1)
{
    if (answer1 == "C#") correctAnswers++;
}

public void CheckAnsQuestion2(string answer2)
{
    if (answer2 == "Верный ответ") correctAnswers++;
}

public void CheckAnsQuestion3(string answer3)
{
    if (answer3 == "dotnet new winforms -o") correctAnswers++;
}

public string Result()
{
    return $"Вы ответили на правильно на {correctAnswers} из 3 вопросов";
}
}   
}