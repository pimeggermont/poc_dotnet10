using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace PocDotnet10.Models;

public class Car
{
    public int Id { get; init; }
    
    public List<string> Windows { get; init; }
    public List<Wheel> Wheels { get; init; }
    public List<Door> Doors { get; init; }
    public List<string> Stickers { get; init; }
}

public class Wheel
{
    public int Size { get; set; }
}

public class Door
{
    public int Id { get; set; }
}