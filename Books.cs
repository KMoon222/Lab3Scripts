using UnityEngine;

public class Books : MonoBehaviour
{

    public float X;
    public int Y;
    private float ship;
    private float cost;
    private float profit;


    // Calculate shipping, $3 for one and $0.75 for each following 
    float CalculateShipping(int Y)
    {

        ship = 3 + 0.75f * (Y - 1);
        return ship;
    }

    // Calculate cost, bookstore gets a 40% discount, times amount of books, plus shipping
    float CalculateCost(float X, int Y, float ship)
    {
        float cost = Y * (X * (0.6f)) + ship;
        return cost;
    }

    // Calculate profit, which is the total price of all books sold minus the cost of purchase
    float CalculateProfit(float X, int Y, float cost)
    {
        float profit = (X * Y) - cost;
        return profit;
    }

 


    void Start()
    {

        ship = CalculateShipping(Y);
        cost = CalculateCost(X, Y, ship);
        profit = CalculateProfit(X, Y, cost);

        Debug.Log("The cost of buying " + Y + " books at $" + X + " is $" + cost + ", and the profit is $" + profit + ".");


    }

}