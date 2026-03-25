#include <iostream>
#include "clsPerson.h"
#include "clsEmploye.h"
using namespace std;

int main()
{
    clsEmployee Employee;

    Employee = Employee.ReadEmployeeInfo();

    Employee.PrintEmployeeInfo(Employee);

    return 0;
}

