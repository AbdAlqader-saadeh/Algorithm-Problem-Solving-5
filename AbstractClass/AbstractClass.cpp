#include <iostream>

using namespace std;

class clsHuman
{
    virtual void Hurt(string HumanName, short HumanAge) = 0;
    virtual void Calling(string HumanName) = 0;
    virtual void Running() =  0;
};

class clsPerson : public clsHuman
{
private:
    int _ID;
    string _FirstName;
    string _LastName;
    string _Email;
    string _Phone;

public:
    // Defult Consturcter For Inheritance
    clsPerson()
    {

    }
    void Hurt(string HumanName, short HumanAge)
    {

    };
    void Calling(string HumanName)
    {

    };
    void Running()
    {

    };
  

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
    clsPerson Person;
    
    Person.Calling("Rami");

    return 0;
}
