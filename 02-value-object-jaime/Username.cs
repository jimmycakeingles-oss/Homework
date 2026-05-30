using System;
using System.Collections.Generic;
using System.Text;

namespace S02_Homework
{
    public class Username
    {
        public string Value { get; }
        private Username(string value) => Value = value;
        public static Result<Username> Create(string value)
        {
            // validar no null / empty
            if (string.IsNullOrEmpty(value))
                return Result<Username>.Fail("El username es requerido.");
            // validar longitud entre 3 y 20 caracteres
            if (value.Length < 3 || value.Length > 20)
                return Result<Username>.Fail("Debe tener entre 3 y 20 caracteres.");
            //validar solo letras, digitos y guiones bajos
            if (value.All(c => char.IsLetterOrDigit(c) || c == '_'))
            {
                return Result<Username>.Fail("Solo letra, digitos y guiones bajos.");
            }
            return Result<Username>.OK(new Username(value.ToLowerInvariant()));
        }
        public override string ToString() => Value;
    }
}
