using System;
using System.Dynamic;

namespace CourseWork;

public class Plane
{
    public Enums.PlaneManufactorer Manufactorer {get;set;}
    public string Model {get;set;}

    public int EstimateSpeed;

    public int FirstClassSeats;
    public int BusinessSeats;
    public int ComfortSeats;
    public int EconomySeats;

    public Plane(Enums.PlaneManufactorer manufactorer,string model,int estimateSpeed,int firstClassSeats,int businessSeats,int comfortSeats, int economySeats)
    {
        this.Manufactorer = manufactorer;
        this.Model = model;
        this.EstimateSpeed = estimateSpeed;
        this.FirstClassSeats = firstClassSeats;
        this.BusinessSeats = businessSeats;
        this.ComfortSeats = comfortSeats;
        this.EconomySeats = economySeats;
    }
}
