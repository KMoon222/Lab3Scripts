using UnityEngine;

public class Dollars : MonoBehaviour
{

    public int amount;
    private int bill;
    private int numBills;
    private int C;
    private int L;
    private int T;
    private int X;
    private int V;
    private int I;


    // Function that takes in the given amount and what bill, and returns the number of that bill
    int CalculateBills(int amount, int bill)
    {
        numBills = amount / bill;
        return numBills;
    }

    // Function that calculates the remaining amount after the given bill has been taken out 
    int CalculateAmount(int amount, int bill)
    {
        amount = amount % bill;
        return amount;
    }



    void Start()
    {

        // Run each function for each bill, starting with the biggest and going down
        C = CalculateBills(amount, 100);
        amount = CalculateAmount(amount, 100);
        L = CalculateBills(amount, 50);
        amount = CalculateAmount(amount, 50);
        T = CalculateBills(amount, 20);
        amount = CalculateAmount(amount, 20);
        X = CalculateBills(amount, 10);
        amount = CalculateAmount(amount, 10);
        V = CalculateBills(amount, 5);
        amount = CalculateAmount(amount, 5);
        I = CalculateBills(amount, 1);
        amount = CalculateAmount(amount, 1);

        // Print statement of how many of each bill 
        // Print statement of how many of each bill 
        Debug.Log("You will receive " + C + " hundreds, " + L + " fifties, " + T + " twenties, " + X + " tens, " + V + " fives, and " + I + " ones.");

    }


}
