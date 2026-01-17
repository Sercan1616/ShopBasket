using MediatR;

namespace BuildingBlocks.CQRS;

//Bu interface, geriye değer döndürmeyen (void mantığında) komutlar içindir.
//Unit, MediatR’ın “herhangi bir şey döndürmüyorum” anlamına gelen türüdür.

//Sen "geriye hiçbir şey döndürmeyen bir komut yazmak" istediğinde, sadece ICommand'ı implement edersin.
//Kodun hem tutarlı, hem okunaklı, hem de standart olmasını sağlar.
//Handler, MediatR’ın Unit tipiyle uğraşmaz.Çünkü ICommand kendi içinde zaten ICommand<Unit>’ten türemiştir.

//Daha temiz bir API sunar.
//Bazı komutlar geriye bir ID veya DTO döndürür; bazıları döndürmez.
//Döndürmeyen komutlarda gereksiz <Unit> kullanmak zorunda kalmazsın:



public interface ICommand : ICommand<Unit>
{

}

//Bu interface, geri dönüş değeri olan komutlar içindir.
//TResponse, handler’ın return edeceği tiptir.
//Bu yer aslında MediatR’ın IRequest<TResponse> implementasyonunu temsil eder.

//CQRS komutlarını tamamen MediatR’dan soyutlamanı sağlar.
//Kodun içinde direkt IRequest<T> kullanmak yerine, daha domain odaklı isim olan ICommand<T> kullanırsın.


public interface ICommand<out TResponse> : IRequest<TResponse>
{

}
