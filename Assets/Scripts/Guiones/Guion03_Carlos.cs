using UnityEngine;

public class Guion03_Carlos : GuionBase
{
    private int enfermeriaint;
    private int olvidadosint;
    private int ciudadelaint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        ComenzarDialogo(1);
        SubEscena(11);
    }

    public override void Guion()
    {
        // ==================================================
        // LISTA DE ÍNDICES PARA EL CAPÍTULO 3
        // ==================================================
        // --- SUBESCENAS (Fondos) ---
        // 1: Patio del Palacio Nacional (Día - Tranquilo)
        // 2: Patio del Palacio Nacional (Día - Caótico)
        // 3: Salón del Palacio (Enfermería Improvisada)
        // 4: Calles de la Ciudad (Caos Narrativo)
        // 5: Calles de la Ciudad (Caos Explorable)
        // 6: Patio Interior de La Ciudadela (Explorable)
        // 7: Interior de La Ciudadela (Despachos/Corredores)
        // 8: Cuarto de Encierro (Simple)
        // 9: Interior de Iglesia Abandonada
        // 10: Sótano Inundado
        // 11: Pantalla de Transición (Texto)

        // --- PERSONAJES (Sprites - Índices) ---
        // 0: Jesús
        // 1: Teniente Fierro
        // 2: Capitán Hernández
        // 3: General Mondragón
        // 4: Sargento (Borracho)
        // 5: Niña (de la Panadería)
        // ==================================================

        switch (indiceGuion)
        {
            // =============================
            // CAPÍTULO 3 - Nueve Días de Fuego y Traición
            // =============================

            case 0: // RESERVADO: Punto de retorno para cerrar UI de diálogo
                FinDialogo();
                break;

            // --- Introducción Cinemática ---
            case 1:
                 // Subescena: Pantalla de Transición
                               // SFX: AMBIENTE - Viento suave, quizás un grito lejano de "¡Tierra y Libertad!"
                Display("", "El año de 1913 encuentra a México en una paz frágil. Francisco I. Madero intenta gobernar con ideales democráticos, pero su gobierno está acorralado.");
                Menu(
                    (2, "...")
                );
                break;

            case 2:
                Display("", "En el sur, la revolución de Emiliano Zapata no cesa. En el norte y en la capital, los fantasmas del Porfiriato esperan en las sombras, afilando los cuchillos de la traición.");
                Menu(
                    (3, "...")
                );
                break;

            case 3:
                Display("", "La democracia de Madero es una vela encendida en medio de un vendaval.");
                Menu(
                    (4, "...")
                );
                break;

            // --- Primera Parte: El Trueno en la Mañana ---
            case 4:
                SubEscena(1); // Subescena: Patio del Palacio Nacional (Día - Tranquilo)
                Display("", "9 de febrero de 1913. Patio del Palacio Nacional. El sol de la mañana apenas calienta las piedras.");
                Menu(
                    (5, "...")
                );
                break;

            case 5:
                Display("Carlos", "(Pateo una piedrita suelta, aburrido. A mi lado, recargado en un fusil Mauser, está Jesús).");
                Menu(
                    (6, "...")
                );
                break;

            case 6:
                show(6); // Muestra a Jesús
                Display("Jesús", "¿Sigues pensando en los tamales de ayer? Se te nota en la cara de hambre.");
                Menu(
                    (7, "...")
                );
                break;

            case 7:
                Display("Carlos", "Cállate. Pienso en que llevamos tres horas aquí parados, viendo pasar generales con cara de funeral. Algo se siente raro hoy.");
                Menu(
                    (8, "...")
                );
                break;

            case 8:
                show(0);
                hide(6);
                Display("Jesús", "Siempre se siente raro. Desde que el Presidente Madero se sentó en esa silla, los bigotes de los generales porfiristas se han torcido más que tripa de puerco.");
                Menu(
                    (9, "...")
                );
                break;

            case 9:
                show(0); // Muestra a Jesús
                Display("Jesús", "No les gusta que un civil les dé órdenes.");
                Menu(
                    (10, "¿Crees que de verdad se atrevan a hacer algo?"),
                    (10, "Mientras nos paguen a tiempo, que se tuerzan lo que quieran."),
                    (10, "Solo espero que no nos toque a nosotros limpiar su desorden.")
                );
                break;

            case 10:
                show(0); // Muestra a Jesús
                Display("Jesús", "Nah, son puro ruido. Ladran, pero no muerden. Dicen que el hermano del Presidente, Don Gustavo, ya los tiene bien medidos.");
                Menu(
                    (11, "...")
                );
                break;

            case 11:
                show(0); // Muestra a Jesús
                Display("Jesús", "Anda, endereza la espalda, que ahí viene el Teniente.");
                Menu(
                    (12, "...")
                );
                break;

            case 12:
                hide(0); // Oculta a Jesús
                show(1); // Muestra al Teniente Fierro
                Display("Teniente Fierro", "Dejen de holgazanear. La ciudad está nerviosa. Quiero que mantengan los ojos abiertos.");
                Menu(
                    (13, "...")
                );
                break;

            case 13:
                show(1); // Muestra al Teniente Fierro
                Display("Teniente Fierro", "Cualquier movimiento sospechoso me informan de inmediato. ¿Entendido?");
                Menu(
                    (14, "...")
                );
                break;

            case 14:
                hide(1); // Oculta al Teniente Fierro
                Display("Carlos y Jesús", "¡Sí, mi Teniente!");
                Menu(
                    (15, "...")
                );
                break;

            case 15:
                // SFX: CAÑONAZO Y AMETRALLADORA
                SubEscena(2); // Subescena: Patio del Palacio Nacional (Día - Caótico)
                Display("", "Apenas se aleja el Teniente, un estruendo sordo y lejano retumba. Luego otro, más cercano. ¡El tableteo de una ametralladora!");
                Menu(
                    (16, "...")
                );
                break;

            case 16:
                Display("Carlos", "Jesús... eso no fue un trueno.");
                Menu(
                    (17, "...")
                );
                break;

            case 17:
                show(7); // Muestra a Jesús
                Display("Jesús", "No... Eso fue un cañón.");
                Menu(
                    (18, "...")
                );
                break;

            case 18:
                hide(7); // Oculta a Jesús
                Display("", "El caos estalla. Un oficial pasa corriendo junto a nosotros.");
                Menu(
                    (19, "...")
                );
                break;

            case 19:
                Display("Oficial", "¡Los aspirantes de Tlalpan se sublevaron! ¡Liberaron a Bernardo Reyes y a Félix Díaz! ¡Vienen para acá!");
                Menu(
                    (20, "...")
                );
                break;

            case 20:
                Display("Carlos", "¡Maldita sea! ¡Tenían razón los rumores!");
                Menu(
                    (21, "...")
                );
                break;

            case 21:
                // SFX: RÁFAGA DE DISPAROS (Cercanos)
                Display("", "Suena una ráfaga de disparos muy cerca. El General Lauro Villar sale al patio gritando órdenes.");
                Menu(
                    (22, "...")
                );
                break;

            case 22:
                Display("General Villar", "¡A sus posiciones! ¡Aseguren las puertas! ¡El Presidente no debe estar aquí!");
                Menu(
                    (23, "...")
                );
                break;

            case 23:
                Display("", "En medio del caos, dos órdenes contradictorias chocan frente a nosotros.");
                Menu(
                    (24, "...")
                );
                break;

            case 24:
                show(2); // Muestra al Capitán Hernández
                Display("Capitán Hernández", "¡Soldados! ¡El verdadero peligro es Félix Díaz! ¡Se dirige a La Ciudadela para tomar el arsenal! ¡Mi unidad va para allá! ¡Vengan conmigo!");
                Menu(
                    (25, "...")
                );
                break;

            case 25:
                hide(2); // Oculta al Capitán Hernández
                show(1); // Muestra al Teniente Fierro
                Display("Teniente Fierro", "¡Carlos! ¡Jesús! ¡A la barricada de la puerta Mariana! ¡El General Reyes viene directo al Zócalo! ¡Vamos a defender el Palacio!");
                Menu(
                    (26, "...")
                );
                break;

            case 26:
                hide(1); // Oculta al Teniente Fierro
                Display("", "Una orden nos envía a la defensa del corazón del poder. La otra, a una misión que podría cortar la cabeza de la rebelión. La lealtad y la estrategia se enfrentan.");
                Menu(
                    // --- DECISIÓN CLAVE DE RAMIFICACIÓN ---
                    (27, "Obedecer al Teniente Fierro. (Defender el Palacio)"),    // RAMA A (Comienza en case 27)
                    (100, "Obedecer al Capitán Hernández. (Ir a La Ciudadela)"), // RAMA B (Comienza en case 100)
                    (200, "Esto es un caos. Mejor buscar refugio y esperar.")    // RAMA C (Comienza en case 200)
                );
                break;

            // ====================================================================================================
            // --- RAMA A: La Lealtad de Sangre (Defender el Palacio) ---
            // ====================================================================================================

            case 27: // Día 1: 9 de febrero. Continuación de la decisión (Opción 1)
                notification("Defendiste el palacio");
                SubEscena(2); // Asegura que el fondo sea Patio del Palacio Nacional (Caótico)
                Display("Carlos", "¡Con el Teniente! ¡A la barricada!");
                Menu(
                    (28, "...")
                );
                break;

            case 28:
                Display("", "Corremos hacia la puerta Mariana, uniéndonos a un puñado de soldados leales. Desde nuestra posición, vemos el Zócalo llenarse de una multitud curiosa.");
                Menu(
                    (29, "...")
                );
                break;

            case 29:
                Display("", "Momentos después, la columna rebelde, encabezada por el General Bernardo Reyes a caballo, entra a la plaza.");
                Menu(
                    (30, "...")
                );
                break;

            case 30:
                show(7); // Muestra a Jesús
                Display("Jesús", "Míralo... tan soberbio. Cree que va a entrar caminando.");
                Menu(
                    (31, "...")
                );
                break;

            case 31:
                hide(7); // Oculta a Jesús
                Display("", "Vemos al General Villar salir a parlamentar. Se escuchan gritos confusos. De repente, el caballo de Reyes se encabrita. Una ráfaga de fuego se desata.");
                Menu(
                    (32, "...")
                );
                break;

            case 32:
                // SFX: RÁFAGA DE DISPAROS (Cercanos) - Intenso
                Display("Carlos", "¡Fuego!");
                Menu(
                    (33, "...")
                );
                break;

            case 33:
                Display("", "Abrimos fuego. La multitud civil grita, atrapada. Cuerpos caen. Vemos al General Reyes desplomarse de su caballo, acribillado.");
                Menu(
                    (34, "...")
                );
                break;

            case 34:
                Display("", "La carga rebelde se deshace en un caos de humo y sangre.");
                Menu(
                    (35, "...")
                );
                break;

            case 35:
                show(1); // Muestra al Teniente Fierro
                Display("Teniente Fierro", "¡Lo logramos! ¡Reyes ha caído!");
                Menu(
                    (36, "...")
                );
                break;

            case 36:
                hide(1); // Oculta al Teniente Fierro
                Display("", "Pero la celebración es corta. Un soldado llega corriendo, ayudando a sostener al General Villar, que sangra profusamente.");
                Menu(
                    (37, "...")
                );
                break;

            case 37:
                Display("", "Poco después, vemos llegar al Presidente Madero a caballo, escoltado por los cadetes del Colegio Militar en la histórica Marcha de la Lealtad.");
                Menu(
                    (38, "...")
                );
                break;

            case 38:
                show(6); // Muestra a Jesús
                Display("Jesús", "¿Viste eso? ¡Qué agallas tiene el Presidente!");
                Menu(
                    (39, "...")
                );
                break;

            case 39:
                Display("Carlos", "Sí... pero mira quién viene con él.");
                Menu(
                    (40, "...")
                );
                break;

            case 40:
                hide(6); // Oculta a Jesús
                Display("", "El General VICTORIANO HUERTA, de mirada impenetrable, es nombrado Comandante de la Plaza. Una sombra de inquietud recorre las filas leales.");
                Menu(
                    (41, "...")
                );
                break;

            case 41:
                show(0); // Muestra a Jesús
                Display("Jesús", "(En voz baja) Huerta... No me fío de ese viejo borracho. Dicen que odia a Madero.");
                Menu(
                    (42, "...")
                );
                break;

            case 42:
                Display("Carlos", "El presidente sabrá lo que hace.");
                Menu(
                    (43, "...")
                );
                break;

            case 43:
                hide(0); // Muestra a Jesús
                show(7);
                Display("Jesús", "Eso espero. Porque acabamos de poner a un zopilote a cuidar la carne.");
                Menu(
                    (44, "...")
                );
                break;

            // --- Transición: Día 2 ---
            case 44:
                hide(7); // Oculta a Jesús
                SubEscena(11); // Subescena: Pantalla de Transición (Texto)
                Display("", "Día 2: 10 de febrero. La Falsa Esperanza.");
                // SFX: AMBIENTE - Bombardeo Constante (lejano, se oye el asedio)
                Menu(
                    (45, "...")
                );
                break;

            case 45:
                SubEscena(2); // Volvemos al Patio del Palacio Nacional (Caótico)
                Display("", "La mañana trae un rayo de esperanza. Las tropas leales del General FELIPE ÁNGELES llegan desde Cuernavaca.");
                Menu(
                    (46, "...")
                );
                break;

            case 46:
                Display("Carlos", "Mira eso, Jesús. Es el General Ángeles. Ahora sí las cosas van a cambiar.");
                Menu(
                    (47, "...")
                );
                break;

            case 47:
                show(6); // Muestra a Jesús
                Display("Jesús", "¡Ya era hora! Con Ángeles al mando, esta rebelión no dura ni un día. Él sí sabe pelear, no como otros... Es un estratega de verdad, no un carnicero.");
                Menu(
                    (48, "Es la lealtad lo que lo hace grande."),
                    (300, "Es un gran general, sin duda. Pero Huerta sigue aquí."),
                    (301, "Un buen general no sirve de nada si los de arriba son traidores.")
                );
                break;

            case 48:
                // Muestra a Jesús (respuesta de Jesús a la opción elegida, se adapta al texto de la tupla)
                Display("Jesús", "Exacto. Lealtad y agallas. Eso es lo que se necesita. Si tuviéramos diez hombres como Ángeles, los rebeldes ya estarían rindiéndose.");
                Menu(
                    (49, "...")
                );
                break;

            case 300:
                hide(6);
                show(7);
                Display("Jesús", "Bueno, sí, el viejo zopilote sigue aquí, pero con Ángeles vigilándolo no se atreverá a estupideces.");
                Menu(
                    (49, "...")
                );
                break;

            case 301:
                hide(6);
                show(0);
                Display("Jesús", "¡No seas así! La presencia de un hombre como Ángeles lo cambia todo. Infunde respeto.");
                Menu(
                    (49, "...")
                );
                break;

            case 49:
                hide(6);
                hide(7);
                hide(0); // Oculta a Jesús
                Display("", "Observamos cómo el General Ángeles se presenta ante Huerta. La conversación es tensa, inaudible, pero el lenguaje corporal lo dice todo.");
                Menu(
                    (50, "...")
                );
                break;

            case 50:
                Display("", "Ángeles gesticula, enérgico; Huerta permanece impasible, casi despectivo. Al final, Huerta le da la espalda y se aleja.");
                Menu(
                    (51, "...")
                );
                break;

            case 51:
                Display("", "Ángeles se queda un momento, con el rostro marcado por la frustración.");
                Menu(
                    (52, "...")
                );
                break;

            case 52:
                show(1); // Muestra al Teniente Fierro
                Display("Teniente Fierro", "¿Lo ven? El Presidente quería a Ángeles jefe de la plaza. ¡Es nuestro mejor hombre! Pero el ministro y Huerta se aferraron al reglamento.");
                Menu(
                    (53, "...")
                );
                break;

            case 53:
                Display("Carlos", "¿Entonces Huerta sigue al mando de todo?");
                Menu(
                    (54, "...")
                );
                break;

            case 54:
                show(1); // Muestra al Teniente Fierro
                Display("Teniente Fierro", "De todo. De los hombres, de la estrategia, de las municiones... Y para demostrar quién manda, acaba de asignar a Ángeles y a sus tropas a un ataque frontal mañana contra La Ciudadela.");
                Menu(
                    (55, "...")
                );
                break;

            case 55:
                hide(1); // Oculta al Teniente Fierro
                show(7); // Muestra a Jesús
                Display("Jesús", "Pero... eso es una carnicería. Las ametralladoras los van a despedazar.");
                Menu(
                    (56, "...")
                );
                break;

            case 56:
                hide(7); // Oculta a Jesús
                show(1); // Muestra al Teniente Fierro
                Display("Teniente Fierro", "Exacto. Huerta va a deshacerse de los mejores hombres que tenemos. Recen, muchachos. Recen por ellos... y por nosotros.");
                Menu(
                    (57, "...")
                );
                break;

            case 57:
                hide(1); // Oculta al Teniente Fierro
                Display("", "El Teniente se aleja, dejándonos con un nudo de hielo en el estómago. La esperanza se ha convertido en la certeza de que la traición ya está en marcha.");
                Menu(
                    (58, "...")
                );
                break;

            // --- Transición: Día 3 ---
            case 58:
                SubEscena(11); // Subescena: Pantalla de Transición (Texto)
                Display("", "Día 3: 11 de febrero. La Carnicería.");
                // SFX: AMBIENTE - Bombardeo Constante (más intenso, la ciudad es un infierno)
                Menu(
                    (59, "...")
                );
                break;

            case 59:
                SubEscena(2); // Volvemos al Patio del Palacio Nacional (Caótico)
                Display("", "La ciudad es un infierno. Félix Díaz y Mondragón bombardean el centro sin piedad. Huerta ordena el asalto frontal.");
                Menu(
                    (60, "...")
                );
                break;

            case 60:
                show(0); // Muestra a Jesús
                Display("Jesús", "(Tosiendo por el humo) ¡Esto es una estupidez! ¡Una carnicería! ¡Huerta nos manda a atacar de frente! ¡Las ametralladoras nos destrozaron!");
                Menu(
                    (61, "...")
                );
                break;

            case 61:
                Display("Carlos", "El Teniente Fierro dice que Huerta no le está dando munición de artillería al General Ángeles. Solo metralla inútil.");
                Menu(
                    (62, "...")
                );
                break;

            case 62:
                Display("Carlos", "¿Tú crees que...?");
                Menu(
                    (63, "...")
                );
                break;

            case 63:
                show(7); // Muestra a Jesús
                hide(0);
                Display("Jesús", "No quiero creer nada. Solo quiero que esto termine.");
                Menu(
                    (64, "...")
                );
                break;

            case 64:
                hide(7); // Oculta a Jesús
                         // SFX: IMPACTO DE PROYECTIL CERCANO
                Display("", "Un proyectil impacta cerca, lanzándonos al suelo. La torre del Reloj Chino se derrumba en una nube de polvo.");
                Menu(
                    (65, "...")
                );
                break;

            case 65:
                Display("", "Por la tarde, hay una calma tensa. Uno de los grandes salones del Palacio ha sido convertido en un hospital de sangre.");
                Menu(
                    (66, "...")
                );
                break;

            case 66:
                SubEscena(3); // Subescena: Salón del Palacio (Enfermería Improvisada)
                              // NOTA: MODO EXPLORACIÓN: El Salón de los Lamentos - Comienza aquí.
                Display("", "El olor a metal, sudor y muerte es abrumador. Podemos explorar la improvisada enfermería.");
                Menu(
                    (0, "Explorar") // El botón para iniciar la exploración "real"
                );
                break;

            // --- MODO EXPLORACIÓN: El Salón de los Lamentos (Simulado narrativamente) ---
            // En tu juego real, este "Menu" llevaría a un estado de exploración.
            // Aquí, simplemente simulamos el recorrido.

            case 67: // Punto 1: Soldado herido
                enfermeriaint++;
                Display("", "(Nos acercamos a un soldado, no mayor de 17 años, que yace con una herida horrible en la pierna. Murmura febrilmente).");
                Menu(
                    (68, "...")
                );
                break;
            case 68:
                Display("Soldado herido", "¿Por qué nos mandaron así...? Directo a las ametralladoras... Fue una trampa... una trampa...");
                Menu(
                    (69, "...")
                );
                break;
            case 69:
                Display("Carlos", "Él lo sabe. Todos lo sabemos, pero nadie se atreve a decirlo en voz alta. Huerta nos está usando como carne de cañón.");
                Menu(
                    (400, "...")
                );
                break;

            case 70: // Punto 2: Altar improvisado
                enfermeriaint++;
                Display("", "(En una esquina, sobre una silla de terciopelo manchada de sangre, alguien ha colocado una pequeña virgen de madera. Está rodeada de cartuchos percutidos).");
                Menu(
                    (71, "...")
                );
                break;
            case 71:
                show(0); // Muestra a Jesús
                Display("Jesús", "Unos rezan a Dios, otros confían en Huerta. No sé quiénes son más ingenuos. Al menos la Virgencita no da órdenes suicidas.");
                Menu(
                    (72, "...")
                );
                break;

            case 72:
                hide(0); // Oculta a Jesús
                Display("", "(Asentimos en silencio, el peso de la desesperanza es palpable).");
                Menu(
                    (400, "...")
                );
                break;

            case 73: // Punto 3: Suministros médicos
                enfermeriaint++;
                Display("", "(Los suministros en una mesa son un chiste. Unas cuantas botellas de yodo, trapos sucios y una botella de tequila que un médico usa como antiséptico).");
                Menu(
                    (74, "...")
                );
                break;
            case 74:
                Display("Carlos", "Nos desangramos aquí dentro, y los traidores en La Ciudadela tienen todo lo que necesitan. Algo está muy mal.");
                Menu(
                    (400, "...")
                );
                break;

            case 75: // Punto 4: Fierro y Ángeles
                enfermeriaint++;
                Display("", "(Vemos al Teniente Fierro hablando en voz baja con el General Ángeles. No podemos oír lo que dicen, pero sus rostros son de pura frustración. Ángeles niega con la cabeza, impotente).");
                Menu(
                    (76, "...")
                );
                break;
            case 76:
                Display("Carlos", "Si ni el General Ángeles puede hacer nada... ¿qué esperanza nos queda a nosotros?");
                Menu(
                    (400, "...")
                );
                break;

            // --- Transición: Día 7 ---
            case 77:
                 // Asegurarse de que no haya personajes
                SubEscena(11); // Subescena: Pantalla de Transición (Texto)
                Display("", "Día 7: 15 de febrero. Las Palabras y los Hechos.");
                // SFX: AMBIENTE - Murmullos de ansiedad, pero sin disparos cercanos.
                Menu(
                    (78, "...")
                );
                break;

            case 78:
                SubEscena(2); // Volvemos al Patio del Palacio Nacional (Caótico) - Cerca del despacho
                Display("", "Tras días de combates intermitentes, la presión sobre Madero no solo viene de las balas. Escuchamos voces alteradas del despacho presidencial.");
                Menu(
                    (79, "...")
                );
                break;

            case 79:
                Display("Voz de Político", "¡Señor Presidente, se lo suplicamos! ¡El cuerpo diplomático exige su renuncia! ¡Los senadores se lo piden! ¡Esta masacre debe terminar!");
                Menu(
                    (80, "...")
                );
                break;

            case 80:
                Display("Voz de Madero", "¡No renunciaré! ¡Fui electo por el pueblo y mi deber es defender las instituciones! ¡Moriré aquí si es necesario, pero no cederé ante la traición!");
                Menu(
                    (81, "...")
                );
                break;

            case 81:
                Display("", "Un SENADOR sale del despacho, rojo de furia. Pasa junto a nosotros murmurando.");
                Menu(
                    (82, "...")
                );
                break;

            case 82:
                Display("Senador", "¡Necio! ¡Nos va a hundir a todos con su idealismo!");
                Menu(
                    (83, "...")
                );
                break;

            case 83:
                show(7); // Muestra a Jesús
                Display("Jesús", "(En voz baja) Cobardes. Quieren entregarle el país a los militares para salvar su propio pellejo.");
                Menu(
                    (84, "El Presidente es valiente."),
                    (84, "¿Y si tienen razón? ¿Cuántos más tienen que morir?"),
                    (84, "Políticos... todos son iguales.")
                );
                break;

            case 84:
                show(7); // Muestra a Jesús (se mantiene la misma respuesta base, el impacto está en el pensamiento de Carlos)
                Display("Jesús", "Sí, es valiente... o tal vez tienen razón y es el caos... O sí, todos son iguales. Al final, somos nosotros los que morimos.");
                Menu(
                    (85, "...")
                );
                break;

            // --- Transición: Día 9 ---
            case 85:
                hide(7); // Oculta a Jesús
                SubEscena(11); // Subescena: Pantalla de Transición (Texto)
                Display("", "Día 9: 17 de febrero. El ambiente en Palacio es de paranoia.");
                // SFX: AMBIENTE - Silencio tenso, rumores lejanos.
                Menu(
                    (86, "...")
                );
                break;

            case 86:
                SubEscena(2); // Volvemos al Patio del Palacio Nacional (Caótico)
                Display("Carlos", "(En voz baja a Jesús) Dicen que Don Gustavo le puso una pistola en la cara a Huerta. Lo llamó traidor.");
                Menu(
                    (87, "...")
                );
                break;

            case 87:
                show(0); // Muestra a Jesús
                Display("Jesús", "¿Y qué pasó?");
                Menu(
                    (88, "...")
                );
                break;

            case 88:
                Display("Carlos", "El Presidente no le creyó. Le dio a Huerta 24 horas para demostrar su lealtad.");
                Menu(
                    (89, "...")
                );
                break;

            case 89:
                show(0); // Muestra a Jesús
                Display("Jesús", "(Negando con la cabeza) Veinticuatro horas... Le acaba de dar veinticuatro horas a un alacrán para que nos pique a todos.");
                Menu(
                    (90, "...")
                );
                break;

            // --- Transición: Día 10 ---
            case 90:
                hide(0); // Oculta a Jesús
                SubEscena(11); // Subescena: Pantalla de Transición (Texto)
                Display("", "Día 10: 18 de febrero. El Fin.");
                // SFX: AMBIENTE - Sonidos de confusión, gritos cercanos.
                Menu(
                    (91, "...")
                );
                break;

            case 91:
                SubEscena(2); // Volvemos al Patio del Palacio Nacional (Caótico)
                Display("", "La traición se consuma. El General Aureliano Blanquet arresta al Presidente Madero. Se escuchan disparos dentro del Palacio.");
                Menu(
                    (92, "...")
                );
                break;

            case 92:
                show(1); // Muestra al Teniente Fierro
                Display("Teniente Fierro", "¡Han tomado al Presidente! ¡Es un golpe de estado!");
                Menu(
                    (93, "...")
                );
                break;

            case 93:
                hide(1); // Oculta al Teniente Fierro
                Display("", "El caos es total. El Teniente Fierro reúne a un puñado de hombres, incluidos Carlos y Jesús.");
                Menu(
                    (94, "...")
                );
                break;

            case 94:
                show(1); // Muestra al Teniente Fierro
                Display("Teniente Fierro", "¡No podemos dejar que se lo lleven! ¡Vamos a liberarlo! ¡Pero necesitamos más municiones! ¡El polvorín principal está al otro lado del patio!");
                Menu(
                    (95, "...")
                );
                break;

            case 95:
                hide(1); // Oculta al Teniente Fierro
                Display("", "El patio está barrido por el fuego de los hombres de Blanquet. Es una carrera suicida.");
                Menu(
                    (96, "...")
                );
                break;

            case 96:
                show(1); // Muestra al Teniente Fierro
                Display("Teniente Fierro", "(Mirando a Carlos y Jesús, su última esperanza) Es todo o nada. Uno de ustedes va por las cajas. El otro se queda aquí y me cubre. Decidan ahora. ¿Quién va?");
                Menu(
                    (1000, "Yo voy, mi Teniente."),      // RAMA A - Final 1: Carlos va por municiones
                    (1001, "Jesús es más rápido. Yo cubro.") // RAMA A - Final 2: Jesús va por municiones
                );
                break;

            // ====================================================================================================
            // --- RAMA B: El Nido de la Traición (Ir a La Ciudadela) ---
            // ====================================================================================================

            case 100: // Día 1: 9 de febrero. Continuación de la decisión (Opción 2)
                notification("Fuiste a la ciudadela");
                SubEscena(4); // Subescena: Calles de la Ciudad (Caos Narrativo)
                Display("Carlos", "¡Con el Capitán! ¡A La Ciudadela!");
                Menu(
                    (101, "...")
                );
                break;

            case 101:
                Display("", "Jesús duda un segundo, pero me sigue. Nos unimos al pelotón del Capitán Hernández, corriendo por calles llenas de pánico.");
                Menu(
                    (102, "...")
                );
                break;

            case 102:
                Display("", "El sonido de la batalla principal en el Zócalo queda a nuestras espaldas.");
                Menu(
                    (103, "...")
                );
                break;

            case 103:
                show(0); // Muestra a Jesús
                Display("Jesús", "(En voz baja a Carlos) Oye, esto no me gusta. El General Reyes está en el Zócalo. ¿Por qué vamos para el otro lado? La lucha está allá.");
                Menu(
                    (104, "...")
                );
                break;

            case 104:
                hide(0); // Oculta a Jesús
                show(2); // Muestra a Capitán Hernández
                Display("Capitán Hernández", "(Con voz cortante) La mejor defensa es un buen ataque, soldado. Aseguramos el arsenal de La Ciudadela y los dejamos sin balas.");
                Menu(
                    (105, "...")
                );
                break;

            case 105:
                show(2); // Muestra a Capitán Hernández
                Display("Capitán Hernández", "Son órdenes del Alto Mando. ¡Dejen de cuestionar y corran!");
                Menu(
                    (106, "...")
                );
                break;

            case 106:
                hide(2); // Oculta al Capitán Hernández
                SubEscena(6); // Subescena: Patio Interior de La Ciudadela (Explorable)
                Display("", "Llegamos a La Ciudadela, un antiguo fuerte de muros gruesos. Pero lo que vemos nos deja helados. No hay combate.");
                Menu(
                    (107, "...")
                );
                break;

            case 107:
                Display("", "Los soldados en las murallas no están en posición de defensa. Al contrario, nos reciben con saludos y sonrisas cómplices.");
                Menu(
                    (108, "...")
                );
                break;

            case 108:
                show(3); // Muestra a General Mondragón
                Display("", "El General MANUEL MONDRAGÓN está en el patio, rodeado de oficiales porfiristas, revisando cañones como si preparara una exhibición. Es la guarida de los lobos.");
                Menu(
                    (109, "...")
                );
                break;

            case 109:
                hide(3); // Oculta a General Mondragón
                show(2); // Muestra a Capitán Hernández
                Display("Capitán Hernández", "(Sonriendo por primera vez) Bienvenidos al lado correcto de la historia, muchachos.");
                Menu(
                    (110, "...")
                );
                break;

            case 110:
                hide(2); // Oculta al Capitán Hernández
                Display("Carlos", "(Jesús y yo nos miramos, el horror reflejado en nuestros rostros. No somos refuerzos, somos prisioneros. Hemos sido engañados).");
                Menu(
                    (111, "Traidor..."),
                    (111, "Tremendo..."),
                    (111, "Lo suponía...")
                );
                break;

            case 111:
                show(7); // Muestra a Jesús
                Display("Jesús", "Nos tendieron una trampa...");
                Menu(
                    (112, "...")
                );
                break;

            case 112:
                hide(7); // Oculta a Jesús
                show(2); // Muestra a Capitán Hernández
                Display("", "El Capitán Hernández nos empuja hacia un cuarto oscuro que huele a humedad y pólvora.");
                Menu(
                    (113, "...")
                );
                break;

            case 113:
                show(2); // Muestra a Capitán Hernández
                Display("Capitán Hernández", "Quédense aquí. No hagan estupideces. Ya veremos qué hacemos con ustedes.");
                Menu(
                    (114, "...")
                );
                break;

            case 114:
                hide(2); // Oculta a Capitán Hernández
                SubEscena(8); // Subescena: Cuarto de Encierro (Simple)
                              // SFX: Sonido de Cerrojo/Puerta Pesada
                Display("", "La pesada puerta de madera se cierra, y el sonido del cerrojo es definitivo. Estamos atrapados.");
                Menu(
                    (115, "...")
                );
                break;

            // --- Transición: Día 2 ---
            case 115:
                 // Asegura que no haya personajes
                SubEscena(11); // Subescena: Pantalla de Transición (Texto)
                Display("", "Día 2: 10 de febrero. El Silencio y el Ruido.");
                // SFX: AMBIENTE - Silencio opresivo, ecos lejanos de batalla.
                Menu(
                    (116, "...")
                );
                break;

            case 116:
                SubEscena(8); // Cuarto de Encierro (Simple)
                Display("", "El segundo día es una tortura de incertidumbre. Solo se escuchan los ecos lejanos de la batalla y los gritos de los oficiales rebeldes.");
                Menu(
                    (117, "...")
                );
                break;

            case 117:
                Display("", "La inacción es enloquecedora.");
                Menu(
                    (118, "...")
                );
                break;

            case 118:
                show(7); // Muestra a Jesús
                Display("Jesús", "(Golpeando la pared con el puño) ¡Maldita sea! ¡Debí saberlo! ¡La cara de ese capitán apestaba a traición! Nuestros compañeros deben estar pensando que desertamos.");
                Menu(
                    (119, "...")
                );
                break;

            case 119:
                Display("Carlos", "Cálmate. Si perdemos la cabeza aquí dentro, estamos muertos.");
                Menu(
                    (120, "...")
                );
                break;

            case 120:
                hide(7);
                show(0); // Muestra a Jesús
                Display("Jesús", "¿Y qué propones que hagamos? ¿Rezar? Afuera se está decidiendo el futuro de México y nosotros estamos aquí, encerrados como ratas.");
                Menu(
                    (302, "Propongo esperar. Observar. Encontrar una debilidad."),
                    (304, "Tienes razón, es desesperante. Pero un error nos costará la vida."),
                    (305, "Quizás... quizás ellos ganen. ¿Has pensado en eso?")
                );
                break;

            case 302:
                show(0); // Muestra a Jesús
                Display("Jesús", "¿Esperar? ¿Esperar a qué, Carlos? ¿A que terminen de matar a todos los que defendimos ayer? .");
                Menu(
                    (303, "...")
                );
                break;

            case 303:
                show(0); // Muestra a Jesús
                Display("Jesús", "Está bien. Eres el que piensa. Yo... yo esperaré. Pero no me pidas que me guste.");
                Menu(
                    (122, "...")
                );
                break;

            case 304:
                show(0); // Muestra a Jesús
                Display("Jesús", "Lo sé. Lo sé. Es solo que... la rabia me ciega. Sentirnos tan inútiles... es peor que una bala. Pero tienes razón. Un movimiento en falso y se acaba. Tenemos que ser listos.");
                Menu(
                    (122, "...")
                );
                break;

            case 305:
                show(0); // Muestra a Jesús
                Display("Jesús", "¿Que ganen?");
                Menu(
                    (306, "...")
                );
                break;

            case 306:
                show(0); // Muestra a Jesús
                Display("Jesús", "¿Los traidores?");
                Menu(
                    (307, "...")
                );
                break;

            case 307:
                show(0); // Muestra a Jesús
                Display("Jesús", "¿Los que les disparan a nuestros compañeros?");
                Menu(
                    (308, "...")
                );
                break;

            case 308:
                show(0); // Muestra a Jesús
                Display("Jesús", "No vuelvas a decir eso, Carlos. Ni en broma. Prefiero que me fusilen aquí mismo a pensar en unirme a ellos. No somos como ellos.");
                Menu(
                    (122, "...")
                );
                break;

            // --- Transición: Día 3 ---
            case 122:
                hide(0); // Oculta a Jesús
                SubEscena(11); // Subescena: Pantalla de Transición (Texto)
                Display("", "Día 3: 11 de febrero. El Corazón del Infierno.");
                // SFX: AMBIENTE - Bombardeo atronador, tierra temblando.
                Menu(
                    (123, "...")
                );
                break;

            case 123:
                SubEscena(8); // Cuarto de Encierro (Simple) - Se abre la puerta
                Display("", "La mañana del tercer día, la tierra comienza a temblar. Un bombardeo atronador se desata. El ruido es ensordecedor.");
                Menu(
                    (124, "...")
                );
                break;

            case 124:
                show(7); // Muestra a Jesús
                Display("Jesús", "¡Están bombardeando a nuestra gente! ¡A nuestros amigos!");
                Menu(
                    (125, "...")
                );
                break;

            case 125:
                hide(7); // Oculta a Jesús
                show(2); // Muestra a Capitán Hernández
                Display("", "La puerta se abre de golpe. Es el Capitán Hernández.");
                Menu(
                    (126, "...")
                );
                break;

            case 126:
                show(2); // Muestra a Capitán Hernández
                Display("Capitán Hernández", "¡De pie! Van a cambiar de alojamiento. ¡Muévanse!");
                Menu(
                    (127, "...")
                );
                break;

            case 127:
                hide(2); // Oculta al Capitán Hernández
                SubEscena(6); // Subescena: Patio Interior de La Ciudadela (Explorable)
                Display("", "Nos escolta a través del patio principal. La escena es dantesca. Artilleros rebeldes cargan y disparan los cañones sin cesar. El aire huele a pólvora quemada.");
                Menu(
                    (0, "Explorar") // El botón para iniciar la exploración "real"
                );
                break;

            // --- MODO EXPLORACIÓN: El Patio de los Traidores (Simulado narrativamente) ---
            // En tu juego real, este "Menu" llevaría a un estado de exploración.
            // Aquí, simplemente simulamos el recorrido.

            case 128: // Punto 1: Bandera pisoteada
                ciudadelaint++;
                Display("", "(Nuestros ojos se clavan en la bandera tricolor, la misma por la que juramos lealtad, que yace en un charco de lodo, pisoteada).");
                Menu(
                    (129, "...")
                );
                break;
            case 129:
                Display("Carlos", "Han manchado todo lo que creíamos. Pisan la bandera y se llaman a sí mismos salvadores. ¿Cómo pueden llamarse soldados?");
                Menu(
                    (403, "...")
                );
                break;

            case 130: // Punto 2: Cajas de municiones
                ciudadelaint++;
                Display("", "(Vemos cajas y cajas de municiones apiladas. Las marcas no son del ejército mexicano. Dicen 'Remington Arms Company, U.S.A.').");
                Menu(
                    (131, "...")
                );
                break;
            case 131:
                show(0); // Muestra a Jesús
                Display("Jesús", "(Diálogo en susurro) Mira eso, Carlos. Armas gringas. ¿De dónde sacaron todo esto? Aquí hay más dinero y poder del que pensábamos.");
                Menu(
                    (132, "...")
                );
                break;

            case 132:
                hide(0); // Oculta a Jesús
                Display("", "(El escalofrío que me recorre no es por el frío).");
                Menu(
                    (403, "...")
                );
                break;

            case 133: // Punto 3: Simpatizantes civiles
                ciudadelaint++;
                Display("", "(Cerca de la entrada, un grupo de señoras elegantes y hombres de bigote encerado reparten comida y cigarros a los soldados rebeldes, como si estuvieran en una kermés).");
                Menu(
                    (134, "...")
                );
                break;
            case 134:
                Display("Carlos", "Para ellos, esto es una fiesta. No escuchan los gritos de la gente que muere por sus ambiciones. Nos ven como salvadores, pero somos parte de su infierno.");
                Menu(
                    (403, "...")
                );
                break;

            case 135: // Punto 4: El General Mondragón
                ciudadelaint++;
                Display("", "(Vemos al General Mondragón, impasible en el centro del patio. No grita, no duda. Señala un punto en un mapa y sus oficiales asienten y corren).");
                Menu(
                    (136, "...")
                );
                break;
            case 136:
                show(0); // Muestra a Jesús
                Display("Jesús", "(Diálogo en susurro) Míralo. Tan tranquilo. Juega a ser dios con la vida de nuestros compañeros. Algún día alguien le hará pagar por esto.");
                Menu(
                    (403, "...")
                );
                break;

            case 137:
                hide(0); // Oculta a Jesús
                SubEscena(8); // Subescena: Cuarto de Encierro (Simple) - Nuevo cuarto
                Display("", "Nos encierran en un nuevo cuarto, más pequeño y oscuro. El bombardeo continúa, ahora con el conocimiento visual de la maquinaria de muerte que lo produce.");
                Menu(
                    (138, "...")
                );
                break;

            // --- Transición: Día 8 ---
            case 138:
                 // Asegura que no haya personajes
                SubEscena(11); // Subescena: Pantalla de Transición (Texto)
                Display("", "Día 8: 16 de febrero. La Fiesta de los Buitres.");
                // SFX: AMBIENTE - Silencio antinatural, música de piano lejana, risas.
                Menu(
                    (139, "...")
                );
                break;

            case 139:
                SubEscena(8); // Cuarto de Encierro (Simple)
                Display("", "Un silencio antinatural cae sobre La Ciudadela. El bombardeo ha cesado. Se ha pactado un armisticio de 24 horas.");
                Menu(
                    (140, "...")
                );
                break;

            case 140:
                Display("", "Lejos de ser un respiro, es una nueva forma de tortura. La Ciudadela se llena de visitantes de la alta sociedad. Hay música de piano y risas.");
                Menu(
                    (141, "...")
                );
                break;

            case 141:
                Display("", "Jesús y yo observamos la celebración con asco desde una ventana enrejada.");
                Menu(
                    (142, "...")
                );
                break;

            case 142:
                show(2); // Muestra a Capitán Hernández
                Display("", "El Capitán Hernández nos saca del cuarto.");
                Menu(
                    (143, "...")
                );
                break;

            case 143:
                show(2); // Muestra a Capitán Hernández
                Display("Capitán Hernández", "Se acabaron sus vacaciones. El General Mondragón quiere verlos.");
                Menu(
                    (144, "...")
                );
                break;

            case 144:
                hide(2); // Oculta a Capitán Hernández
                SubEscena(7); // Subescena: Interior de La Ciudadela (Despachos/Corredores)
                Display("", "Nos llevan a través de la grotesca fiesta hasta el despacho del General. Mondragón está de pie, estudiando un mapa, con una copa de coñac en la mano.");
                Menu(
                    (145, "...")
                );
                break;

            case 145:
                show(3); // Muestra a General Mondragón
                Display("General Mondragón", "El armisticio se acaba en unas horas. Y el Presidente sigue sin renunciar. Es un iluso sentimental. Es hora de aumentar la presión.");
                Menu(
                    (146, "...")
                );
                break;

            case 146:
                show(3); // Muestra a General Mondragón
                Display("General Mondragón", "Se gira y nos mira, sus ojos fríos no muestran ninguna emoción. Ustedes dos. Ya han tenido tiempo de reflexionar sobre su lealtad.");
                Menu(
                    (147, "...")
                );
                break;

            case 147:
                show(3); // Muestra a General Mondragón
                Display("General Mondragón", "Tomen un fusil y suban a la torre de la iglesia del Campo Florido. Desde allí tienen una vista perfecta de la entrada del Palacio. Dispararán a todo soldado leal que vean.");
                Menu(
                    (148, "...")
                );
                break;

            case 148:
                hide(3); // Oculta a General Mondragón
                Display("", "La orden es una daga de hielo. Nos están ordenando asesinar a nuestros propios hermanos de armas.");
                Menu(
                    (149, "...")
                );
                break;

            case 149:
                show(7); // Muestra a Jesús
                Display("Jesús", "(En un susurro desesperado a Carlos) No podemos hacer esto. Es traición. Es asesinar a nuestra gente.");
                Menu(
                    // --- DECISIÓN FINAL DE RAMA B ---
                    (1002, "No, mi General. Somos leales al Presidente Madero."), // RAMA B - Final 1
                    (1003, "Sí, mi General.")                                  // RAMA B - Final 2
                );
                break;

            // ====================================================================================================
            // --- RAMA C: Atrapados en el Medio (Buscar Refugio) ---
            // ====================================================================================================

            case 200: // Día 1: 9 de febrero. Continuación de la decisión (Opción 3)
                notification("Abandonaste tu puesto");
                SubEscena(2); // Subescena: Patio del Palacio Nacional (Caótico) - Último punto conocido
                Display("Carlos", "¡Ninguno! ¡Esto es una locura! ¡Salgamos de aquí!");
                Menu(
                    (201, "...")
                );
                break;

            case 201:
                SubEscena(4); // Subescena: Calles de la Ciudad (Caos Explorable) - Empiezan a huir
                Display("", "Aprovechando el caos, Jesús y yo nos escabullimos por una puerta lateral del Palacio. Corremos por las calles, arrancándonos las insignias militares.");
                Menu(
                    (202, "...")
                );
                break;

            case 202:
                Display("", "La ciudad es una pesadilla de barricadas y cuerpos en las aceras. Ya no somos soldados, somos solo dos jóvenes tratando de sobrevivir.");
                Menu(
                    (203, "...")
                );
                break;

            case 203:
                show(7); // Muestra a Jesús
                Display("Jesús", "(Con la respiración agitada, mirando sus manos vacías) ¿Y ahora qué, Carlos? No somos de un bando ni del otro. Para todos somos traidores.");
                Menu(
                    (204, "...")
                );
                break;

            case 204:
                Display("Carlos", "Ahora sobrevivimos. Agachamos la cabeza, esperamos a que se maten entre ellos y, cuando el humo se disipe, volvemos a casa. Esto ya no es nuestra lucha.");
                Menu(
                    (205, "...")
                );
                break;

            case 205:
                show(7); // Muestra a Jesús
                Display("Jesús", "(Con amargura) ¿Seguro? Porque se siente como que acabamos de declararle la guerra al mundo entero.");
                Menu(
                    (206, "...")
                );
                break;

            case 206:
                hide(7); // Oculta a Jesús
                SubEscena(9); // Subescena: Interior de Iglesia Abandonada
                Display("", "Nos refugiamos en una iglesia abandonada.");
                // SFX: AMBIENTE - Silencio de iglesia, eco.
                Menu(
                    (207, "...")
                );
                break;

            // --- Transición: Día 3 ---
            case 207:
                 // Asegura que no haya personajes
                SubEscena(11); // Subescena: Pantalla de Transición (Texto)
                Display("", "Día 3: 11 de febrero.");
                // SFX: AMBIENTE - Bombardeo constante y atronador, vibración.
                Menu(
                    (208, "...")
                );
                break;

            case 208:
                SubEscena(9); // Interior de Iglesia Abandonada
                Display("", "Llevamos dos días escondidos. El bombardeo constante hace vibrar el suelo. Cada cañonazo es un recordatorio de nuestra impotencia.");
                Menu(
                    (209, "...")
                );
                break;

            case 209:
                Display("", "El hambre, que antes era una molestia, ahora es un dolor agudo.");
                Menu(
                    (210, "...")
                );
                break;

            case 210:
                show(0); // Muestra a Jesús
                Display("Jesús", "No han dejado de disparar en todo el día. Dicen que el Reloj Chino de Bucareli ya no existe... lo hicieron pedazos.");
                Menu(
                    (211, "...")
                );
                break;

            case 211:
                Display("Carlos", "Escuché a unos civiles gritar que los rebeldes atacaron la cárcel de Belén. La ciudad debe estar llena de criminales sueltos.");
                Menu(
                    (212, "...")
                );
                break;

            case 212:
                show(0); // Muestra a Jesús
                Display("Jesús", "(Tocándose el estómago) Genial. Soldados, rebeldes y ahora también bandidos. Y nosotros sin un mendrugo de pan.");
                Menu(
                    (213, "No podemos pensar en eso ahora. Solo importa sobrevivir al día de hoy."),
                    (310, "A veces me pregunto si hicimos lo correcto... Quizás debimos quedarnos."),
                    (311, "Al final, no importa el uniforme. En esta guerra, todos somos iguales.")
                );
                break;

            case 213:
                // Adaptación de las respuestas de Jesús según la elección
                show(0); // Muestra a Jesús
                Display("Jesús", "Tienes razón... Tienes razón. Un día a la vez. Pensar en todo lo demás es volverse loco. Bueno... un día a la vez.");
                Menu(
                    (214, "...")
                );
                break;

            case 310:
                // Adaptación de las respuestas de Jesús según la elección
                show(0); // Muestra a Jesús
                Display("Jesús", "¡No digas eso mi amor! Ni lo pienses. Ya lo hicimos, Carlos. Mirar atrás solo sirve para tropezar con los muertos. ¿Entiendes? Ya no hay vuelta atrás.");
                Menu(
                    (214, "...")
                );
                break;

            case 311:
                // Adaptación de las respuestas de Jesús según la elección
                show(0); // Muestra a Jesús
                Display("Jesús", "Cállate... no hables así. Suenas como uno de esos viejos que ya se rindieron. Me das más miedo que los cañones de allá afuera.");
                Menu(
                    (214, "...")
                );
                break;

            case 214:
                hide(0); // Oculta a Jesús
                         // SFX: Crujido de Puerta/ráfaga de viento
                Display("", "La puerta de la iglesia cruje con una ráfaga de viento, y ambos se sobresaltan, llevando instintivamente la mano a donde antes llevaban el fusil. No hay nada. Están indefensos.");
                Menu(
                    (215, "...")
                );
                break;

            // --- Transición: Día 4 ---
            case 215:
                 // Asegura que no haya personajes
                SubEscena(11); // Subescena: Pantalla de Transición (Texto)
                Display("", "Día 4: 12 de febrero.");
                // SFX: AMBIENTE - Goteo de agua, ruidos de estómago.
                Menu(
                    (216, "...")
                );
                break;

            case 216:
                SubEscena(9); // Interior de Iglesia Abandonada
                Display("Carlos", "El hambre es insoportable. El agua de la pila bautismal se está acabando y tiene un sabor a moho. La necesidad de salir es ahora más fuerte que el miedo.");
                Menu(
                    (217, "...")
                );
                break;

            case 217:
                Display("Carlos", "No podemos seguir así, Jesús. El agua se acabó y no hemos comido nada sólido en tres días. Tenemos que salir a buscar algo, lo que sea.");
                Menu(
                    (218, "...")
                );
                break;

            case 218:
                show(7); // Muestra a Jesús
                Display("Jesús", "Es un suicidio. Allá afuera te matan por un pedazo de pan.");
                Menu(
                    (219, "Es más suicida quedarse aquí a morir de hambre."),
                    (219, "Iremos juntos. Nos cuidaremos la espalda."),
                    (219, "Esperemos a que anochezca. Será más seguro.")
                );
                break;

            case 219:
                hide(7); // Oculta a Jesús
                         // SFX: Bombardeo disminuye.
                SubEscena(5); // Subescena: Calles de la Ciudad (Caos Explorable)
                Display("", "Esperamos a que el bombardeo disminuya un poco y, con el corazón en la garganta, nos asomamos a la calle. La desolación es absoluta.");
                Menu(
                    (0, "Explorar") // El botón para iniciar la exploración "real"
                );
                break;

            // --- MODO EXPLORACIÓN: La Calle de los Olvidados (Simulado narrativamente) ---

            case 220: // Punto 1: Barricada improvisada
                olvidadosint++;
                Display("", "(Nos acercamos a una barricada hecha con adoquines, los restos de un piano y el cuerpo hinchado de un caballo. Un monumento anónimo al caos).");
                Menu(
                    (221, "...")
                );
                break;
            case 221:
                Display("Carlos", "Unos se matan por defender esto, otros por tomarlo. ¿De qué sirvió todo esto? El caballo es el único que parece haber entendido la estupidez de la guerra.");
                Menu(
                    (401, "...")
                );
                break;

            case 222: // Punto 2: Periódico ensangrentado
                olvidadosint++;
                Display("", "(La página de un periódico pegada al suelo por la lluvia y la sangre. El titular apenas legible dice: 'EL PRESIDENTE PROMETE PAZ'. La ironía es brutal).");
                Menu(
                    (223, "...")
                );
                break;
            case 223:
                show(7); // Muestra a Jesús
                Display("Jesús", "Mira eso. Paz... Nos están ahogando en plomo y ellos siguen escribiendo mentiras en sus papeles. ¿Crees que alguien todavía les cree?");
                Menu(
                    (224, "...")
                );
                break;

            case 224:
                hide(7); // Oculta a Jesús
                Display("", "(El papel se desgarra al intentar levantarlo, como la esperanza).");
                Menu(
                    (401, "...")
                );
                break;

            case 225: // Punto 3: Civil muerto
                olvidadosint++;
                Display("", "(El cuerpo de un hombre mayor, vestido de civil, yace junto a una pared. En su mano aún aprieta un rosario. No era un soldado).");
                Menu(
                    (226, "...")
                );
                break;
            case 226:
                Display("Carlos", "Él no eligió ningún bando. Solo quería vivir. Y míralo ahora. ¿Será ese nuestro destino? ¿Morir como desconocidos en una guerra ajena?");
                Menu(
                    (401, "...")
                );
                break;

            case 227: // Punto 4: Tienda saqueada (Panadería)
                Display("", "(Se observa la vitrina de una panadería hecha añicos. El interior está oscuro y en desorden. Podría quedar algo de comida, pero también podría haber alguien adentro. Es una invitación y una trampa).");
                Menu(
                    (228, "Entrar a la panadería."), // Activa la decisión táctica
                    (238, "Seguir buscando.")          // Activa la otra ruta
                );
                break;

            // --- Decisión Táctica - Panadería ---
            case 228: // Entrar a la panadería
                SubEscena(12);
                      // SFX: Sonido de cristales rotos al pisar.
                Display("", "Entramos con cuidado, pisando sobre cristales rotos. El olor a pan quemado y a humedad lo impregna todo. Se escucha un ruido en la trastienda.");
                Menu(
                    (229, "...")
                );
                break;
            case 229:
                Display("", "Nos escondemos detrás del mostrador. De la oscuridad emerge una niña pequeña, no mayor de seis años, con los ojos llenos de terror.");
                Menu(
                    (230, "...")
                );
                break;
            case 230:
                show(5); // Muestra a Niña (de la Panadería)
                Display("Niña", "(Llorando en silencio) ¿Ustedes... ustedes son de los malos?");
                Menu(
                    (231, "...")
                );
                break;
            case 231:
                hide(5); // Oculta a Niña
                show(0); // Muestra a Jesús
                Display("Jesús", "No, pequeña. No somos nadie. ¿Estás sola?");
                Menu(
                    (232, "...")
                );
                break;
            case 232:
                hide(0); // Oculta a Jesús
                show(5); // Muestra a Niña
                Display("Niña", "Mi mamá... no despierta.");
                Menu(
                    (233, "...") // Continúa con la tragedia y decisión moral
                );
                break;
            case 233:
                hide(5); // Oculta a Niña
                Display("", "La niña nos guía a un pequeño almacén donde una mujer yace inmóvil. Una bala perdida. La tragedia es silenciosa y absoluta.");
                Menu(
                    (234, "...")
                );
                break;
            case 234:
                show(0); // Muestra a Jesús
                Display("", "Jesús encuentra un saco casi vacío con unos cuantos bolillos duros como piedras. Veo una pequeña caja de madera con galletas de animalitos.");
                Menu(
                    (235, "Tomar toda la comida. (La supervivencia es lo primero)."), // RAMA C - Sub-Final 1
                    (236, "Dejarle las galletas a la niña.")                        // RAMA C - Sub-Final 2
                );
                break;

            case 235: // Entrar a la panadería - Tomar toda la comida
                notification("Ratero!");
                hide(0); // Oculta a Jesús
                Display("Carlos", "(Salgo con más provisiones, pero la imagen de la niña sola me perseguirá. La supervivencia es lo primero, ¿verdad?)");
                Menu(
                    (237, "...") // Salir de la panadería
                );
                break;

            case 236: // Entrar a la panadería - Dejar las galletas a la niña
                hide(0); // Oculta a Jesús
                Display("Carlos", "(Coloco la caja de galletas junto a la niña. Es un pequeño gesto de humanidad en medio de la barbarie. Salimos de la panadería con los bolillos y un peso aún mayor en el alma).");
                Menu(
                    (237, "...") // Salir de la panadería
                );
                break;

            case 237:
                SubEscena(5); // Volvemos a las calles (Caos Explorable)
                Display("Carlos", "Volvemos a las calles, con algo en el estómago, pero con el corazón más pesado.");
                Menu(
                    (240, "...") // Ir al punto de encuentro después de la búsqueda
                );
                break;

            // --- Decisión Táctica - Seguir buscando (ruta alternativa a la panadería) ---
            case 238: // Seguir buscando (del case 227)
                Display("Carlos", "No me gusta. Demasiado arriesgado. Sigamos.");
                Menu(
                    (239, "...")
                );
                break;
            case 239:
                Display("", "Decidimos evitar la panadería y nos adentramos en una calle silenciosa, donde el hambre se siente más aguda que el miedo.");
                Menu(
                    (240, "...")
                );
                break;
            case 240:
                Display("", "Al pasar junto a una tienda de abarrotes con la puerta destrozada, vemos un movimiento.");
                Menu(
                    (241, "...")
                );
                break;
            case 241:
                Display("", "Escondidos, observamos a una ANCIANA recogiendo granos de maíz esparcidos por el suelo polvoriento. Entramos lentamente, con las manos en alto para no asustarla.");
                Menu(
                    (242, "...")
                );
                break;
            case 242:
                show(0); // Muestra a Jesús
                Display("Jesús", "(En voz baja) Señora... no queremos hacerle daño. Solo buscamos algo que comer.");
                Menu(
                    (243, "...")
                );
                break;
            case 243:
                hide(0); // Oculta a Jesús
                Display("", "La anciana nos mira con ojos cansados. Sin decir una palabra, divide el pequeño montón de maíz que ha recogido y nos ofrece la mitad en un trozo de tela.");
                Menu(
                    (244, "...")
                );
                break;
            case 244:
                Display("Anciana", "Tomen. Lo necesitan mas que yo."); // La anciana no es un personaje con sprite
                Menu(
                    (245, "...")
                );
                break;
            case 245:
                Display("Carlos", "(Aceptamos el gesto con un nudo en la garganta y nos alejamos. No hemos encontrado mucho, pero es suficiente. El silencioso acto de solidaridad de la anciana nos pesa más que cualquier sermón).");
                Menu(
                    (246, "...")
                );
                break;

            // --- Transición: Día 5 al 9 ---
            case 246:
                 // Asegura que no haya personajes
                SubEscena(11); // Subescena: Pantalla de Transición (Texto)
                Display("", "Día 5 al 9: La Larga Espera.");
                // SFX: AMBIENTE - Goteo de agua, ruidos de rata, bombardeo lejano.
                Menu(
                    (247, "...")
                );
                break;

            case 247:
                SubEscena(10); // Subescena: Sótano Inundado
                Display("", "Logramos volver a un nuevo escondite, un sótano inundado. Los días siguientes son una tortura monótona. Racionamos la comida.");
                Menu(
                    (248, "...")
                );
                break;

            case 248:
                Display("", "Escuchamos los rumores de un armisticio que se rompe, de la traición de Huerta, de la intervención del embajador gringo. La ciudad se ha vuelto una prisión al aire libre.");
                Menu(
                    (249, "...")
                );
                break;

            case 249:
                Display("", "La esperanza de que la lucha termine se va desvaneciendo, reemplazada por una resignación gris.");
                Menu(
                    (250, "...")
                );
                break;

            case 250:
                show(6); // Muestra a Jesús
                Display("Jesús", "(Masticando un pedazo de pan duro) ¿Sabes qué es lo peor? Que ya ni siquiera sé por quién sentir coraje. ¿Por los rebeldes? ¿Por los leales? ¿O por nosotros, por habernos acobardado?");
                Menu(
                    (251, "...")
                );
                break;

            case 251:
                Display("Carlos", "Yo solo siento coraje por tener hambre. Y por tener miedo todo el tiempo.");
                Menu(
                    (252, "...")
                );
                break;

            // --- Transición: Día 10 ---
            case 252:
                hide(6); // Oculta a Jesús
                SubEscena(11); // Subescena: Pantalla de Transición (Texto)
                Display("", "Día 10: 18 de febrero.");
                // SFX: AMBIENTE - Silencio tenso, pasos lejanos.
                Menu(
                    (253, "...")
                );
                break;

            case 253:
                SubEscena(5); // Volvemos a Calles de la Ciudad (Caos Explorable) - Para la huida
                Display("", "Se corre la voz de que Madero ha sido arrestado. Que la lucha ha terminado. Creyendo que el peligro ha pasado, decidimos intentar nuestra última carrera hacia las afueras de la ciudad.");
                Menu(
                    (254, "...")
                );
                break;

            case 254:
                Display("", "Pero esa noche, la suerte se nos acaba. Mientras cruzamos una calle oscura, una patrulla de soldados nos intercepta. No llevan insignias. Son irregulares, liderados por un SARGENTO borracho.");
                // SFX: Sonido de pasos pesados, voces de hombres.
                Menu(
                    (255, "...")
                );
                break;

            case 255:
                show(4); // Muestra a Sargento (Borracho)
                Display("Sargento", "Vaya, vaya. Dos ratas sin uniforme. ¿Espías maderistas? ¿O desertores? Da lo mismo. Vacíen los bolsillos.");
                Menu(
                    (256, "...")
                );
                break;

            case 256:
                hide(4); // Oculta a Sargento Borracho
                Display("Carlos", "(Jesús y yo entregamos lo poco que tenemos). No somos nadie, sargento. La lucha ya terminó. Solo queremos llegar a casa.");
                Menu(
                    (257, "...")
                );
                break;

            case 257:
                show(4); // Muestra a Sargento (Borracho)
                Display("Sargento", "(Riendo) La lucha nunca termina, muchacho. Solo cambia de dueños. Y hoy, nadie llega a casa.");
                Menu(
                    (1004, "...") // Fin de la Rama C, lleva a la cinemática final.
                );
                break;

            case 1000: // FINAL MALO - El Sacrificio del Héroe (Si defendiste el Palacio y Carlos se ofreció)
                hide(1);
                notification("Fuiste por la municion");
                SubEscena(2); // Fondo: Patio del Palacio Nacional (Caótico) - Contexto visual
                Display("Carlos", "¡Yo voy, mi Teniente!");
                Menu(
                    (10001, "...")
                );
                break;

            case 10001:
                // SFX: Balas silbando, impacto de bala.
                Display("", "Corres a través del patio bajo una lluvia de balas. Llegas al polvorín, cargas una caja pesada y emprendes el camino de regreso.");
                Menu(
                    (10002, "...")
                );
                break;

            case 10002:
                Display("", "A mitad del patio, un dolor ardiente te atraviesa el pecho. Caes de rodillas. Tu última visión es el rostro de Jesús, gritando tu nombre desde la barricada.");
                Menu(
                    (10003, "...")
                );
                break;

            case 10003:
                SubEscena(11); // Fondo Oscuro (o una imagen de lápida/silueta de Jesús)
                               // SFX: Grito de Jesús lejano, luego silencio.
                Display("", "Mueres como un soldado leal, defendiendo un gobierno que ya había sido traicionado por sus generales. Jesús sobrevive, pero con el recuerdo imborrable de tu muerte.");
                Menu(
                    (602, "FIN") // Lleva al menú principal o créditos.
                );
                break;

            case 1001: // FINAL - MUERTE DEL COMPAÑERO (Si defendiste el Palacio y enviaste a Jesús)
                hide(1);
                notification("Enviaste a Jesus por la municion");
                SubEscena(2); // Fondo: Patio del Palacio Nacional (Caótico)
                Display("Carlos", "¡Jesús es más rápido! ¡Yo cubro!");
                Menu(
                    (10011, "...")
                );
                break;

            case 10011:
                show(0); // Muestra a Jesús
                         // SFX: Disparos de fusil, balascopias.
                Display("", "Jesús asiente, me da una última mirada y corre. Disparo hacia las azoteas para darle cobertura. Lo veo llegar al polvorín. Carga la caja. Corre de vuelta.");
                Menu(
                    (10012, "...")
                );
                break;
            case 10012:
                // SFX: Impacto de bala, grito de dolor.
                Display("", "Está casi a salvo cuando una bala lo alcanza en la espalda. Cae a pocos metros de la barricada. Corro a arrastrarlo, pero ya es tarde. Muere en mis brazos.");
                Menu(
                    (10013, "...")
                );
                break;
            case 10013:
                hide(0); // Oculta a Jesús
                SubEscena(11); // Fondo Oscuro (o una imagen de Carlos con Jesús en brazos)
                               // SFX: Lamento de Carlos, luego silencio.
                Display("", "Sobrevivo para ver la traición a, cargando con la culpa de haber enviado a mi amigo a la muerte.");
                Menu(
                    (602, "FIN")
                );
                break;

            case 1002: // FINAL - EL SACRIFICIO DEL HERMANO (Si fueron a La Ciudadela y rechazaron la orden)
                hide(7);
                notification("Te mantuviste fiel a Madero");
                SubEscena(7); // Fondo: Interior de La Ciudadela (Despachos/Corredores)
                show(3); // General Mondragón
                Display("Carlos", "¡No, General! ¡Somos leales al Presidente Madero!");
                Menu(
                    (10021, "...")
                );
                break;
            case 10021:
                hide(3); // General Mondragón
                Display("Mondragón", "(Sonríe fríamente) Qué lástima.");
                Menu(
                    (10022, "...")
                );
                break;
            case 10022:
                show(0); // Jesús
                         // SFX: Carga de fusiles, empujón fuerte.
                Display("", "Los guardias levantan sus fusiles. En ese instante, Jesús me empuja con todas sus fuerzas.");
                Menu(
                    (10023, "...")
                );
                break;
            case 10023:
                hide(0); // Jesús
                Display("Jesús", "¡Corre, Carlos! ¡CORRE!");
                Menu(
                    (10024, "...")
                );
                break;
            case 10024:
                // SFX: Disparos de fusil, gritos.
                Display("", "Jesús se abalanza sobre el guardia más cercano. Escucho los disparos mientras huyo. Logro escapar, pero él no.");
                Menu(
                    (10025, "...")
                );
                break;
            case 10025:
                SubEscena(11); // Fondo Oscuro (o una imagen de Carlos huyendo, con el recuerdo de Jesús)
                               // SFX: Ecos de disparos, pisadas de Carlos.
                Display("", "Sobrevivo gracias a su sacrificio, un desertor para un bando y un traidor para el otro, solo en una ciudad que ha perdido el alma.");
                Menu(
                    (612, "FIN")
                );
                break;

            case 1003: // FINAL MALO - LA OBEDIENCIA DEL TRAIDOR (Si fueron a La Ciudadela y aceptaron la orden)
                hide(7);
                notification("Aceptaste la orden");
                SubEscena(7); // Fondo: Interior de La Ciudadela (Despachos/Corredores) - Implicando la torre
                Display("Carlos", "...Sí, mi General.");
                Menu(
                    (10031, "...")
                );
                break;
            case 10031:
                
                Display("", "Subimos a la torre, con el alma helada. Desde allí, vemos el Palacio. Vemos a los soldados leales, nuestros antiguos compañeros.");
                Menu(
                    (10032, "...")
                );
                break;
            case 10032:
                show(7); // Jesús
                Display("Jesús", "No puedo, Carlos. No puedo.");
                Menu(
                    (10033, "...")
                );
                break;
            case 10033:
                // SFX: Disparo de fusil (uno solo, seco), gritos de oficiales.
                Display("", "Antes de que pueda responder, Jesús levanta su fusil y dispara, pero no hacia el Palacio. Dispara contra un oficial rebelde que está en la calle de abajo. Es un acto suicida.");
                Menu(
                    (10034, "...")
                );
                break;
            case 10034:
                // SFX: Ráfaga de disparos intensa, cuerpo cayendo.
                Display("", "Los tiradores rebeldes en la misma torre se giran y lo acribillan al instante. En el caos, logro escapar, marcado para siempre como el hombre que aceptó la orden que su amigo murió por rechazar.");
                Menu(
                    (10035, "...")
                );
                break;
            case 10035:
                hide(7); // Jesús
                SubEscena(11); // Fondo Oscuro (o imagen de Carlos solo, atormentado)
                               // SFX: Sonidos de caos, luego silencio opresivo.
                Display("", "Marcado para siempre como el hombre que aceptó la orden que su amigo murió por rechazar.");
                Menu(
                    (612, "FIN")
                );
                break;

            case 1004: // FINAL MÁS MALÍSIMO - La Muerte Anónima (Si desertaron - Rama C)
                notification("No puedes evadir tu destino");
                SubEscena(5); // Fondo: Calles de la Ciudad (Caos Explorable) - Implicando callejón
                show(4); // Sargento (Borracho)
                Display("Sargento", "La lucha nunca termina, muchacho. Solo cambia de dueños. Y hoy, nadie llega a casa.");
                Menu(
                    (10041, "...")
                );
                break;

            case 10041:
                hide(4); // Sargento (Borracho)
                         // SFX: Dos disparos secos y cercanos. Cuerpos cayendo.
                Display("", "El sargento hace una seña. No hay juicio, no hay preguntas. Solo el sonido seco de dos disparos en la oscuridad de un callejón.");
                Menu(
                    (10042, "...")
                );
                break;
            case 10042:
                SubEscena(11); // Fondo Oscuro
                               // SFX: Silencio total, solo ambiente de ciudad lejana.
                Display("", "Carlos y Jesús caen juntos, sus cuerpos anónimos sumándose a los cientos que cubren las calles de la capital. Su intento de escapar de la guerra solo los llevó a una muerte sin gloria, sin significado y sin testigos.");
                Menu(
                    (622, "FIN")
                );
                break;

            case 400:
                if (enfermeriaint < 4)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 77;
                    Guion();
                }
                break;

            case 401:
                if (olvidadosint < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 227;
                    Guion();
                }
                break;

            case 403:
                if (ciudadelaint < 4)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 137;
                    Guion();
                }
                break;

            case 602:
                Logros.DesbloquearNormal(8);
                endit("03_Outro", "El sacrificio del heroe");
                break;

            case 612:
                Logros.DesbloquearNormal(7);
                endit("03_Outro", "La obediencia del traidor");
                break;

            case 622:
                Logros.DesbloquearNormal(6);
                endit("03_Outro", "La Muerte Anónima");
                break;

        }
    }
}
