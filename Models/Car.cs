using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations.Schema;

namespace PocDotnet10.Models;

public class Car
{
    public int Id { get; init; }
    
    [Column(TypeName = "jsonb")] public ImmutableHashSet<string> Windows { get; init; }
    [Column(TypeName = "jsonb")] public ImmutableHashSet<Wheel> Wheels { get; init; }
    [Column(TypeName = "jsonb")] public ImmutableList<Door> Doors { get; init; }
    [Column(TypeName = "jsonb")] public ImmutableList<string> Stickers { get; init; }
}

public class Wheel
{
    public int Size { get; set; }
}

public class Door
{
    public int Id { get; set; }
}