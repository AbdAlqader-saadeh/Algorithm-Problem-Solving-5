#pragma once
#include <iostream>
#include "clsPerson.h"

using namespace std;

class clsEmployee : public clsPerson
{
private:
    string _EmployeeFunction;
    string _Country;
    short _Age;

public:
    // Proparity Set
    void setEmployeeFunction(string EmployeeFunction)
    {
        _EmployeeFunction = EmployeeFunction;
    }
    // Proparity Get
    string EmployeeFunction()
    {
        return _EmployeeFunction;
    }
    // Proparity Set
    void setCountry(string Country)
    {
        _Country = Country;
    }
    // Proparity Get
    string Country()
    {
        return _Country;
    }
    // Proparity Set
    void setAge(int Age)
    {
        _Age = Age;
    }
    // Proparity Get
    int Age()
    {
        return _Age;
    }

    __declspec(property(get = EmployeeFunction, put = setEmployeeFunction)) string PersonFunction;
    __declspec(property(get = Country, put = setCountry)) string PersonCountry;
    __declspec(property(get = Age, put = setAge)) int PersonAge;

    string ReadString(string Massage)
    {
        string MyString;

        cout << Massage;
        cin >> MyString;

        return MyString;
    }

    int ReadInt(string Massage)
    {
        int Number;

        cout << Massage;
        cin >> Number;

        return Number;
    }

    clsEmployee ReadEmployeeInfo()
    {
        clsEmployee Person1;

        Person1.PersonFirstName = ReadString("Pleas Enter First Name : ");
        Person1.PersonLastName = ReadString("Pleas Enter Last Name : ");
        Person1.PersonAge = ReadInt("Enter Int Number : ");
        return Person1;
    }

    void PrintEmployeeInfo(clsEmployee Person1)
    {

        cout << "\nFirst Name : " << Person1.PersonFirstName << endl;
        cout << "\nLast Name : " << Person1.PersonLastName << endl;
        cout << "\nFull Name : " << Person1.FullName() << endl;
        cout << "\nEmployee Age : " << Person1.PersonAge << endl;
        cout << "\nEmployee ID : " << Person1.PersonID << endl;
        cout << "\nEmployee Counrty: " << Person1.PersonCountry << endl;
        cout << "\nEmployee Function: " << Person1.PersonFunction;
    }

};


