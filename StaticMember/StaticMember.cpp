#include <iostream>

using namespace std;

class clsA
{

public:
    int Var;
    static int Counter;

    clsA()
    {
        Counter++;
    }

    void Print()
    {
        cout << "\nVar   = " << Var << endl;
        cout << "Counter   = " << Counter << endl;
    }
    
    // static methods you can call it by class level or object level
    static int fuc1()
    {
        return 20;
    }
    // non - static method you can call it just object level
    int fuc2()
    {
        return 30;
    }
};
//static variable initialisation outside the class
int clsA::Counter = 0;

int main()
{
    clsA A1, A2, A3;

    A1.Var = 10;
    A2.Var = 20;
    A3.Var = 30;

    A1.Print();

    cout << "\nafter chaning the static member counter in one object:\n";
    A1.Counter = 400;
    A1.Print();
    A2.Print();
    A3.Print();

    // static Method Calling By Class
    cout << clsA::fuc1() << endl;

    // Not static Method Can't Calling By Class
    //cout << clsA::fuc2() << endl;
}

