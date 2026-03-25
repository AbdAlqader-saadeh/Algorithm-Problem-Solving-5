#include <iostream>

using namespace std;

struct stPerson
{
    string firstName;
    string _LastName;
};

class clsEmployee
{
private :
    int variable1;

    int function1()
    {
        return 30;
    }

protected :
    int variable2;

    int function2()
    {
        return 50;
    }
public :

    string _FirstName;
    string _LastName;

    string FullName()
    {
        return _FirstName + " " + _LastName;
    }
    int Function3()
    {
        return function1() * function2() * variable2 * variable1;
    }
};
int main()
{
    clsEmployee Person1;

    Person1._FirstName = "AbdAlqader";
    Person1._LastName = "Saadeh";

    cout << Person1.FullName() << endl;
    
    cout << Person1.Function3();
    string s1;

    
   
}
