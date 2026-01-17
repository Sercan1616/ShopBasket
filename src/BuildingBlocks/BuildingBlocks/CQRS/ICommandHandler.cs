using MediatR;

namespace BuildingBlocks.CQRS;


// Bu yapı geri dönüş değeri olmayan komutları handle eden handler’ların şablonudur.

public interface ICommandHandler<in TCommand> : ICommandHandler<TCommand, Unit> where TCommand : ICommand<Unit> /// Yanıt dönmeyen hali
{

}
public interface ICommandHandler<in TCommand, TResponse> // Bu handler, CQRS yapısında bir "Command Handler" olduğunu belirtir.
    : IRequestHandler<TCommand, TResponse> // Bu interface, MediatR’ın kendi IRequestHandler mekanizmasına bağlar.
    where TCommand : ICommand<TResponse> // Bu handler sadece Command nesnelerini handle eder.
    where TResponse : notnull // Null olmayan ve yanıt dönen hali 
    // Çünkü CQRS komutlarında null dönmek kötü pratiktir: Uygulama flow’u bozulur, “boş ama null mı, yoksa hata mı?” belirsizliği oluşur, Domain kuralları ihlal edilir. Bu seni runtime hatadan korur.
{
}
