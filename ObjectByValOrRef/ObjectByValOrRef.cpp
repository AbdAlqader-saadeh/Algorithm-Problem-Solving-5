#include <iostream>

using namespace std;

class clsProduct
{
public:
    int Quantity = 100;

    void Print()
    {
        cout << "\nCurrent stock quantity: " << Quantity << " units\n";
    }
};

void SellProduct(clsProduct& Product, int Amount)
{
    if (Product.Quantity >= Amount)
    {
        Product.Quantity -= Amount;
        cout << "\nSale processed successfully. Remaining stock: " << Product.Quantity << " units\n";
    }
    else
    {
        cout << "\nError: Insufficient stock to fulfill the request\n";
    }
}

void RestockProduct(clsProduct& Product, int Amount)
{
    Product.Quantity += Amount;
    cout << "\nNew shipment added. Current stock quantity: " << Product.Quantity << " units\n";
}

int main()
{
    clsProduct Product;
    Product.Print();

    SellProduct(Product, 20);
    RestockProduct(Product, 70);
    Product.Print();

    cout << "\nProgram ended. Thank you for using the inventory management system.\n";

    system("pause>0");
    return 0;
}
