namespace BuradayimManagement;

public class Entity : Entity<int>
{

}
public class Entity<TId> 
{
    public TId Id { get; set; }
    public DateTime CreatedAt { get; set; }
}
