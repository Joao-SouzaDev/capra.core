namespace capra.core.domain.Entities;

public class Animal
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Type { get; private set; }
    public int BreedId { get; private set; }
    public DateTime BirthDate { get; private set; }
    public virtual Raca Raca { get; set; }

    public Animal(int id, string name, string type, int breedId, DateTime birthDate)
    {
        Id = id;
        Name = name;
        Type = type;
        BreedId = breedId;
        BirthDate = birthDate;
    }
}