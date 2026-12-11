using System;
using System.Dynamic;

namespace CourseWork;

public class Plane
{
    public Data.PlaneManufactorer Manufactorer {get;set;}
    public string Model {get;set;}

    public Plane(Data.PlaneManufactorer manufactorer,string model)
    {
        this.Manufactorer = manufactorer;
        this.Model = model;
    }
    public struct Capacity
    {
        int FirstClass;
        int Business;
        int Comfort;
        int Economy;
    }

}
