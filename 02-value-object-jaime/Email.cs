using System;
using System.Collections.Generic;
using System.Text;

namespace S02_Homework
{
    public class Email
    {
        public string Value { get; }
        private Email(string value) => Value = value;

        public static Result<Email> Create(string value)
        {
            // vaidar not null / empty
            if (string.IsNullOrEmpty(value))
                return Result<Email>.Fail("El email es requerido.");
            //validar que contenga el simbolo @
            if (!value.Contains("@"))
                return Result<Email>.Fail("Email invalido.");
            //validar longitud maxima 254 caracteres
            if (value.Length > 254)
                return Result<Email>.Fail("El email es demasiado largo.");
            return Result<Email>.OK(new Email(value.ToLowerInvariant()));
        }
        public override string ToString() => Value;
    }
}
