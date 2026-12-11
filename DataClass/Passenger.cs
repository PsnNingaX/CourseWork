using System;

namespace CourseWork;

public class Passenger
{
    public string FirstName {get;}
    public string LastName {get;}

    public int Age {get;}
    public Data.Country Country {get;}
    
    public Passenger(string firstName,string lastName,int age,Data.Country country)
    {
        this.FirstName = firstName;
        this.LastName = lastName;
        this.Age = age;
        this.Country = country;
    }

    

}
