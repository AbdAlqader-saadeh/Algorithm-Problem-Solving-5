#include<iostream>

using namespace std;

class clsPerson
{
	class clsAddress
	{
	private :
		string _AddressLine1;
		string _AddressLine2;
		string _City;
		string _Country;

	public :
		clsAddress(string AddressLine1,string  AddressLine2,string  City,string  Country)
		{
			_AddressLine1 = AddressLine1;
			_AddressLine2 = AddressLine2;
			_City = City;
			_Country = Country;
		}
		void PrintAddress()
		{
			cout << "\nAddress:\n";
			cout << "------------------------\n";
			cout << "AddrssLine1 :" << _AddressLine1 << endl;
			cout << "AddrssLine2 :" << _AddressLine2 << endl;
			cout << "City        :" << _City << endl;
			cout << "Country     :" << _Country << endl;
			cout << "------------------------\n";
		}

		friend class clsPerson;
	};
public:
	string _FullName;
	/*clsAddress Address;*/

	/*clsPerson(string AddressLine1, string AddressLine2, string City, string Country, string FullName)
	{
		_FullName = FullName;
		Address._AddressLine1 = AddressLine1;
		Address._AddressLine2 = AddressLine2;
		Address._City = City;
		Address._Country = Country;
	}*/

	// Another Way
	clsAddress Address = clsAddress("", "", "", "");

	clsPerson(string FullName, string AddressLine1, string AddressLine2,
		string City, string Country)
	{
		_FullName = FullName;
		//initiate address class by it's constructor
		Address = clsAddress(AddressLine1, AddressLine2, City, Country);
	}
};
int main()
{
	clsPerson Person1("qarqa" , "Irbd" , "Amman" , "Jordan" , "Rami jamal");
	Person1.Address.PrintAddress();


	system("pause>0");
	return 0;
}