[System.Serializable]
public class GameDate
{
    public int day = 1;
    public int month = 1;
    public int year = 1066;

    int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

    public void NextDay()
    {
        day++;

        if (day > daysInMonth[month - 1])
        {
            day = 1;
            month++;
        }

        if (month > 12)
        {
            month = 1;
            year++;
        }
    }

    public override string ToString()
    {
        return day + "/" + month + "/" + year;
    }
}
