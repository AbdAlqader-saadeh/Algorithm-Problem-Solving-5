#include <iostream>

using namespace std;

class clsClaculater
{
private :
    int _ClacultingNumber;
    int _NumberOfOperation;
    string _CalculateOperation;

    void setClacultingNumber(int ClacultingNumber)
    {
        _ClacultingNumber = ClacultingNumber;
    }
    // Proparity Get
    int ClacultingNumber()
    {
        return _ClacultingNumber;
    }

    void setCalculateOperation(string CalculateOperation)
    {
        _CalculateOperation = CalculateOperation;
    }
    // Proparity Get
    string CalculateOperation()
    {
        return _CalculateOperation;
    }

    void setNumberOfOperation(int NumberOfOperation)
    {
        _NumberOfOperation = NumberOfOperation;
    }
    // Proparity Get
    int NumberOfOperation()
    {
        return _NumberOfOperation;
    }

    __declspec(property(get = ClacultingNumber, put = setClacultingNumber)) int Number;
    __declspec(property(get = CalculateOperation, put = setCalculateOperation)) string TheOperation;
    __declspec(property(get = NumberOfOperation, put = setNumberOfOperation)) int NumberofOperation;

public:

    void Clear()
    {
         Number = 0;
        NumberofOperation = 0;
        TheOperation = "Clear";
    }

    void Add(int AddingNumber)
    {
        Number += AddingNumber;
        TheOperation = "Adding";
        NumberofOperation = AddingNumber;
    }

    void Suctraction(int SubractionNumber)
    {
        Number -= SubractionNumber;
        TheOperation = "Suctraction";
        NumberofOperation = SubractionNumber;
    }

    void Devid(int DevisionNumber)
    {
        if (DevisionNumber != 0)
        {
            NumberofOperation = DevisionNumber;
            Number /= DevisionNumber;
        }
        else
        {
            NumberofOperation = 1;
            Number /= 1;
        }
        TheOperation = "Devid";
    }

    void Multiple(int MultipleNumber)
    {
        Number *= MultipleNumber;
        TheOperation = "Multiple";
        NumberofOperation = MultipleNumber;

    }

    void PrintResult()
    {
        cout << "\nResult After " << TheOperation << " ";
        cout << NumberofOperation << " is " << Number << endl;
    }

};

// Another Way
class clsClaculater1
{
private:
    int _Result = 0;
    int _PrevousResult = 0;
    int _LastNumber = 0;
    string _LastOperation = "Clear";

    bool _IsZero(float Number)
    {
        return (Number == 0);
    }

public:

    void Clear()
    {
        _Result = 0;
        _LastNumber = 0;
        _LastOperation = "Clear";
        _PrevousResult = 0;
    }

    void Add(int AddingNumber)
    {
        _LastNumber = AddingNumber;
        _PrevousResult = _Result;
        _LastOperation = "Adding";
        _Result += AddingNumber;
    }

    void Suctraction(int SubractionNumber)
    {
        _LastNumber = SubractionNumber;
        _PrevousResult = _Result;
        _LastOperation = "Suctraction";
        _Result -= SubractionNumber;
    }

    void Devid(int DevisionNumber)
    {
        _PrevousResult = _Result;
        _LastNumber = DevisionNumber;

        if (_IsZero(DevisionNumber))
        {
            _LastNumber = 1;
        }
        _LastOperation = "Devid";
        _Result /= _LastNumber;
    }

    void Multiple(int MultipleNumber)
    {
        _LastNumber = MultipleNumber;
        _PrevousResult = _Result;
        _LastOperation = "Multiply";
        _Result *= MultipleNumber;
    }

    void PrintResult()
    {
        cout << "\nResult After " << _LastOperation << " ";
        cout << _LastNumber << " is " << _Result << endl;
    }

};

int main()
{
    clsClaculater1 Calculate;

    Calculate.Clear();
    Calculate.Add(100);
    Calculate.PrintResult();


    Calculate.Suctraction(10);
    Calculate.PrintResult();

    Calculate.Multiple(3);
    Calculate.PrintResult();

    Calculate.Devid(0);
    Calculate.PrintResult();

    Calculate.Devid(5);
    Calculate.PrintResult();

    Calculate.Clear();
    Calculate.PrintResult();

    return 0;
}
