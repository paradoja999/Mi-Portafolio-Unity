# Mi-Portafolio-Unity
Proyectos Unity: Sistema de Interacción Modular
Este repositorio documenta el desarrollo de un sistema de interacción modular diseñado para entornos 3D en Unity. El objetivo principal ha sido crear un sistema escalable que funcione de forma consistente tanto en cámaras de primera como de tercera persona.

Tecnologías y Conceptos
Motor: Unity 6.

Lenguaje: C#.

Arquitectura: Uso de Interfaces (IContratoInteractivo) para desacoplar el sistema de interacción del objeto interactuado, permitiendo mayor flexibilidad y orden en el código.

Componentes Destacados
1. GestorDeInteraccion.cs
El núcleo del sistema. Utiliza Camera.ViewportPointToRay para proyectar un rayo desde el centro exacto de la pantalla.

Resolución de problemas: Implementé esta lógica para solucionar el conflicto de perspectiva que ocurre al cambiar entre cámaras de primera y tercera persona, asegurando que el rayo siempre detecte objetos en el centro de la visión del jugador.

2. ObjetoInteractuable.cs
Ejemplo de implementación basada en contrato.

Este script utiliza la interfaz IContratoInteractivo, lo que permite que cualquier objeto del juego sea interactuable simplemente añadiendo el componente y definiendo su comportamiento propio dentro del método Interaccion().
