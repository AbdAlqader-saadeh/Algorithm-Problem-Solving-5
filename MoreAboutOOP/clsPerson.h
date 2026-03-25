#pragma once
#include <iostream>

using namespace std;

class clsPerson
{
private:
    string _FirstName;
    string _LastName;
    int _Id = 10202;

public:
    // Proparity Set
    void setFirstName(string firstName)
    {
        _FirstName = firstName;
    }
    // Proparity Set
    void setLastName(string lastName)
    {
        _LastName = lastName;
    }
    // Proparity Get
    string FirstName()
    {
        return _FirstName;
    }
    // Proparity Get
    string LastName()
    {
        return _LastName;
    }

    // Proparity Get , this is Read only Properity because we have just getProperity
    int ID()
    {
        return _Id;
    }

    __declspec(property(get = FirstName, put = setFirstName)) string PersonFirstName;
    __declspec(property(get = LastName, put = setLastName)) string PersonLastName;
    __declspec(property(get = ID)) int PersonID;

    string FullName()
    {
        return _FirstName + " " + _LastName;
    }
};

