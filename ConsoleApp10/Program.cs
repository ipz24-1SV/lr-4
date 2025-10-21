using System;

public interface IAid
{
    double CalculateAid();
    void PrintInfo();
}

public class DisabilityAid : IAid, IComparable<DisabilityAid>
{
    private int group;
    private const double MIN_AID = 2361; // Прожитковий мінімум 2025

    public DisabilityAid(int group)
    {
        this.group = group;
    }

    public double CalculateAid()
    {
        return group switch
        {
            1 => MIN_AID,        // 2361 грн (I група)
            2 => MIN_AID * 0.8,  // 1888.8 грн (II група)
            3 => MIN_AID * 0.6,  // 1416.6 грн (III група)
            _ => 0
        };
    }

    public void PrintInfo()
    {
        Console.WriteLine($"мін допомога={MIN_AID} група={group} допомога={CalculateAid()}");
    }

    public int CompareTo(DisabilityAid other)
    {
        return this.group.CompareTo(other.group);
    }
}

public class LargeFamilyAid : IAid, IComparable<LargeFamilyAid>
{
    private int childrenCount;
    private const double MIN_AID = 1700; // Базова допомога на дитину

    public LargeFamilyAid(int childrenCount)
    {
        this.childrenCount = childrenCount;
    }

    public double CalculateAid()
    {
        if (childrenCount <= 5)
            return 1700; // Для 3–5 дітей
        return 2100; // Для 6–8 дітей
    }

    public void PrintInfo()
    {
        Console.WriteLine($"мін допомога={MIN_AID} дітей={childrenCount} допомога={CalculateAid()}");
    }

    public int CompareTo(LargeFamilyAid other)
    {
        return this.CalculateAid().CompareTo(other.CalculateAid()); 
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Random rand = new Random();
        DisabilityAid[] disabilityAids = new DisabilityAid[3];
        LargeFamilyAid[] largeFamilyAids = new LargeFamilyAid[3];

        Console.WriteLine("---за інвалідністю---");
        for (int i = 0; i < disabilityAids.Length; i++)
        {
            int group = rand.Next(1, 4); 
            disabilityAids[i] = new DisabilityAid(group);
            disabilityAids[i].PrintInfo();
        }

        Console.WriteLine("---сортування за групою---");
        Array.Sort(disabilityAids);
        foreach (var aid in disabilityAids)
        {
            aid.PrintInfo();
        }

        Console.WriteLine();

        Console.WriteLine("---багатодітним---");
        for (int i = 0; i < largeFamilyAids.Length; i++)
        {
            int children = rand.Next(3, 9);
            largeFamilyAids[i] = new LargeFamilyAid(children);
            largeFamilyAids[i].PrintInfo();
        }

        Console.WriteLine("---сортування за допомогою---");
        Array.Sort(largeFamilyAids);
        foreach (var aid in largeFamilyAids)
        {
            aid.PrintInfo();
        }
    }
}