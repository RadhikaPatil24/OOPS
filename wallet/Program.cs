using wallet;

internal class Program
{
    private static void Main(string[] args)
    {
        Wallet myWallet = new Wallet();

        myWallet.AddMoney(2000);      // add ₹2000
        myWallet.Pay(1500);           // pay ₹1500 → ok
        myWallet.Pay(700);            // pay ₹700 → insufficient
        myWallet.AddMoney(-100);      // invalid
        myWallet.AddMoney(200000);    // invalid
        myWallet.Pay(-50);
    }
}