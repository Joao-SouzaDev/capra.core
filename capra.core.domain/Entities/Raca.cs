using System;

namespace capra.core.domain.Entities;

public class Raca
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public virtual List<Animal> Pets { get; set; }

    public Raca(int id, string name)
    {
        Id = id;
        Name = name;
        Pets = new List<Animal>();
    }
}
