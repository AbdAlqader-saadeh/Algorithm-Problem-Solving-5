#include <iostream>

using namespace std;

class clsAdress
{
private:
    string _AddressLine1;
    string _AddressLine2;
    string _POBox;
    string _ZipCode;

public:

    // Constructer , it should Fill that after difinition Object
    // Main Constructer
    clsAdress(string AddressLine1, string AddressLine2, string POBox, string ZipCode)
    {
        _AddressLine1 = AddressLine1;
        _AddressLine2 = AddressLine2;
        _POBox = POBox;
        _ZipCode = ZipCode;
    }

    // Copy Constructer
    clsAdress(clsAdress & OldAddress)
    {
        _AddressLine1 = OldAddress.AddressLine1();
        _AddressLine2 = OldAddress.AddressLine2();
        _POBox = OldAddress.POBox();
        _ZipCode = OldAddress.ZipCode();
    }

    void setAddressLine1(string AddressLine1)
    {
        _AddressLine1 = AddressLine1;
    }
    string AddressLine1()
    {
        return _AddressLine1;
    }
    void setAddressLine2(string AddressLine2)
    {
        _AddressLine2 = AddressLine2;
    }
    string AddressLine2()
    {
        return _AddressLine2;
    }

    void set_POBox(string POBox)
    {
        _POBox = POBox;
    }
    string POBox()
    {
        return _POBox;
    }

    void setZipCode(string ZipCode)
    {
        _ZipCode = ZipCode;
    }
    string ZipCode()
    {
        return _ZipCode;
    }

    void Print()
    {
        cout << "\nAddress Info ";
        cout << "\n-------------------\n";
        cout << "Addrss Line 1   : " << _AddressLine1;
        cout << "\nAddrss Line 2 : " << _AddressLine2;
        cout << "\nPO Box        : " << _POBox;
        cout << "\nZip Code      : " << _ZipCode;
    }
};


class clsPerson
{
    string FirstName;
public:

    clsPerson()
    {
        FirstName = "rami jamal";
        cout << "\nHi Iam Consturcter";
    }
    ~clsPerson()
    {
        cout << "\nHi Iam Dessturcter";
    }
};

void Fun1()
{
    clsPerson Person;
}
void Fun2()
{
    clsPerson *Person = new clsPerson;
    // you should using delete for destructer
    delete Person;
}
int main()
{
    clsAdress Address("jordan street", "00skdfj", "a;lksdjf" , "a;lksdf");
    Address.Print();

    // Copy Constructer By Userc
    /*clsAdress Address2(Address);
    Address2.Print();*/
    // Copy Constructer By Compiler
    clsAdress Address2 = Address;
    Address2.Print();

    Fun1();
    Fun2();
}

