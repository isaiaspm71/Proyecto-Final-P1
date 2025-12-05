namespace Final_Inventario.Negocio
{
    public interface IValidador<T>
    {
        void Validar(T entidad);
    }
}
