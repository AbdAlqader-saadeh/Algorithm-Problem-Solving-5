#include <iostream>

using namespace std;

template <typename T>

T MaxNumber(T Number1, T Number2)
{
    return (Number1 > Number2) ? Number1 : Number2;
}

template <class T>

class Calculator {

private:

	T _results;
	T _lastNumber;
	T _previousResults;
	string _lastOperation;

public:

	Calculator() {

		_results = 0;
		_results = 0;
		_lastNumber = 0;
		_previousResults = 0;
		_lastOperation = "";
	}

	void add(T number) {

		_lastNumber = number;
		_previousResults = _results;
		_lastOperation = "+";
		_results += number;
	}

	void subtract(T number) {

		_lastNumber = number;
		_previousResults = _results;
		_lastOperation = "-";
		_results -= number;
	}

	void multiply(T number) {

		_lastNumber = number;
		_previousResults = _results;
		_lastOperation = "*";
		_results *= number;
	}

	void divide(T number) {

		_lastNumber = number;

		if (number == 0)
			number = 1;

		_previousResults = _results;
		_lastOperation = "/";
		_results /= number;
	}

	T getResults() {
		return _results;
	}

	void clear() {

		_lastNumber = 0;
		_previousResults = 0;
		_lastOperation = "CLEAR";
		_results = 0;
	}

	void cancelLastOperation() {

		_results = _previousResults;
		_lastOperation = "CANCEL LAST OPERATION";
	}


	void displayResults() {
		cout << " " << _lastOperation << " " << _lastNumber << endl;
		cout << " = " << _results << "\n" << endl;
	}

	~Calculator() {

	}

};

int main()
{
    cout << "\nMax Number int = " << MaxNumber<int>(90000, 30000);
    cout << "\nMax Number double = " << MaxNumber<double>(9.43, 3.3);
    cout << "\nMax Number short = " << MaxNumber<short>(9, 3);

	Calculator <int> intCalc;

	intCalc.add(5);
	intCalc.displayResults();

	Calculator <double> intCalc;

	intCalc.add(5.7);
	intCalc.displayResults();

	intCalc.add(6.2);
	intCalc.displayResults();


    return 0;
}

