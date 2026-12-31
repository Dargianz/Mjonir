namespace Mjonir.Collections;

internal interface IMjonirListItemValidator<T>
{
    void Validate(T item);
}
