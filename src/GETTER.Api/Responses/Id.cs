namespace GETTER.Api.Responses;

public sealed record Id
{
    public Guid Value {  get;  }

    public Id(Guid id) {  
        Value = id;
    }
}
