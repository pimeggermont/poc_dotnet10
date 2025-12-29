using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace PocDotnet10.Models;

public class Car
{
    public int Id { get; init; }
    
    [Column(TypeName = "jsonb")] public List<string> Windows { get; init; }
    [Column(TypeName = "jsonb")] public List<Wheel> Wheels { get; init; }
    [Column(TypeName = "jsonb")] public List<Door> Doors { get; init; }
    [Column(TypeName = "jsonb")] public List<string> Stickers { get; init; }
}

public class Wheel
{
    public int Size { get; set; }
}

public class Door
{
    public int Id { get; set; }
}