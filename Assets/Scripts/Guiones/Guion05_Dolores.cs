using UnityEngine;

public class Guion05_Dolores : GuionBase
{
    private int convencionInt = 0;
    private int puebloPacificadoInt = 0;
    private int campoReconcentracionInt = 0;
    private int diagnosticoInt = 0;

    private int despachoPoderInt = 0;
    private int refugioGuerrilleroInt = 0;

    private int esconditeMontanaInt = 0;
    private int boticaRecuerdosInt = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        ComenzarDialogo(1);
    }

    public override void Guion()
    {
        // ==================================================
        // LISTA DE PERSONAJES (SPRITES) PARA EL CAPÍTULO 5
        // ==================================================
        // 0: Doctor Fuentes
        // 1: Capitán Rojas
        // 2: Coronel Arturo
        // 3: Ricardo (Periodista)
        // 4: Coronel Montemayor

        // ==================================================
        // LISTA DE ESCENARIOS (BACKGROUNDS) PARA EL CAPÍTULO 5
        // ==================================================
        // 0: Escena de Transición (Pantalla en negro)
        // 1: Vagón de Tren Hospital
        // 2: Campamento de la Convención (Aguascalientes)
        // 3: Cerca de Celaya (Campo de Batalla)
        // 4: Pueblo "Pacificado" en Morelos
        // 5: Despacho en Hospital Militar (CDMX)
        // 6: Clínica de Caridad (CDMX)
        // 7: Refugio Guerrillero (Sierra de Chihuahua)
        // 8: Botica "La Adelita" (Parral)
        // 9: Calle de Parral (Asesinato de Villa)
        // ==================================================

        switch (indiceGuion)
        {
            case 0:
                FinDialogo();
                break;

            // =================================================================
            // INICIO CAPÍTULO 5
            // =================================================================

            // --- PRIMERA PARTE: LA CRUZ BLANCA NEUTRAL ---
            case 1:
                SubEscena(0); // Escena de transición
                Display("", "En un tren hospital de la Cruz Blanca, rumbo a Aguascalientes. Octubre de 1914.");
                Menu((2, "Continuar"));
                break;

            case 2:
                SubEscena(1); // Cambia al Vagón de Tren Hospital
                              // SFX: Ambiente de traqueteo de tren constante, quejidos suaves y lejanos de heridos.
                Display("", "El olor a yodo, a sudor y a sangre impregna el aire. DOLORES, una joven enfermera de mirada serena pero cansada, cambia el vendaje de un soldado.");
                Menu((3, "..."));
                break;

            case 3:
                show(0); // Muestra al Doctor Fuentes
                Display("Doctor Fuentes", "Más firme ese nudo, Dolores. No queremos que se le salga el alma por la herida.");
                Menu((4, "..."));
                break;

            case 4:
                Display("Doctor Fuentes", "Y recuerde la primera regla de este tren.");
                Menu((5, "..."));
                break;

            case 5:
                hide(0);
                Display("Dolores", "Lo sé, doctor. \"No preguntamos por el color de su bandera, solo por el color de su sangre\".");
                Menu((6, "..."));
                break;

            case 6:
                show(0);
                Display("Doctor Fuentes", "Aquí no hay villistas, ni carrancistas, ni zapatistas. Solo hay mexicanos desangrándose.");
                Menu((7, "..."));
                break;

            case 7:
                Display("Doctor Fuentes", "Nuestro trabajo es intentar que dejen de hacerlo. Y créame, es el trabajo más agotador del mundo.");
                Menu((8, "..."));
                break;

            case 8:
                hide(0);
                Display("Soldado Villista", "(Con un hilo de voz) Enfermera... ¿cree usted que llegaremos pronto a Aguascalientes? Dicen que ahí se acabará la guerra. Que mi General Villa será presidente.");
                Menu((9, "..."));
                break;

            case 9:
                // SFX: Risa seca y corta.
                Display("Soldado Carrancista", "¿Presidente? Ese bandolero no podría ni gobernar una cantina. El único con la visión para dirigir este país es Don Venustiano Carranza.");
                Menu((10, "..."));
                break;

            case 10:
                Display("Dolores", "(Pensando) “Abrazos, no balazos”...");
                Menu((11, "..."));
                break;

            case 11:
                Display("Soldado Villista", "¡Las leyes de tu Carranza no le llenan el estómago a la gente! ¡Mi General Villa sí reparte las tierras!");
                Menu((12, "..."));
                break;

            case 12:
                show(0);
                Display("Doctor Fuentes", "(Sin levantar la vista) Suficiente. El próximo que hable de política en mi vagón, lo opero sin cloroformo.");
                Menu((13, "..."));
                break;

            case 13:
                Display("Doctor Fuentes", "Dolores, dele agua a estos dos... y un golpe en la cabeza si es necesario.");
                Menu((14, "..."));
                break;

            case 14:
                hide(0);
                Display("", "Dolores interviene, tratando de calmar los ánimos en el tenso vagón.");
                Menu(
                    (15, "Señores, por favor. Guarden sus fuerzas para sanar."),
                    (16, "(Al Villista) ¿Cómo se siente ese brazo, soldado?"),
                    (17, "(Al Carrancista) ¿La herida de la cabeza le sigue doliendo?")
                );
                break;

            // --- Respuestas a las decisiones de diálogo ---
            case 15:
                Display("Soldado Carrancista", "(Murmurando) Tiene razón la enfermera... ya ni fuerza para pelear me queda.");
                Menu((20, "...")); // Salta al punto de unión
                break;

            case 16:
                Display("Soldado Villista", "Me duele... pero me dolería menos si este no hablara tantas sandeces.");
                Menu((20, "...")); // Salta al punto de unión
                break;

            case 17:
                Display("Soldado Carrancista", "La cabeza me da vueltas, enfermera. Sobre todo al oír las tonterías que dice este bandolero.");
                Menu((20, "...")); // Salta al punto de unión
                break;

            // --- Punto de Unión ---
            case 20:
                Display("", "La conversación revela la profunda división ideológica, pero también la humanidad compartida de los soldados, ambos demasiado jóvenes para una guerra tan cruel.");
                Menu((21, "Continuar...")); // Enlace a la SEGUNDA PARTE
                break;

            // --- SEGUNDA PARTE: LA FRACTURA ---
            case 21:
                SubEscena(0); // Escena de transición
                Display("", "Estación de Aguascalientes. Noviembre de 1914.");
                Menu((22, "Continuar"));
                break;

            case 22:
                SubEscena(2); // Cambia al Campamento de la Convención
                              // SFX: Ambiente de campamento grande, murmullo de muchas voces, tren detenido en la distancia.
                Display("", "El tren se ha detenido en una vía muerta. La Convención está en su apogeo y la atmósfera es de una esperanza frágil y eléctrica.");
                Menu((23, "..."));
                break;

            case 23:
                Display("", "Dolores tiene permiso para bajar a buscar suministros en el campamento que rodea la estación.");
                Menu((24, "..."));
                break;

            case 24:
                show(0); // Muestra al Doctor Fuentes
                Display("Doctor Fuentes", "Vaya con cuidado, Dolores. Hay más generales por metro cuadrado que moscas en un basurero. Y todos creen que tienen la razón.");
                Menu((25, "..."));
                break;

            case 25:
                hide(0);
                Display("", "El campamento es un microcosmos de la Revolución, un mosaico de uniformes, acentos y esperanzas.");
                Menu((0, "Explorar el campamento"));
                break;

            // =================================================================
            // INICIO MODO EXPLORACIÓN: El Campamento de la Convención
            // =================================================================

            case 30: // Punto 1: Delegación Zapatista
                convencionInt++;
                Display("", "Un grupo de hombres de Morelos, de piel curtida por el sol y vestidos con calzón de manta. No miran los edificios, miran la tierra.");
                Menu((31, "..."));
                break;

            case 31:
                Display("Zapatista", "(A otro) No confío en estos norteños. Hablan de sufragio y de presidencia. Nosotros hablamos de la milpa.");
                Menu((32, "..."));
                break;

            case 32:
                Display("Dolores", "(Pensando) Vienen de un mundo diferente. Su revolución huele a tierra mojada, no a pólvora y discursos políticos.");
                Menu((907, "Seguir observando.")); // Salta al case de verificación
                break;

            case 35: // Punto 2: Oficial Carrancista
                convencionInt++;
                Display("", "Un oficial constitucionalista, de uniforme impecable, fuma un cigarro con aire de superioridad, leyendo un periódico.");
                Menu((36, "..."));
                break;

            case 36:
                Display("Oficial Carrancista", "(A un subordinado) Esto es una pérdida de tiempo. La única autoridad legítima es la del Primer Jefe Carranza.");
                Menu((37, "..."));
                break;

            case 37:
                Display("Dolores", "(Pensando) Habla de 'ley y orden' como si fuera un arma. Como si no viera la herida abierta que es este país.");
                Menu((907, "Mirar a otro grupo.")); // Salta al case de verificación
                break;

            case 40: // Punto 3: Soldados Villistas
                convencionInt++;
                Display("", "Un grupo de soldados de la División del Norte ríe y bebe sotol alrededor de una fogata. Son leales a Villa de una forma casi personal.");
                Menu((41, "..."));
                break;

            case 41:
                Display("Villista", "¡Que se decidan ya! ¡Si nombran presidente a mi General Villa, para Navidad estamos todos en casa! ¡Y con tierras para todos!");
                Menu((42, "..."));
                break;

            case 42:
                Display("Dolores", "(Pensando) Ellos luchan por un hombre. Los del sur luchan por una idea. ¿Quiénes son más fuertes?");
                Menu((907, "Continuar caminando.")); // Salta al case de verificación
                break;

            case 45: // Punto 4: Fotógrafo de Prensa
                convencionInt++;
                Display("", "Un fotógrafo con una cámara de tripié intenta tomar un retrato de un general zapatista, quien mira al aparato con una mezcla de curiosidad y sospecha.");
                Menu((46, "..."));
                break;

            case 46:
                Display("Dolores", "(Pensando) Intentan capturar la historia en una placa de vidrio. Pero la verdadera historia está en los rostros cansados. Eso no sale en las fotos.");
                Menu((907, "Apartar la vista.")); // Salta al case de verificación
                break;

            // =================================================================
            // FIN MODO EXPLORACIÓN (El guion continúa aquí)
            // =================================================================

            case 50:
                // SFX: Gritos lejanos, pasos corriendo sobre grava.
                Display("", "De repente, un joven telegrafista sale corriendo del edificio de la estación, agitando un papel, su rostro pálido de pánico.");
                Menu((51, "..."));
                break;

            case 51:
                Display("Telegrafista", "¡Se rompió! ¡Se rompió la Convención! ¡Carranza desconoce a la Asamblea y se va a Veracruz!");
                Menu((52, "..."));
                break;

            case 52:
                Display("Telegrafista", "¡Llama a Obregón a tomar las armas! ¡Esto es la guerra!");
                Menu((53, "..."));
                break;

            case 53:
                // SFX: El murmullo del campamento se apaga abruptamente. Silencio tenso.
                Display("", "Un silencio sepulcral cae sobre el campamento. La última esperanza de paz se ha desvanecido.");
                Menu((54, "..."));
                break;

            case 54:
                Display("", "En cuestión de minutos, los hombres que compartían cigarros y esperanzas comienzan a verse como enemigos mortales. Dolores corre de vuelta al tren.");
                Menu((55, "..."));
                break;

            case 55:
                SubEscena(1); // Vuelve al vagón del tren
                show(0); // Muestra al Doctor Fuentes
                Display("Doctor Fuentes", "(Con una calma sombría) Lo sabía.");
                Menu((56, "..."));
                break;

            case 56:
                Display("Doctor Fuentes", "El único acuerdo al que pueden llegar los lobos es sobre cómo repartirse las ovejas. Prepare los vendajes, Dolores.");
                Menu((57, "..."));
                break;

            case 57:
                hide(0);
                Display("Doctor Fuentes", "Vamos a tener mucho trabajo.");
                Menu((58, "Continuar...")); // Enlace a la TERCERA PARTE
                break;

            // --- TERCERA PARTE: LA BATALLA DE CELAYA ---
            case 58:
                SubEscena(0); // Escena de transición
                Display("", "Guanajuato. Abril de 1915.");
                Menu((59, "Continuar"));
                break;

            case 59:
                SubEscena(3); // Cambia a Cerca de Celaya (Campo de Batalla)
                              // SFX: Ambiente de batalla intenso pero distante, cañonazos, ametralladoras.
                Display("", "El tren hospital está detenido cerca de Celaya, en el corazón de la batalla más grande de la Revolución. La División del Norte de Villa se estrella contra las trincheras de Álvaro Obregón.");
                Menu((60, "..."));
                break;

            case 60:
                SubEscena(1); // De vuelta al Vagón de Tren Hospital
                              // SFX: Ambiente agobiante, quejidos y lamentos de muchos heridos.
                Display("", "El tren es un infierno desbordado. Los heridos se apilan en los pasillos. Dolores y el Doctor Fuentes no han dormido en tres días.");
                Menu((61, "..."));
                break;

            case 61:
                show(0); // Muestra al Doctor Fuentes
                Display("Dolores", "¡Doctor, ya no tenemos más morfina!");
                Menu((62, "..."));
                break;

            case 62:
                show(0);
                Display("Doctor Fuentes", "¡Use tequila! ¡Haga lo que pueda! ¡Siguiente!");
                Menu((63, "..."));
                break;

            case 63:
                hide(0);
                Display("", "Dolores se acerca a un nuevo herido, un soldado zapatista adolescente. A su lado, un veterano villista le da ánimos.");
                Menu((64, "..."));
                break;

            case 64:
                Display("Soldado Villista", "Aguanta, muchacho. Ya verás que sales de esta.");
                Menu((65, "..."));
                break;

            case 65:
                // SFX: Puerta del vagón se abre de golpe, gritos y conmoción.
                Display("", "De repente, la puerta del vagón se abre de golpe. Entran varios oficiales carrancistas, llevando en una camilla al General ÁLVARO OBREGÓN, con el brazo derecho destrozado.");
                Menu((66, "..."));
                break;

            case 66:
                // Usaremos el sprite del Capitán Rojas para el oficial.
                show(1);
                Display("Oficial Carrancista", "¡Doctor! ¡Deje lo que está haciendo! ¡Es el General Obregón! ¡Está grave! ¡Si él muere, perdemos la guerra!");
                Menu((67, "..."));
                break;

            case 67:
                hide(1);
                show(5);
                Display("", "El Doctor Fuentes se gira y ve la gravedad de la herida. Pero en la única mesa de operaciones yace un coronel villista inconsciente.");
                Menu((68, "..."));
                break;

            case 68:
                show(0);
                hide(5);
                Display("Doctor Fuentes", "(Al oficial) ¡No puedo! ¡Este hombre morirá si lo muevo!");
                Menu((69, "..."));
                break;

            case 69:
                hide(0);
                show(1);
                // SFX: Sonido de pistola al ser desenfundada y amartillada.
                Display("Oficial Carrancista", "(Sacando su pistola) ¡Ese hombre es un enemigo de la patria! ¡El General Obregón es su futuro!");
                Menu((70, "..."));
                break;

            case 70:
                Display("Oficial Carrancista", "¡Le doy tres segundos para que lo quite de esa mesa o le juro por mi madre que lo mato aquí mismo!");
                Menu((71, "..."));
                break;

            case 71:
                hide(1);
                Display("", "El Doctor Fuentes se congela, con el bisturí en la mano, atrapado en un dilema imposible. Mira a Dolores, sus ojos pidiendo una salida que no existe.");
                Menu(
                    (101, "Interponerse. \"¡Alto! Este es un hospital neutral...\""), // Senda de la Humanidad
                    (460, "Suplicar al Doctor. \"Doctor, por favor... es el General Obregón...\""), // Senda del Pragmatismo
                    (630, "Crear una distracción. \"¡Miren, los villistas atacan el tren...!\"") // Senda del Partidismo
                );
                break;

            // --- CUARTA PARTE: EL PRECIO DE LA DECISIÓN ---
            // =================================================================
            // INICIO RAMA 1: Senda de la Humanidad
            // =================================================================
            case 101:
                notification("Elegiste la Senda de la Humanidad");
                Display("Dolores", "¡Alto! Este es un hospital neutral. Bajo el techo de la Cruz Blanca, su rango no importa. Solo su herida.");
                Menu((102, "..."));
                break;

            case 102:
                show(1); // Muestra al Capitán Rojas
                Display("Capitán Rojas", "¡Quítese de en medio, enfermera! ¿Va a morir por este traidor?");
                Menu((103, "..."));
                break;

            case 103:
                hide(1);
                show(0); // Muestra al Doctor Fuentes
                Display("Doctor Fuentes", "(Con nueva firmeza) Ella no está sola, Capitán. Si nos va a fusilar por hacer nuestro juramento, hágalo.");
                Menu((104, "..."));
                break;

            case 104:
                Display("Doctor Fuentes", "Pero este hombre no se mueve de aquí hasta que yo lo estabilice.");
                Menu((105, "..."));
                break;

            case 105:
                hide(0);
                Display("", "La tensión es insoportable. Obregón gime de dolor en la camilla, su vida pendiendo de un hilo.");
                Menu((106, "..."));
                break;

            case 106:
                show(1);
                // SFX: Sonido de pistola bajando o guardándose en su funda.
                Display("", "Finalmente, el Capitán Rojas, superado por la situación, baja la pistola con un gruñido de frustración.");
                Menu((107, "..."));
                break;

            case 107:
                Display("Capitán Rojas", "(Con rabia) Tiene un minuto, doctor. Un minuto. O la vida de mi General pesará sobre su conciencia por el resto de su vida.");
                Menu((108, "..."));
                break;

            case 108:
                hide(1);
                show(0);
                // SFX: Sonidos tensos de cirugía de campo (metal, telas rasgándose).
                Display("", "El Doctor Fuentes trabaja con una velocidad febril. Logra cauterizar la herida del coronel villista, lo suficiente para que no muera desangrado.");
                Menu((109, "..."));
                break;

            case 109:
                Display("", "De inmediato, con tu ayuda, se vuelcan sobre Obregón. La operación es una carnicería, pero logran detener la hemorragia y salvarle la vida.");
                Menu((110, "..."));
                break;

            case 110:
                hide(0);
                Display("", "Has mantenido tus principios intactos.");
                Menu((111, "..."));
                break;

            case 111:
                SubEscena(0); // Transición
                              // SFX: Traqueteo de tren más calmado y rítmico.
                Display("", "Días después. El tren se mueve lentamente, alejándose del campo de batalla de Celaya.");
                Menu((112, "..."));
                break;

            case 112:
                SubEscena(1); // De vuelta al vagón hospital
                Display("", "La victoria carrancista ha sido total. La División del Norte, destrozada, se ha retirado. El tren ahora está lleno de heridos del ejército vencedor.");
                Menu((113, "..."));
                break;

            case 113:
                Display("", "Te acercas al catre del coronel villista, Arturo. Está pálido y débil, pero consciente.");
                Menu((114, "..."));
                break;

            case 114:
                show(2); // Muestra al Coronel Arturo
                Display("Coronel Arturo", "(Con voz débil) Usted... usted me salvó. Vi lo que hizo. Se enfrentó a ese capitán... por mí.");
                Menu((115, "..."));
                break;

            case 115:
                Display("Coronel Arturo", "¿Por qué arriesgó su vida por un enemigo?");
                Menu(
                    (116, "Mi deber es salvar vidas, no preguntar por bandos."),
                    (116, "Nadie merece morir indefenso en una mesa de operaciones."),
                    (116, "Quizás para demostrar que aún queda algo de humanidad en esta guerra.")
                );
                break;

            case 116:
                Display("Coronel Arturo", "Humanidad...");
                Menu((117, "..."));
                break;

            case 117:
                Display("Coronel Arturo", "(Sonríe con tristeza) Mi General Villa dice que la humanidad es un lujo que los revolucionarios no podemos darnos. Quizás por eso estamos perdiendo.");
                Menu((118, "..."));
                break;

            case 118:
                Display("Coronel Arturo", "Gracias, enfermera. Mi nombre es Arturo. Si alguna vez necesita algo de la División del Norte... si es que queda algo de ella... búsqueme.");
                Menu((119, "..."));
                break;

            case 119:
                hide(2);
                Display("", "Más tarde, mientras revisas los suministros, el Capitán Rojas se te acerca.");
                Menu((120, "..."));
                break;

            case 120:
                show(1); // Muestra al Capitán Rojas
                Display("Capitán Rojas", "Enfermera. Mi General Obregón está fuera de peligro. Gracias a usted y al doctor.");
                Menu((121, "..."));
                break;

            case 121:
                hide(1);
                Display("Dolores", "Solo hicimos nuestro trabajo, Capitán.");
                Menu((122, "..."));
                break;

            case 122:
                show(1);
                Display("Capitán Rojas", "(Te mira fijamente) Lo que hizo fue una locura. Una insubordinación. Pude haberla fusilado.");
                Menu((123, "..."));
                break;

            case 123:
                Display("Capitán Rojas", "Pero también... fue lo más valiente que he visto en esta maldita guerra. Tenga cuidado. No todos los oficiales tienen mi paciencia.");
                Menu((124, "..."));
                break;

            case 124:
                hide(1);
                Display("", "Tu acto te ha ganado un lugar único y solitario. Los carrancistas te miran con respeto a regañadientes. Los pocos villistas, con una gratitud silenciosa.");
                Menu((125, "..."));
                break;

            case 125:
                Display("", "El tren recibe nuevas órdenes. No irá a la capital. Se dirige al sur.");
                Menu((126, "..."));
                break;

            case 126:
                show(0); // Muestra al Doctor Fuentes
                Display("Dolores", "¿Al sur, doctor? ¿Por qué?");
                Menu((127, "..."));
                break;

            case 127:
                // SFX: Suspiro cansado del doctor.
                Display("Doctor Fuentes", "(Con un profundo suspiro) Porque Villa está casi vencido. Ahora el General Pablo González, el carnicero de Carranza, va a lanzar la ofensiva final contra los zapatistas en Morelos.");
                Menu((128, "..."));
                break;

            case 128:
                Display("Doctor Fuentes", "Y nosotros vamos con él. La guerra no ha terminado, Dolores. Solo ha cambiado de víctima.");
                Menu((129, "..."));
                break;

            case 129:
                hide(0);
                Display("Dolores", "(Pensando) Morelos. La tierra de Zapata. La guerra que huele a tierra mojada. Siento que vamos de un infierno a otro, y mi neutralidad será puesta a prueba una vez más.");
                Menu((218, "Continuar...")); // Enlace a la QUINTA PARTE de esta rama.
                break;

            // --- QUINTA PARTE: LA GUERRA SIN ROSTRO (RAMA 1) ---
            case 218:
                SubEscena(0); // Escena de Transición
                Display("", "En el tren hospital, atravesando Morelos. Principios de 1916.");
                Menu((219, "Continuar"));
                break;

            case 219:
                SubEscena(1); // Vagón de Tren Hospital
                              // SFX: Ambiente de tren en marcha, pero más sombrío. Quizás el viento o quejidos lejanos.
                Display("", "El viaje al sur ha sido un descenso a un nuevo tipo de infierno. La guerra aquí no es de trincheras; es una cacería.");
                Menu((220, "..."));
                break;

            case 220:
                Display("", "El tren ya no solo recoge soldados; a menudo se detiene cerca de pueblos arrasados para atender a civiles: ancianos, mujeres y niños.");
                Menu((221, "..."));
                break;

            case 221:
                show(1); // Muestra al Capitán Rojas
                Display("", "El respeto a regañadientes del Capitán Rojas se ha convertido en una tensa tregua; él sabe que eres incorruptible, y tú sabes que él cumple órdenes brutales.");
                Menu((222, "..."));
                break;

            case 222:
                hide(1);
                Display("", "Una tarde, mientras el tren carga agua, una anciana del pueblo cercano se acerca a Dolores con un pequeño tamal de ceniza.");
                Menu((223, "..."));
                break;

            case 223:
                Display("Anciana", "Tenga, niña. Ustedes nos dieron un poco de yodo para mi nieto. Es lo único que nos queda.");
                Menu((224, "..."));
                break;

            case 224:
                Display("Dolores", "No podría aceptarlo, señora. Ustedes lo necesitan más.");
                Menu((225, "..."));
                break;

            case 225:
                Display("Anciana", "(Con dignidad) En esta tierra, la dignidad es lo último que nos pueden quitar. Y la dignidad manda compartir. Cómaselo.");
                Menu((226, "..."));
                break;

            case 226:
                Display("", "Dolores acepta, con un nudo en la garganta. Más tarde, el Capitán Rojas se acerca mientras ella observa los campos de caña quemados.");
                Menu((227, "..."));
                break;

            case 227:
                show(1);
                Display("Capitán Rojas", "Es tierra difícil, esta. Llena de gente terca.");
                Menu((228, "..."));
                break;

            case 228:
                Display("Dolores", "Solo defienden sus hogares, Capitán.");
                Menu((229, "..."));
                break;

            case 229:
                Display("Capitán Rojas", "(Suspira) Eran sus hogares. Ahora son nidos de rebeldes. El General González tiene órdenes claras. Pacificar la zona. Cueste lo que cueste.");
                Menu((230, "..."));
                break;

            case 230:
                hide(1);
                SubEscena(4); // Cambia a Pueblo "Pacificado" en Morelos
                Display("", "El tren se detiene cerca del pueblo de Tlaltizapán. Dolores baja con un pequeño botiquín.");
                Menu((0, "Explorar el pueblo")); // Transición al modo exploración
                break;

            // =================================================================
            // INICIO MODO EXPLORACIÓN: El Pueblo Pacificado
            // =================================================================

            case 231: // Punto 1: La Escuela Rural
                puebloPacificadoInt++;
                Display("", "La pequeña escuela es un cascarón quemado. Los libros infantiles son un montón de cenizas.");
                Menu((232, "..."));
                break;

            case 232:
                Display("Dolores", "(Pensando) Queman escuelas... ¿Qué clase de paz se construye sobre las cenizas del conocimiento? Matan el cuerpo y después matan el futuro.");
                Menu((908, "Seguir caminando.")); // Salta al case de verificación
                break;

            case 233: // Punto 2: Muro con Consigna
                puebloPacificadoInt++;
                Display("", "En una pared, alguien raspó el yeso para borrar una consigna. Aún se lee la sombra de: 'La tierra es de quien la trabaja'.");
                Menu((234, "..."));
                break;

            case 234:
                Display("Soldado Carrancista", "Mírelos, enfermera. Analfabetos, pero buenos para pintar paredes. Les traeremos patria y progreso, les guste o no.");
                Menu((908, "Apartar la vista.")); // Salta al case de verificación
                break;

            case 235: // Punto 3: Mujeres en el Molino
                puebloPacificadoInt++;
                Display("", "Un grupo de mujeres muelen maíz en un metate junto a las ruinas de sus casas. Su silencio es más pesado que cualquier grito.");
                Menu((236, "..."));
                break;

            case 236:
                Display("Dolores", "(Pensando) La vida sigue. Incluso aquí. Quizás esa es la única victoria que les queda.");
                Menu((908, "Regresar al tren.")); // Salta al case de verificación
                break;

            // =================================================================
            // FIN MODO EXPLORACIÓN (El guion continúa aquí)
            // =================================================================

            case 237:
                SubEscena(1); // De vuelta al vagón
                Display("", "De vuelta en el tren, el Capitán Rojas la espera. Traen a un hombre en una camilla, brutalmente golpeado. Es un JEFE ZAPATISTA capturado.");
                Menu((238, "..."));
                break;

            case 238:
                show(1);
                Display("Capitán Rojas", "Enfermera. El General González quiere interrogar a este hombre. Pero está demasiado débil. Cúrelo. Solo lo suficiente para que pueda hablar. Es una orden.");
                Menu((239, "..."));
                break;

            case 239:
                hide(1);
                Display("Dolores", "(Pensando) La misma prueba, una y otra vez. ¿Hasta cuándo podré seguir eligiendo la humanidad?");
                Menu((318, "Continuar...")); // Enlace a la SEXTA PARTE de esta rama.
                break;

            // --- SEXTA PARTE: EL ÚLTIMO JURAMENTO (RAMA 1) ---
            case 318:
                SubEscena(1); // Vagón Hospital
                              // SFX: Ambiente nocturno, traqueteo suave del tren detenido, grillos lejanos.
                Display("", "Enfermería del tren, Morelos. Noche. Estás a solas con el JEFE ZAPATISTA capturado. A pesar de sus heridas, sus ojos arden con una convicción inquebrantable.");
                Menu((319, "..."));
                break;

            case 319:
                Display("", "Te cuenta de su pueblo, de cómo los federales de Huerta quemaron su cosecha y de cómo los carrancistas de González ahora hacen lo mismo.");
                Menu((320, "..."));
                break;

            case 320:
                // SFX: Puerta del vagón abriéndose.
                Display("", "La puerta se abre. Es el CAPITÁN ROJAS.");
                Menu((321, "..."));
                break;

            case 321:
                show(1); // Muestra al Capitán Rojas
                Display("Capitán Rojas", "¿Ya está listo para hablar, enfermera? El General González es un hombre impaciente.");
                Menu((322, "..."));
                break;

            case 322:
                Display("", "El jefe zapatista te mira. En sus ojos no hay súplica, sino un desafío. Es el momento de la verdad.");
                Menu((323, "..."));
                break;

            case 323:
                hide(1);
                Display("Dolores", "(Con una calma profesional) Si se lo llevan en este estado, morirá por el shock de las heridas en menos de una hora.");
                Menu((324, "..."));
                break;

            case 324:
                Display("Dolores", "Y un muerto no le dirá nada, Capitán.");
                Menu((325, "..."));
                break;

            case 325:
                show(1);
                Display("Capitán Rojas", "(Entrecerrando los ojos) ¿Me está diciendo que no puede ser interrogado?");
                Menu((326, "..."));
                break;

            case 326:
                hide(1);
                Display("Dolores", "Le estoy diciendo que si quiere interrogar a un hombre vivo, necesita que yo lo mantenga con vida. Denme hasta el amanecer.");
                Menu((327, "..."));
                break;

            case 327:
                show(1);
                Display("", "Rojas te mira fijamente, una larga y tensa pausa. Sabe que podrías estar mintiendo, pero también sabe la ira del General González si le entregan un cadáver.");
                Menu((328, "..."));
                break;

            case 328:
                Display("Capitán Rojas", "De acuerdo, enfermera. Hasta el amanecer. Pondré un guardia en la puerta. No intente ninguna estupidez.");
                Menu((329, "..."));
                break;

            case 329:
                hide(1);
                Display("", "El Capitán se va. Te quedas a solas con el zapatista. Trabajas en silencio, dándole un sedante para el dolor.");
                Menu((330, "..."));
                break;

            case 330:
                Display("Jefe Zapatista", "¿Por qué? ¿Por qué hace esto?");
                Menu((331, "..."));
                break;

            case 331:
                Display("Dolores", "Porque mi guerra no es contra los heridos.");
                Menu((332, "..."));
                break;

            case 332:
                // SFX: Sonido de una escotilla de metal abriéndose con cuidado.
                Display("", "Durante la noche, aprovechando un cambio de guardia, abres una pequeña escotilla de servicio en el suelo del vagón.");
                Menu((333, "..."));
                break;

            case 333:
                Display("Dolores", "(En un susurro) Váyase. Corra hacia el sur. No se detenga.");
                Menu((334, "..."));
                break;

            case 334:
                Display("Jefe Zapatista", "La tierra se lo pagará.");
                Menu((335, "..."));
                break;

            case 335:
                // SFX: Sonido de alguien bajando y corriendo suavemente en la oscuridad.
                Display("", "Desaparece en la oscuridad.");
                Menu((336, "..."));
                break;

            case 336:
                // SFX: Sonidos matutinos, pájaros.
                Display("", "A la mañana siguiente, cuando el Capitán Rojas encuentra el catre vacío, su furia es silenciosa pero terrible.");
                Menu((337, "..."));
                break;

            case 337:
                show(1);
                Display("", "Te confronta, pero no hay pruebas. Solo su certeza y tu mirada tranquila. Ya no te habla, solo te observa.");
                Menu((338, "..."));
                break;

            case 338:
                hide(1);
                Display("", "Has elegido tu juramento por encima de todo, y en el proceso, te has convertido en una enemiga silenciosa dentro del tren de los vencedores.");
                Menu((340, "Continuar...")); // Enlace a la SÉPTIMA PARTE de esta rama
                break;

            // --- SÉPTIMA PARTE: EL LARGO CAMINO A QUERÉTARO (RAMA 1) ---
            case 340:
                SubEscena(0); // Escena de Transición
                Display("", "En el tren hospital, atravesando Morelos. Finales de 1916.");
                Menu((341, "Continuar"));
                break;

            case 341:
                SubEscena(1); // Vagón de Tren Hospital
                              // SFX: Traqueteo de tren, ambiente más sombrío y melancólico.
                Display("", "La guerra en el sur es un veneno lento. El tren avanza por un paisaje de pueblos fantasma y campos de caña quemados.");
                Menu((342, "..."));
                break;

            case 342:
                Display("", "El General carrancista Pablo González está \"pacificando\" Morelos, y Dolores es testigo de su brutalidad.");
                Menu((343, "..."));
                break;

            case 343:
                Display("", "Tu decisión de salvar al jefe zapatista te ha puesto en una posición precaria. El Capitán Rojas te evita, pero sientes su mirada de sospecha constantemente.");
                Menu((344, "..."));
                break;

            case 344:
                Display("", "Una tarde, atiendes a una mujer de un pueblo arrasado. Ella te cuenta sobre \"La Coronela\", una líder zapatista que lucha en las colinas.");
                Menu((345, "..."));
                break;

            case 345:
                Display("Mujer", "Dicen que ella nunca se rinde. Que lucha por la tierra como si fuera su propia madre. Que mientras ella respire, la lucha de Zapata vive.");
                Menu((346, "..."));
                break;

            case 346:
                SubEscena(10); // Cambia al Pueblo/Campo de Reconcentración
                              // SFX: Ambiente desolador, viento, quizás llantos lejanos o toses.
                Display("", "El tren se detiene en las afueras de un \"campo de reconcentración\" carrancista. El hedor a enfermedad y desesperación es insoportable.");
                Menu((347, "..."));
                break;

            case 347:
                Display("", "Bajas con el Doctor Fuentes para repartir lo poco que tienen de quinina y vendas.");
                Menu((0, "Explorar el campo")); // Transición al modo exploración
                break;

            // =================================================================
            // INICIO MODO EXPLORACIÓN: El Campo de Reconcentración
            // =================================================================

            case 350: // Punto 1: Una Familia Hambrienta
                campoReconcentracionInt++;
                Display("", "Una madre, con la mirada perdida, intenta amamantar a un bebé que ya no tiene fuerzas para llorar. Sus otros dos hijos son apenas esqueletos.");
                Menu((351, "..."));
                break;

            case 351:
                Display("Dolores", "(Pensando) Esto no es una guerra. Es un exterminio lento. Los matan de hambre para 'pacificarlos'. Y este tren... nosotros... somos parte de esta maquinaria.");
                Menu((909, "Seguir caminando.")); // Salta al case de verificación
                break;

            case 352: // Punto 2: El Doctor Fuentes y un Oficial
                campoReconcentracionInt++;
                Display("", "Ves al Doctor Fuentes en una acalorada discusión con un oficial del campamento, señalando las ollas vacías y a la gente enferma.");
                Menu((353, "..."));
                break;

            case 353:
                Display("Doctor Fuentes (a lo lejos)", "¡Se están muriendo de disentería! ¡Necesitan agua limpia y comida, no discursos!");
                Menu((354, "..."));
                break;

            case 354:
                Display("Oficial (a lo lejos)", "Hacemos lo que podemos, doctor. Además, por cada tortilla que les damos, una acaba en manos de los zapatistas.");
                Menu((909, "Continuar la ronda.")); // Salta al case de verificación
                break;

            case 355: // Punto 3: Un Decreto Oficial
                campoReconcentracionInt++;
                Display("", "Clavado en un poste, un decreto firmado por el General Pablo González: \"Artículo 3: Todo individuo sorprendido llevando alimentos o medicinas fuera del campamento será considerado traidor y pasado por las armas\".");
                Menu((356, "..."));
                break;

            case 356:
                Display("Dolores", "(Pensando) Cada acto de humanidad aquí es sentenciado como traición. ¿Cuántas veces he merecido morir, según sus leyes?");
                Menu((909, "Regresar al tren.")); // Salta al case de verificación
                break;

            // =================================================================
            // FIN MODO EXPLORACIÓN (El guion continúa aquí)
            // =================================================================

            case 358:
                SubEscena(1); // De vuelta al vagón
                Display("", "Esa noche, de vuelta en el tren, no puedes más. Buscas al Doctor Fuentes.");
                Menu((359, "..."));
                break;

            case 359:
                show(0); // Muestra al Doctor Fuentes
                Display("Dolores", "Doctor... no puedo seguir. No puedo ser parte de esto. Este tren ya no es neutral. Somos la ambulancia de un ejército de verdugos.");
                Menu((360, "..."));
                break;

            case 360:
                Display("Doctor Fuentes", "(Con profunda tristeza) Lo sé, Dolores. Lo sé desde que salimos de Celaya.");
                Menu((361, "..."));
                break;

            case 361:
                Display("Dolores", "Entonces, ¿por qué seguimos aquí?");
                Menu((362, "..."));
                break;

            case 362:
                Display("Doctor Fuentes", "Porque si nos vamos... ¿quién le dará esa dosis de quinina a un niño con fiebre? Hacemos un bien minúsculo en medio de un mal inmenso.");
                Menu((363, "..."));
                break;

            case 363:
                Display("Dolores", "Para mí ya no, doctor. Mi juramento es sanar, no mantener a la gente viva para que siga sufriendo bajo esta tiranía.");
                Menu((364, "..."));
                break;

            case 364:
                hide(0);
                Display("", "A finales de 1916, llega la noticia: Carranza ha convocado un Congreso Constituyente en Querétaro. La guerra \"ha terminado\".");
                Menu((365, "..."));
                break;

            case 365:
                Display("", "En el vagón, los soldados carrancistas celebran. Pero tú ya has tomado tu decisión.");
                Menu((366, "..."));
                break;

            case 366:
                // SFX: Sonidos nocturnos, grillos, pasos suaves y decididos.
                Display("", "Esa noche, dejas una nota de despedida para el Doctor Fuentes, tomas una bolsa con suministros médicos y, al amparo de la oscuridad, abandonas el tren.");
                Menu((367, "..."));
                break;

            case 367:
                Display("", "Caminas hacia las montañas de Morelos, buscando no una facción, sino a la gente olvidada por la paz de los generales.");
                Menu((400, "Continuar...")); // Enlace a la OCTAVA PARTE de esta rama
                break;

            // --- OCTAVA PARTE: EL POLVO Y LA MEMORIA (RAMA 1) ---
            case 400:
                SubEscena(0); // Escena de Transición
                Display("", "Clínica Rural, Morelos. 1919.");
                Menu((401, "Continuar"));
                break;

            case 401:
                SubEscena(6); // Cambia a la Clínica de Caridad
                              // SFX: Ambiente tranquilo de un pueblo, pájaros, gente hablando en voz baja a lo lejos.
                Display("", "Han pasado los años. El estruendo de la guerra se ha desvanecido. Tu pequeña clínica es ahora el corazón de la comunidad. Eres \"la Doctora\".");
                Menu((402, "..."));
                break;

            case 402:
                // NOTA: Se necesitaría un sprite para "Ana", una joven aprendiz.
                Display("", "La escena comienza contigo enseñando a ANA, una joven aprendiz del pueblo, a moler hierbas en un mortero.");
                Menu((403, "..."));
                break;

            case 403:
                Display("Dolores", "Más suave, Ana. No es fuerza, es paciencia. Tienes que sentir cómo las hojas sueltan su medicina.");
                Menu((404, "..."));
                break;

            case 404:
                Display("Ana", "Es que usted hace que parezca tan fácil, Doctora.");
                Menu((405, "..."));
                break;

            case 405:
                Display("Dolores", "(Sonriendo) Llevo muchos años moliendo tristezas, hija. Se le hace a una la mano.");
                Menu((406, "..."));
                break;

            case 406:
                // SFX: Puerta abriéndose de golpe, pasos apresurados, voz de hombre agitada.
                Display("", "Un hombre del pueblo, MATEO, entra corriendo, cargando a su hijo pequeño, que arde en fiebre.");
                Menu((407, "..."));
                break;

            case 407:
                Display("Mateo", "¡Doctora, por favor! ¡Es el niño! ¡No deja de temblar!");
                Menu((408, "..."));
                break;

            case 408:
                Display("", "Colocas al niño en un catre. Su piel está hirviendo.");
                Menu((0, "Examinar al niño"));
                break;

            // =================================================================
            // INICIO INTERACCIÓN DE DIAGNÓSTICO
            // =================================================================

            case 410: // Opción 1: Revisar ojos y garganta
                diagnosticoInt++;
                Display("", "(Observas que la garganta está muy inflamada).");
                Menu((910, "Seguir examinando...")); // Salta al case de verificación
                break;

            case 411: // Opción 2: Tomar pulso y respiración
                diagnosticoInt++;
                Display("", "(El pulso es rápido, la respiración agitada).");
                Menu((910, "Seguir examinando...")); // Salta al case de verificación
                break;

            case 412: // Opción 3: Preguntar a Mateo
                diagnosticoInt++;
                Display("Mateo", "Nada fuera de lo normal, doctora. Solo que ayer jugó cerca del arroyo que bajó muy crecido...");
                Menu((910, "Seguir examinando...")); // Salta al case de verificación
                break;

            // =================================================================
            // FIN INTERACCIÓN (El guion continúa aquí)
            // =================================================================

            case 413:
                Display("", "Con la información, te das cuenta de que no es una simple fiebre. Es una infección grave por el agua contaminada.");
                Menu((414, "..."));
                break;

            case 414:
                Display("Dolores", "(A Ana) Prepara la infusión de sauce para la fiebre, rápido. Y trae el frasco de la tintura de equinácea. El que guardamos para emergencias.");
                Menu((415, "..."));
                break;

            case 415:
                // SFX: Murmullo de sorpresa y dolor en la clínica.
                Display("", "Mientras preparas la medicina, otro hombre entra corriendo, con el rostro desencajado. Sostiene un periódico de la capital.");
                Menu((416, "..."));
                break;

            case 416:
                Display("Hombre", "(Con la voz rota) Doctora... es el Jefe. Lo mataron.");
                Menu((417, "..."));
                break;

            case 417:
                Display("", "Te muestra el titular: \"EMILIANO ZAPATA, ASESINADO EN CHINAMECA\". La noticia cae con el peso de una lápida.");
                Menu((418, "..."));
                break;

            case 418:
                Display("", "Miras al niño febril en el catre, luego al titular. Una vida que empieza, una lucha que termina.");
                Menu((419, "..."));
                break;

            case 419:
                // NOTA: Se necesitaría un sprite para el "Anciano" (Jefe Zapatista envejecido).
                Display("", "Un anciano, el mismo jefe zapatista que salvaste en el tren, se te acerca. Ha envejecido, pero sus ojos son los mismos.");
                Menu((420, "..."));
                break;

            case 420:
                Display("Anciano", "Lo mataron a traición, doctora. Como a todos los hombres buenos. Dígame usted que lo ha visto todo... al final, ¿quién ganó?");
                Menu((421, "..."));
                break;

            case 421:
                Display("", "Dolores mira al niño que empieza a calmarse con la medicina, luego al anciano, y finalmente a la gente del pueblo que la observa en silencio.");
                Menu(
                    (422, "Nadie gana en una guerra, compadre. Solo se pierde más o menos."),
                    (422, "Él ganó. Mire los campos. La gente está trabajando su propia tierra."),
                    (422, "La guerra por la tierra aún no termina. Solo ha cambiado de nombre.")
                );
                break;

            case 422:
                Display("", "El anciano asiente lentamente, aceptando tu respuesta. Te quedas atendiendo al niño, convertida en el ancla silenciosa de una comunidad que ha perdido a su líder, pero no la esperanza.");
                Menu((1000, "Fin del Capítulo")); // Enlace a la NOVENA PARTE (Final)
                break;

            // --- CUARTA PARTE: EL PRECIO DE LA DECISIÓN (Continuación) ---
            // =================================================================
            // INICIO RAMA 2: Senda del Pragmatismo
            // =================================================================
            case 460:
                notification("Elegiste la Senda del Pragmatismo");
                Display("Dolores", "(Con voz quebrada) Doctor, por favor... es el General Obregón. Piense en la nación. Quizás su vida... su vida pueda salvar a miles.");
                Menu((461, "..."));
                break;

            case 461:
                show(0); // Muestra al Doctor Fuentes
                Display("", "El Doctor Fuentes te mira con una infinita decepción que te parte el alma. Su voz es apenas un susurro.");
                Menu((462, "..."));
                break;

            case 462:
                Display("Doctor Fuentes", "Quítenlo.");
                Menu((463, "..."));
                break;

            case 463:
                hide(0);
                // SFX: Sonido de cuerpo siendo arrastrado bruscamente, un quejido final, luego silencio tenso.
                Display("", "Sin delicadeza, los camilleros arrastran al coronel villista al suelo, donde muere segundos después. Obregón es colocado en su lugar y la operación es un éxito.");
                Menu((464, "..."));
                break;

            case 464:
                SubEscena(0); // Transición
                              // SFX: Traqueteo de tren, ambiente más ordenado pero frío y silencioso.
                Display("", "DÍAS DESPUÉS. EL TREN VIAJA CON UNA FUERTE ESCOLTA CARRANCISTA.");
                Menu((465, "..."));
                break;

            case 465:
                SubEscena(1); // Vagón Hospital
                Display("", "Días después, el tren recibe los mejores suministros, pero ha perdido su neutralidad. El ambiente es gélido, y ahora eres parte del ejército vencedor.");
                Menu((466, "..."));
                break;

            case 466:
                Display("", "Te acercas al joven soldado villista para cambiarle un vendaje, pero se aparta de tu tacto.");
                Menu((467, "..."));
                break;

            case 467:
                Display("Soldado Villista", "¡No me toques, traidora!");
                Menu((468, "..."));
                break;

            case 468:
                Display("Dolores", "Solo quiero ayudarte... tu herida...");
                Menu((469, "..."));
                break;

            case 469:
                Display("Soldado Villista", "¡Ayudaste a que mataran a mi coronel! ¡Lo vi todo! ¡Lo dejaron morir en el suelo como a un perro!");
                Menu((470, "..."));
                break;

            case 470:
                Display("Soldado Villista", "Todos creíamos en usted... Váyase con sus amos. Asesina.");
                Menu((471, "..."));
                break;

            case 471:
                Display("", "Las miradas de los otros prisioneros villistas te confirman tu nuevo rol: eres su carcelera. Más tarde, encuentras al Doctor Fuentes entre los vagones.");
                Menu((472, "..."));
                break;

            case 472:
                show(0); // Muestra al Doctor Fuentes
                Display("Doctor Fuentes", "(Sin mirarte) ¿Lo ve, Dolores? Tenemos morfina, vendas limpias... y hemos perdido el alma de este tren. Condenamos nuestra neutralidad al infierno.");
                Menu((473, "..."));
                break;

            case 473:
                Display("", "La culpa y la justificación luchan dentro de ti.");
                Menu(
                    (474, "Hice lo que creí necesario para acabar la guerra antes."),
                    (474, "No pasa un minuto sin que me arrepienta de haberlo dicho."),
                    (474, "La neutralidad ya estaba muerta, doctor. Solo elegimos el bando ganador.")
                );
                break;

            case 474:
                // SFX: Sonido de alguien exhalando humo de cigarro.
                Display("Doctor Fuentes", "(Suelta una bocanada de humo) Quizás. Recibí nuevas órdenes. Nos han \"ascendido\".");
                Menu((475, "..."));
                break;

            case 475:
                Display("Dolores", "¿A dónde vamos?");
                Menu((476, "..."));
                break;

            case 476:
                Display("Doctor Fuentes", "(Finalmente te mira) A la capital. Quieren que usted organice el nuevo sistema de hospitales militares. La \"Heroína de Celaya\".");
                Menu((477, "..."));
                break;

            case 477:
                Display("Doctor Fuentes", "Y yo... yo seré su subordinado.");
                Menu((478, "..."));
                break;

            case 478:
                Display("Doctor Fuentes", "Parece que salvar a un general paga bien.");
                Menu((479, "..."));
                break;

            case 479:
                hide(0);
                Display("Dolores", "(Pensando) A la capital. Lejos del frente. Me están dando una jaula de oro como premio por mis principios. ¿Es esto la victoria?");
                Menu((480, "Continuar...")); // Enlace a la QUINTA PARTE de esta rama.
                break;

            // --- QUINTA PARTE: LA GUERRA SIN ROSTRO (RAMA 2) ---
            case 480:
                SubEscena(0); // Escena de Transición
                Display("", "HOSPITAL MILITAR CENTRAL, CIUDAD DE MÉXICO - DÍA, 1916.");
                Menu((481, "Continuar"));
                break;

            case 481:
                SubEscena(5); // Cambia al Despacho en Hospital Militar
                              // SFX: Ambiente de oficina tranquilo, pluma escribiendo sobre papel, reloj de pared.
                Display("", "Tu nuevo mundo es un despacho en el Hospital Militar. Has cambiado tu uniforme manchado por el de una jefa y la guerra ahora es una estadística en tus informes.");
                Menu((482, "..."));
                break;

            case 482:
                Display("", "Una mañana, un TENIENTE entra a tu despacho.");
                Menu((483, "..."));
                break;

            case 483:
                Display("Teniente", "Jefa. Con su permiso. Le traigo los manifiestos de carga para el frente de Yucatán. El General Almazán pide su firma.");
                Menu((484, "..."));
                break;

            case 484:
                show(0); // Muestra al Doctor Fuentes
                Display("", "Mientras firmas, el Doctor Fuentes entra sin anunciarse. Se le ve más viejo, más cansado.");
                Menu((485, "..."));
                break;

            case 485:
                Display("Dolores", "Doctor Fuentes... pase, por favor. ¿Gusta un café?");
                Menu((486, "..."));
                break;

            case 486:
                Display("Doctor Fuentes", "(Permanece de pie) No, gracias, Jefa. Solo vine a entregarle el informe mensual de suministros. Con su permiso.");
                Menu((487, "..."));
                break;

            case 487:
                Display("", "El uso de tu título es una pared de hielo entre ustedes. Se va, pero regresa al instante, su máscara de profesionalismo rota por la ira.");
                Menu((488, "..."));
                break;

            case 488:
                Display("Doctor Fuentes", "(Al Teniente) Retírese. Ahora.");
                Menu((489, "..."));
                break;

            case 489:
                // SFX: Sonido de una carpeta golpeando secamente el escritorio.
                Display("", "El Teniente obedece. El Doctor pone una carpeta delgada sobre tu escritorio. El golpe seco hace eco en el silencio.");
                Menu((490, "..."));
                break;

            case 490:
                Display("Doctor Fuentes", "Están desviando cargamentos de quinina para las tropas en Yucatán. Un protegido del General Almazán los vende en el mercado negro.");
                Menu((491, "..."));
                break;

            case 491:
                Display("Doctor Fuentes", "Los soldados se están muriendo de fiebre. En esa carpeta está la prueba.");
                Menu((492, "..."));
                break;

            case 492:
                Display("", "El doctor te mira, esperando una reacción.");
                Menu(
                    (493, "¿Está seguro de esto? Es una acusación increíblemente grave."),
                    (493, "Dios mío... ¿Cómo pueden hacer algo así?"),
                    (493, "¿Y por qué me trae estas pruebas a mí, doctor?")
                );
                break;

            case 493:
                Display("Doctor Fuentes", "(Ignora tu pregunta) Te lo traigo a ti, Dolores, porque tú eres la \"Heroína de Celaya\". La que entiende de sacrificios por el \"bien mayor\".");
                Menu((494, "..."));
                break;

            case 494:
                Display("Doctor Fuentes", "Tú eres la única que puede detener esto. O puedes seguir firmando esos papeles y mandar a más hombres a morir por la avaricia de un general.");
                Menu((495, "..."));
                break;

            case 495:
                hide(0);
                Display("", "Señala los manifiestos de Almazán que tienes bajo la mano. Se da la vuelta y se va, dejándote sola con el veneno sobre tu escritorio.");
                Menu((496, "..."));
                break;

            case 496:
                Display("", "El silencio es opresivo. Observas tu despacho, tu jaula de oro.");
                Menu((0, "Observar el despacho")); // Transición al modo exploración
                break;

            // =================================================================
            // INICIO MODO EXPLORACIÓN: El Despacho del Poder
            // =================================================================

            case 500: // Punto 1: Pila de Requisiciones
                despachoPoderInt++;
                Display("", "Miras la bandeja de documentos pendientes. Cada firma es una vida. O una muerte.");
                Menu((501, "..."));
                break;

            case 501:
                Display("Dolores", "(Pensando) ¿En qué momento dejé de ver sus rostros y empecé a ver solo números? ¿Cuántos hombres como el coronel villista han muerto por un papel firmado aquí?");
                Menu((911, "Mirar por la ventana.")); // Salta al case de verificación
                break;

            case 502: // Punto 2: La Ventana
                despachoPoderInt++;
                Display("", "Te acercas al ventanal. Abajo, el Paseo de la Reforma bulle de vida. La guerra no existe aquí.");
                Menu((503, "..."));
                break;

            case 503:
                Display("Dolores", "(Pensando) Salvé a un general para tener esta vista... para vivir en una burbuja de paz mientras el país se desangra por la corrupción. ¿Valió la pena?");
                Menu((911, "Ver el escritorio.")); // Salta al case de verificación
                break;

            case 504: // Punto 3: Artículo de Periódico
                despachoPoderInt++;
                Display("", "Tu mirada cae sobre un recorte enmarcado en tu escritorio: 'La Eficiencia y Humanismo de la Señorita Dolores, Heroína de Celaya'.");
                Menu((505, "..."));
                break;

            case 505:
                Display("Dolores", "(Pensando) Heroína. No escriben sobre el coronel que dejé morir. La historia es la mentira que se imprime con más fuerza. Esta carpeta... esta es la verdad.");
                Menu((911, "Reflexionar.")); // Salta al case de verificación
                break;

            // =================================================================
            // FIN MODO EXPLORACIÓN (El guion continúa aquí)
            // =================================================================

            case 506:
                Display("Dolores", "(Pensando) Él tiene razón. Esta es mi oportunidad. Mi única oportunidad de redimirme... o de hundirme para siempre en esta jaula.");
                Menu((507, "Continuar...")); // Enlace a la SEXTA PARTE de esta rama
                break;

            // --- SEXTA PARTE: EL ÚLTIMO JURAMENTO (RAMA 2) ---
            case 507:
                // NOTA: Se necesitaría un nuevo fondo: "Café La Concordia (Noche)"
                // Por ahora, podemos usar una escena genérica de interior.
                SubEscena(13); // Usando Clínica de Caridad como marcador de posición
                              // SFX: Ambiente de un café tranquilo por la noche, murmullo bajo, tazas.
                Display("", "Has decidido actuar. Esa noche, te reúnes con un contacto en el Café \"La Concordia\", un nido de opositores al régimen.");
                Menu((508, "..."));
                break;

            case 508:
                show(3); // Muestra a Ricardo (Periodista)
                Display("", "Te sientes fuera de lugar. La carpeta del Doctor Fuentes pesa en tu regazo como una lápida. Frente a ti está RICARDO, un periodista visiblemente nervioso.");
                Menu((509, "..."));
                break;

            case 509:
                Display("Ricardo", "(Sin levantar la vista) Llega tarde. Empezaba a pensar que no vendría. Que el miedo la había vencido.");
                Menu((510, "..."));
                break;

            case 510:
                Display("Dolores", "No fue fácil salir sin ser vista. Me vigilan.");
                Menu((511, "..."));
                break;

            case 511:
                Display("Ricardo", "(Levanta la vista) Lo sé. Nada que valga la pena es fácil en esta ciudad. El que esté aquí... es el acto más valiente que he visto en meses.");
                Menu((512, "..."));
                break;

            case 512:
                Display("Ricardo", "¿Trajo lo que me prometió? ¿Las pruebas contra Almazán?");
                Menu((513, "..."));
                break;

            case 513:
                Display("", "Dudas un segundo, el corazón te martillea. Asientes.");
                Menu((514, "..."));
                break;

            case 514:
                Display("Dolores", "Está todo aquí. Manifiestos, órdenes de desvío, las rutas del mercado negro... La firma del protegido de Almazán está en cada página.");
                Menu((515, "..."));
                break;

            case 515:
                Display("Ricardo", "Con esto... con esto podemos destruirlo. Será el mayor escándalo del gobierno de Carranza.");
                Menu((516, "..."));
                break;

            case 516:
                Display("Ricardo", "Pero nos cazarán, señorita. A usted, a mí, a mi impresor...");
                Menu((517, "..."));
                break;

            case 517:
                // SFX: Campana de puerta de tienda/café suena. Silencio tenso.
                
                Display("", "Justo en ese momento, la campana de la puerta suena. Entra el CORONEL MONTEMAYOR. Su porte militar congela el aire. Se sienta en la barra y te observa a través del espejo.");
                Menu((518, "..."));
                break;

            case 518:
                Display("Ricardo", "(En un susurro aterrorizado) Dios Santo... es Montemayor. Sabían que vendría. Nos han seguido.");
                Menu((519, "..."));
                break;

            case 519:
                Display("Ricardo", "Olvídalo, señorita. No vale la pena. Mi vida no vale un titular. Ni la suya.");
                Menu((520, "..."));
                break;

            case 520:
                hide(3); // Ricardo se va
                show(4); // Muestra al Coronel Montemayor
                Display("", "El periodista se levanta y se va, dejándote sola. Te quedas con la carpeta en tus manos y la mirada del Coronel fija en tu reflejo.");
                Menu((521, "..."));
                break;

            case 521:
                Display("Dolores", "(Pensando) Lo sabía. Sabía que me vigilaban. Esto ya no es una prueba de mi conciencia. Es una sentencia.");
                Menu((522, "..."));
                break;

            case 522:
                Display("Dolores", "(Pensando) Montemayor no ha venido a arrestarme... ha venido a ver qué hago. Me está ofreciendo una última oportunidad para elegir.");
                Menu((523, "..."));
                break;

            case 523:
                Display("", "[LA DECISIÓN FINAL]");
                Menu(
                    (530, "Dejar la carpeta sobre la mesa y salir."),
                    (600, "Tomar la carpeta y acercarte a Montemayor.")
                );
                break;

            // --- SEXTA PARTE: EL ÚLTIMO JURAMENTO (RAMA 2 - Finales) ---

            // =================================================================
            // INICIO RAMA 2.1: Dejar la carpeta (La Olvidada)
            // =================================================================
            case 530:
                notification("Desafiaste al poder");
                // SFX: Sonido de silla arrastrándose, pasos decididos.
                Display("", "Dejas la carpeta sobre la mesa, un acto de desafío silencioso. Caminas hacia la salida, sintiendo la mirada de Montemayor en tu nuca.");
                Menu((531, "..."));
                break;

            case 531:
                show(4); // Muestra a Montemayor
                Display("Coronel Montemayor", "(Sin girarse) Qué valiente... y qué ingenua, señorita.");
                Menu((532, "..."));
                break;

            case 532:
                hide(4);
                Display("", "Sales a la noche fría. Sabes que has firmado tu sentencia, pero por primera vez desde Celaya, te sientes limpia.");
                Menu((533, "..."));
                break;

            case 533:
                SubEscena(0); // Transición
                Display("", "A la mañana siguiente...");
                Menu((534, "..."));
                break;

            case 534:
                SubEscena(5); // Despacho del Secretario de Guerra (reusamos el despacho)
                Display("", "Eres convocada al despacho del Secretario de Guerra. La reunión es breve y brutal.");
                Menu((535, "..."));
                break;

            case 535:
                Display("Secretario de Guerra", "(Sin mirarte) Señorita Dolores. A la luz de la reciente \"fuga de información sensible\", su puesto ya no es sostenible. Queda relevada de su cargo.");
                Menu((536, "..."));
                break;

            case 536:
                Display("", "No hay juicio ni preguntas. Es el golpe silencioso del poder. Eres escoltada fuera del edificio. Tu nombre entra en una lista negra. Lo has perdido todo.");
                Menu((537, "..."));
                break;

            case 537:
                SubEscena(0); // Transición
                Display("", "Semanas después...");
                Menu((538, "..."));
                break;

            case 538:
                SubEscena(6); // Clínica de Caridad
                              // SFX: Ambiente de clínica abarrotada, toses, llantos de niños.
                show(0); // Muestra al Doctor Fuentes
                Display("", "Semanas después, el Doctor Fuentes te encuentra en una ruidosa clínica de caridad. Estás atendiendo a un niño con fiebre.");
                Menu((539, "..."));
                break;

            case 539:
                Display("Doctor Fuentes", "Oí lo que hizo, Dolores. El escándalo le costará la carrera al General Almazán. Dicen que el Primer Jefe está furioso, pero tuvo que actuar.");
                Menu((540, "..."));
                break;

            case 540:
                Display("Dolores", "Me costó todo, doctor. Mi puesto, mi apartamento... todo.");
                Menu((541, "..."));
                break;

            case 541:
                Display("Doctor Fuentes", "(Con una sonrisa genuina) No. Hoy, Dolores, hoy lo ha recuperado todo. Bienvenida de vuelta.");
                Menu((542, "..."));
                break;

            case 542:
                hide(0);
                Display("", "A finales de 1916, lees en un periódico viejo sobre el Congreso Constituyente. La paz de los generales se ha firmado, pero tú has encontrado la tuya.");
                Menu((543, "Fin de la Senda")); // Salta a la sección de finales del capítulo
                break;

            // =================================================================
            // INICIO RAMA 2.1: La Olvidada (Justicia)
            // =================================================================
            case 543:
                SubEscena(0); // Transición
                Display("", "CLÍNICA DE CARIDAD \"LA CANDELARIA\", CIUDAD DE MÉXICO - DÍA, 1919.");
                Menu((544, "Continuar"));
                break;

            case 544:
                SubEscena(6); // Clínica de Caridad
                              // SFX: Ambiente de clínica abarrotada, toses, llantos de niños, voces bajas.
                Display("", "Han pasado los años. Tu mundo es el adobe agrietado de la clínica de La Candelaria. No tienes poder, pero la gente te busca. Te llaman \"la Doctora\".");
                Menu((545, "..."));
                break;

            case 545:
                Display("Mujer", "No es mucho, Doctora, pero es lo que tengo.");
                Menu((546, "..."));
                break;

            case 546:
                Display("Dolores", "(Sonriendo) Con esto haremos un buen caldo, Guadalupe.");
                Menu((547, "..."));
                break;

            case 547:
                // SFX: Murmullo de sorpresa en la clínica.
                Display("", "Un niño te trae un periódico viejo para el fogón. Al tomarlo, ves el titular: \"EMILIANO ZAPATA, ASESINADO EN CHINAMECA\".");
                Menu((548, "..."));
                break;

            case 548:
                show(7); // Muestra al Doctor Fuentes
                Display("", "Suspiras con amarga familiaridad. El DOCTOR FUENTES entra con una caja de medicinas.");
                Menu((549, "..."));
                break;

            case 549:
                Display("Doctor Fuentes", "Logré conseguir un poco de quinina. ¿Vio las noticias? Otro idealista devorado por los políticos.");
                Menu((550, "..."));
                break;

            case 550:
                Display("", "Miras a la gente que espera en la clínica, un recordatorio constante de por qué luchas.");
                Menu(
                    (551, "Al menos él no se vendió, doctor. Murió por lo que creía."),
                    (551, "Al final, a todos nos devoran. Lo importante es elegir cómo."),
                    (551, "¿Cree que la lucha por la tierra murió con él?")
                );
                break;

            case 551:
                Display("Doctor Fuentes", "(Mira a la gente que espera) No lo sé, Dolores. Pero mientras gente como usted siga aquí, curando a los olvidados... la lucha de todos ellos no habrá sido en vano.");
                Menu((552, "..."));
                break;

            case 552:
                hide(7);
                Display("", "Continúas tu trabajo, anónima, pobre, pero con la conciencia tranquila y un propósito claro.");
                Menu((1150, "Fin de la Senda")); // Salta a la sección de finales del capítulo
                break;

            // =================================================================
            // INICIO RAMA 2.2: Tomar la carpeta (La Burócrata)
            // =================================================================
            case 600:
                notification("Aceptaste el pacto");
                show(4); // Muestra a Montemayor
                Display("", "Tomas la carpeta. Cada paso hacia la barra es el regreso a tu jaula. Te sientas a su lado y, sin decir una palabra, le entregas la carpeta.");
                Menu((601, "..."));
                break;

            case 601:
                Display("Coronel Montemayor", "Otro coñac para mí. Y uno para la Subsecretaria.");
                Menu((602, "..."));
                break;

            case 602:
                hide(4);
                // SFX: Sonido de copa de coñac siendo servida y bebida de un trago.
                Display("", "La palabra \"Subsecretaria\" es el precio de tu alma. Has aceptado el pacto. Bebes el coñac de un trago; quema, pero no sientes nada.");
                Menu((603, "..."));
                break;

            case 603:
                SubEscena(0); // Transición
                Display("", "Meses después...");
                Menu((604, "..."));
                break;

            case 604:
                SubEscena(12); // Despacho (ahora es el tuyo, más grande)
                Display("", "Tu ascenso es meteórico. Tu nuevo despacho es más grande, tus órdenes se obedecen sin dudar. Eres una burócrata experta en los silencios cómplices del poder.");
                Menu((605, "..."));
                break;

            case 605:
                SubEscena(0); // Transición
                Display("", "Finales de 1916...");
                Menu((606, "..."));
                break;

            case 606:
                SubEscena(12);
                Display("", "El Coronel Montemayor entra a tu oficina con champaña.");
                Menu((607, "..."));
                break;

            case 607:
                show(4);
                Display("Coronel Montemayor", "¡A celebrar, Dolores! El Primer Jefe ha convocado al Congreso Constituyente en Querétaro. La guerra ha terminado. ¡Hemos ganado!");
                Menu((608, "..."));
                break;

            case 608:
                // SFX: Sonido de corcho de champaña, copas brindando.
                Display("Dolores", "(Con una sonrisa ensayada) Por la victoria, Coronel.");
                Menu((609, "..."));
                break;

            case 609:
                hide(4);
                Display("", "Brindas con él. El champán te sabe a ceniza.");
                Menu((610, "Fin de la Senda")); // Salta a la sección de finales del capítulo
                break;

            // =================================================================
            // INICIO RAMA 2.2: La Burócrata (Poder)
            // =================================================================
            case 610:
                SubEscena(0); // Transición
                Display("", "DESPACHO DE LA SUBSECRETARÍA DE SANIDAD, CIUDAD DE MÉXICO - DÍA, 1919.");
                Menu((611, "Continuar"));
                break;

            case 611:
                SubEscena(12); // Despacho en Hospital Militar
                              // SFX: Ambiente de oficina de alto rango, pluma firmando papeles, un teléfono sonando a lo lejos.
                Display("", "Han pasado los años. Eres una arquitecta de la paz carrancista desde tu impecable despacho. Tu asistente, HERIBERTO, entra con varias carpetas.");
                Menu((612, "..."));
                break;

            case 612:
                Display("Heriberto", "Subsecretaria, le traigo los presupuestos de Sonora, el informe de vacunación y... esto. Llegó esta mañana.");
                Menu((613, "..."));
                break;

            case 613:
                Display("", "Te entrega una carpeta con el sello de \"URGENTE\". Es una petición de fondos para un brote de tifus en el barrio \"La Candelaria de los Patos\".");
                Menu((614, "..."));
                break;

            case 614:
                Display("Dolores", "¿Cuántos fondos solicitan?");
                Menu((615, "..."));
                break;

            case 615:
                Display("Heriberto", "Cincuenta mil pesos, señora. El problema es... que el presupuesto de emergencias se reasignó para el banquete de victoria del General Obregón.");
                Menu((616, "..."));
                break;

            case 616:
                Display("", "El dilema es frío y burocrático: fondos para los pobres o el favor de los generales.");
                Menu(
                    (617, "Redacta una negativa oficial. Cita 'limitaciones presupuestarias'."),
                    (617, "Cancela la compra de los nuevos escritorios para esta oficina. Usa ese dinero."),
                    (617, "Convoca una reunión con el Tesorero. No aceptaré un no por respuesta.")
                );
                break;

            case 617:
                Display("", "Mientras Heriberto se retira, anuncian una visita no programada. Es el DOCTOR FUENTES, muy envejecido. Su ropa humilde contrasta con el lujo de tu despacho.");
                Menu((618, "..."));
                break;

            case 618:
                show(0); // Muestra al Doctor Fuentes
                Display("Dolores", "(Firmas una autorización parcial) Doctor... la burocracia es lenta. Le autorizo las gasas y el yodo. La quinina es exclusivamente para uso militar.");
                Menu((619, "..."));
                break;

            case 619:
                // SFX: Sonido de papel siendo tomado bruscamente.
                Display("Doctor Fuentes", "(Toma el papel sin mirarlo) Por supuesto. La burocracia. Recuerdo cuando nuestro único trámite era un torniquete bien apretado. Que tenga buen día, Subsecretaria.");
                Menu((620, "..."));
                break;

            case 620:
                hide(0);
                Display("", "Se va sin haberte mirado a los ojos. Justo entonces, Heriberto entra de nuevo, pálido, con un telegrama.");
                Menu((621, "..."));
                break;

            case 621:
                Display("Heriberto", "Señora... de la Secretaría de Guerra. Confirman la... \"eliminación\" del cabecilla Emiliano Zapata.");
                Menu((622, "..."));
                break;

            case 622:
                Display("", "Lees el telegrama, un asesinato disfrazado de lenguaje oficial. Miras los papeles sobre tu escritorio y sientes el peso inmenso de tu jaula de oro.");
                Menu((1100, "Fin de la Senda")); // Salta a la sección de finales del capítulo
                break;

            // --- CUARTA PARTE: EL PRECIO DE LA DECISIÓN (Continuación) ---
            // =================================================================
            // INICIO RAMA 3: Senda del Partidismo
            // =================================================================
            case 630:
                notification("Elegiste la Senda del Partidismo");
                // SFX: Sonido de botella de vidrio rompiéndose en el suelo.
                Display("", "Agarras una botella de alcohol y la estrellas contra el suelo metálico.");
                Menu((631, "..."));
                break;

            case 631:
                Display("Dolores", "(Gritando) ¡Fuego! ¡Los villistas están atacando el tren por el flanco!");
                Menu((632, "..."));
                break;

            case 632:
                show(1); // Muestra al Capitán Rojas
                Display("", "El caos es instantáneo. El Capitán Rojas y sus hombres se giran, corriendo hacia la puerta para repeler el \"ataque\".");
                Menu((633, "..."));
                break;

            case 633:
                hide(1);
                show(0); // Muestra al Doctor Fuentes
                Display("Doctor Fuentes", "(En un susurro urgente) ¡Rápido, ayúdame!");
                Menu((634, "..."));
                break;

            case 634:
                Display("", "En esos segundos de confusión, tú y el doctor mueven al coronel villista a un catre oscuro, cubriéndolo con una manta sucia.");
                Menu((635, "..."));
                break;

            case 635:
                hide(0);
                show(1);
                Display("", "Cuando el Capitán Rojas regresa, furioso, Obregón ya está sobre la mesa.");
                Menu((636, "..."));
                break;

            case 636:
                Display("Capitán Rojas", "(Fulminándote con la mirada) No vi ningún ataque, enfermera. Muy... oportuno su grito.");
                Menu((637, "..."));
                break;

            case 637:
                hide(1);
                Display("", "Salvan la vida de Obregón. Pero has cruzado una línea. Ya no eres neutral, eres una conspiradora.");
                Menu((638, "..."));
                break;

            case 638:
                SubEscena(0); // Transición
                Display("", "Días después. El tren está en una estación controlada por carrancistas.");
                Menu((639, "..."));
                break;

            case 639:
                SubEscena(1); // Vagón Hospital
                Display("", "La sospecha del Capitán Rojas te sigue como una sombra. Te vigila constantemente. Sientes que es solo cuestión de tiempo.");
                Menu((640, "..."));
                break;

            case 640:
                show(2); // Muestra al Coronel Arturo
                Display("", "Una noche, mientras haces tu ronda, el Coronel Arturo, a quien salvaste, te intercepta en un pasillo oscuro.");
                Menu((641, "..."));
                break;

            case 641:
                Display("Coronel Arturo", "Enfermera, no olvidaré lo que hizo. Arriesgó todo por mí. Pero no está segura aquí.");
                Menu((642, "..."));
                break;

            case 642:
                Display("Coronel Arturo", "Ese capitán... ha estado haciendo preguntas. Sabe que lo engañaron.");
                Menu((643, "..."));
                break;

            case 643:
                Display("Dolores", "No tengo a dónde ir. Si me voy, me considerarán una desertora. Si me quedo...");
                Menu((644, "..."));
                break;

            case 644:
                Display("Coronel Arturo", "Si se queda, la fusilarán. Mi General Villa se retira al norte. Ahora es una guerra de guerrillas. Venga con nosotros.");
                Menu((645, "..."));
                break;

            case 645:
                Display("", "Es una decisión terrible. Abandonar la seguridad de la Cruz Blanca por la vida de una fugitiva.");
                Menu((646, "..."));
                break;

            case 646:
                hide(2);
                show(0);
                Display("", "Te encuentras con el Doctor Fuentes mientras guardas tus pocas pertenencias en una bolsa.");
                Menu((647, "..."));
                break;

            case 647:
                Display("Doctor Fuentes", "¿Así que eligió un bando después de todo?");
                Menu((648, "..."));
                break;

            case 648:
                Display("Dolores", "Ellos eligieron por mí, doctor. Aquí ya no estoy segura.");
                Menu((649, "..."));
                break;

            case 649:
                Display("", "El doctor te mira, comprendiendo la situación sin necesidad de más palabras.");
                Menu(
                    (650, "Espero que me perdone, doctor."),
                    (650, "No veo otra opción para sobrevivir."),
                    (650, "Mi lugar está con los que perdieron. Los ganadores ya tienen suficientes médicos.")
                );
                break;

            case 650:
                Display("Doctor Fuentes", "(Poniendo una mano en tu hombro) No hay nada que perdonar. Solo le pido una cosa: sobreviva.");
                Menu((651, "..."));
                break;

            case 651:
                Display("Doctor Fuentes", "Tenga cuidado, Dolores. El camino de la lealtad en esta guerra casi siempre termina frente a un paredón.");
                Menu((652, "..."));
                break;

            case 652:
                hide(0);
                // SFX: Sonidos nocturnos, grillos, galope de caballos que se aleja.
                Display("", "Esa noche, con la ayuda de Arturo, huyes del tren y te reúnes con un pequeño grupo de soldados villistas.");
                Menu((653, "..."));
                break;

            case 653:
                Display("", "Te subes a un caballo, dejando atrás el tren y tu vida pasada.");
                Menu((654, "..."));
                break;

            case 654:
                Display("Dolores", "(Pensando) Miro hacia atrás, al tren que fue mi hogar. Ahora soy una fugitiva, una traidora para el bando que está ganando la guerra.");
                Menu((655, "..."));
                break;

            case 655:
                Display("Dolores", "(Pensando) He cruzado un punto de no retorno. Ya no soy una enfermera neutral. Soy una Adelita.");
                Menu((656, "Continuar...")); // Enlace a la QUINTA PARTE de esta rama
                break;

            // --- QUINTA PARTE: LA GUERRA SIN ROSTRO (RAMA 3) ---
            case 656:
                SubEscena(0); // Escena de Transición
                Display("", "Sierra de Chihuahua. 1916.");
                Menu((657, "Continuar"));
                break;

            case 657:
                SubEscena(7); // Cambia a Refugio Guerrillero
                              // SFX: Ambiente nocturno, fogata crepitando, grillos, viento de la sierra.
                Display("", "La vida como Adelita es dura, pero extrañamente honesta. La División del Norte ya no es un ejército glorioso; es una guerrilla de fantasmas.");
                Menu((658, "..."));
                break;

            case 658:
                Display("", "Curas a los heridos en cuevas y ranchos abandonados. Has aprendido a disparar un rifle y a vivir con el hambre como una compañera constante.");
                Menu((659, "..."));
                break;

            case 659:
                Display("Viejo Dorado", "...y entonces mi General Villa, en persona, dirigió la carga en Zacatecas. ¡Hicimos temblar el mundo! Ahora... ahora somos apenas un arroyo.");
                Menu((660, "..."));
                break;

            case 660:
                show(2); // Muestra al Coronel Arturo
                Display("", "El Coronel Arturo, tu protector y amigo, te pasa una taza de café.");
                Menu((661, "..."));
                break;

            case 661:
                Display("Coronel Arturo", "No escuche a los viejos. Aún tenemos filo. Mientras Villa respire, la causa vive. Usted nos ha dado una nueva esperanza, doctora.");
                Menu((662, "..."));
                break;

            case 662:
                hide(2);
                Display("", "Tu relación con él es de profundo respeto mutuo. La sospecha del Capitán Rojas te obligó a elegir, y elegiste una lealtad que se ha vuelto el centro de tu vida.");
                Menu((663, "..."));
                break;

            case 663:
                Display("", "Es momento de observar la vida en el refugio.");
                Menu((0, "Observar el refugio")); // Transición a modo exploración
                break;

            // =================================================================
            // INICIO MODO EXPLORACIÓN: El Refugio Guerrillero
            // =================================================================

            case 665: // Punto 1: Altar a Villa
                refugioGuerrilleroInt++;
                Display("", "En la humilde casa de una familia, un altar tiene una estampa de la Virgen de Guadalupe junto a una foto gastada de Pancho Villa.");
                Menu((666, "..."));
                break;

            case 666:
                Display("Dolores", "(Pensando) Para esta gente, Villa no es un general derrotado. Es un santo, un protector.");
                Menu((912, "Seguir observando.")); // Salta al case de verificación
                break;

            case 667: // Punto 2: Niños Jugando
                refugioGuerrilleroInt++;
                Display("", "Unos niños juegan a la guerra con rifles de madera. No gritan '¡Viva Madero!', gritan '¡Viva Villa! ¡Mueran los pelones!'");
                Menu((668, "..."));
                break;

            case 668:
                Display("Madre", "Crecen con la guerra. No conocen otra cosa. Ojalá mi Pancho les dé un México en paz.");
                Menu((912, "Ver qué más hay.")); // Salta al case de verificación
                break;

            case 669: // Punto 3: El Correo Secreto
                refugioGuerrilleroInt++;
                Display("", "Ves al Coronel Arturo hablando con un arriero. Le entrega un mensaje oculto en la suela de su huarache. La red de inteligencia de Villa sigue funcionando.");
                Menu((670, "..."));
                break;

            case 670:
                Display("Dolores", "(Pensando) Esta guerra ya no se pelea con trenes y cañones. Se pelea con secretos.");
                Menu((912, "Volver con el grupo.")); // Salta al case de verificación
                break;

            // =================================================================
            // FIN MODO EXPLORACIÓN (El guion continúa aquí)
            // =================================================================

            case 671:
                // SFX: Pasos apresurados, voces de mando.
                Display("", "La paz se rompe. Una patrulla trae a un prisionero. Es un SOLDADO CARRANCISTA muy joven, herido en la pierna.");
                Menu((672, "..."));
                break;

            case 672:
                show(2); // Muestra a Arturo
                Display("Coronel Arturo", "(Con voz dura) Este es de los que quemaron el pueblo de San Miguel. Interróguenlo.");
                Menu((673, "..."));
                break;

            case 673:
                Display("Coronel Arturo", "Quiero saber la posición de las tropas del General Murguía. Y si no habla... ya saben qué hacer.");
                Menu((674, "..."));
                break;

            case 674:
                hide(2);
                Display("", "Te quedas a solas con el prisionero para curarle la herida.");
                Menu((675, "..."));
                break;

            case 675:
                Display("Soldado Carrancista", "(Aterrorizado) Por favor, señora... no deje que me maten. Tengo familia... Me reclutaron a la fuerza.");
                Menu((676, "..."));
                break;

            case 676:
                Display("", "Reconoces en sus ojos el mismo miedo que veías en los villistas en tu tren. Es solo un muchacho asustado.");
                Menu((677, "..."));
                break;

            case 677:
                Display("Dolores", "(Pensando) Mi juramento como enfermera contra mi lealtad como Adelita. ¿Se pueden ser las dos cosas al mismo tiempo?");
                Menu((678, "Continuar...")); // Enlace a la SEXTA PARTE de esta rama
                break;

            // --- SEXTA PARTE: EL ÚLTIMO JURAMENTO (RAMA 3) ---
            case 678:
                SubEscena(7); // Refugio Guerrillero
                show(2); // Muestra a Arturo
                Display("", "Dos guerrilleros se acercan para tomar al joven RAFAEL, que llora desconsoladamente. El Coronel Arturo te da la espalda, endurecido.");
                Menu((679, "..."));
                break;

            case 679:
                // SFX: Silencio tenso, el crepitar de la fogata es el único sonido.
                Display("Dolores", "(Con voz firme) ¡Alto!");
                Menu((680, "..."));
                break;

            case 680:
                Display("", "Todos se detienen y te miran. Te pones de pie y te enfrentas a Arturo.");
                Menu((681, "..."));
                break;

            case 681:
                Display("Dolores", "¡No! ¡Me niego! Este no es el camino. El General Villa no nos perdonaría esto.");
                Menu((682, "..."));
                break;

            case 682:
                Display("Coronel Arturo", "¡El General Villa no está aquí, doctora! ¡Y este muchacho es un carranclán, de los que quemaron mi pueblo!");
                Menu((683, "..."));
                break;

            case 683:
                Display("Coronel Arturo", "¡Son las reglas de la guerra!");
                Menu((684, "..."));
                break;

            case 684:
                Display("Dolores", "¡Entonces cambiemos las reglas! ¿Nos hemos vuelto como ellos? ¿Carniceros que asesinan muchachos asustados?");
                Menu((685, "..."));
                break;

            case 685:
                Display("Dolores", "Yo me uní a esta causa para luchar por la gente, no para convertirme en un monstruo.");
                Menu((686, "..."));
                break;

            case 686:
                Display("Dolores", "Si lo matan, me habrán matado a mí también.");
                Menu((687, "..."));
                break;

            case 687:
                Display("", "Hay un silencio tenso, cargado. Los hombres miran a Arturo, esperando su orden. Él te mira, una batalla librándose en sus ojos.");
                Menu((688, "..."));
                break;

            case 688:
                Display("Coronel Arturo", "(Con un gruñido de frustración) Su compasión nos va a matar a todos, doctora.");
                Menu((689, "..."));
                break;

            case 689:
                Display("Coronel Arturo", "(A sus hombres) Llévenselo. Amárrenlo. Lo usaremos para un intercambio de prisioneros.");
                Menu((690, "..."));
                break;

            case 690:
                hide(2);
                Display("", "Se da la vuelta y se va, furioso. Has ganado. Has salvado la vida del muchacho y, quizás, el alma del pequeño grupo.");
                Menu((691, "..."));
                break;

            case 691:
                Display("", "Te acercas a Rafael y le das un trago de agua.");
                Menu((692, "..."));
                break;

            case 692:
                Display("Rafael", "(Entre sollozos) Gracias... gracias...");
                Menu((693, "..."));
                break;

            case 693:
                Display("Dolores", "No hay de qué. Aquí, mientras yo esté, nadie te hará daño.");
                Menu((694, "..."));
                break;

            case 694:
                Display("", "En ese momento, te das cuenta de que tu papel ha cambiado. Ya no eres solo la doctora que cura las heridas.");
                Menu((695, "..."));
                break;

            case 695:
                Display("", "Eres la conciencia de la guerrilla, la guardiana de la humanidad en un rincón de la sierra donde la humanidad es lo primero que se pierde.");
                Menu((696, "Continuar...")); // Enlace a la SÉPTIMA PARTE de esta rama
                break;

            // --- SÉPTIMA PARTE: EL LARGO CAMINO A QUERÉTARO (RAMA 3) ---
            case 696:
                SubEscena(0); // Escena de Transición
                Display("", "La Sierra de Chihuahua. 1916.");
                Menu((697, "Continuar"));
                break;

            case 697:
                SubEscena(11); // Refugio Guerrillero
                              // SFX: Viento de la sierra, el crepitar de una fogata.
                Display("", "La guerra de guerrillas es una guerra de sombras y hambre. La División del Norte ha sido aplastada, pero no aniquilada. Te has convertido en \"la Doctora de la División\".");
                Menu((698, "..."));
                break;

            case 698:
                show(2); // Muestra a Arturo
                Display("", "Tu relación con el Coronel Arturo es una tregua fría. Respetó tu decisión de salvar al prisionero, pero te considera un riesgo sentimental.");
                Menu((699, "..."));
                break;

            case 699:
                Display("", "Una noche, la tensión llega a un punto crítico. El campamento es azotado por un brote de tifus. Uno de los más graves es el hijo adolescente de Arturo.");
                Menu((700, "..."));
                break;

            case 700:
                Display("", "Durante dos días, no te separas de su lado. Finalmente, la fiebre cede. Le has salvado la vida. A la mañana siguiente, Arturo te busca.");
                Menu((701, "..."));
                break;

            case 701:
                Display("Coronel Arturo", "(Con voz ronca) Doctora... me salvó a mi muchacho. Después de que yo... después de que usted...");
                Menu((702, "..."));
                break;

            case 702:
                Display("Dolores", "Hice mi juramento, Coronel. Es todo.");
                Menu((703, "..."));
                break;

            case 703:
                Display("Coronel Arturo", "(Negando con la cabeza) No. Su lealtad no es a un rifle, es a la vida. Y esa... es una lealtad más fuerte.");
                Menu((704, "..."));
                break;

            case 704:
                Display("Coronel Arturo", "Perdóneme. Fui un necio.");
                Menu((705, "..."));
                break;

            case 705:
                hide(2);
                Display("", "La grieta entre ustedes ha sanado, reemplazada por un respeto profundo.");
                Menu((0, "Observar el escondite")); // Transición a modo exploración
                break;

            // =================================================================
            // INICIO MODO EXPLORACIÓN: El Escondite en la Montaña
            // =================================================================

            case 710: // Punto 1: El Rifle
                esconditeMontanaInt++;
                Display("", "Junto a tu botiquín, descansa un rifle. Ya no te sientes extraña sosteniéndolo. A veces, para salvar una vida, primero hay que estar dispuesta a tomar otra.");
                Menu((913, "Seguir observando.")); // Salta al case de verificación
                break;

            case 711: // Punto 2: Una Foto Vieja
                esconditeMontanaInt++;
                Display("", "Una fotografía tuya con el Doctor Fuentes antes de la guerra. Sonríen. Parecen niños ingenuos.");
                Menu((712, "..."));
                break;

            case 712:
                Display("Dolores", "(Pensando) Neutralidad... qué palabra tan simple para un mundo que ya no existe. El Doctor Fuentes... ¿qué pensaría de mí ahora?");
                Menu((913, "Mirar alrededor.")); // Salta al case de verificación
                break;

            case 713: // Punto 3: Un Mensaje de Villa
                esconditeMontanaInt++;
                Display("", "Un correo villista te trae un mensaje. No de un general, sino del propio Pancho Villa. Un agradecimiento por tu lealtad.");
                Menu((714, "..."));
                break;

            case 714:
                show(2); // Muestra a Arturo
                Display("Coronel Arturo", "(Con calidez) El Jefe no se olvida de los suyos. Mientras él siga peleando, nosotros también.");
                Menu((913, "Terminar de observar.")); // Salta al case de verificación
                break;

            // =================================================================
            // FIN MODO EXPLORACIÓN (El guion continúa aquí)
            // =================================================================

            case 715:
                hide(2);
                Display("", "A finales de 1916, la noticia del Congreso Constituyente llega a la sierra. Los carrancistas proclaman el fin de la guerra.");
                Menu((716, "..."));
                break;

            case 716:
                show(2);
                Display("Coronel Arturo", "(Escupiendo al suelo) Su ley. Escrita por los traidores que le dieron la espalda a Aguascalientes. Esta no es nuestra paz, doctora. Es solo una pausa.");
                Menu((717, "..."));
                break;

            case 717:
                Display("Dolores", "¿Entonces qué haremos?");
                Menu((718, "..."));
                break;

            case 718:
                Display("Coronel Arturo", "(Te mira, con nueva determinación) Sobrevivir. Cuidar a nuestra gente. Y esperar.");
                Menu((719, "..."));
                break;

            case 719:
                Display("Coronel Arturo", "El General Villa nunca se rinde. Y nosotros tampoco.");
                Menu((720, "..."));
                break;

            case 720:
                hide(2);
                Display("", "Tu guerra no ha terminado. Solo ha encontrado un nuevo propósito: mantener viva la llama de la resistencia en la derrota.");
                Menu((730, "Fin de la Senda")); // Salta a la sección de finales del capítulo
                break;

            // --- SÉPTIMA PARTE: EL LARGO CAMINO A QUERÉTARO (RAMA 3 - Continuación) ---
            case 730:
                SubEscena(0); // Escena de Transición
                Display("", "Botica \"La Adelita\", Parral, Chihuahua. 1923.");
                Menu((731, "Continuar"));
                break;

            case 731:
                SubEscena(8); // Cambia a la Botica "La Adelita"
                              // SFX: Ambiente tranquilo de un pueblo, el tintineo de frascos, una radio lejana.
                Display("", "La guerra terminó hace años, pero en Parral, para los veteranos de la División del Norte, nunca lo hizo del todo. Tu botica es su refugio.");
                Menu((732, "..."));
                break;

            case 732:
                show(6); // Muestra al Coronel Arturo
                Display("Coronel Arturo", "...y entonces mi General nos dijo: 'Muchachos, perdimos la guerra, pero no la razón'. Y por eso seguimos aquí. Por él.");
                Menu((733, "..."));
                break;

            case 733:
                hide(6);
                Display("", "Tomas un sorbo de café, disfrutando de la calma de la tarde.");
                Menu((0, "Explorar la botica")); // Transición a modo exploración
                break;

            // =================================================================
            // INICIO MODO EXPLORACIÓN: La Botica de los Recuerdos
            // =================================================================

            case 735: // Punto 1: Fotografía en la pared
                boticaRecuerdosInt++;
                Display("", "Una fotografía vieja y descolorida. Eres tú, más joven, junto a un grupo de Adelitas y soldados villistas. Parecen una familia.");
                Menu((736, "..."));
                break;

            case 736:
                Display("Dolores", "(Pensando) Encontré mi lugar en el mundo en medio de una guerra perdida. Qué extraña es la vida.");
                Menu((914, "Seguir observando.")); // Salta al case de verificación
                break;

            case 737: // Punto 2: Frascos de remedios
                boticaRecuerdosInt++;
                Display("", "Estantes llenos de frascos con hierbas de la sierra. Has combinado tus conocimientos de enfermera con la sabiduría de las curanderas locales.");
                Menu((738, "..."));
                break;

            case 738:
                Display("Veterano", "Doctora, esa pomada para la reuma es milagrosa. Ni los médicos carrancistas de la capital saben tanto como usted.");
                Menu((739, "..."));
                break;

            case 739:
                Display("Dolores", "El conocimiento del pueblo es la mejor medicina, Don Pedro.");
                Menu((914, "Atender la tienda.")); // Salta al case de verificación
                break;

            case 740: // Punto 3: El Periódico del Día
                boticaRecuerdosInt++;
                Display("", "Un periódico local sobre el mostrador. El titular habla de las próximas elecciones y de las tensiones políticas entre el presidente Obregón y sus opositores.");
                Menu((741, "..."));
                break;

            case 741:
                show(6); // Muestra a Arturo
                Display("Coronel Arturo", "Papeles y más papeles. Siguen peleando por la silla, como si no hubieran aprendido nada. La única palabra que vale es la de un hombre como mi General.");
                Menu((914, "Dejar el periódico.")); // Salta al case de verificación
                break;

            // =================================================================
            // FIN MODO EXPLORACIÓN (El guion continúa aquí)
            // =================================================================

            case 742:
                hide(6);
                Display("", "Un cliente entra a comprar vendas. Mientras lo atiendes, una conversación casual comienza.");
                Menu((743, "..."));
                break;

            case 743:
                Display("Cliente", "¿Vio qué movimiento en el pueblo, Doctora? Dicen que llegaron unos forasteros... con rifles nuevos. Mal asunto.");
                Menu((744, "..."));
                break;

            case 744:
                show(6);
                Display("Coronel Arturo", "(Con seriedad) Siempre hay forasteros con rifles nuevos. No hay de qué preocuparse mientras el General esté en su rancho.");
                Menu((745, "..."));
                break;

            case 745:
                hide(6);
                // SFX: Ráfaga ensordecedora de rifles, muy cercana y brutal. Gritos de pánico en la calle. Sonido de taza de café rompiéndose.
                Display("", "De repente, una ráfaga ensordecedora de rifles retumba en la calle. Gritos, pánico. La taza de café de Arturo se estrella contra el suelo.");
                Menu((746, "..."));
                break;

            case 746:
                SubEscena(9); // Cambia a la Calle de Parral (Asesinato de Villa)
                Display("", "Corres hacia afuera. A media calle, un automóvil Dodge negro está detenido, acribillado. El humo de la pólvora aún flota en el aire.");
                Menu((747, "..."));
                break;

            case 747:
                Display("", "Te abres paso entre la gente. En el asiento del conductor, yace el cuerpo de Pancho Villa.");
                Menu((748, "..."));
                break;

            case 748:
                Display("", "Tu instinto de enfermera se activa, pero es inútil. Es una masacre. Arturo llega a tu lado, desencajado, y cae de rodillas junto al coche, sollozando.");
                Menu((749, "..."));
                break;

            case 749:
                show(2);
                Display("Coronel Arturo", "(Golpeando el suelo) ¡Lo cazaron! ¡Lo cazaron como a un perro en la calle! ¡Traidores!");
                Menu((750, "..."));
                break;

            case 750:
                hide(2);
                Display("", "Te quedas de pie, paralizada, mirando el cuerpo sin vida del hombre que fue tu causa, tu líder, tu familia.");
                Menu((751, "..."));
                break;

            case 751:
                Display("", "La Revolución, para ti, no termina con la firma de un papel. Termina aquí, en el polvo sangriento de una calle de Parral.");
                Menu((1200, "Fin de la Senda")); // Salta a la sección de finales del capítulo
                break;

            // =================================================================
            // FINAL: Senda de la Humanidad
            // =================================================================
            case 1000:
                SubEscena(0); // Escena de Transición
                Display("FINAL NEUTRAL", "La Enfermera: Has mantenido tus principios por encima de las banderas y los generales.");
                Menu((1001, "..."));
                break;

            case 1001:
                Display("", "La guerra termina, pero tú continúas tu propia lucha en una pequeña clínica rural en el corazón de Morelos. Eres respetada por el pueblo, pero estás profundamente sola.");
                Menu((1002, "..."));
                break;

            case 1002:
                Display("", "Has visto demasiada sangre para volver a creer en las grandes causas. Eres, y siempre serás, solo una enfermera, una sanadora en una nación llena de cicatrices.");
                Menu((1003, "Fin"));
                break;

            case 1003:
                Logros.DesbloquearNormal(13);
                endit("05_Outro", "La Enfermera");
                break;

            // =================================================================
            // FINAL: Senda del Pragmatismo (La Burócrata)
            // =================================================================
            case 1100:
                SubEscena(0); // Escena de Transición
                Display("FINAL MALO", "La Burócrata: Sacrificaste tu alma por la \"paz\" de la nación y por un lugar en el poder.");
                Menu((1101, "..."));
                break;

            case 1101:
                Display("", "Tras la guerra, te conviertes en una burócrata eficiente y poderosa. Vives en una jaula de oro, respetada y temida...");
                Menu((1102, "..."));
                break;

            case 1102:
                Display("", "...pero cada noche, en el silencio de tu lujoso despacho, te persigue el rostro del hombre que dejaste morir en Celaya.");
                Menu((1103, "Fin"));
                break;

            case 1103:
                Logros.DesbloquearNormal(12);
                endit("05_Outro", "La Burócrata");
                break;

            // =================================================================
            // FINAL: Senda del Pragmatismo (La Olvidada)
            // =================================================================
            case 1150:
                SubEscena(0); // Escena de Transición
                Display("FINAL NEUTRAL", "La Olvidada: Desafiaste al poder y perdiste tu lugar en él.");
                Menu((1151, "..."));
                break;

            case 1151:
                Display("", "No te convertiste en una burócrata, pero tu acto de justicia te costó todo.");
                Menu((1152, "..."));
                break;

            case 1152:
                Display("", "Vives anónimamente en la pobreza, trabajando en una clínica de caridad, con la conciencia limpia pero como un fantasma en el país que te desechó.");
                Menu((1153, "Fin"));
                break;

            case 1153:
                Logros.DesbloquearNormal(13);
                endit("05_Outro", "La Enfermera");
                break;

            // =================================================================
            // FINAL: Senda del Partidismo
            // =================================================================
            case 1200:
                SubEscena(0); // Escena de Transición
                Display("FINAL BUENO", "La Adelita: No salvaste a la nación, pero te mantuviste leal a tu gente y a ti misma hasta el final.");
                Menu((1201, "..."));
                break;

            case 1201:
                Display("", "Te uniste a las fuerzas de Pancho Villa y encontraste un nuevo propósito, una familia en la causa de los desposeídos.");
                Menu((1202, "..."));
                break;

            case 1202:
                Display("", "Sobreviviste a la guerra y, aunque tu causa fue derrotada, viviste para honrar la memoria de los caídos, convirtiéndote en la guardiana de la leyenda de la División del Norte.");
                Menu((1203, "Fin"));
                break;

            case 1203:
                Logros.DesbloquearNormal(14);
                endit("05_Outro", "La Adelita");
                break;

            // =================================================================
            // Case condicional para controlar el fin del modo exploración
            // =================================================================
            case 914: // Verificación para "La Botica de los Recuerdos"
                if (boticaRecuerdosInt < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 742;
                    Guion();
                }
                break;

            case 913: // Verificación para "El Escondite en la Montaña"
                if (esconditeMontanaInt < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 715;
                    Guion();
                }
                break;

            case 912: // Verificación para "El Refugio Guerrillero"
                if (refugioGuerrilleroInt < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 671;
                    Guion();
                }
                break;

            case 911: // Verificación para "El Despacho del Poder"
                if (despachoPoderInt < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 506;
                    Guion();
                }
                break;

            case 910:
                if (diagnosticoInt < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 413;
                    Guion();
                }
                break;

            case 909: // Verificación para "El Campo de Reconcentración"
                if (campoReconcentracionInt < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 358;
                    Guion();
                }
                break;

            case 908: // Verificación para "El Pueblo Pacificado"
                if (puebloPacificadoInt < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 237;
                    Guion();
                }
                break;

            case 907: // Verificación para "El Campamento de la Convención"
                if (convencionInt < 4)
                {
                    // Si aún no se ha interactuado con los 4 puntos, permite seguir explorando.
                    FinDialogo();
                }
                else
                {
                    // Si ya se exploró todo, continúa con la historia principal en el case 50
                    indiceGuion = 50;
                    Guion();
                }
                break;

        }
    }

}
