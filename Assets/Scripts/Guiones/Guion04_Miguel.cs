using UnityEngine;

public class Guion04_Miguel : GuionBase
{
    private int campamentoInt = 0;
    private int corazonZapatistaInt = 0;
    private int puebloCenizasInt = 0;
    private int ingenioGuerrillaInt = 0;
    private int puertoHeroicoInt = 0;
    private int campoBatallaInt = 0;
    private int ciudadAtrapadaInt = 0;
    private int finalPath = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        ComenzarDialogo(1);
        SubEscena(1);
    }

    public override void Guion()
    {
        // LISTA DE PERSONAJES (SPRITES) PARA EL CAPÍTULO 4
        // 0: Samuel (Garrotero)
        // 1: Líder Constitucionalista
        // 2: Teniente Villista
        // 3: Pancho Villa
        // 4: Coronel Fierro
        // 5: Capitana Elena
        // 6: Pedro (Líder zapatista)
        // 7: Isidro (Líder zapatista)
        // 8: Cadete de la Naval
        // 9: Sargento Federal
        // 10: Sargento Marine (EE.UU.)

        // LISTA DE ESCENARIOS (BACKGROUNDS) PARA EL CAPÍTULO 4 (Actualizada)
        // 0: Escena de Transición (Pantalla en negro o con texto)
        // 1: Estación de Monclova
        // 2: Campamento de la División del Norte (Noche)
        // 3: Cabina de la Locomotora
        // 4: Hospital de Campaña Villista
        // 5: Pueblo Zapatista en Ruinas
        // 6: Hacienda Azucarera (Campamento Zapatista)
        // 7: Campamento Zapatista Oculto (En la cañada)
        // 8: Puerto de Veracruz (Muelles durante la invasión)
        // 9: Afueras de Veracruz (Campo de Batalla)
        // 10: Calles de Veracruz / Sótano
        // 11: Campo de Prisioneros en la Playa
        // 12: Callejón sin Salida en Veracruz

        switch (indiceGuion)
        {

            case 0:
                FinDialogo();
                break;

            case 1:
                // Establece el escenario en la Estación de Monclova
                SubEscena(1);
                // SFX: Ambiente de estación, locomotora con siseo de vapor
                Display(
                    "",
                    "Estación de Monclova, Coahuila. Marzo de 1913. El aire huele a carbón, a grasa caliente y a la tensión que se respira en todo el norte."
                );
                Menu((2, "Continuar"));
                break;

            case 2:
                Display(
                    "",
                    "Miguel, un joven maquinista de unos veinte años, limpia con un trapo los manómetros de su locomotora, \"La Golondrina\"."
                );
                Menu((3, "..."));
                break;

            case 3:
                Display(
                    "",
                    "Su rostro es una máscara de cinismo juvenil, un intento de ocultar el miedo que todos sienten."
                );
                Menu((4, "..."));
                break;

            case 4:
                Display(
                    "",
                    "A su lado, Samuel, el garrotero, un hombre mayor, de manos callosas y mirada cansada, revisa los acoplamientos."
                );
                Menu((5, "..."));
                break;

            case 5:
                // Aparece Samuel
                show(11);
                Display(
                    "Samuel",
                    "Dale con más ganas a ese latón, Miguel. Dicen que al nuevo 'Presidente' Huerta le gustan las cosas brillantes."
                );
                Menu((6, "..."));
                break;

            case 6:
                Display("Samuel", "A lo mejor te nombra su limpiador de medallas personal.");
                Menu((7, "..."));
                break;

            case 7:
                Display(
                    "Miguel",
                    "Cállate, viejo. Con que nos paguen la quincena, me da igual si el que manda se llama Huerta, Díaz o Jesucristo."
                );
                Menu((8, "..."));
                break;

            case 8:
                Display("Miguel", "Este tren es lo único que me importa.");
                Menu((9, "..."));
                break;

            case 9:
                hide(11);
                show(0);
                Display(
                    "Samuel",
                    "Ese es tu problema, muchacho. Crees que este tren es tuyo. Pero en una guerra, los trenes no tienen dueño."
                );
                Menu((10, "..."));
                break;

            case 10:
                Display("Samuel", "Solo tienen destino. Y casi nunca es uno bueno.");
                // Menú con las 3 opciones de diálogo para el jugador
                Menu(
                    (
                        12,
                        "Mientras nos lleve lejos de los problemas, es un buen destino."
                    ),
                    (
                        12,
                        "¿Guerra? Son solo rumores. Políticos peleando, como siempre."
                    ),
                    (
                        12,
                        "Este tren y yo hemos salido de peores. No me asusta un general borracho."
                    )
                );
                break;

            case 11:
                // Samuel reacciona al comentario del jugador
                Display("Samuel", "...");
                Menu((12, "Continuar"));
                break;

            case 12:
                // La historia converge aquí después de la decisión. Desaparece Samuel y entra el Líder.
                hide(0);
                // SFX: Galope de caballos que se detienen bruscamente
                Display(
                    "",
                    "De repente, un grupo de hombres a caballo irrumpe en la estación. Visten ropas de ranchero y llevan carrilleras cruzadas al pecho."
                );
                Menu((13, "..."));
                break;

            case 13:
                // Aparece el Líder Constitucionalista
                show(1);
                Display("Líder Constitucionalista", "¿Usted es el maquinista?");
                Menu((14, "..."));
                break;

            case 14:
                Display("Miguel", "Depende. ¿Quién pregunta?");
                Menu((15, "..."));
                break;

            case 15:
                Display("Líder Constitucionalista", "El Ejército Constitucionalista.");
                Menu((16, "..."));
                break;

            case 16:
                Display(
                    "Líder Constitucionalista",
                    "Por órdenes del Primer Jefe, Don Venustiano Carranza, este tren queda requisado para la causa de la Revolución."
                );
                Menu((17, "..."));
                break;

            case 17:
                // Reaparece Samuel para mostrar su reacción junto a Miguel.
                
                // SFX: Ruido metálico de herramienta al caer
                Display(
                    "",
                    "Samuel deja caer su herramienta con un ruido metálico. Miguel se queda helado."
                );
                Menu((18, "..."));
                break;

            case 18:
                
                Display("Miguel", "Oiga, no puede hacer eso. Este tren lleva carga comercial a Torreón.");
                Menu((19, "..."));
                break;

            case 19:
                Display("Líder Constitucionalista", "Ya no. Ahora lleva artillería. Y ustedes dos lo van a conducir.");
                Menu((20, "..."));
                break;

            case 20:
                Display(
                    "Líder Constitucionalista",
                    "A menos que prefieran quedarse aquí... a explicarle al próximo pelotón de federales por qué nos dejaron ir."
                );
                Menu((21, "..."));
                break;

            case 21:
                hide(1);
                
                Display(
                    "",
                    "La amenaza es clara. No hay opción. Miguel y Samuel intercambian una mirada de resignación. La guerra ha llegado a su estación."
                );
                // SFX: Silbato de tren, corto y decidido
                // Aquí llamaremos al índice que inicie la SEGUNDA PARTE
                Menu((22, "Continuar..."));
                break;

            case 22:
                // SFX: Tren en marcha, traqueteo rítmico
                SubEscena(3); // Cambia a la cabina de la locomotora
                Display(
                    "",
                    "A bordo de La Golondrina. Rumbo a Chihuahua. El tren ya no es el mismo. Los vagones de carga ahora llevan cañones, cajas de municiones y caballos."
                );
                Menu((23, "..."));
                break;

            case 23:
                Display(
                    "",
                    "Sobre los techos, hombres de la División del Norte de Pancho Villa han montado nidos de ametralladora."
                );
                Menu((24, "..."));
                break;

            case 24:
                show(0); // Muestra a Samuel en la cabina
                Display(
                    "",
                    "Miguel conduce, pero no es el dueño de la ruta. Samuel se encarga del carbón, su rostro cubierto de hollín y preocupación."
                );
                Menu((25, "..."));
                break;

            case 25:
                hide(0);
                // SFX: Sonido de tren deteniéndose, ambiente de campamento con fogatas y murmullos
                SubEscena(2); // Cambia al campamento de la División del Norte
                Display(
                    "",
                    "Una noche, el tren se detiene en un campamento improvisado en medio del desierto de Chihuahua. Miles de fogatas iluminan la noche. Es el ejército de Villa."
                );
                Menu((26, "..."));
                break;

            case 26:
                show(2); // Muestra al Teniente Villista
                Display(
                    "Teniente Villista",
                    "El General quiere que el tren esté listo para partir al amanecer. Vamos a darle una sorpresa a los federales en Torreón."
                );
                Menu((27, "..."));
                break;

            case 27:
                Display(
                    "Teniente Villista",
                    "Pueden bajar a estirar las piernas y comer algo. No se alejen mucho."
                );
                Menu((28, "..."));
                break;

            case 28:
                hide(2);
                // FinDialogo() permite que el jugador haga clic en los objetos interactivos.
                // Cada objeto llamará a su respectivo case (30, 35, 40, 45).
                FinDialogo();
                break;

            // =================================================================
            // INICIO MODO EXPLORACIÓN (El motor del juego llama a estos cases)
            // =================================================================

            case 30: // Punto 1: Los Dorados
                campamentoInt++;
                Display(
                    "",
                    "Un grupo de hombres con sombreros tejanos y las mejores armas. Son los 'Dorados', la legendaria escolta personal de Pancho Villa."
                );
                Menu((31, "..."));
                break;

            case 31:
                Display("Miguel", "(Pensando) Míralos. No parecen soldados, parecen bandidos con buenos caballos. Pero hay algo en su mirada... una lealtad a toda prueba.");
                Menu((900, "Dejar de observar."));
                break;

            case 35: // Punto 2: Las Adelitas
                campamentoInt++;
                Display(
                    "",
                    "Un grupo de mujeres alrededor de una fogata, preparando comida, remendando uniformes y curando a los heridos. Son el corazón que mantiene vivo al ejército."
                );
                Menu((36, "..."));
                break;

            case 36:
                Display(
                    "Adelita",
                    "Pásame ese café. Mañana va a ser un día largo. Dicen que en Torreón los federales tienen nidos de ametralladora en cada azotea."
                );
                Menu((900, "Alejarse."));
                break;

            case 40: // Punto 3: Prisioneros Federales
                campamentoInt++;
                Display(
                    "",
                    "En un corral improvisado, una docena de soldados federales, jóvenes y asustados, son vigilados por un solo revolucionario."
                );
                Menu((41, "..."));
                break;

            case 41:
                Display("Miguel", "(Pensando) Ayer, ellos eran la ley. Hoy, esperan la muerte o la suerte de que Villa los obligue a unirse a sus filas.");
                Menu((900, "Seguir caminando."));
                break;

            case 45: // Punto 4: Pancho Villa
                campamentoInt++;
                Display(
                    "",
                    "Sentado cerca de su tienda, rodeado de sus generales, está el hombre del que todo México habla: Pancho Villa. No parece un general. Ríe a carcajadas, come con las manos."
                );
                Menu((46, "..."));
                break;

            case 46:
                show(0); // Muestra a Samuel para que dé su opinión
                Display("Samuel", "(Susurrando) Ahí está el Centauro. Unos dicen que es un héroe, otros que un asesino. Yo creo que es las dos cosas.");
                Menu((47, "..."));
                break;

            case 47:
                Display("Samuel", "(Susurrando) Pero una cosa es segura: ese hombre sabe cómo ganar batallas.");
                Menu((900, "Apartar la vista."));
                break;

            // =================================================================
            // FIN MODO EXPLORACIÓN (El guion continúa aquí)
            // =================================================================

            case 50:
                hide(0); // Oculta a Samuel si estaba visible
                         // SFX: Fondo de batalla distante que va en aumento
                SubEscena(3); // De vuelta a la cabina del tren
                Display(
                    "",
                    "El viaje continúa. Miguel es forzado a conducir su tren directamente hacia el combate. La Toma de Torreón es un infierno de diez días."
                );
                Menu((51, "..."));
                break;

            case 51:
                // SFX: Sonido de batalla intenso, silbido de balas, balas rebotando en metal
                Display(
                    "",
                    "Desde su cabina, ve a los villistas lanzarse en oleadas contra las defensas federales. Escucha el silbido de las balas y el estruendo de los cañones que él mismo transportó."
                );
                Menu((52, "..."));
                break;

            case 52:
                Display(
                    "",
                    "Una tarde, mientras esperan órdenes, un joven MENSAJERO villista se refugia junto a la locomotora."
                );
                Menu((53, "..."));
                break;

            case 53:
                // Aquí podrías usar el sprite del Teniente (2) para el mensajero genérico
                
                Display("Mensajero", "¡El General dice que hay que mover el tren! ¡Necesitamos acercar el cañón grande a la línea del cerro de la Pila!");
                Menu((54, "..."));
                break;

            case 54:
                
                Display("Miguel", "¡Estás loco! ¡Nos van a hacer pedazos! ¡La vía está bajo fuego directo!");
                Menu((55, "..."));
                break;

            case 55:
                show(0);
                Display("Samuel", "¡No podemos, muchacho! ¡Es un suicidio!");
                Menu((56, "..."));
                break;

            case 56:
                
                Display("Mensajero", "¡Son órdenes! ¡Si no lo hacemos, perderemos el cerro y la batalla! ¡El General confía en ustedes!");
                Menu((57, "..."));
                break;

            case 57:
                hide(0);
                
                Display("", "La decisión que tomes determinará tu destino y el de Samuel en la batalla.");
                // Decisión de Ramificación - Importante
                Menu(
                    (
                        82, // Índice de inicio de la RAMA 1
                        "Maldita sea... ¡Échale más carbón, Samuel! ¡Vamos a mover esta chatarra!"
                    ),
                    (
                        115, // Índice de inicio de la RAMA 2
                        "¡No! ¡No voy a morir por Villa ni por nadie! ¡Dile a tu General que busque a otro idiota!"
                    ),
                    (
                        142, // Índice de inicio de la RAMA 3
                        "Hay otra vía de servicio... podríamos intentarlo por ahí. Es más largo, pero más seguro."
                    )
                );
                break;

            // =================================================================
            // INICIO RAMA 1: La Carga Suicida
            // =================================================================
            case 82:
                notification("Villa recordará tu valentía");
                show(11); // Muestra a Samuel
                Display("Samuel", "¡Estás loco, muchacho! ¡Pero si vamos a morir, moriremos haciendo ruido!");
                Menu((83, "..."));
                break;

            case 83:
                Display("", "Samuel arroja paladas de carbón al fogón con una furia renovada. Miguel toma el regulador, sus nudillos blancos por la tensión.");
                Menu((84, "..."));
                break;

            case 84:
                // SFX: Sonido de locomotora a toda potencia, mezclado con batalla intensa
                Display("", "\"La Golondrina\" chilla y se sacude, comenzando a moverse lentamente hacia la vía expuesta.");
                Menu((85, "..."));
                break;

            case 85:
                // SFX: Balas rebotando en metal
                Display("", "El mundo se convierte en un infierno de acero y fuego. Las balas de las ametralladoras federales repiquetean contra el blindaje improvisado.");
                Menu((86, "..."));
                break;

            case 86:
                // SFX: Explosión de artillería cercana y violenta
                
                Display("", "Un proyectil de artillería explota a pocos metros, haciendo que el tren se tambalee violentamente sobre las vías.");
                Menu((87, "..."));
                break;

            case 87:
                Display("Miguel", "¡Aguanta, Samuel! ¡Casi llegamos!");
                Menu((88, "..."));
                break;

            case 88:
                Display("Samuel", "(Gritando) ¡Le estoy dando todo lo que tiene!");
                Menu((89, "..."));
                break;

            case 89:
                // SFX: Sonido de bala atravesando metal, impacto y grito de Samuel
                hide(11);
                Display("", "Una bala atraviesa la lámina delgada de la cabina y Samuel grita, cayendo hacia atrás con una mano en el hombro ensangrentado.");
                Menu((90, "..."));
                break;

            case 90:
                Display("Miguel", "¡Samuel!");
                Menu((91, "..."));
                break;

            case 91:
                Display("Samuel", "¡Sigue, Miguel! ¡No te detengas por mí! ¡Sigue!");
                Menu((92, "..."));
                break;

            case 92:
                Display("", "Con el corazón en la garganta, Miguel empuja la locomotora los últimos metros hasta la posición.");
                Menu((93, "..."));
                break;

            case 93:
                // SFX: Cañonazo potente y cercano (aliado)
                Display("", "Los artilleros villistas, eufóricos, comienzan a operar el cañón, desatando el infierno sobre el cerro de la Pila.");
                Menu((94, "..."));
                break;

            case 94:
                
                Display("", "La batalla cambia de rumbo gracias a su sacrificio.");
                Menu((95, "..."));
                break;

            case 95:

                SubEscena(4); // Cambia al Hospital de Campaña Villista
                Display("", "Día siguiente. La batalla de Torreón ha sido ganada. Miguel está sentado junto a un catre donde Samuel yace, pálido y vendado, pero vivo.");
                Menu((96, "..."));
                break;

            case 96:
                show(3); // Aparece Pancho Villa
                Display("", "El mismísimo Pancho Villa entra en la tienda, su presencia llena el espacio.");
                Menu((97, "..."));
                break;

            case 97:
                Display("Pancho Villa", "El maquinista valiente. Y su garrotero. Ayer tuvieron más agallas que un regimiento entero. Gracias a ustedes, tomamos el cerro.");
                Menu((98, "..."));
                break;

            case 98:
                Display("Miguel", "Solo hacíamos nuestro trabajo, mi General.");
                Menu((99, "..."));
                break;

            case 99:
                Display("Pancho Villa", "(Riendo) No. Su trabajo era llevar carga. Lo de ayer fue un acto de la Revolución. Y la Revolución necesita hombres como ustedes.");
                Menu((100, "..."));
                break;

            case 100:
                Display("Pancho Villa", "Tengo una misión importante. Necesito que lleven a un enviado mío al sur, a Morelos. A hablar con el señor Zapata.");
                Menu((101, "..."));
                break;

            case 101:
                Display("Pancho Villa", "Es un viaje peligroso, lleno de federales. Pero si pudieron mover un tren bajo una lluvia de balas, podrán con esto.");
                Menu((102, "..."));
                break;

            case 102:
                Display("Pancho Villa", "Su amigo estará bien para viajar en dos días. Su tren está siendo reparado. Vayan con Dios. Y díganle a Zapata que el Centauro del Norte le manda saludos.");
                Menu((103, "..."));
                break;

            case 103:
                hide(3);
                show(11); // Muestra a Samuel en la cama
                Display("", "Miguel mira a Samuel, quien le devuelve una mirada débil pero orgullosa. Ya no son simples ferrocarrileros. Son emisarios de la División del Norte.");
                // Aquí llamaría al índice que inicie la CUARTA PARTE de esta rama.
                Menu((168, "Continuar..."));
                break;

            // =================================================================
            // INICIO RAMA 2: La Furia del General
            // =================================================================
            case 115:
                notification("Has desatado la furia del General");
                 // Muestra al Mensajero (usando el sprite del Teniente)
                Display("Mensajero", "¿Se... se niega a obedecer una orden directa del General Villa?");
                Menu((116, "..."));
                break;

            case 116:
                
                Display("Miguel", "Llámalo como quieras. Yo lo llamo seguir vivo.");
                Menu((117, "..."));
                break;

            case 117:
                show(0);
                Display("Samuel", "(En voz baja) Miguel, piénsalo bien...");
                Menu((118, "..."));
                break;

            case 118:
                hide(0);
                Display("", "Pero es tarde. El mensajero ya ha salido corriendo. Una hora después, la batalla por el cerro de la Pila se gana, a un costo terrible en vidas villistas.");
                Menu((119, "..."));
                break;

            case 119:
                // Podemos usar el sprite del Teniente Villista (2) para el Dorado
                show(2);
                Display("", "Dos DORADOS de aspecto temible llegan a la locomotora.");
                Menu((120, "..."));
                break;

            case 120:
                Display("Dorado", "El General Villa quiere verlos.");
                Menu((121, "..."));
                break;

            case 121:
                hide(2);
                SubEscena(2); // Aseguramos que la escena es el campamento
                Display("", "Los escoltan a la tienda de Villa. El aire está cargado de tensión. Pancho Villa está sentado, limpiando una pistola. Ni siquiera los mira.");
                Menu((122, "..."));
                break;

            case 122:
                show(3); // Aparece Pancho Villa
                Display("Pancho Villa", "(Con voz tranquila) Me dicen que un maquinista y un garrotero cobardes se negaron a mover el tren.");
                Menu((123, "..."));
                break;

            case 123:
                Display("Pancho Villa", "Me dicen que por su culpa, murieron treinta de mis muchachos en el cerro.");
                Menu((124, "..."));
                break;

            case 124:
                Display("Miguel", "Mi General, era una misión suicida...");
                Menu((125, "..."));
                break;

            case 125:
                // SFX: Sonido de silla raspando el suelo, tensión
                Display("Pancho Villa", "(Levantando la vista, furioso) ¡LA REVOLUCIÓN ES SUICIDA!");
                Menu((126, "..."));
                break;

            case 126:
                Display("Pancho Villa", "¡Cada día que respiro es un suicidio! ¿Creen que sus vidas valen más que las de mis hombres?");
                Menu((127, "..."));
                break;

            case 127:
                Display("Pancho Villa", "Pero matarlos sería un desperdicio de balas. No. Ustedes no merecen una muerte de soldado.");
                Menu((128, "..."));
                break;

            case 128:
                Display("Pancho Villa", "Quítenles el tren. Quítenles el agua. Quítenles todo. Déjenlos en medio del desierto. ¡Que se vayan al diablo!");
                Menu((129, "..."));
                break;

            case 129:
                hide(3);
                // SFX: Silbato de tren melancólico y lejano
                Display("", "Son arrastrados fuera y abandonados. El silbato de \"La Golondrina\" alejándose es el sonido más solitario que Miguel ha escuchado en su vida.");
                Menu((130, "..."));
                break;

            case 130:
                show(0);
                Display("Samuel", "Y ahora qué, muchacho listo...");
                Menu((131, "..."));
                break;

            case 131:
                hide(0);
                Display("Miguel", "...Ahora caminamos. Hacia el sur.");
                Menu((132, "..."));
                break;

            case 132:
                Display("", "Ya no son ferrocarrileros. Son desertores. Fantasmas en una tierra en guerra, sin aliados y sin rumbo fijo.");
                // Aquí llamaría al índice que inicie la CUARTA PARTE de esta rama.
                Menu((212, "Continuar..."));
                break;

            // =================================================================
            // INICIO RAMA 3: La Vía del Ingenio
            // =================================================================
            case 142:
                notification("Tu ingenio ha sido notado");
                 // Muestra al Mensajero (usando sprite del Teniente)
                Display("Mensajero", "¿Estás seguro? No está en los mapas.");
                Menu((143, "..."));
                break;

            case 143:
                
                Display("Miguel", "Los mapas no lo muestran todo. Yo conozco estas vías como la palma de mi mano.");
                Menu((144, "..."));
                break;

            case 144:
                Display("Miguel", "Es una ruta de mantenimiento. Larga, llena de curvas, pero nos mantendrá fuera de la línea de fuego principal.");
                Menu((145, "..."));
                break;

            case 145:
                
                Display("Mensajero", "¡De acuerdo. ¡Háganlo! ¡Pero apúrense!");
                Menu((146, "..."));
                break;

            case 146:
                
                 // Mostramos a Samuel trabajando
                SubEscena(3); // De vuelta a la cabina del tren
                              // SFX: Rechinido de tren en vías viejas
                Display("", "Es un viaje tenso. Miguel maneja \"La Golondrina\" con una pericia increíble por una vía vieja y descuidada. Samuel trabaja sin descanso.");
                Menu((147, "..."));
                break;

            case 147:
                // SFX: Cañonazo aliado, seguido de vítores lejanos
                Display("", "Tardan casi una hora más, pero finalmente, llegan al flanco del cerro. El cañón entra en acción y la posición federal cae.");
                Menu((148, "..."));
                break;

            case 148:
                SubEscena(1); // Cambia a la Estación de Torreón (ya tomada)
                Display("", "Día siguiente. La ciudad ha sido tomada. Miguel y Samuel están supervisando una reparación menor en la locomotora.");
                Menu((149, "..."));
                break;

            case 149:
                show(2); // Aparece el Teniente Villista
                Display("Teniente Villista", "El General Villa me pidió que les diera las gracias. Lo que hicieron ayer fue... ingenioso.");
                Menu((150, "..."));
                break;

            case 150:
                Display("Teniente Villista", "No fue la carga heroica que a él le gusta, pero funcionó. Y salvó vidas.");
                Menu((151, "..."));
                break;

            case 151:
                hide(2);
                Display("Miguel", "Solo usamos la cabeza. De nada sirve un héroe muerto.");
                Menu((152, "..."));
                break;

            case 152:
                show(2);
                Display("Teniente Villista", "(Sonriendo) Cierto. Y por eso el General tiene una nueva tarea para ustedes. No es glamorosa, pero es importante.");
                Menu((153, "..."));
                break;

            case 153:
                Display("Teniente Villista", "Hemos capturado varios vagones de equipo federal. Necesitamos que los lleven a un depósito seguro en el sur, cerca de Aguascalientes.");
                Menu((154, "..."));
                break;

            case 154:
                hide(2);
                show(0);
                Display("Samuel", "¿Aguascalientes? Eso es un largo camino.");
                Menu((155, "..."));
                break;

            case 155:
                hide(0);
                show(2);
                Display("Teniente Villista", "El General confía más en su conocimiento de las vías que en la valentía de otros. Llévenlos a salvo. Es todo lo que pide.");
                Menu((156, "..."));
                break;

            case 156:
                hide(2);
                Display("", "Miguel asiente. No los han tratado como héroes, sino como trabajadores eficientes. Es un rol que le acomoda más.");
                Menu((157, "..."));
                break;

            case 157:
                Display("", "Su viaje al sur será como los transportistas de la Revolución, una pieza clave pero anónima en la maquinaria de guerra.");
                // Aquí llamaría al índice que inicie la CUARTA PARTE de esta rama.
                Menu((247, "Continuar..."));
                break;

            // =================================================================
            // INICIO RAMA 1: La Misión Diplomática
            // =================================================================
            case 168:
                hide(11);
                SubEscena(3); // Cabina del tren
                              // SFX: Tren en marcha, traqueteo más lento y tenso
                Display("", "Un tren solitario, en las montañas de Guerrero. Una semana después. \"La Golondrina\", reparada, avanza con dificultad por las vías sinuosas.");
                Menu((169, "..."));
                break;

            case 169:
                
                Display("", "A bordo viajan Miguel, Samuel (con el brazo en cabestrillo) y un hombre bajo y serio llamado Coronel Fierro, el enviado de Villa.");
                Menu((170, "..."));
                break;

            case 170:
                // SFX: Explosión de dinamita en la vía, muy fuerte y repentina
                Display("", "De repente, una explosión sacude el tren. La vía por delante ha sido dinamitada.");
                Menu((171, "..."));
                break;

            case 171:
                show(4); // Coronel Fierro
                // SFX: Sonido de batalla, disparos intensos y cercanos
                Display("Coronel Fierro", "¡Federales! ¡Nos tendieron una emboscada!");
                Menu((172, "..."));
                break;

            case 172:
                Display("", "Desde las laderas de la montaña, una lluvia de balas cae sobre el tren. Miguel y Samuel se agachan en la cabina.");
                Menu((173, "..."));
                break;

            case 173:
                Display("Miguel", "¡No podemos avanzar ni retroceder!");
                Menu((174, "..."));
                break;

            case 174:
                Display("Coronel Fierro", "(Gritando) ¡Tome esto! ¡Es el despacho para Zapata! ¡Si muero, tiene que llegar a Morelos!");
                Menu((175, "..."));
                break;

            case 175:
                // SFX: Disparo certero y cuerpo cayendo
                Display("", "Le arroja un maletín de cuero. Momentos después, una bala certera lo alcanza y cae. La escolta es aniquilada.");
                Menu((176, "..."));
                break;

            case 176:
                hide(4); // Oculta al Coronel Fierro
                show(0);
                Display("Samuel", "¡Tenemos que saltar, Miguel! ¡Por el barranco!");
                Menu((177, "..."));
                break;

            case 177:
                hide(0);
                Display("", "Con el maletín en mano, ambos saltan del tren y ruedan por la ladera, perdiéndose en la espesura del bosque.");
                Menu((178, "..."));
                break;

            case 178:
                SubEscena(7); // Cambia al Campamento Zapatista Oculto
                              // SFX: Sonidos nocturnos de bosque, grillos
                Display("", "Tras dos días de caminar perdidos, son encontrados por una patrulla de campesinos armados con machetes y rifles viejos.");
                Menu((179, "..."));
                break;

            case 179:
                Display("", "Son llevados con desconfianza a un campamento oculto en una cañada. Una mujer de trenzas largas, la Capitana Elena, los interroga.");
                Menu((180, "..."));
                break;

            case 180:
                show(5); // Muestra a la Capitana Elena
                Display("Capitana Elena", "(Con frialdad) ¿Qué hacen dos norteños de Villa en nuestra tierra?");
                Menu((181, "..."));
                break;

            case 181:
                hide(5);
                Display("Miguel", "Teníamos una misión. Llevábamos un mensaje del General Villa para el General Zapata.");
                Menu((182, "..."));
                break;

            case 182:
                show(5);
                Display("Capitana Elena", "El General Zapata no se reúne con cualquiera. ¿Dónde está su coronel?");
                Menu((183, "..."));
                break;

            case 183:
                hide(5);
                show(0);
                Display("Samuel", "Muerto. Los federales emboscaron el tren. Solo quedamos nosotros... y esto.");
                Menu((184, "..."));
                break;

            case 184:
                hide(0);
                Display("", "Miguel pone el maletín sobre la mesa. La Capitana lo mira, pero no lo abre.");
                Menu((185, "..."));
                break;

            case 185:
                show(5);
                Display("Capitana Elena", "Se quedarán aquí hasta que decidamos si son espías o dicen la verdad.");
                Menu((186, "..."));
                break;

            case 186:
                hide(5);
                Display("", "(Mientras esperan, Miguel puede observar la vida en el campamento).");
                Menu((0, "..."));
                break;

            // --- Puntos de Exploración: El Corazón Zapatista ---
            case 190: // Punto 1: El Estandarte
                corazonZapatistaInt++;
                Display("", "En el centro del campamento, no está la bandera de México, sino un estandarte de la Virgen de Guadalupe con una frase pintada: 'Tierra y Libertad'.");
                Menu((191, "..."));
                break;

            case 191:
                Display("Miguel", "(Pensando) Esto es diferente al norte. No luchan por un gobierno o un general. Su lucha es más antigua, más profunda.");
                Menu((901, "Alejarse."));
                break;

            case 192: // Punto 2: La Comida Comunal
                corazonZapatistaInt++;
                Display("", "Un grupo de mujeres reparte tortillas y frijoles de una olla común. Le dan la misma ración a un niño que a un general.");
                Menu((193, "..."));
                break;

            case 193:
                show(0);
                Display("Samuel", "(Susurrando) Aquí no hay Dorados ni generales con mejor rancho. O todos comen, o ninguno. Interesante.");
                Menu((901, "Seguir caminando."));
                break;

            case 194: // Punto 3: El Plan de Ayala
                corazonZapatistaInt++;
                Display("", "Bajo un árbol, un hombre mayor le lee a un grupo de jóvenes analfabetos un documento gastado. Es el Plan de Ayala.");
                Menu((195, "..."));
                break;

            case 195:
                Display("Miguel", "(Pensando) Para ellos, estas palabras son la ley. No necesitan un presidente, necesitan que les devuelvan sus campos de maíz.");
                Menu((901, "Escuchar un poco más."));
                break;

            // --- Fin de Exploración ---
            case 196:
                hide(0);
                show(5);
                Display("Capitana Elena", "El despacho es auténtico. Villa quiere una alianza. El General Zapata no está aquí, pero su mensaje será entregado.");
                Menu((197, "..."));
                break;

            case 197:
                Display("Capitana Elena", "Han cumplido, norteños. Coman algo. Mañana los guiaremos a una ruta segura para que sigan su camino.");
                Menu((271, "...")); // Aquí saltaría a la siguiente parte de la historia
                break;

            // =================================================================
            // INICIO RAMA 2: El Refugio Desesperado
            // =================================================================
            case 212:
                SubEscena(5); // Cambia al Pueblo en Ruinas / Desierto
                              // SFX: Viento solitario del desierto
                Display("", "El desierto de Durango. Dos semanas después. Caminan bajo un sol implacable. Están flacos, sus ropas son harapos.");
                Menu((213, "..."));
                break;

            case 213:
                Display("", "La decisión de Miguel los salvó de la batalla, pero los condenó a una agonía lenta. Son fantasmas en una tierra sin ley.");
                Menu((214, "..."));
                break;

            case 214:
                show(0);
                Display("Samuel", "(Con los labios partidos) No... no puedo más, Miguel. Déjame aquí.");
                Menu((215, "..."));
                break;

            case 215:
                hide(0);
                Display("Miguel", "¡No! Ya casi llegamos a Morelos. Ahí hay gente, pueblos... comida.");
                Menu((216, "..."));
                break;

            case 216:
                // SFX: Galope de caballos que se acercan
                Display("", "Justo entonces, escuchan el galope de caballos. Es una patrulla federal liderada por un Sargento cruel.");
                Menu((217, "..."));
                break;

            case 217:
                show(9); // Muestra al Sargento Federal
                Display("Sargento", "Miren lo que encontró el viento. Dos desertores.");
                Menu((218, "..."));
                break;

            case 218:
                Display("Miguel", "No desertamos. Somos ferrocarrileros. Nuestro tren fue destruido.");
                Menu((219, "..."));
                break;

            case 219:
                Display("Sargento", "(Riendo) Sí, claro. Y yo soy sobrino de Porfirio Díaz. De rodillas. Los traidores como ustedes merecen una sola cosa.");
                Menu((220, "..."));
                break;

            case 220:
                hide(9);
                // SFX: Ráfaga de disparos de emboscada
                Display("", "Justo cuando los federales levantan sus rifles, una ráfaga de disparos estalla desde las rocas cercanas. Es una emboscada.");
                Menu((221, "..."));
                break;

            case 221:
                Display("", "Un grupo de campesinos zapatistas emerge, liderados por un hombre curtido llamado Pedro.");
                Menu((222, "..."));
                break;

            case 222:
                show(6); // Muestra a Pedro
                Display("Pedro", "¿Quiénes son ustedes? Hablen rápido.");
                Menu((223, "..."));
                break;

            case 223:
                hide(6);
                show(0);
                Display("Samuel", "(Débilmente) Nadie... solo tratamos de sobrevivir.");
                Menu((224, "..."));
                break;

            case 224:
                hide(0);
                show(6);
                Display("Pedro", "La suerte estuvo de su lado hoy. Pero la suerte se acaba. Llévenlos.");
                Menu((225, "..."));
                break;

            case 225:
                hide(6);
                Display("", "Son llevados a un pequeño pueblo. Pero no es un refugio. Es un cementerio humeante.");
                Menu((0, "...")); // Inicia modo exploración
                break;

            // --- Puntos de Exploración: El Pueblo de las Cenizas ---
            case 230: // Punto 1: La Iglesia Quemada
                puebloCenizasInt++;
                Display("", "La iglesia del pueblo no tiene techo. Las vigas carbonizadas apuntan al cielo como dedos acusadores.");
                Menu((231, "..."));
                break;

            case 231:
                Display("Miguel", "(Pensando) Ni siquiera los lugares sagrados se salvan. ¿Qué clase de guerra es esta, donde se queman las casas de Dios?");
                Menu((902, "Seguir caminando."));
                break;

            case 232: // Punto 2: La Milpa Destruida
                puebloCenizasInt++;
                Display("", "Lo que antes era un campo de maíz ahora es un lodazal negro y pisoteado. Los federales echaron sal para que nada vuelva a crecer.");
                Menu((233, "..."));
                break;

            case 233:
                show(6);
                Display("Pedro", "(Con rabia) Esto es lo que nos hace Huerta. No le basta con matarnos. Quiere matar la tierra misma. Por eso luchamos.");
                Menu((902, "Apartar la vista."));
                break;

            case 234: // Punto 3: Juguete de un niño
                puebloCenizasInt++;
                Display("", "En el umbral de una casa quemada, yace un pequeño caballo de madera, a medio carbonizar.");
                Menu((235, "..."));
                break;

            case 235:
                Display("Miguel", "(Pensando) Aquí vivía gente. Familias. No eran soldados. ¿Qué crimen cometieron para merecer esto?");
                Menu((902, "Continuar."));
                break;

            // --- Fin de Exploración ---
            case 236:
                hide(6);
                Display("", "Son llevados ante la líder del pueblo, una mujer mayor y digna, la Abuela María.");
                Menu((237, "..."));
                break;

            case 237:
                // Podemos reusar el sprite de la Capitana Elena (5) para la Abuela María
                
                Display("Abuela María", "Les salvamos la vida. Ahora tienen una deuda. O toman un rifle y nos ayudan a vengar a nuestros muertos, o se largan.");
                Menu((238, "..."));
                break;

            case 238:
                
                show(0);
                Display("Samuel", "Nos salvamos de una... para meternos en otra.");
                Menu((310, "...")); // Aquí saltaría a la siguiente parte de la historia
                break;

            // =================================================================
            // INICIO RAMA 3: El Accidente
            // =================================================================
            case 247:
                SubEscena(3); // Cabina del Tren
                              // SFX: Traqueteo de tren lento y pesado
                Display("", "Vías de tren en Zacatecas. Una semana después. \"La Golondrina\" avanza lentamente, tirando de una larga fila de vagones con equipo federal capturado.");
                Menu((248, "..."));
                break;

            case 248:
                show(0);
                Display("Samuel", "Al menos aquí estamos tranquilos. Lejos de Villa y sus locuras.");
                Menu((249, "..."));
                break;

            case 249:
                hide(0);
                Display("Miguel", "No te confíes. Estas vías no las han usado en años. Siento el tren muy inestable.");
                Menu((250, "..."));
                break;

            case 250:
                // SFX: Chirrido metálico de vías cediendo, muy fuerte
                Display("", "Sus palabras son proféticas. Al tomar una curva cerrada, un chirrido metálico espantoso sacude el tren.");
                Menu((251, "..."));
                break;

            case 251:
                // SFX: Estruendo de vagones descarrilando y cayendo por un barranco
                Display("", "La vía, saboteada, cede. Varios vagones descarrilan y caen por el terraplén. Miguel y Samuel son lanzados dentro de la cabina como muñecos.");
                Menu((252, "..."));
                break;

            case 252:
                SubEscena(6); // Hacienda Azucarera (campamento Zapatista)
                Display("", "Cuando recuperan la conciencia, están rodeados por campesinos zapatistas.");
                Menu((253, "..."));
                break;

            case 253:
                // Usamos el sprite de Pedro (6) para el líder genérico
                show(6);
                Display("Líder Zapatista", "Un tren menos del mal gobierno. ¿Quiénes son ustedes?");
                Menu((254, "..."));
                break;

            case 254:
                hide(6);
                Display("Miguel", "(Adolorido) Ferrocarrileros... llevábamos carga para la Revolución. Para Villa.");
                Menu((255, "..."));
                break;

            case 255:
                show(6);
                Display("Líder Zapatista", "(Escupiendo) Villa... Carranza... todos son iguales. Norteños que quieren quedarse con todo. Pero su chatarra... quizás nos sirva.");
                Menu((256, "..."));
                break;

            case 256:
                hide(6);
                Display("", "Son llevados como prisioneros a un campamento zapatista improvisado en una antigua hacienda azucarera.");
                Menu((0, "..."));
                break;

            // --- Puntos de Exploración: El Ingenio de la Guerrilla ---
            case 260: // Punto 1: Rieles Convertidos
                ingenioGuerrillaInt++;
                Display("", "Varios zapatistas, usando una fragua improvisada, calientan y martillan trozos de riel, convirtiéndolos en machetes y puntas de lanza.");
                Menu((261, "..."));
                break;

            case 261:
                Display("Miguel", "(Pensando) Nada se desperdicia. Lo que para nosotros era un camino, para ellos es un arsenal. Su ingenio da miedo.");
                Menu((903, "Observar otro grupo."));
                break;

            case 262: // Punto 2: Taller de Municiones
                ingenioGuerrillaInt++;
                Display("", "En un taller, mujeres y niños desarman cartuchos que no sirven, fundiendo el plomo para crear nuevas balas de diferentes calibres.");
                Menu((263, "..."));
                break;

            case 263:
                show(0);
                Display("Samuel", "(Susurrando) Mira eso. Hacen sus propias balas. Sabía que eran pobres, pero no tanto. Pelean esta guerra con las uñas.");
                Menu((903, "Ver qué más hacen."));
                break;

            case 264: // Punto 3: La Bomba de Agua Rota
                ingenioGuerrillaInt++;
                Display("", "En el centro del campamento hay una vieja bomba de agua a vapor, claramente averiada. Un grupo de hombres intenta repararla sin éxito.");
                Menu((265, "..."));
                break;

            case 265:
                Display("Miguel", "(Pensando) Conozco ese mecanismo. Es una bomba de locomotora adaptada. Podría repararla... si quisiera.");
                Menu((903, "Dejar de mirar."));
                break;

            // --- Fin de Exploración ---
            case 266:
                hide(0);
                Display("", "El líder zapatista, que se llama Isidro, los saca de su encierro.");
                Menu((267, "..."));
                break;

            case 267:
                show(7); // Muestra a Isidro
                Display("Isidro", "Ustedes no son soldados. Son técnicos. ¿Verdad?");
                Menu((268, "..."));
                break;

            case 268:
                hide(11);
                Display("Miguel", "Somos ferrocarrileros.");
                Menu((269, "..."));
                break;

            case 269:
                show(7);
                Display("Isidro", "Esa máquina usaba la misma energía que su tren. Llevamos semanas sin poder hacerla funcionar. Si de verdad no son nuestros enemigos, háganla funcionar.");
                Menu((270, "..."));
                break;

            case 270:
                Display("Isidro", "Si lo logran, se ganarán su libertad. Si no... nos serán más útiles como abono para la milpa.");
                Menu((340, "...")); // Aquí saltaría a la siguiente parte de la historia
                break;

            // =================================================================
            // INICIO RAMA 1: La Misión de Inteligencia
            // =================================================================
            case 271:
                SubEscena(7); // Campamento Zapatista Oculto
                show(5); // Muestra a la Capitana Elena
                Display("Capitana Elena", "Norteños, su mensaje fue entregado. Si Villa y Zapata llegarán a un acuerdo, solo el tiempo lo dirá.");
                Menu((272, "..."));
                break;

            case 272:
                Display("Capitana Elena", "Pero ahora tenemos otro problema. Un problema para todos.");
                Menu((273, "..."));
                break;

            case 273:
                Display("", "Extiende un telegrama interceptado.");
                Menu((274, "..."));
                break;

            case 274:
                Display("Capitana Elena", "Tenemos informes de que un enorme cargamento de armas para Huerta está por llegar a Veracruz en un barco llamado Ypiranga.");
                Menu((275, "..."));
                break;

            case 275:
                hide(5);
                Display("Miguel", "¿Y qué podemos hacer? No tenemos ejército para tomar un puerto.");
                Menu((276, "..."));
                break;

            case 276:
                show(5);
                Display("Capitana Elena", "No. Pero ustedes dos no parecen zapatistas. Pueden pasar desapercibidos. Necesito que vayan a Veracruz y confirmen la llegada de ese barco.");
                Menu((277, "..."));
                break;

            case 277:
                hide(5);
                show(0);
                Display("Samuel", "(Mirando su brazo) Otra misión peligrosa. Parece que es nuestro destino.");
                Menu((278, "..."));
                break;

            case 278:
                hide(0);
                SubEscena(8); // AJUSTADO: Puerto de Veracruz (Muelles)
                              // SFX: Ambiente de puerto, gaviotas, campanas de barcos
                Display("", "Llegan a Veracruz. La ciudad es un hervidero de marinos y comerciantes. Pero algo está mal. Barcos de guerra estadounidenses están anclados en la bahía.");
                Menu((279, "..."));
                break;

            case 279:
                Display("Miguel", "¿Qué demonios está pasando aquí? Esto es más que una entrega de armas.");
                Menu((280, "..."));
                break;

            case 280:
                // SFX: Sirenas del puerto, seguidas de un cañonazo de barco de guerra
                Display("", "De repente, suenan las sirenas del puerto, seguidas del estruendo de un cañonazo desde uno de los acorazados gringos.");
                Menu((281, "..."));
                break;

            case 281:
                Display("", "La invasión ha comenzado.");
                Menu((282, "..."));
                break;

            case 282:
                // SFX: Sonido de batalla general, disparos, gritos
                Display("", "El caos se apodera del puerto. Marines desembarcan y abren fuego. Quedan atrapados entre los invasores y la defensa desesperada de cadetes y civiles.");
                Menu((283, "..."));
                break;

            case 283:
                Display("", "(En medio del caos, deben buscar refugio y observar la situación).");
                Menu((0, "..."));
                break;

            // --- Puntos de Exploración: El Puerto Heroico (Ahora re-numerados para evitar conflictos) ---
            case 800: // Punto 1: La Escuela Naval
                puertoHeroicoInt++;
                Display("", "El edificio de la Escuela Naval es el centro de la resistencia. Desde sus ventanas, jóvenes cadetes, casi niños, disparan sus viejos fusiles.");
                Menu((801, "..."));
                break;

            case 801:
                Display("Miguel", "(Pensando) Están muriendo por la bandera. No por Madero, no por Huerta, no por Villa. Por México...");
                Menu((904, "Buscar otro refugio."));
                break;

            case 802: // Punto 2: Civiles Defensores
                puertoHeroicoInt++;
                Display("", "Ciudadanos comunes han tomado las armas que han podido encontrar, formando barricadas improvisadas.");
                Menu((803, "..."));
                break;

            case 803:
                show(0);
                Display("Samuel", "Míralos. No tienen ninguna oportunidad, pero pelean. A veces, el coraje es lo único que le queda a la gente.");
                Menu((904, "Seguir moviéndose."));
                break;

            case 804: // Punto 3: El Barco Ypiranga
                puertoHeroicoInt++;
                Display("", "A lo lejos, anclado fuera de la bahía, se ve el barco de vapor alemán Ypiranga. Ha detenido su avance, esperando el desenlace.");
                Menu((805, "..."));
                break;

            case 805:
                Display("Miguel", "(Pensando) Nuestra misión... ya no importa. Los gringos se nos adelantaron. Ahora solo se trata de salir de aquí con vida.");
                Menu((904, "Encontrar un escondite."));
                break;

            // --- Fin de Exploración ---
            case 284: // Continúa la historia después de la exploración
                hide(0);
                Display("", "Se refugian en una bodega mientras los combates arrecian. Un joven CADETE herido se arrastra junto a ellos.");
                Menu((285, "..."));
                break;

            case 285:
                show(8); // Muestra al Cadete
                Display("Cadete", "(Con dificultad) Tenemos que... volar el polvorín del muelle... antes de que lo tomen los gringos.");
                Menu((286, "..."));
                break;

            case 286:
                Display("Cadete", "¡No podemos dejar que se queden con nuestras municiones! Necesito... ayuda para llegar.");
                Menu((287, "..."));
                break;

            case 287:
                hide(8);
                Menu(
                    (400, "Te ayudaremos. Dinos qué hacer."), // Salta a la Sexta Parte, Rama 1.1
                    (410, "Lo siento, muchacho. No es nuestra lucha.") // Salta a la Sexta Parte, Rama 1.2
                );
                break;

            // =================================================================
            // INICIO RAMA 2: La Marcha Forzada
            // =================================================================
            case 310:
                SubEscena(5); // Siguen en el Pueblo en Ruinas
                Display("", "Afueras de Veracruz. Abril de 1914. Llevas meses luchando como un guerrillero más. El hambre y el peligro son constantes.");
                Menu((311, "..."));
                break;

            case 311:
                show(6); // Muestra a Pedro
                Display("Pedro", "¡Atención! ¡Llegan noticias de la costa. ¡Los gringos han invadido Veracruz!");
                Menu((312, "..."));
                break;

            case 312:
                Display("Pedro", "¡El gobierno de Huerta está en caos, moviendo todas sus tropas para enfrentarlos!");
                Menu((313, "..."));
                break;

            case 313:
                Display("Pedro", "¡Este es el momento que esperábamos! ¡Marcharemos hacia el este, atacaremos sus guarniciones mientras miran hacia el mar!");
                Menu((314, "..."));
                break;

            case 314:
                hide(6);
                Display("", "La marcha es brutal. Días y noches caminando, con poco descanso y menos comida.");
                Menu((315, "..."));
                break;

            case 315:
                SubEscena(9); // AJUSTADO: Afueras de Veracruz (Campo de Batalla)
                Display("", "Finalmente, llegan a las afueras de Veracruz. La ciudad es una zona de guerra. No ven a los estadounidenses, solo a las tropas federales en desorden.");
                Menu((316, "..."));
                break;

            case 316:
                Display("", "(Desde una colina, observan el teatro de la guerra).");
                Menu((0, "..."));
                break;

            // --- Puntos de Exploración: El Campo de Batalla ---
            case 810: // Punto 1: Líneas Federales
                campoBatallaInt++;
                Display("", "Las tropas de Huerta están en pánico. Montan ametralladoras apuntando hacia el puerto, pero dejan sus espaldas y flancos desprotegidos.");
                Menu((811, "..."));
                break;

            case 811:
                show(0);
                Display("Samuel", "Son un desastre. Están tan asustados de los gringos que se han olvidado de nosotros. Es ahora o nunca.");
                Menu((905, "Observar a los civiles."));
                break;

            case 812: // Punto 2: Refugiados Civiles
                campoBatallaInt++;
                Display("", "Un río de civiles huye de la ciudad, cargando con lo poco que pueden. Sus rostros reflejan el terror de estar atrapados entre dos fuegos.");
                Menu((813, "..."));
                break;

            case 813:
                Display("Miguel", "(Pensando) Escapan de los gringos para toparse con nosotros. Y de nosotros para toparse con los federales. En esta guerra, no hay lugar seguro.");
                Menu((905, "Mirar hacia el puerto."));
                break;

            case 814: // Punto 3: El Resplandor del Puerto
                campoBatallaInt++;
                // SFX: Trueno grave y constante de artillería naval
                Display("", "A lo lejos, sobre el puerto, se ven las explosiones y el humo de la batalla. El sonido de la artillería naval es un trueno grave y constante.");
                Menu((815, "..."));
                break;

            case 815:
                show(6);
                Display("Pedro", "Escuchen eso. Es el sonido de un imperio moribundo. Huerta no puede luchar contra ellos y contra nosotros al mismo tiempo. Hoy, sangrará.");
                Menu((905, "Esperar órdenes."));
                break;

            // --- Fin de Exploración ---
            case 317:
                hide(0);
                show(6);
                Display("", "Pedro se gira hacia su gente, y su mirada se posa en Miguel y Samuel. Todavía no confía plenamente en ellos.");
                Menu((318, "..."));
                break;

            case 318:
                Display("Pedro", "Necesitamos crear el caos. Ustedes dos, los ex-soldados. Tomarán a cinco hombres y atacarán ese nido de ametralladora federal en el flanco.");
                Menu((319, "..."));
                break;

            case 319:
                hide(6);
                Display("Miguel", "Pero, mi jefe... nos barrerán antes de llegar.");
                Menu((320, "..."));
                break;

            case 320:
                show(6);
                Display("Pedro", "(Con frialdad) Esa es la idea. Mientras mueren, mi fuerza principal atacará por el centro. Su muerte servirá a la causa.");
                Menu((321, "..."));
                break;

            case 321:
                Display("Pedro", "O pueden negarse y los fusilaré aquí mismo por cobardía. Elijan.");
                Menu(
                    (420, "Lo haremos. Por la causa."), // Salta a la Sexta Parte, Rama 2.1
                    (430, "Hay otra manera. Denos una oportunidad.") // Salta a la Sexta Parte, Rama 2.2
                );
                break;

            // =================================================================
            // INICIO RAMA 3: El Escape por Ferrocarril
            // =================================================================
            case 340:
                SubEscena(6); // Hacienda Azucarera
                show(7); // Muestra a Isidro
                Display("Isidro", "Son libres. Pero no vayan al norte, los de Villa los reclutarán. No vayan al oeste, los federales los colgarán.");
                Menu((341, "..."));
                break;

            case 341:
                Display("Isidro", "Vayan al este, hacia Veracruz. Quizás en el puerto puedan encontrar un barco y largarse de este país enfermo.");
                Menu((342, "..."));
                break;

            case 342:
                hide(7);
                Display("", "Miguel y Samuel viajan durante semanas, siguiendo las vías a pie, a veces subiendo a vagones de carga vacíos.");
                Menu((343, "..."));
                break;

            case 343:
                Display("", "Su único objetivo es llegar al mar y escapar.");
                Menu((344, "..."));
                break;

            case 344:
                SubEscena(10); // AJUSTADO: Calles de Veracruz / Sótano
                               // SFX: Cañonazo, sirenas, ambiente de batalla caótica
                Display("", "Finalmente, llegan a Veracruz. Pero no encuentran un puerto de escape. Encuentran el infierno.");
                Menu((345, "..."));
                break;

            case 345:
                Display("", "Llegan a la ciudad justo cuando la invasión estadounidense estalla. El caos es absoluto.");
                Menu((346, "..."));
                break;

            case 346:
                Display("", "Son simplemente dos hombres en el lugar y el momento equivocados, atrapados en el fuego cruzado.");
                Menu((347, "..."));
                break;

            case 347:
                Display("", "(Buscan desesperadamente un lugar para esconderse).");
                Menu((0, "..."));
                break;

            // --- Puntos de Exploración: La Ciudad Atrapada ---
            case 820: // Punto 1: Barricada Civil
                ciudadAtrapadaInt++;
                Display("", "Un grupo de ciudadanos desesperados ha volcado un tranvía para usarlo como barricada. Un hombre les grita al verlos.");
                Menu((821, "..."));
                break;

            case 821:
                Display("Civil", "¡O están con nosotros o son traidores! ¡Agarren un rifle o lárguense!");
                Menu((822, "..."));
                break;

            case 822:
                Display("Miguel", "(Pensando) Acabamos de escapar de una guerra para caer en otra. ¿Es que no hay escapatoria?");
                Menu((906, "Buscar otro sitio."));
                break;

            case 823: // Punto 2: Consulado Extranjero
                ciudadAtrapadaInt++;
                Display("", "El consulado de España. Una multitud de extranjeros aterrorizados trata de entrar. Los guardias no dejan pasar a nadie que no sea europeo.");
                Menu((824, "..."));
                break;

            case 824:
                show(0);
                Display("Samuel", "Mira eso. Para ellos, hay un refugio. Para nosotros, solo hay balas.");
                Menu((906, "Esto no es seguro."));
                break;

            case 825: // Punto 3: Los Muelles
                ciudadAtrapadaInt++;
                Display("", "Los muelles son una zona de muerte. Los marines estadounidenses avanzan, disparando a todo lo que se mueve.");
                Menu((826, "..."));
                break;

            case 826:
                Display("Miguel", "(Pensando) Nuestra única salida... y es la boca del lobo. Si intentamos llegar a esos barcos, nos matarán.");
                Menu((906, "¡A cubierto!"));
                break;

            // --- Fin de Exploración ---
            case 348:
                hide(0);
                Display("", "Se refugian en el sótano de una bodega, junto a una familia aterrorizada. El estruendo de la batalla es ensordecedor.");
                Menu((349, "..."));
                break;

            case 349:
                // SFX: Sonido de rezos en voz baja, mezclado con batalla
                Display("", "(rezando en voz baja) Ave María purísima, sin pecado concebida...");
                Menu((350, "..."));
                break;

            case 350:
                // SFX: Puerta de sótano pateada, muy fuerte
                Display("", "La puerta del sótano se abre de una patada. Un grupo de MARINES ESTADOUNIDENSES les apunta con sus rifles.");
                Menu((351, "..."));
                break;

            case 351:
                show(10); // Muestra al Sargento Marine
                Display("Sargento Marine", "(En inglés) Hands up! Get on the ground, now!");
                Menu((352, "..."));
                break;

            case 352:
                Display("", "No hay tiempo para explicar. Para los invasores, cualquier hombre en edad militar es un enemigo.");
                Menu((353, "..."));
                break;

            case 353:
                hide(10);
                Menu(
                    (440, "Levantar las manos y rendirse."), // Salta a la Sexta Parte, Rama 3.1
                    (450, "Intentar huir por la otra salida del sótano.") // Salta a la Sexta Parte, Rama 3.2
                );
                break;

            // =================================================================
            // INICIO RAMA 1.1: Ayudar al Cadete
            // =================================================================
            case 400:
                notification("Has elegido defender la bandera");
                Display("Miguel", "Te ayudaremos. Dinos qué hacer.");
                Menu((401, "..."));
                break;

            case 401:
                // SFX: Batalla intensa, disparos de acorazado, gritos
                Display("", "El cadete les explica el plan: volar el polvorín del muelle. Es una carrera suicida a través del infierno.");
                Menu((402, "..."));
                break;

            case 402:
                show(8); // Muestra al Cadete
                Display("", "Corren por los muelles bajo el fuego. El cadete, a pesar de su herida, se mueve con una valentía que inspira a Miguel.");
                Menu((403, "..."));
                break;

            case 403:
                Display("", "Llegan a la bodega y preparan los explosivos. Una patrulla de marines irrumpe; el cadete se sacrifica para darles tiempo.");
                Menu((404, "..."));
                break;

            case 404:
                hide(8); // El Cadete muere
                         // SFX: Mecha encendiéndose
                Display("Miguel", "(Encendiendo la mecha) ¡Corre, Samuel! ¡CORRE!");
                Menu((405, "..."));
                break;

            case 405:
                // SFX: Gran explosión del polvorín, muy fuerte
                Display("", "Salen de la bodega segundos antes de que una explosión ensordecedora la desintegre, deteniendo el avance estadounidense en esa zona.");
                Menu((406, "..."));
                break;

            case 406:
                Display("", "Han sobrevivido, pero la defensa heroica de Veracruz los ha cambiado para siempre. Ya no son cínicos ni neutrales.");
                Menu((407, "..."));
                break;

            case 407:
                // Asigna el valor para el epílogo de las ramas 1 y 2
                finalPath = 1;
                Display("", "Han elegido un bando: el de México.");
                Menu((500, "Continuar...")); // Salta a la Escena Final
                break;

            // =================================================================
            // INICIO RAMA 1.2: Abandonar al Cadete
            // =================================================================
            case 410:
                notification("La supervivencia es tu única bandera");
                Display("Miguel", "Lo siento, muchacho. No es nuestra lucha.");
                Menu((411, "..."));
                break;

            case 411:
                show(8);
                Display("", "Dejan al cadete herido en la bodega, su mirada de decepción los persigue mientras se escabullen por una salida trasera.");
                Menu((412, "..."));
                break;

            case 412:
                hide(8);
                Display("", "Su misión original ha fracasado, y su breve impulso patriótico se ha desvanecido, reemplazado por el instinto de supervivencia.");
                Menu((413, "..."));
                break;

            case 413:
                // SFX: Sonidos de sigilo, agua de puerto, voces lejanas
                Display("", "Finalmente, logran colarse en un pequeño barco pesquero, pagando su pasaje con lo último que les queda.");
                Menu((414, "..."));
                break;

            case 414:
                // Asigna el valor para el epílogo de las ramas 1 y 2
                finalPath = 1;
                Display("", "Escapan dejando atrás una ciudad en llamas y la vergüenza de su decisión. Han perdido el respeto por sí mismos.");
                Menu((500, "Continuar...")); // Salta a la Escena Final
                break;

            // =================================================================
            // INICIO RAMA 2.1: El Sacrificio
            // =================================================================
            case 420:
                notification("La causa exige sacrificios");
                Display("Miguel", "(Con determinación sombría) Lo haremos. Por la causa.");
                Menu((421, "..."));
                break;

            case 421:
                // SFX: Batalla muy cercana, ametralladora enemiga disparando
                hide(6);
                Display("", "Pedro asiente. Miguel, Samuel y cinco zapatistas más se arrastran por el campo de batalla. Es una carnicería.");
                Menu((422, "..."));
                break;

            case 422:
                show(0);
                Display("Samuel", "(Con una herida en el costado) No llegaremos... Miguel...");
                Menu((423, "..."));
                break;

            case 423:
                Display("Miguel", "¡Tenemos que hacerlo!");
                Menu((424, "..."));
                break;

            case 424:
                // SFX: Fuego concentrado de ametralladora, grito de Samuel
                Display("", "En un último acto desesperado, Samuel se levanta y corre directamente hacia la ametralladora, atrayendo todo el fuego.");
                Menu((425, "..."));
                break;

            case 425:
                hide(0); // Samuel muere
                         // SFX: Explosión de dinamita
                Display("", "Mientras las balas lo destrozan, Miguel logra lanzar una carga de dinamita. La explosión silencia el nido.");
                Menu((426, "..."));
                break;

            case 426:
                // Asigna el valor para el epílogo de las ramas 1 y 2
                finalPath = 1;
                Display("", "Miguel es encontrado más tarde, malherido, el único superviviente. Ha cumplido la misión, pero ha perdido a su amigo y su alma.");
                Menu((500, "Continuar...")); // Salta a la Escena Final
                break;

            // =================================================================
            // INICIO RAMA 2.2: El Plan
            // =================================================================
            case 430:
                notification("La astucia es tu mejor arma");
                Display("Miguel", "¡Hay otra manera, mi jefe! ¡Un ataque frontal es lo que esperan!");
                Menu((431, "..."));
                break;

            case 431:
                show(6);
                Display("Pedro", "(Con escepticismo) ¿Ah, sí? ¿Y cuál es tu brillante plan, ferrocarrilero?");
                Menu((432, "..."));
                break;

            case 432:
                Display("Miguel", "Conozco las vías. A un kilómetro al sur hay un desvío que lleva a un terraplén justo detrás de su línea. Podemos atacarlos por la espalda.");
                Menu((433, "..."));
                break;

            case 433:
                // SFX: Disparos y gritos de sorpresa de los Federales
                Display("", "El plan funciona a la perfección. La sorpresa desata el pánico entre los federales, y la guarnición se desmorona.");
                Menu((434, "..."));
                break;

            case 434:
                Display("Pedro", "Hoy no peleaste con el rifle, peleaste con la cabeza. Salvaste muchas vidas, incluida la mía. La deuda está pagada.");
                Menu((435, "..."));
                break;

            case 435:
                hide(6);
                show(0);
                Display("Samuel", "¿Y ahora a dónde?");
                Menu((436, "..."));
                break;

            case 436:
                hide(0);
                Display("Miguel", "Ya no lo sé. Pero por primera vez... siento que estamos en el lugar correcto.");
                Menu((437, "..."));
                break;

            case 437:
                // Asigna el valor para el epílogo de las ramas 1 y 2
                finalPath = 1;
                Display("", "Han dejado de ser víctimas para convertirse en estrategas.");
                Menu((500, "Continuar...")); // Salta a la Escena Final
                break;

            // =================================================================
            // INICIO RAMA 3.1: Rendirse
            // =================================================================
            case 440:
                notification("Te has rendido a tu destino");
                Display("Miguel", "(Levantando las manos) ¡Don't shoot! ¡Amigos!");
                Menu((441, "..."));
                break;

            case 441:
                SubEscena(11); // Cambia al Campo de Prisioneros en la Playa
                               // SFX: Ambiente de playa, olas, voces lejanas en inglés
                Display("", "Son golpeados, atados y llevados a un campo de prisioneros en la playa. Pasan semanas en un limbo, olvidados por el mundo.");
                Menu((442, "..."));
                break;

            case 442:
                // Asigna el valor para este epílogo específico
                finalPath = 2;
                Display("", "No son combatientes, así que no los pueden juzgar. No son importantes, así que no los pueden intercambiar. Son una nota al pie de página en la historia.");
                Menu((500, "Continuar...")); // Salta a la Escena Final
                break;

            // =================================================================
            // INICIO RAMA 3.2: Huir
            // =================================================================
            case 450:
                notification("Lucharás hasta el último segundo");
                show(0);
                Display("Miguel", "(En un susurro a Samuel) ¡La puerta trasera! ¡Ahora!");
                Menu((451, "..."));
                break;

            case 451:
                Display("", "Mientras los marines se concentran en la familia, Miguel y Samuel se lanzan hacia una pequeña puerta al fondo del sótano.");
                Menu((452, "..."));
                break;

            case 452:
                hide(0);
                SubEscena(12); // Cambia al Callejón sin Salida
                Display("", "Salen a un callejón estrecho y oscuro. Por un segundo, creen que lo han logrado. Pero el callejón no tiene salida.");
                Menu((453, "..."));
                break;

            case 453:
                show(10); // Muestra a los Marines
                          // SFX: Gritos en inglés
                Display("", "Se giran y ven a la patrulla de marines en la entrada del callejón, apuntándoles con sus rifles.");
                Menu((454, "..."));
                break;

            case 454:
                hide(10);
                // SFX: Estruendo ensordecedor de disparos en un espacio cerrado
                Display("", "No hay escapatoria. No hay preguntas. Solo el estruendo ensordecedor de los disparos. Su intento desesperado solo les compró unos segundos más de vida.");
                Menu((455, "..."));
                break;

            case 455:
                // Asigna el valor para este epílogo específico
                finalPath = 3;
                // No hay texto aquí, solo el salto a la escena final
                indiceGuion = 500;
                Guion();
                break;

            // =================================================================
            // INICIO ESCENA FINAL
            // =================================================================
            case 500:
                SubEscena(0); // Escena de transición con imágenes de archivo
                Display("", "Julio de 1914.");
                Menu((501, "..."));
                break;

            case 501:
                Display("", "La ocupación de Veracruz fue la herida mortal para el régimen de Huerta. Sin las armas del Ypiranga, su ejército se desangraba.");
                Menu((502, "..."));
                break;

            case 502:
                Display("", "En el norte, la División del Norte de Pancho Villa logró la victoria decisiva en la sangrienta Toma de Zacatecas, destrozando al ejército federal.");
                Menu((503, "..."));
                break;

            case 503:
                Display("", "Acorralado, sin dinero, sin armas y sin aliados, el 15 de julio de 1914, Victoriano Huerta, 'El Chacal', presentó su renuncia y huyó del país.");
                Menu((504, "..."));
                break;

            case 504:
                // Este case mostrará el epílogo correcto según el camino del jugador
                if (finalPath == 1)
                {
                    // Epílogo para Ramas 1 y 2
                    Display("", "Miguel, ahora un veterano curtido, escucha la noticia en un campamento revolucionario. Hay vítores, pero en su rostro hay una calma tensa.");
                    Menu((510, "...")); // Salta a la cinemática final
                }
                else if (finalPath == 2)
                {
                    // Epílogo para Rama 3.1 (Prisioneros)
                    Display("", "Un oficial estadounidense entra al campo de prisioneros: \"Huerta... se fue. La guerra... terminó. Son libres\". Miguel y Samuel se ponen de pie y comienzan a caminar, sin rumbo.");
                    Menu((510, "...")); // Salta a la cinemática final
                }
                else if (finalPath == 3)
                {
                    // Epílogo para Rama 3.2 (Muerte en el callejón)
                    Display("", "Tu destino, permanece anonimo");
                    Menu((510, "...")); // Salta a la cinemática final
                }
                break;

            case 510:
                // Este case termina el capítulo y asigna el logro final
                // según el camino que haya tomado el jugador.
                switch (finalPath)
                {
                    case 1:
                        // Final para las Ramas 1 y 2, donde Miguel se involucra en la lucha.
                        Logros.DesbloquearNormal(11);
                        endit("04_Outro", "Soldado de la Causa");
                        break;

                    case 2:
                        // Final para la Rama 3 donde se rinden y son hechos prisioneros.
                        Logros.DesbloquearNormal(10);
                        endit("04_Outro", "Nota al Pie de Página");
                        break;

                    case 3:
                        // Final para la Rama 3 donde mueren en el callejón.
                        Logros.DesbloquearNormal(9);
                        endit("04_Outro", "Callejón sin Salida");
                        break;

                    default:
                        // Opción por defecto por si algo falla.
                        FinDialogo();
                        break;
                }
                break;



            // =================================================================
            // Cases condicionales para los modos de exploración
            // =================================================================
            case 900:
                if (campamentoInt < 4)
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

            case 901: // Verificación para "El Corazón Zapatista"
                if (corazonZapatistaInt < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 196; // Continúa con el regreso de la Capitana Elena
                    Guion();
                }
                break;

            case 902: // Verificación para "El Pueblo de las Cenizas"
                if (puebloCenizasInt < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 236; // Continúa con la aparición de la Abuela María
                    Guion();
                }
                break;

            case 903: // Verificación para "El Ingenio de la Guerrilla"
                if (ingenioGuerrillaInt < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 266; // Continúa con la aparición de Isidro
                    Guion();
                }
                break;

            case 904: // Verificación para "El Puerto Heroico"
                if (puertoHeroicoInt < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 284; // Continúa cuando encuentran al Cadete
                    Guion();
                }
                break;

            case 905: // Verificación para "El Campo de Batalla"
                if (campoBatallaInt < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 317; // Continúa cuando Pedro les da la misión
                    Guion();
                }
                break;

            case 906: // Verificación para "La Ciudad Atrapada"
                if (ciudadAtrapadaInt < 3)
                {
                    FinDialogo();
                }
                else
                {
                    indiceGuion = 348; // Continúa cuando se refugian en el sótano
                    Guion();
                }
                break;
        }
    }

}
