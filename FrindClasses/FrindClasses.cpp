#include <iostream>

using namespace std;

class clsPerson
{
private:
    int _ID = 10;
    string _FirstName;
    string _LastName;
    string _Email;
    string _Phone;

public:
    int y = 30;
    int ID()
    {
        return _ID;
    }

    void setFirstName(string FirstName)
    {
        _FirstName = FirstName;
    }
    string FirstName()
    {
        return _FirstName;
    }

    void setLastName(string LastName)
    {
        _LastName = LastName;
    }
    string LastName()
    {
        return _LastName;
    }

    void setEmail(string Email)
    {
        _Email = Email;
    }
    string Email()
    {
        return _Email;
    }

    void setPhone(string Phone)
    {
        _Phone = Phone;
    }
    string Phone()
    {
        return _Phone;
    }

    string FullName()
    {
        return _FirstName + " " + _LastName;
    }

    void Print()
    {
        cout << "Info\n";
        cout << "\n-------------------\n";
        cout << "ID        : " << _ID << endl;
        cout << "First Name: " << _FirstName << endl;
        cout << "Last Name : " << _LastName << endl;
        cout << "Full Name : " << FullName() << endl;
        cout << "Email     : " << _Email << endl;
        cout << "Phone     : " << _Phone << endl;
        cout << "-------------------\n";
    }

    void SendEmail(string Subject, string body)
    {
        cout << "\nThe Folloing Massage Sent Successfully to Email : " << _Email;
        cout << "\nSubject : " << Subject;
        cout << "\nbody : " << body;
    }

    void SendSMS(string TextMassage)
    {
        cout << "\nThe Folloing SMS Sent Successfully to Phone : " << _Phone;
        cout << "\n" << TextMassage;
    }

    /*~clsPerson()
    {
        cout << "\n\nHi I'm Destructer !";
    }*/

    friend class clsEmployee;   // Friend Class

    friend int Sum(clsPerson Person); // Friend Function
    //friend int MySum(clsPerson Person); // Friend Function
        
};

class clsEmployee
{
public:
    void Print(clsPerson Person)
    {
        cout << "\nValue Of Var 1 = " << Person._LastName;
        cout << "\nValue Of Var 2 = " << Person.Email();
    }
};

int Sum(clsPerson Person)
{
    return Person._ID + Person._ID;
}
//
//int MySum(clsPerson Person)
//{
//    return Person._ID + Person._ID;
//}

int main()
{
    clsPerson Person;

    cout << Sum(Person);

    return 0;
}
