#include <iostream>

using namespace std;

class clsPerson
{
private:
    int _ID;
    string _FirstName;
    string _LastName;
    string _Email;
    string _Phone;

public:
    // Defult Consturcter For Inheritance
    //clsPerson()
    //{

    //}

    clsPerson(int ID, string FirstName, string LastName, string Email, string Phone)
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

class clsEmployee : public clsPerson
{
private:
    float _Salary;
    string _Department;
    string _Title;

public:
    clsEmployee(int ID, string FirstName, string LastName, string Email, string Phone, float Salary, string Department, string Title) :
        clsPerson(ID, FirstName, LastName, Email, Phone)
    {
        _Salary = Salary;
        _Department = Department;
        _Title = Title;
    }
    void Print()
    {
        // function From Base Class
        //clsPerson::Print();

        cout << "Info\n";
        cout << "\n-------------------\n";
        cout << "ID        : " << ID() << endl;
        cout << "First Name: " << FirstName() << endl;
        cout << "Last Name : " << LastName() << endl;
        cout << "Full Name : " << FullName() << endl;
        cout << "Email     : " << Email() << endl;
        cout << "Phone     : " << Phone() << endl;
        cout << "Salary    : " << _Salary << endl;
        cout << "Department: " << _Department << endl;
        cout << "Title     : " << _Title << endl;
        cout << "-------------------\n";
    }

    void setSalary(float Salary)
    {
        _Salary = Salary;
    }
    float Salary()
    {
        return _Salary;
    }

    void setDepartment(string Department)
    {
        _Department = Department;
    }
    string Department()
    {
        return _Department;
    }

    void setTitle(string Title)
    {
        _Title = Title;
    }
    string Title()
    {
        return _Title;
    }

};

class clsPrgrammer : public clsEmployee
{
private:
    string _MainProgrammingLanguage;

public:
    clsPrgrammer(int ID, string FirstName, string LastName, string Email, string Phone, float Salary, string Department, string Title, string MainProgrammingLanguage) :
        clsEmployee(ID, FirstName, LastName, Email, Phone, Salary, Department, Title)
    {
        _MainProgrammingLanguage = MainProgrammingLanguage;
    }

    void setSalary(string MainProgrammingLanguage)
    {
        _MainProgrammingLanguage = MainProgrammingLanguage;
    }
    string MainProgrammingLanguage()
    {
        return _MainProgrammingLanguage;
    }

    void Print()
    {
        cout << "Info\n";
        cout << "\n-------------------\n";
        cout << "ID        : " << ID() << endl;
        cout << "First Name: " << FirstName() << endl;
        cout << "Last Name : " << LastName() << endl;
        cout << "Full Name : " << FullName() << endl;
        cout << "Email     : " << Email() << endl;
        cout << "Phone     : " << Phone() << endl;
        cout << "Salary    : " << Salary() << endl;
        cout << "Department: " << Department() << endl;
        cout << "Title     : " << Title() << endl;
        cout << "MainProgramming Language: " << _MainProgrammingLanguage << endl;
        cout << "-------------------\n";
    }
};

class clsA
{
private:
    int fun1()
    {
        return 30;
    }

protected:
    int fun2()
    {
        return 40;
    }
public:
    int fun3()
    {
        return 50;
    }
};

class clsB : protected clsA
{
public:
    int fun4()
    {
        return 60;
    }
    // protected
    int fun5()
    {
        return clsA::fun2();
    }
};

class clsC : private clsB
{
public:
    int fun6()
    {
        return clsB::fun2();
    }
};

int main()
{
    clsPerson Person(10 , "jamal" , "rami" , "kamal@gmail.com" , "07889999"  );
    Person.Print();

    

    /*clsEmployee* Person1 = &Programmer;

    Person1->SendEmail("Hi" , "this is Massage");
    Person1->SendSMS("Hi I'am Massage");*/

    /*clsPerson Person1(10, "Ali", "Jamal", "alijamal@gmail.com", "07888877");

    Person1.Print();

    Person1.SendEmail("Hi", "How Are You");
    Person1.SendSMS("How Are You");*/

    return 0;
}
