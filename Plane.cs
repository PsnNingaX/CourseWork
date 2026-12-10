using System;
using System.Dynamic;

namespace CourseWork;

public class Plane
{
    public Data.PlaneManufactorer Manufactorer {get;set;}
    public string Model {get;set;}

    public struct Capacity
    {
        int FirstClass;
        int Business;
        int Comfort;
        int Economy;
    }

}
