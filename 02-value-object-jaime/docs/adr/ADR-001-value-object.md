#ADR-001 - [Creacion de Value Objects para Email y Username]
**Status:** Aceptado
**Date:** 09/05/2026
**Deciders:** "Desarrollador de backend"

##Contexto
En el proyecto actual, se están utilizando tipos de datos primitivos (como `string`) para representar 
conceptos clave como el correo electrónico y el nombre de usuario. Esto puede llevar a problemas de 
validación, falta de claridad en el código y dificultades para mantener la lógica de negocio relacionada 
con estos conceptos.

##Decisión
Se ha decidido crear Value Objects específicos para representar el correo electrónico y el nombre de usuario.
Estos Value Objects encapsularán la lógica de validación y las reglas de negocio relacionadas con estos conceptos,
lo que mejorará la claridad del código y facilitará el mantenimiento a largo plazo.

##Consecuencias
1. **Mejora de la claridad del código:** Al utilizar Value Objects, el código será más expresivo y fácil de entender, ya que los tipos de datos reflejarán claramente su propósito.
2. **Centralización de la lógica de validación:** La lógica de validación para el correo electrónico y el nombre de usuario estará centralizada dentro de los Value Objects, lo que facilitará su mantenimiento y actualización.
3. **Mayor robustez:** Al encapsular la lógica de validación dentro de los Value Objects, se reducirá la posibilidad de errores relacionados con datos inválidos en otras partes del código.
4. **Posible aumento de la complejidad inicial:** La creación de Value Objects puede requerir un esfuerzo inicial adicional para definir las clases y la lógica de validación, pero a largo plazo se espera que esto resulte en un código más limpio y mantenible.
5. **Impacto en el rendimiento:** En la mayoría de los casos, el impacto en el rendimiento será mínimo, pero es importante considerar que la creación de objetos adicionales puede tener un costo en términos de memoria y tiempo de ejecución. Sin embargo, los beneficios en términos de claridad y mantenibilidad suelen superar este costo.


