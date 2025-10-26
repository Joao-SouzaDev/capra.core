namespace capra.core.domain.Entities;

public class Pet
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Type { get; private set; }
    public int BreedId { get; private set; }
    public DateTime BirthDate { get; private set; }
    public virtual Breed Breed { get; set; }

    public Pet(Guid id, string name, string type, int breedId, DateTime birthDate)
    {
        Id = id;
        Name = name;
        Type = type;
        BreedId = breedId;
        BirthDate = birthDate;
    }
}