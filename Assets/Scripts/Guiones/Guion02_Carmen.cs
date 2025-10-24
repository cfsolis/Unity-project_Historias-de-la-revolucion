using UnityEngine;

public class Guion02_Carmen : GuionBase
{
    private int plazaR3int;
    private int plazaR2int;
    private int plazaR1int;
    private int transmisionint;
    private int oficinaint = 0;
    private int sotanoint = 0;
    private bool sotano = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        ComenzarDialogo(900);
        SubEscena(7);
    }

    public override void Guion()
    {
        // ==================================================
        // ORDEN DE IDs PARA EL ARRAY DE SPRITES
        // Sprites[0]: Don Julián
        // Sprites[1]: Agustín
        // Sprites[2]: Luisa
        // Sprites[3]: Vendedora / Vendedor
        // ==================================================
        // Sprites[4]: Julian Alegre
        // Sprites[5]: Agustin Alegre
        // Sprites[6]: Agustin Enojado
        // Sprites[7]: Luisa Preocupada
        // Sprites[8]: Luisa Triste

        switch (indiceGuion)
        {
            // =============================
            // CAPÍTULO 2 - Carmen telegrafista
            // =============================
            case 0:
                FinDialogo();
                break;

            case 1: // Encuentro con Don Julián
                show(0); // Muestra a Don Julián
                Display("Don Julián", "¡Buenos días, señorita Carmen! ¿Ya lista para mandar los chismes del gobierno?");
                Menu(
                    (2, "No son chismes, son noticias importantes."),
                    (5, "Si supiera usted lo que me toca leer…"),
                    (8, "Ni me recuerde, Don Julián, mejor cuénteme algo alegre.")
                );
                break;

            // --- Opción 1: Noticias importantes ---
            case 2:
                show(4);
                hide(0);
                Display("Don Julián", "¡Ah, caray! Así que ahora la señorita Carmen es guardiana de los secretos del país… Mire nomás.");
                Menu(
                    (3, "...")
                );
                break;

            case 3:
                Display("Don Julián", "Pero, entre nos, ¿no le pesa cargar con tantas 'importancias'?");
                Menu(
                    (4, "...")
                );
                break;

            case 4:
                Display("Carmen", "A veces pesa… pero alguien tiene que hacerlo.");
                Menu(
                    (11, "...")
                );
                break;

            // --- Opción 2: Lo que le toca leer ---
            case 5:
                show(4);
                hide(0);
                Display("Don Julián", "¡Jesús, María y José! No me diga eso, que me da curiosidad. ¿Qué será? ¿Rebeliones? ¿Cartas de amor de algún general?");
                Menu(
                    (6, "...")
                );
                break;

            case 6:
                Display("Carmen", "Un poco de todo, don Julián… pero créame, lo que menos sobra es pleito.");
                Menu(
                    (11, "...")
                );
                break;

            // --- Opción 3: Algo alegre ---
            case 8:
                show(4);
                hide(0);
                Display("Don Julián", "¿Alegre? Pues lo único alegre últimamente es que los frijoles no han subido de precio… todavía.");
                Menu(
                    (9, "...")
                );
                break;

            case 9:
                Display("Don Julián", "Pero si me permite, señorita Carmen, ojalá pronto haya motivos de verdad para sonreír.");
                Menu(
                    (10, "...")
                );
                break;

            case 10:
                Display("Carmen", "Yo también lo espero, don Julián… yo también lo espero.");
                Menu(
                    (11, "...")
                );
                break;

            // --- Diálogo común ---
            case 11:
                show(0);
                hide(4);
                Display("Don Julián", "Pero dígame una cosa, ¿no le da miedo andar entre tantos mensajes y soldados? Porque los que llevan noticias, aunque no quieran, se vuelven parte del juego.");
                Menu(
                    (12, "...")
                );
                break;

            case 12:
                Display("Carmen", "Miedo siempre da un poco, don Julián. Pero no tengo otra opción más que seguir.");
                Menu(
                    (13, "...")
                );
                break;

            case 13:
                Display("Don Julián", "Pues cuídese, muchacha. Los que cargan secretos, tarde o temprano pagan el precio.");
                Menu(
                    (14, "...")
                );
                break;

            case 14:
                Display("Carmen", "Ya lo sé, don Julián. Pero mientras me dejen, seguiré haciendo mi trabajo.");
                Menu(
                    (15, "...")
                );
                break;

            case 15:
                Display("Carmen", "Trabajo… a veces me pregunto si de verdad es eso, o si solo soy otra pieza en el tablero del gobierno.");
                Menu(
                    (16, "...")
                );
                break;

            // =============================
            // Escena: Oficina y exploración
            // =============================
            case 16:
                hide(0); // Oculta a Don Julián al cambiar de escena
                SubEscena(1);
                Display("", "Carmen llega a la oficina. Escritorios, cables, papeles, el telégrafo. Un retrato de Díaz cuelga en la pared.");
                Menu(
                    (0, "...")
                );
                break;

            case 17: // Escritorio
                oficinaint++;
                activables[0].SetActive(false);
                Display("", "Un viejo escritorio de madera, lleno de manchas de tinta. Aquí se escriben mensajes que pueden cambiar el rumbo del país.");
                if (oficinaint >= 4)
                {
                    Menu(
                    (22, "..."));
                }
                else
                {
                    Menu(
                    (0, "..."));
                }
                break;

            case 18: // Telégrafo
                oficinaint++;
                activables[1].SetActive(false);
                Display("", "Inventada en el siglo XIX, el telegrafo permite mandar mensajes en código Morse a cientos de kilómetros en minutos. Vital para federales y revolucionarios.");
                if (oficinaint >= 4)
                {
                    Menu(
                    (22, "..."));
                }
                else
                {
                    Menu(
                    (0, "..."));
                }
                break;

            case 19: // Retrato
                oficinaint++;
                activables[2].SetActive(false);
                Display("", "El presidente eterno. Para algunos, símbolo de orden y progreso; para otros, dictador que se aferra al poder.");
                if (oficinaint >= 4)
                {
                    Menu(
                    (22, "..."));
                }
                else
                {
                    Menu(
                    (0, "..."));
                }
                break;

            case 20: // Fotografía
                oficinaint++;
                activables[3].SetActive(false);
                Display("", "Compañeros de Carmen, todos empleados del gobierno. Algunos obedientes, otros con secretos en las manos.");
                if (oficinaint >= 4)
                {
                    Menu(
                    (22, "..."));
                }
                else
                {
                    Menu(
                    (0, "..."));
                }
                break;

            case 21: // Telegrama viejo
                Display("", "Fragmentos de un mensaje censurado. Apenas se lee: '...levantamiento… San Luis… noviembre 20…'");
                Menu(
                    (0, "")
                );
                break;

            // =============================
            // Escena: llega Agustín
            // =============================
            case 22:
                show(1); // Muestra a Agustín
                Display("Agustín", "¡Carmen! Buenos días. Espero que hoy tengamos una jornada tranquila… aunque ya sabe, los revoltosos no dejan de inventar cosas.");
                Menu(
                    (23, "...")
                );
                break;

            case 23:
                Display("Agustín", "Recuerde: si llega un mensaje sospechoso, lo revisa conmigo primero. El gobierno no quiere que circulen rumores. ¿Entendido?");
                Menu(
                    (24, "Sí, señor, como usted diga."), // Semilla obediencia
                    (27, "¿Y si el mensaje es verdad? La gente debería saberlo."), // Semilla rebelión
                    (30, "Lo que usted mande, jefe…") // Neutral
                );
                break;

            // --- Opción 1 Obediencia ---
            case 24:
                hide(1);
                show(5);
                Display("Agustín", "Así se habla, disciplina y orden. Con gente como usted, señorita Carmen, el país sigue en pie.");
                Menu(
                    (25, "...")
                );
                break;

            case 25:
                hide(5);
                show(1);
                Display("Carmen", "Haré lo que sea necesario, señor.");
                Menu(
                    (33, "...")
                );
                break;

            // --- Opción 2 Rebelión ---
            case 27:
                hide(1);
                show(6);
                Display("Agustín", "¿Verdad? Mire, muchacha, la 'verdad' siempre la dicta el gobierno, no la calle. Para eso estamos aquí, para mantener el orden.");
                Menu(
                    (28, "...")
                );
                break;

            case 28:
                hide(6);
                show(1);
                Display("Carmen", "Pues a veces el orden no basta…");
                Menu(
                    (33, "...")
                );
                break;

            // --- Opción 3 Neutral ---
            case 30:
                Display("Agustín", "Hmmm… noto un tonito en sus palabras, señorita. Recuerde que la oficina no es lugar para jugar con el deber.");
                Menu(
                    (31, "...")
                );
                break;

            case 31:
                Display("Carmen", "No se preocupe, jefe. El deber siempre se cumple.");
                Menu(
                    (33, "...")
                );
                break;

            // --- Continuación común ---
            case 33:
                Display("Agustín", "En fin. Solo hágame caso y no se meta en problemas. Uno nunca sabe quién escucha… ni quién toma nota.");
                Menu(
                    (34, "...")
                );
                break;

            case 34:
                Display("Carmen", "Entendido, señor.");
                Menu(
                    (35, "...")
                );
                break;

            case 35:
                Display("Agustín", "Muy bien, me esperan en el despacho. Siga con la rutina.");
                Menu(
                    (36, "...")
                );
                break;

            case 36:
                hide(1); // Oculta a Agustín porque se retira
                Display("", "Agustín se retira. La oficina queda en silencio, solo se oye el clic-clic del telégrafo.");
                Menu(
                    (37, "...")
                );
                break;

            case 37:
                Display("Sistema", "“De: Ferrocarriles Nacionales → Para: Estación Chihuahua.\r\nAsunto: Retraso en tren carguero por desperfecto mecánico. Llegada estimada: mañana.”");
                Menu(
                    (39, "...")
                );
                break;

            case 39:
                Display("Carmen", "Al menos estos mensajes no levantan dolores de cabeza…");
                Menu(
                    (40, "...")
                );
                break;

            case 40:
                Display("Sistema", "“De: Hacienda Federal → Para: Oficina en Ciudad Juárez.\r\nAsunto: Revisión de cuentas atrasadas. Se solicita reporte inmediato.”");
                Menu(
                    (41, "...")
                );
                break;

            case 41:
                Display("Carmen", "Hacienda… siempre tan puntuales cuando se trata de cobrar.");
                Menu(
                    (42, "...")
                );
                break;

            case 42:
                Display("", "El telégrafo zumba distinto, la cinta corre más rápido. Carmen descifra el mensaje con cuidado.");
                Menu(
                    (43, "...")
                );
                break;

            case 43:
                Display("Sistema", "MENSAJE CONFIDENCIAL URGENTE\r\nDe: Secretaría de Guerra y Marina, Ciudad de México\r\nPara: Comandancia Militar, Ciudad Juárez\r\nFecha: Noviembre 20, 1910\r\n");
                Menu(
                    (44, "...")
                );
                break;

            case 44:
                Display("Sistema", "Confirmado: Francisco I. Madero ha cruzado la frontera. Aplique la ley marcial. Alerta a las tropas y culmine la represión. Establezca puntos de vigilancia. Arreste a todo sospechoso de subversión. Mantenga la paz y el orden a toda costa. Envíe informe cada dos horas.\r\n");
                Menu(
                    (45, "...")
                );
                break;

            case 45:
                Display("Carmen", "Entonces… es cierto. Madero está aquí. Y lo primero que ordenan es represión… Si mando esto, muchos van a caer presos o peor. Si lo callo, me juego mi vida.");
                Menu(
                    (46, "...")
                );
                break;

            case 46: // Agustín aparece
                show(1); // Muestra a Agustín
                Display("Agustín", "¿Algún telegrama, Carmen? Tiene cara de haber leído algo pesado. Muéstremelo.");
                Menu(
                    (47, "[Obedecer y entregar el mensaje]"),
                    (51, "[Ocultar el mensaje]"),
                    (57, "[Reenviar el mensaje alterado]")
                );
                break;

            case 47:
                notification("Decidiste entregar el mensaje");
                Display("Carmen", "Sí, señor. Aquí está el mensaje, tal como llegó");
                Menu(
                    (48, "...")
                );
                break;

            case 48:
                hide(1);
                show(5);
                Display("Agustín", "Bien hecho. Con gente como usted, podemos mantener todo bajo control. Siga así, Carmen, su dedicación no pasa desapercibida.");
                Menu(
                    (49, "...")
                );
                break;

            case 49:
                Display("Carmen", "Solo cumplí mi deber… ¿no?");
                Menu(
                    (50, "...")
                );
                break;

            case 50:
                hide(5); // Oculta a Agustín al finalizar la escena
                Display("", "Gracias al telegrama, el ejército se moviliza rápidamente en Juárez. Esa noche hay redadas, golpes en las calles, hombres arrestados sin explicación.\r\nCarmen regresa a casa exhausta, escuchando a las familias llorar afuera del cuartel.");
                Menu(
                    (290, "...")
                );
                break;

            /////////////////////////////////////////

            case 51:
                sotano = true;
                notification("Decidiste ocultar el mensaje");
                Display("Carmen", "Señor, todavía estoy revisando algunos detalles del mensaje antes de pasarlo");
                Menu(
                    (52, "...")
                );
                break;

            case 52:
                hide(1);
                show(6);
                Display("Agustín", "Hmm… “detalles”, dice. Muy bien, pero no olvide que todo debe llegar puntual. Últimamente llegan demasiados mensajes raros.");
                Menu(
                    (53, "...")
                );
                break;

            case 53:
                hide(6); // Oculta a Agustín al finalizar la escena
                Display("", "Carmen guarda el mensaje en secreto, intentando disimular, pero su nerviosismo no pasa desapercibido.");
                Menu(
                    (54, "...")
                );
                break;

            case 54:
                Display("", "Más tarde, Agustín revisa la bandeja de mensajes y descubre que algo falta; su desconfianza se confirma y decide tomar medidas. Esa misma tarde, Carmen es llevada a una sala de interrogatorios, enfrentando las consecuencias de su desobediencia.");
                Menu(
                    (55, "...")
                );
                break;

            case 55:
                Display("", "La orden no llegó al cuartel a tiempo, lo que permitió que algunas patrullas se retrasaran y varios revolucionarios se movieran sin ser arrestados, aunque ahora Carmen paga el precio. La tensión crece mientras permanece bajo vigilancia");
                Menu(
                    (56, "...")
                );
                break;

            case 56:
                
                Display("Carmen", "Hoy pagué por mi decisión… pero no puedo arrepentirme del todo");
                Menu(
                    (63, "...")
                );
                break;

            ////////////////////////////
            ///

            case 57:
                notification("Decidiste modificar el mensaje");
                Display("Carmen", "Ya lo he transmitido, señor, todo en orden.");
                Menu(
                    (58, "...")
                );
                break;

            case 58:
                Display("Agustín", "Excelente. Si continúa así, esta oficina va a estar en perfectas condiciones. Buen trabajo, Carmen.");
                Menu(
                    (59, "...")
                );
                break;

            case 59:
                Display("", "Carmen altera cuidadosamente el mensaje antes de enviarlo, suavizando la orden de represión");
                Menu(
                    (60, "...")
                );
                break;

            case 60:
                Display("Carmen", "Si descubren esto, se acaba mi vida…");
                Menu(
                    (61, "...")
                );
                break;

            case 61:
                Display("", "Carmen respira agitada al regresar a casa, con las manos aun temblando. Pero dentro de ella nace una chispa de orgullo.");
                Menu(
                    (62, "...")
                );
                break;

            case 62:
                hide(1); // Oculta a Agustín al finalizar la escena
                Display("", "Esa misma noche, un desconocido la intercepta en la calle: un enlace rebelde que la felicita en clave. Sin saberlo, Carmen acaba de entrar a una red secreta de informantes.");
                Menu(
                    (390, "...")
                );
                break;

            // =============================
            // RAMA 2 - Ocultar el telegrama (Encarcelamiento y Democión)
            // =============================

            case 63: // Narración parte 1
                SubEscena(10);
                Display("", "Tras semanas en una celda, donde conoció el verdadero rostro de la oposición al régimen, Carmen es liberada.");
                Menu(
                    (64, "...")
                );
                break;

            case 64: // Narración parte 2
                Display("", "Sin embargo, no vuelve a su antiguo puesto. La \"falta de pruebas\" para condenarla no borra la mancha de la sospecha. Agustín la degrada a un puesto inferior: archivera.");
                Menu(
                    (65, "...")
                );
                break;

            case 65: // Narración parte 3
                SubEscena(2);
                Display("", "Ya no transmite mensajes urgentes; ahora se pasa el día organizando telegramas viejos en un sótano polvoriento, lejos del corazón de la información.");
                Menu(
                    (66, "...")
                );
                break;

            case 66: // Diálogo de Agustín
                show(6); // Muestra a Agustín
                Display("Agustín", "Tendrá suerte de conservar un trabajo, Ortega. Aquí no puede hacer mucho daño.");
                Menu(
                    (67, "...")
                );
                break;

            case 67:
                Display("Agustín", "Quiero que organice el archivo de los últimos cinco años. Cada mensaje, cada orden. No quiero volver a saber de usted a menos que el sótano se incendie.");
                Menu(
                    (68, "...")
                );
                break;

            case 68: // Pensamiento de Carmen
                Display("Carmen", "\"Me quitó el poder del ahora, pero me dio las llaves del pasado. Entre estos papeles se esconde la historia de cada traición, de cada orden de represión.\"");
                Menu(
                    (69, "...")
                );
                break;

            case 69:
                hide(6); // Oculta a Agustín al finalizar la escena
                Display("Carmen", "\"Quizás... aquí pueda ser más útil que nunca.\"");
                Menu(
                    (0, "Continuar.") // Enlace al índice 0 para finalizar el diálogo.
                );
                break;

            // =============================
            // MODO EXPLORACIÓN - SÓTANO DE ARCHIVOS
            // =============================

            // --- Pila 1: Telegramas de Haciendas (Inicia en 70) ---
            case 70:
                sotanoint++;
                Display("", "Una serie de mensajes de hacendados de Chihuahua. La mayoría reportan \"incidentes con bandoleros\" o solicitan \"mano dura\" contra trabajadores que protestan.");
                Menu(
                    (71, "...")
                );
                break;

            case 71:
                Display("", "Uno detalla el castigo a un niño \"por insolencia\", pidiendo a los Rurales que lo dejen como ejemplo. El nombre del niño se desconoce, solo se sabe que le decían Juanito.");
                Menu(
                    (72, "...")
                );
                break;

            case 72:
                Display("Carmen", "\"Siempre la misma historia. Para ellos, un niño inocente que pide lo justo es un bandolero. Y el telégrafo es el arma que usan para aplastarlo.\"");
                Menu(
                    (1000, "Dejar de leer.") // Regresa al estado neutral para explorar otro objeto.
                );
                break;

            // --- Pila 2: Archivos de Ferrocarriles (Inicia en 80) ---
            case 80:
                sotanoint++;
                Display("", "Documentos sobre la logística del Ferrocarril Central. Reportes de retrasos, manifiestos de carga con equipo minero para compañías extranjeras y, más reciente, órdenes para dar prioridad a trenes militares sobre los de pasajeros.");
                Menu(
                    (81, "...")
                );
                break;

            case 81:
                Display("Carmen", "\"El 'progreso' del que tanto habla el Presidente. Vías para mover la riqueza del país hacia manos extrañas y soldados para protegerla. Nada para la gente.\"");
                Menu(
                    (1000, "Dejar de leer.") // Regresa al estado neutral.
                );
                break;

            // --- Pila 3: Mensajes Militares Recientes (Inicia en 90) ---
            case 90:
                sotanoint++;
                Display("", "Una caja con los mensajes de las últimas semanas que ya han sido procesados. Carmen encuentra uno que le llama la atención, fechado hace tres días.");
                Menu(
                    (91, "Leer el telegrama.")
                );
                break;

            case 91:
                Display("", "De: Comandancia Militar, Chihuahua\nPara: Unidades de Artillería, Cuartel Juárez\nAsunto: Reasignación táctica de unidad de artillería M1902.");
                Menu(
                    (92, "...")
                );
                break;

            case 92:
                Display("", "Contenido: Muevan la unidad 3A hacia el este, posición de resguardo en el Paso del Coyote. Esperen órdenes para apoyar operaciones contra insurgentes en la región de Ojinaga. Máxima discreción.");
                Menu(
                    (93, "...")
                );
                break;

            case 93:
                Display("Carmen", "\"Cañones... los están moviendo en secreto. No es una simple patrulla, se preparan para algo grande en el este.\"");
                Menu(
                    (1000, "Dejar la caja.") // Regresa al estado neutral.
                );
                break;

            // --- Pila 4: Reportes de Vigilancia (Inicia en 100) ---
            case 100:
                sotanoint++;
                Display("", "Una carpeta con el título \"Sujetos de Interés\". Dentro hay una lista de nombres de ciudadanos de Juárez bajo vigilancia por \"posibles simpatías maderistas\".");
                Menu(
                    (101, "...")
                );
                break;

            case 101:
                Display("", "La mayoría son maestros, periodistas y pequeños comerciantes. El nombre de \"Julián Mendoza, zapatero\" está en la lista.");
                Menu(
                    (102, "...")
                );
                break;

            case 102:
                Display("Carmen", "\"Don Julián... ¿Él también? Vigilan a todos. A cualquiera que se atreva a pensar diferente. Esta no es una guerra en las montañas, es una guerra en cada calle.\"");
                Menu(
                    (1000, "Cerrar la carpeta.") // Regresa al estado neutral.
                );
                break;

            // =============================
            // ESCENA - LLEGADA DE LUISA
            // =============================

            case 110:
                Display("", "El silencio del sótano es interrumpido por el sonido de pasos cuidadosos bajando la escalera de madera.");
                Menu(
                    (111, "...")
                );
                break;

            case 111:
                show(2); // Muestra a Luisa
                Display("", "Carmen se tensa por un instante, pero se relaja al ver que no es Agustín. Es Luisa, una de las oficinistas de arriba, una mujer joven de mirada perpetuamente cansada. Carga una pesada caja de archivos.");
                Menu(
                    (112, "...")
                );
                break;

            case 112:
                Display("Luisa", "Carmen... Con permiso. Aquí te traigo más muertos para enterrar.");
                Menu(
                    (113, "...")
                );
                break;

            case 113:
                Display("", "Deja la caja sobre la mesa con un ruido sordo que levanta una nube de polvo.");
                Menu(
                    (114, "...")
                );
                break;

            case 114:
                Display("Carmen", "Luisa. Con cuidado, esos escalones son traicioneros.");
                Menu(
                    (115, "...")
                );
                break;

            case 115:
                Display("", "Luisa se sacude las manos en el vestido y suspira, mirando a su alrededor con un escalofrío.");
                Menu(
                    (116, "...")
                );
                break;

            case 116:
                hide(2);
                show(8);
                Display("Luisa", "Allá arriba ya nadie habla, ¿sabes? Solo se escuchan las teclas del telégrafo y el miedo.");
                Menu(
                    (117, "...")
                );
                break;

            case 117:
                hide(8);
                show(7);
                Display("Luisa", "Ayer despidieron a Roberto, el de contabilidad, solo por un chiste que hizo sobre el bigote del Presidente. Su esposa vino a rogarle a Agustín, pero nada. Se fue sin un centavo.");
                Menu(
                    (118, "...")
                );
                break;

            case 118:
                hide(7);
                show(8);
                Display("Luisa", "A veces siento que nos están tapando la boca con tierra, de a poquito... y lo peor es que dejamos que lo hagan.");
                Menu(
                    (119, "...")
                );
                break;

            case 119: // Punto de decisión del jugador
                Display("", "Carmen siente el peso de las palabras de Luisa, que hacen eco con los secretos que acaba de leer.");
                Menu(
                    (120, "El silencio es lo que ellos quieren, Luisa. Es rendirse sin pelear."),
                    (130, "A veces, el silencio es lo único que nos mantiene a salvo. Las paredes oyen."),
                    (140, "¿Y qué ganaríamos hablando? Solo un viaje a la misma celda de la que yo salí.")
                );
                break;

            // --- Rama 1: Desafiante (Inicia en 120) ---
            case 120:
                Display("Luisa", "Shhh, por Dios, no digas eso aquí. Hablas como los muchachos de los periódicos prohibidos.");
                Menu(
                    (121, "...")
                );
                break;

            case 121:
                Display("Luisa", "Ten cuidado, Carmen. Esa valentía es la mecha que más rápido se apaga en estos tiempos. Pero... ojalá yo tuviera un poco de ella.");
                Menu(
                    (150, "...") // Salta al final de la conversación
                );
                break;

            // --- Rama 2: Cautelosa (Inicia en 130) ---
            case 130:
                Display("Luisa", "Así es. Mejor cabeza agachada y a seguir trabajando.");
                Menu(
                    (131, "...")
                );
                break;

            case 131:
                Display("Luisa", "Es lo único que nos queda para llevar el pan a casa. No estamos para hacernos las heroínas.");
                Menu(
                    (150, "...") // Salta al final de la conversación
                );
                break;

            // --- Rama 3: Cínica (Inicia en 140) ---
            case 140:
                Display("Luisa", "Tienes razón. No hay escapatoria. Solo... sobrevivir el día.");
                Menu(
                    (141, "...")
                );
                break;

            case 141:
                Display("Luisa", "Supongo que la cárcel te quitó cualquier esperanza que te quedaba. Lo siento, Carmen.");
                Menu(
                    (150, "...") // Salta al final de la conversación
                );
                break;

            // --- Punto de Unión (Inicia en 150) ---
            case 150:
                show(2);
                hide(8);
                Display("Luisa", "Bueno, te dejo esto. Es el archivo de la Jefatura Política. Más tristezas para la colección. Cuídate mucho.");
                Menu(
                    (151, "...")
                );
                break;

            case 151:
                hide(2); // Oculta a Luisa porque se va
                Display("", "Luisa sube las escaleras, y sus pasos se desvanecen, dejando a Carmen de nuevo en la soledad del sótano.");
                Menu(
                    (152, "...")
                );
                break;

            case 152:
                Display("", "La caja que trajo tiene una etiqueta: \"Embargos y Sanciones a Subversivos - 1910\". La curiosidad es más fuerte que su deber de archivar.");
                Menu(
                    (160, "Abrir la caja.")
                );
                break;

            case 153:
                FinDialogo();
                break;

            // =============================
            // EXPLORACIÓN - Archivo de la Jefatura Política
            // =============================

            case 160:
                SubEscena(6);
                Display("Carmen", "\"Esto es distinto... no son telegramas. Son documentos oficiales, fríos. 'Notificaciones de embargo'. La manera legal que tiene el gobierno para robarle a la gente 'por alterar el orden'.\"");
                Menu(
                    (161, "...")
                );
                break;

            case 161:
                Display("Carmen", "\"Y al leer la lista, no veo nombres, veo vidas destrozadas... una imprenta silenciada, las tierras de un ranchero arrebatadas, los pocos ahorros de una maestra... robados.\"");
                Menu(
                    (162, "...")
                );
                break;

            case 162:
                Display("", "Una orden de embargo resalta sobre las demás. Es contra una pequeña zapatería en la Calle del Comercio por \"impagos fiscales y sospecha de actividades sediciosas\". El propietario: Julián Mendoza.");
                Menu(
                    (163, "...")
                );
                break;

            case 163:
                Display("Carmen", "\"No solo te vigilan. No solo te silencian. Te lo quitan todo. Usan la ley como un arma para despojar a la gente... a Don Julián.\"");
                Menu(
                    (164, "...")
                );
                break;

            case 164:
                Display("Carmen", "\"El 'impago de impuestos' es solo la excusa para castigar su forma de pensar.\"");
                Menu(
                    (170, "Cerrar el archivo.")
                );
                break;

            // =============================
            // ESCENA - EL MANDADO
            // =============================

            case 170:
                SubEscena(9);
                Display("", "Al día siguiente...");
                Menu(
                    (171, "...")
                );
                break;

            case 171:
                SubEscena(2);
                Display("", "La voz de Agustín retumba desde el piso de arriba, interrumpiendo el silencio del sótano.");
                Menu(
                    (172, "...")
                );
                break;

            case 172:
                Display("Agustín", "¡Ortega, suba!");
                Menu(
                    (173, "...")
                );
                break;

            case 173:
                SubEscena(1);
                
                Display("", "Carmen sube a la oficina principal. Agustín la mira con fastidio desde su escritorio.");
                Menu(
                    (174, "...")
                );
                break;

            case 174:
                show(1); // Muestra a Agustín
                Display("Agustín", "El recadero Morales está enfermo. Necesito tinta y papel sellado de la plaza. Como su trabajo en el sótano no urge, irá usted.");
                Menu(
                    (175, "...")
                );
                break;

            case 175:
                Display("Carmen", "Sí, señor.");
                Menu(
                    (176, "...")
                );
                break;

            case 176:
                Display("", "Agustín lanza unas monedas sobre el escritorio, sin mirarla.");
                Menu(
                    (177, "...")
                );
                break;

            case 177:
                Display("Agustín", "Vuelva en menos de una hora. Sin distracciones.");
                Menu(
                    (178, "...")
                );
                break;

            case 178:
                hide(1);
                Display("Carmen", "Entendido.");
                Menu(
                    (180, "Salir a la plaza.")
                );
                break;

            case 179:
                hide(1); // Oculta a Agustín porque Carmen se va a la plaza
                FinDialogo();
                break;

            // =============================
            // MODO EXPLORACIÓN - LA PLAZA
            // =============================

            case 180:
                SubEscena(5);
                Display("", "La plaza de Ciudad Juárez es un hervidero de tensión.");
                Menu(
                    (0, "Observar")
                );
                break;

            case 181:
                plazaR2int++;
                Display("", "Varios grupos de Soldados Federales patrullan con la mirada dura, representando el control y el peligro.");
                Menu(
                    (4000, "...")
                );
                break;

            case 182:
                plazaR2int++;
                Display("", "Un edicto clavado en un poste advierte sobre el \"castigo severo a los traidores y simpatizantes de los bandoleros\".");
                Menu(
                    (4000, "...")
                );
                break;

            case 183:
                plazaR2int++;
                Display("", "En el atrio, un sacerdote llama a la paz, pero sus ojos miran con nerviosismo a los soldados.");
                Menu(
                    (4000, "...")
                );
                break;

            case 184:
                Display("", "Una mujer mayor te mira con reconocimiento. Es la hermana de una de las presas que conociste en la cárcel. Te hace una seña discreta para que te acerques.");
                Menu(
                    (185, "Acercarse.")
                );
                break;

            case 185:
                show(3); // Muestra a la Vendedora
                Display("Vendedora", "(en voz baja, mientras te entrega una naranja) Mi hermana me dijo que eras de fiar.");
                Menu(
                    (186, "...")
                );
                break;

            case 186:
                Display("Vendedora", "Escucha, los muchachos en la sierra necesitan saber... ¿es cierto que el ejército está moviendo cañones hacia el este? Lo oímos como un rumor.");
                Menu(
                    (187, "...")
                );
                break;

            case 187:
                Display("", "Carmen se congela. El corazón le da un vuelco. No es un rumor. Recuerda perfectamente el telegrama que encontró apenas ayer.");
                Menu(
                    (188, "...")
                );
                break;

            case 188:
                Display("", "Ayudar es arriesgarse a volver a la cárcel, o peor. No decir nada es darle la espalda a la gente con la que compartió celda.");
                Menu(
                    (200, "\"No sé nada. Solo me dejaron salir para un mandado.\""),
                    (210, "Susurrar: \"El rumor es cierto. Díganles que se cuiden del paso del coyote.\""),
                    (220, "\"No puedo hablar aquí. Deje una señal en la fuente mañana si necesita saber más.\"")
                );
                break;

            // --- Rama 1: Elección Segura (Inicia en 200) ---
            case 200:
                transmisionint = 4;
                notification("Decidiste ocultar la informacion");
                Display("", "La vendedora asiente con una decepción silenciosa que pesa más que cualquier reproche.");
                Menu(
                    (201, "...")
                );
                break;

            case 201:
                hide(3); // Oculta a la Vendedora
                Display("", "Has elegido la seguridad, pero el precio es el amargo sabor de la culpa. El silencio que te protege también te aísla.");
                Menu(
                    (500, "Regresar a la oficina.")
                );
                break;

            // --- Rama 2: Elección Arriesgada (Inicia en 210) ---
            case 210:
                transmisionint = 2;
                notification("Decidiste compartir la informacion");
                Display("", "La gratitud en la mirada de la mujer es inmediata. Carmen se aleja sintiendo el pulso acelerado, consciente de que ha cruzado una línea invisible.");
                Menu(
                    (211, "...")
                );
                break;

            case 211:
                hide(3); // Oculta a la Vendedora
                Display("", "Tu miedo es real, pero por primera vez, está acompañado de la certeza de haber elegido un bando.");
                Menu(
                    (500, "Regresar a la oficina.")
                );
                break;

            // --- Rama 3: Elección Inteligente (Inicia en 220) ---
            case 220:
                transmisionint = 5;
                notification("Decidiste guardarte la informacion");
                Display("", "La vendedora comprende y asiente, reconociendo la prudencia en tus palabras.");
                Menu(
                    (221, "...")
                );
                break;

            case 221:
                hide(3); // Oculta a la Vendedora
                Display("", "De vuelta en el archivo, ya no ves pilas de papeles viejos, sino un arsenal de información. El miedo ha sido reemplazado por una fría determinación.");
                Menu(
                    (500, "Regresar a la oficina.")
                );
                break;

            // =============================
            // RAMA 1 - Senda de la Obediencia y la Culpa
            // =============================
            case 290:
                SubEscena(9);
                Display("", "Febrero de 1911. La revolución de Madero ya no es un plan; es una guerra abierta que arde por todo Chihuahua. El líder militar rebelde, Pascual Orozco, se ha convertido en el objetivo número uno del Ejército Federal gracias a sus constantes y audaces victorias.");
                Menu(
                    (291, "...")
                );
                break;

            case 291:
                Display("", "Debido a esto, la oficina de telégrafos de Ciudad Juárez es ahora un centro nervioso para el ejército, donde cada mensaje puede cambiar el rumbo de la guerra.");
                Menu(
                    (300, "...")
                );
                break;

            case 300:
                SubEscena(1);
                
                Display("Agustín", "Ortega, venga un momento. Tengo este sobre para el Capitán Rivas en la comandancia.");
                Menu(
                    (301, "...")
                );
                break;

            case 301:
                show(1); // Muestra a Agustín
                Display("Agustín", "Es de baja prioridad, pero el recadero no aparece. Llévelo usted, por favor. Es más rápido si va usted que si esperamos.");
                Menu(
                    (302, "...")
                );
                break;

            case 302:
                Display("Carmen", "Sí, señor. Enseguida.");
                Menu(
                    (303, "...")
                );
                break;

            case 303:
                hide(1); // Oculta a Agustín
                Display("", "Carmen toma el sobre sellado. El gesto de confianza de Agustín le pesa como plomo.");
                Menu(
                    (304, "Ir a la plaza.")
                );
                break;

            case 304:
                
                SubEscena(3);
                FinDialogo();
                break;

            // =============================
            // MODO EXPLORACIÓN - PLAZA (CULPABLE)
            // =============================

            case 310:
                plazaR1int++;
                Display("Carmen", "(Pensando) \"Castigo a los traidores... ¿Qué soy yo? Una obediente. ¿O una traidora a mi propia gente por no hacer nada?\"");
                Menu(
                    (2000, "Alejarse.")
                );
                break;

            case 315:
                plazaR1int++;
                Display("Carmen", "(Pensando) \"Juegan sin saber que las órdenes que yo transmito pueden dejar huérfanos a niños como ellos.\"");
                Menu(
                    (2000, "Seguir caminando.")
                );
                break;

            case 320:
                plazaR1int++;
                Display("Carmen", "(Pensando) \"¿Debería comprar uno? Quizás si leo sus mentiras suficientes veces, empiece a creérmelas y deje de sentirme así.\"");
                Menu(
                    (2000, "No comprar nada.")
                );
                break;

            // =============================
            // EVENTO OBLIGATORIO - ENCUENTRO CON DON JULIÁN
            // =============================

            case 325:                
                Display("", "De repente, un hombre tropieza contigo, tirando tu bolso. Es Don Julián, el zapatero.");
                Menu(
                    (326, "...")
                );
                break;

            case 326:
                show(4); // Muestra a Don Julián
                Display("Don Julián", "¡Discúlpeme, señorita! Qué torpe soy.");
                Menu(
                    (327, "...")
                );
                break;

            case 327:
                Display("Carmen", "No se preocupe, Don Julián, estoy bien.");
                Menu(
                    (328, "...")
                );
                break;

            case 328:
                Display("", "Mientras te ayuda a recoger tus cosas, Don Julián se acerca y te susurra con urgencia.");
                Menu(
                    (329, "...")
                );
                break;

            case 329:
                show(0);
                hide(4);
                Display("Don Julián", "(en voz baja) Muchacha, dicen que los federales van a hacer una redada grande. Mi sobrino anda en malos pasos... si oyes algo, por el amor de Dios, ten cuidado.");
                Menu(
                    (330, "...")
                );
                break;

            case 330:
                hide(0); // Oculta a Don Julián
                Display("", "Don Julián te da una última mirada preocupada y se pierde entre la gente.");
                Menu(
                    (340, "Regresar a la oficina.")
                );
                break;

            case 331:
                FinDialogo();
                break;

            // =============================
            // ESCENA - EL TELEGRAMA DE OROZCO
            // =============================

            case 340:
                SubEscena(1);
                Display("", "De vuelta en la oficina, el retrato de Porfirio Díaz parece mirarte con aprobación, lo que solo aumenta tu náusea.");
                Menu(
                    (341, "...")
                );
                break;

            case 341:
                Display("", "Justo en ese momento, el telégrafo cobra vida con un ritmo urgente.");
                Menu(
                    (342, "Descifrar el mensaje.")
                );
                break;

            case 342:
                Display("", "MENSAJE URGENTE - MÁXIMA PRIORIDAD\nDe: Capitán Montes, 3er Regimiento\nPara: Comandancia Militar, Ciudad Juárez");
                Menu(
                    (343, "...")
                );
                break;

            case 343:
                Display("", "Contenido: “Confirmada posición de campamento de PASCUAL OROZCO en Cañón del Muerto. Solicitamos refuerzos inmediatos para operación de captura al amanecer. Son vulnerables. Repito: VULNERABLES.”");
                Menu(
                    (344, "...")
                );
                break;

            case 344:
                
                Display("", "Es la orden de aniquilación que Don Julián temía. Agustín entra, notando la tensión en tu rostro.");
                Menu(
                    (345, "...")
                );
                break;

            case 345:
                show(1); // Muestra a Agustín
                Display("Agustín", "¿Alguna novedad, Ortega? Parece que ha visto un fantasma. Déjeme ver.");
                Menu(
                    (350, "Entregar el telegrama sin decir nada."),
                    (360, "Dudar: \"Señor, una parte del código es confusa...\""),
                    (370, "Mentir: \"La línea está fallando, señor...\"")
                );
                break;

            // --- Rama 1.1: Obedecer (Inicia en 350) ---
            case 350:
                transmisionint = 1;
                hide(1);
                show(5);
                notification("Obedeciste y entregaste el telegrama");
                Display("Agustín", "¡Excelente, Ortega! Eficiencia y lealtad.");
                Menu(
                    (351, "...")
                );
                break;

            case 351:
                hide(5); // Oculta a Agustín
                Display("", "Esa noche, el eco de las botas militares en las calles confirma que tu obediencia ha sido efectiva. Tu silencio fue una acción en sí misma.");
                Menu(
                    (500, "Continuar.")
                );
                break;

            // --- Rama 1.2: Dudar (Inicia en 360) ---
            case 360:
                transmisionint = 4;
                notification("Dudaste, Agustin recordara eso");
                Display("", "Agustín te arrebata el papel con impaciencia.");
                Menu(
                    (361, "...")
                );
                break;

            case 361:
                hide(1);
                show(6);
                Display("Agustín", "¡No hay tiempo para confusiones! Usted, termine esto. Ortega, parece que la presión la supera.");
                Menu(
                    (362, "...")
                );
                break;

            case 362:
                hide(6); // Oculta a Agustín
                Display("", "Humillada, entiendes que el miedo te hizo fallar. Sin embargo, por primera vez, la idea de rebelarse es real.");
                Menu(
                    (500, "Continuar.")
                );
                break;

            // --- Rama 1.3: Mentir (Inicia en 370) ---
            case 370:
                notification("Intentaste mentir");
                Display("Agustín", "No sea ridícula, la línea funciona perfectamente.");
                Menu(
                    (371, "...")
                );
                break;

            case 371:
                Display("Agustín", "Venga conmigo, Ortega. Vamos a tener una conversación muy seria sobre la deslealtad.");
                Menu(
                    (372, "...")
                );
                break;

            case 372:
                hide(1); // Oculta a Agustín
                Display("", "Tu silencio es una confesión. Agustín hace un gesto a los soldados federales. Te escoltan fuera de la oficina.");
                Menu(
                    (373, "...")
                );
                break;

            case 373:
                SubEscena(10);
                Display("", "El siguiente sonido que registras es el eco metálico y pesado de una puerta de celda al cerrarse.");
                Menu(
                    (374, "...")
                );
                break;

            case 374:
                Display("", "Piensas en Don Julián, en su sobrino, en todos los que querías proteger... y has fallado.");
                Menu(
                    (375, "...")
                );
                break;

            case 375:
                Display("Carmen", "(en un susurro roto) ¿Qué he hecho...?");
                Menu(
                    (623, "...")
                );
                break;

            case 376:
                FinDialogo();
                break;

            // =============================
            // RAMA 3 - Senda de la Resistencia Encubierta
            // =============================

            case 390:
                SubEscena(9);
                Display("", "Febrero de 1911. La revolución de Madero ya no es un plan; es una guerra abierta que arde por todo Chihuahua. El líder militar rebelde, Pascual Orozco, se ha convertido en el objetivo número uno del Ejército Federal gracias a sus constantes y audaces victorias.");
                Menu(
                    (391, "...")
                );
                break;

            case 391:
                Display("", "Debido a esto, la oficina de telégrafos de Ciudad Juárez es ahora un centro nervioso para el ejército, donde cada mensaje puede cambiar el rumbo de la guerra.");
                Menu(
                    (400, "...")
                );
                break;

            case 400:
                SubEscena(1);
                show(1); // Muestra a Agustín
                Display("Carmen", "Señor Agustín, con su permiso... me está matando un dolor de cabeza. ¿Cree que podría salir un momento a tomar un poco de aire?");
                Menu(
                    (401, "...")
                );
                break;

            case 401:
                Display("Agustín", "(sin mirarla) Cinco minutos, Ortega. No más.");
                Menu(
                    (402, "...")
                );
                break;

            case 402:
                hide(1); // Oculta a Agustín
                Display("", "Sales con un propósito oculto, tu rostro mostrando alivio en cuanto le das la espalda a tu jefe.");
                Menu(
                    (403, "Ir a la plaza.")
                );
                break;

            case 403:
                SubEscena(4);
                FinDialogo();
                break;

            // =============================
            // MODO EXPLORACIÓN - PLAZA (REBELDE)
            // =============================

            case 410:
                plazaR3int++;
                Display("Carmen", "(Pensando) \"Papel y tinta para asustar a la gente. La verdadera guerra se pelea con información, y esa la controlo yo.\"");
                Menu(
                    (3000, "Seguir.")
                );
                break;

            case 415:
                plazaR3int++;
                Display("Carmen", "(Pensando) \"Lucho para que estos niños no tengan que crecer viendo un rifle en cada esquina.\"");
                Menu(
                    (3000, "Seguir.")
                );
                break;

            case 420:
                Display("Carmen", "(Pensando) \"Ahora necesito un periódico para la entrega. Nadie sospecha de una mujer leyendo las noticias.\"");
                Menu(
                    (421, "Acercarse al vendedor de periodicos.")
                );
                break;

            // =============================
            // EVENTO OBLIGATORIO - CONTACTO CON EL VENDEDOR
            // =============================

            case 421:
                Display("Carmen", "Me da el Diario de hoy, por favor.");
                Menu(
                    (422, "...")
                );
                break;

            case 422:
                Display("", "Él te da un periódico diferente al de la pila principal. Sus manos se rozan mientras te susurra la advertencia.");
                Menu(
                    (423, "...")
                );
                break;

            case 423:
                Display("Vendedor", "(en voz muy baja) Ojo al cable hoy. Esperamos movimiento de tropas hacia el oeste. Cualquier cosa que sepas, avísanos por el método de siempre.");
                Menu(
                    (424, "...")
                );
                break;

            case 424:
                Display("Carmen", "Gracias.");
                Menu(
                    (430, "Regresar a la oficina.")
                );
                break;

            case 425:
                FinDialogo();
                break;

            // =============================
            // ESCENA - EL TELEGRAMA (RESISTENCIA)
            // =============================

            case 430:
                SubEscena(1);
                Display("", "Regresas sintiendo una mezcla de adrenalina y control. En máxima alerta, esperas.");
                Menu(
                    (431, "...")
                );
                break;

            case 431:
                Display("", "Justo entonces, el mensaje urgente comienza a llegar. Con manos firmes, descifras el código.");
                Menu(
                    (432, "Leer telegrama.")
                );
                break;

            case 432:
                Display("", "MENSAJE URGENTE - MÁXIMA PRIORIDAD\nDe: Capitán Montes, 3er Regimiento\nPara: Comandancia Militar, Ciudad Juárez");
                Menu(
                    (433, "...")
                );
                break;

            case 433:
                Display("", "Contenido: “Confirmada posición de campamento de PASCUAL OROZCO en Cañón del Muerto. Solicitamos refuerzos inmediatos para operación de captura al amanecer. Son vulnerables. Repito: VULNERABLES.”");
                Menu(
                    (434, "...")
                );
                break;

            case 434:
                Display("", "Agustín está ocupado en su despacho, dándote una ventana de tiempo crucial para actuar.");
                Menu(
                    (435, "...")
                );
                break;

            case 435:
                Display("Carmen", "(Pensando) \"La segura: crear una falla técnica, retrasar el mensaje. Les daría tiempo... O la audaz: alterar la información, convertir su ataque en una trampa...\"");
                Menu(
                    (450, "La opción segura: Retrasar el mensaje."),
                    (460, "La opción audaz: Alterar la información.")
                );
                break;

            // --- Rama 3.1: La opción segura (Inicia en 450) ---
            case 450:
                transmisionint = 5;
                Display("", "Manipulas hábilmente la conexión del transmisor, simulando una interferencia. Pierdes una hora crucial, culpando a la \"pobre calidad de la línea\".");
                Menu(
                    (451, "...")
                );
                break;

            case 451:
                Display("", "Esa noche, te enteras que los hombres de Orozco evacuaron el campamento a tiempo. Ganas una batalla silenciosa. La resistencia sigue viva, y tú sigues oculta.");
                Menu(
                    (500, "Continuar.")
                );
                break;

            // --- Rama 3.2: La opción audaz (Inicia en 460) ---
            case 460:
                transmisionint = 3;
                Display("", "Retransmites el mensaje, pero cambias una de las coordenadas y añades la \"errata\" secreta que sirve como señal de emboscada.");
                Menu(
                    (461, "...")
                );
                break;

            case 461:
                Display("", "Al día siguiente, la oficina es un caos. Llegan informes de una desastrosa operación militar: las tropas atacaron un cañón vacío y fueron flanqueadas.");
                Menu(
                    (462, "...")
                );
                break;

            case 462:
                Display("", "Hoy, esta oficina no fue una imprenta de órdenes del gobierno... fue el lugar donde se escribió su derrota. Comprendes que ya no eres solo una pieza en el juego, sino la mano que mueve las piezas.");
                Menu(
                    (500, "Continuar.")
                );
                break;

            // =============================
            // CAPÍTULO FINAL - LA BATALLA DE CIUDAD JUÁREZ
            // =============================

            case 500:
                SubEscena(9);
                Display("", "Mayo de 1911. El régimen de Porfirio Díaz, que parecía eterno, se desmorona.");
                Menu(
                    (501, "...")
                );
                break;

            case 501:
                Display("", "Ahora, todas las miradas de México se centran en un solo lugar: Ciudad Juárez, la joya de la frontera.");
                Menu(
                    (502, "...")
                );
                break;

            case 502:
                Display("", "La ciudad está sitiada. Afuera, Villa y Orozco esperan. Adentro, los federales se preparan para una defensa desesperada.");
                Menu(
                    (503, "...")
                );
                break;

            case 503:
                Display("", "Estos son los últimos días del Porfirato, y estás a punto de vivir el desenlace desde el corazón de la tormenta.");
                Menu(
                    (504, "...")
                );
                break;

            case 504:
                if (sotano)
                {
                    indiceGuion = 505;
                    Guion();
                }
                else
                {
                    SubEscena(8);
                    indiceGuion = 510;
                    Guion();
                }
                break;

            // --- Condicional: Si vienes de la Senda del Encarcelamiento (Inicia en 505) ---
            case 505:
                SubEscena(2);
                Display("", "Desde el sótano, escuchas el caos de arriba. Un grito, pasos corriendo, la voz de Agustín llena de pánico.");
                Menu(
                    (506, "...")
                );
                break;

            case 506:
                Display("Agustín (Voz)", "¡Un médico! ¡Ramírez está herido! ¡Le cayeron los escombros! ¡Maldita sea, lo necesito en el telégrafo!");
                Menu(
                    (507, "...")
                );
                break;

            case 507:
                Display("Agustín (Voz)", "¡Ortega! ¡Deje esos papeles! ¡Suba ahora mismo! ¡La necesito en el puesto de Ramírez! ¡Muévase!");
                Menu(
                    (508, "Subir corriendo.")
                );
                break;

            case 508:
                SubEscena(8);
                
                Display("", "Subes y encuentras a un telegrafista herido y a un Agustín desesperado que te señala hacia la máquina de telégrafo.");
                Menu(
                    (509, "...")
                );
                break;

            case 509:
                Display("", "La necesidad del ejército te ha sacado de tu exilio y te ha puesto, de nuevo, en el centro de la acción.");
                Menu(
                    (510, "...") // Se une a la ruta principal
                );
                break;

            // --- Ruta Principal (Inicia en 510) ---
            case 510:
                
                Display("", "Para el 8 de mayo de 1911. El tableteo esporádico de los rifles en las afueras es una melodía constante. La oficina de telégrafos es un hervidero.");
                Menu(
                    (511, "...")
                );
                break;

            // --- Punto de Unión ---
            case 511:
                Display("", "Un joven soldado entra corriendo, entregando un paquete a Agustín.");
                Menu(
                    (512, "...")
                );
                break;

            case 512:
                Display("Soldado", "¡Señor! Avistaron movimiento en las acequias. Creemos que son los hombres de Villa.");
                Menu(
                    (513, "...")
                );
                break;

            case 513:
                show(1); // Muestra a Agustín
                Display("Agustín", "\"Creemos\" no me sirve, soldado. Necesito certezas. Vuelva a su puesto.");
                Menu(
                    (514, "...")
                );
                break;

            case 514:
                hide(1);
                show(7); // Muestra a Luisa
                Display("", "El soldado sale. Luisa se acerca a ti con una jarra de agua, sus manos tiemblan.");
                Menu(
                    (515, "...")
                );
                break;

            case 515:
                Display("Luisa", "(en un susurro) Las acequias... están muy cerca. Dicen que intentarán tomar la planta de luz esta noche. Carmen, ¿qué vamos a hacer?");
                Menu(
                    (516, "Mantener la calma, Luisa. El pánico no ayuda a nadie."),
                    (516, "No lo sé. Pero debemos estar preparadas para lo peor."),
                    (516, "Concentrarnos en el trabajo. Es lo único que podemos hacer.")
                );
                break;

            case 516:
                hide(7);
                Display("", "Justo cuando Luisa va a responder, una explosión ensordecedora sacude el edificio. Los cristales vibran y el polvo cae del techo.");
                Menu(
                    (520, "...")
                );
                break;

            // --- Tarde: La Batalla Ha Comenzado (Inicia en 520) ---
            case 520:
                Display("", "El aire se llena con el estruendo de los cañones y el crepitar incesante de los rifles. Un oficial con la cara manchada de sangre entra corriendo.");
                Menu(
                    (521, "...")
                );
                break;

            case 521:
                Display("Oficial", "¡Rompieron el cerco por el oeste! ¡Están en la casa de adobe! ¡Necesitamos refuerzos o nos masacran!");
                Menu(
                    (522, "...")
                );
                break;

            case 522:
                show(6);
                Display("Agustín", "¡Ortega! ¡Transmita eso a la Comandancia! ¡Prioridad máxima!");
                Menu(
                    (523, "...")
                );
                break;

            case 523:
                hide(6);
                Display("", "Durante las siguientes horas, te conviertes en el nexo de la desesperación federal.");
                Menu(
                    (524, "...")
                );
                break;

            case 524:
                Display("Soldado 2", "¡Mensaje del puente! ¡Necesitan apoyo de artillería o se derrumba!");
                Menu(
                    (525, "...")
                );
                break;

            case 525:
                Display("Carmen", "Transmitiendo... \"Posición en el puente necesita apoyo...\"");
                Menu(
                    (526, "...")
                );
                break;

            case 526:
                Display("Luisa", "¡Señor Agustín! ¡Perdimos contacto con la guarnición del hipódromo!");
                Menu(
                    (540, "Continuar...")
                );
                break;

            // --- Noche, 10 de Mayo: El Desenlace (Inicia en 540) ---
            case 540:
                SubEscena(9);
                Display("", "10 de Mayo, dos días de lucha brutal han dejado la ciudad en llamas. El Ayudante del General Navarro supervisa las comunicaciones.");
                Menu(
                    (541, "...")
                );
                break;

            case 541:
                SubEscena(8);
                Display("", "De repente, la línea directa con la Ciudad de México comienza a recibir. El código es de máxima seguridad.");
                Menu(
                    (542, "Descifrar.")
                );
                break;

            case 542:
                Display("", "MENSAJE CRÍTICO - SOLO PARA EL GRAL. NAVARRO\nContenido: “Situación insostenible. Presidente Díaz autoriza retirada estratégica (...) La plaza está perdida. Salven a los hombres.”");
                Menu(
                    (543, "...")
                );
                break;

            case 543:
                Display("Ayudante", "(con voz temblorosa) Dios mío... Se acabó.");
                Menu(
                    (544, "...")
                );
                break;

            case 544:
                show(1);
                Display("Agustín", "Déme eso. Debo llevarlo al General de inmediato.");
                Menu(
                    (545, "...")
                );
                break;

            case 545:
                Display("", "Pero justo cuando va a tomar el papel, el telégrafo local chilla con desesperación.");
                Menu(
                    (546, "Leer mensaje local.")
                );
                break;

            case 546:
                Display("", "¡¡¡URGENTE!!!\nDe: Puesto 'Campanario'\nContenido: “Rebeldes concentran fuerzas para asalto final a la Aduana. Villa lidera el ataque (...) ¿Procedemos con plan de contingencia 'Escorpión'?”");
                Menu(
                    (547, "...")
                );
                break;

            case 547:
                Display("Ayudante", "¡El plan 'Escorpión'! ¡Van a bombardear la Aduana y las calles civiles!");
                Menu(
                    (548, "...")
                );
                break;

            case 548:
                Display("Agustín", "¡Pero la orden de la capital es retirarse!");
                Menu(
                    (549, "...")
                );
                break;

            case 549:
                Display("Ayudante", "¡Esa orden no es oficial hasta que el General la vea! ¡Si no respondemos, Villa tomará la Aduana y cortará nuestra retirada!");
                Menu(
                    (550, "...")
                );
                break;

            case 550:
                Display("", "Se crea un vacío de poder. Agustín está paralizado. El ayudante está aterrado. Ambos te miran.");
                Menu(
                    (551, "...")
                );
                break;

            case 551:
                Display("Agustín", "(con la voz rota) Ortega... Responda al 'Campanario'.");
                Menu(
                    (552, "...")
                );
                break;

            case 552:
                notification("Tus decisiones pasadas afectan las opciones en esta decision final");
                Display("", "Tu respuesta decidirá el destino de la ciudad.");
                switch (transmisionint)
                {
                    case 1:
                        Menu(
                        (600, "Transmitir: 'Procedan con Escorpión'.")

                    );
                        break;

                    case 2:
                        Menu(

                        (610, "Transmitir: 'Mantengan posición. No ataquen. Refuerzos en camino.'")

                    );
                        break;

                    case 3:
                        Menu(
                        (620, "Avisar a ambos bandos: 'Rendición' y 'Ataquen AHORA'.")
                    );
                        break;

                    case 4:
                        Menu(
                        (600, "Transmitir: 'Procedan con Escorpión'."),
                        (610, "Transmitir: 'Mantengan posición. No ataquen. Refuerzos en camino.'")
                    );
                        break;

                    case 5:
                        Menu(

                        (610, "Transmitir: 'Mantengan posición. No ataquen. Refuerzos en camino.'"),
                        (620, "Avisar a ambos bandos: 'Rendición' y 'Ataquen AHORA'.")
                    );
                        break;
                }

                break;

            // =============================
            // FINALES
            // =============================

            case 600:
                hide(1); // Oculta a Agustín para la narración final
                Display("", "Tus dedos teclean la orden: \"Procedan con Escorpión\". Momentos después, el horizonte se ilumina. El suelo tiembla.");
                Menu(
                    (601, "...")
                );
                break;

            case 601:
                Display("", "El bombardeo detiene a Villa, pero a un costo terrible. Los federales escapan, dejando una ciudad masacrada. Eres una telegrafista modelo en un México que nació de la sangre que tus dedos ayudaron a derramar.");
                Menu(
                    (602, "Fin.")
                );
                break;

            case 610:
                hide(1); // Oculta a Agustín para la narración final
                Display("", "Tecleas una mentira calculada: \"Mantengan posición\". El bombardeo no ocurre. En el tiempo que has ganado, la orden de retirada se hace oficial.");
                Menu(
                    (611, "...")
                );
                break;

            case 611:
                Display("", "Villa toma la Aduana casi sin resistencia. La ciudad se salva de la masacre. Nadie sabrá nunca que tu mentira salvó cientos de vidas. No eres una heroína, eres una sobreviviente que eligió la vida sobre la guerra.");
                Menu(
                    (612, "Fin.")
                );
                break;

            case 620:
                hide(1); // Oculta a Agustín para la narración final
                Display("", "Tus manos se mueven con una velocidad asombrosa. En un transmisor, envías la orden de rendición. En el otro, alertando a los rebeldes: \"Aduana vulnerable AHORA.\"");
                Menu(
                    (621, "...")
                );
                break;

            case 621:
                Display("", "El ataque de Villa es arrollador. Toman la Aduana en minutos, forzando la rendición incondicional. La victoria es total. En el nuevo gobierno, una telegrafista anónima es reclutada para un nuevo servicio de inteligencia.");
                Menu(
                    (622, "Fin.")
                );
                break;

            case 602:
                Logros.DesbloquearNormal(3);
                endit("02_Outro", "El precio de la obediencia");
                break;

            case 612:
                Logros.DesbloquearNormal(4);
                endit("02_Outro", "La Victoria Anónima");
                break;

            case 622:
                Logros.DesbloquearNormal(5);
                endit("02_Outro", "El Gambito de Juárez");
                break;

            case 623:
                endit("MainMenu", "Sabes... la Sinceridad Tambien Era una Opción");
                break;

            case 1000:
                if (sotanoint < 4)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 110;
                    Guion();
                }
                break;

            case 2000:
                if (plazaR1int < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 325;
                    Guion();
                }
                break;

            case 3000:
                if (plazaR3int < 2)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 420;
                    Guion();
                }
                break;

            case 4000:
                if (plazaR2int < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 184;
                    Guion();
                }
                break;

            // =============================
            // INTRODUCCIÓN - ENCUENTRO CON DON JULIÁN
            // =============================

            case 900:
                Display("", "Ciudad Juárez, finales de 1910. El telégrafo se ha convertido en la sangre de un país dividido: cada chispa de electricidad carga órdenes, rumores… y secretos.");
                Menu(
                    (901, "...")
                );
                break;

            case 901:
                Display("", "Entre cables y teclas trabaja Carmen Ortega, telegrafista joven, que cada día camina entre soldados y comerciantes, sin saber si la próxima noticia será la paz… o la guerra.");
                Menu(
                    (902, "...")
                );
                break;

            case 902:
                SubEscena(0);
                Display("", "Un vecino, Don Julián el zapatero, la intercepta en la calle en camino al trabajo.");
                Menu(
                    (1, "...") // Aquí comenzaría el diálogo con Don Julián.
                );
                break;

        }
    }
}
