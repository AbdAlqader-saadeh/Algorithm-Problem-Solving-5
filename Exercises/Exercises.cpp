#include <iostream>

using namespace std;

class clsPerson
{
private :
    int _ID;
    string _FirstName;
    string _LastName;
    string _Email;
    string _Phone;

public :
    clsPerson(int ID , string FirstName , string LastName ,string Email , string Phone )
    {
        _ID = ID;
        _FirstName = FirstName;
        _LastName = LastName;
        _Email = Email;
        _Phone = Phone;
    }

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

    ~clsPerson()
    {
        cout << "\n\nHi I'm Destructer !";
    }
};

int main()
{
    clsPerson Person1(10  , "Ali" , "Jamal" , "alijamal@gmail.com" , "07888877");

    Person1.Print();

    Person1.SendEmail("Hi", "How Are You");
    Person1.SendSMS("How Are You");

    return 0;
}
