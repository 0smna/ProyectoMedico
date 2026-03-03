using System;
using System.Collections.Generic;
using System.Text;


namespace ProyectoMedicoBLL.Dtos
{
    public class CustomResponse<T>
    {
        public bool EsCorrecto { get; set; }
        public string Mensaje { get; set; }
        public T Data { get; set; }
        public int CodigoStatus { get; set; }

        // Constructor por defecto
        public CustomResponse()
        {
            EsCorrecto = true;
            Mensaje = "Operación realizada correctamente.";
            CodigoStatus = 200;
        }

        // Método para respuesta exitosa
        public static CustomResponse<T> Ok(T data, string mensaje = "Operación realizada correctamente.")
        {
            return new CustomResponse<T>
            {
                EsCorrecto = true,
                Mensaje = mensaje,
                Data = data,
                CodigoStatus = 200
            };
        }

        // Método para respuesta de error
        public static CustomResponse<T> Fail(string mensaje, int codigo = 400)
        {
            return new CustomResponse<T>
            {
                EsCorrecto = false,
                Mensaje = mensaje,
                Data = default,
                CodigoStatus = codigo
            };
        }
    }
}
