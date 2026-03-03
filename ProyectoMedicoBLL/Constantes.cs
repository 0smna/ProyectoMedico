namespace ProyectoMedicoBLL
{
    public static class Constantes
    {
        public static class Producto
        {
            public const string Null = "El objeto producto no puede ser nulo.";
            public const string InvalidId = "El id del producto no puede ser 0.";
            public const string PrecioInvalido = "El precio debe ser mayor que 0.";
            public const string PrecioNegativo = "El precio no puede ser negativo.";
            public const string ErrorActualizar = "Error al actualizar el producto en la base de datos.";
            public const string ErrorGuardar = "Error al guardar el producto en la base de datos.";
            public const string ErrorEliminar = "Error al eliminar el producto en la base de datos.";
            public const string NotFound = "El producto no existe.";
        }

        
        public static class Categoria
        {
            public const string Null = "La categoria no puede ser nula.";
            public const string InvalidId = "El id de la categoria no puede ser 0.";
            public const string ErrorGuardar = "Error al guardar la categoria.";
            public const string ErrorEliminar = "Error al eliminar la categoria.";
            public const string NotFound = "La categoria no existe.";
        }
    }
}