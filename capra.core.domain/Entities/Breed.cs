using System;

namespace capra.core.domain.Entities;

public class Breed
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public virtual List<Pet> Pets { get; set; }

    public Breed(Guid id, string name)
    {
        Id = id;
        Name = name;
        Pets = new List<Pet>();
    }
}
