using UnityEngine;

public class Guion01_Juanito : GuionBase
{
    [SerializeField] protected AudioSource SFX;

    private int tubo = 0;
    private int puebloint = 0;
    private int tiendaint = 0;
    private bool desayuno = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        ComenzarDialogo(1);

    }

    public override void Guion()
    {
        switch(indiceGuion)
        {
            case 0:
                FinDialogo();
                break;

            case 1:
                show(0);
                Display("Madre", "Juanito, ven a comer…");
                Menu(
                    (2, "No tengo hambre, ma."));
                break;

            case 2:
                Display("Madre", "Coma, m’ijo… usted lo necesita más que yo."); 
                Menu(
                    (3,"Bueno solo un pedazo..."),
                    (4, "No quiero..."));
                break;

            case 3:
                desayuno = true;
                notification("Aceptaste el pedazo de tortilla");
                Display("", "[Juanito toma un pedazo de la tortilla, su madre sonrie al verlo comer]"); 
                Menu(
                    (5, "..."));
                break;

            case 4:
                notification("Rechazaste el pedazo de tortilla");
                Display("", "[La madre suspira, parte la tortilla en pedacitos y pone uno en la mano de Juanito de todos modos]"); 
                Menu(
                    (5, "..."));
                break;

            case 5:
                Display("", "[Juanito piensa en como podria ayudarla]");
                Menu(
                    (6, "Yo puedo trabajar, ma, ya estoy fuerte..."),
                    (7, "¿Y si mejor nos vamos lejos, ma?"),
                    (8, "No quiero que sufra, yo quiero ayudarle"));
                break;

            case 6:
                Display("Madre", "Fuerte sí, pero todavía es mi niño"); 
                Menu(
                    (9, "..."));
                break;

            case 7:
                Display("Madre", "Ay... si fuera tan fácil. Pero no podemos dejar todo atrás"); 
                Menu(
                    (9, "..."));
                break;

            case 8:
                Display("Madre", "Ya me ayudas bastante, m’ijo"); 
                Menu(
                    (9, "..."));
                break;

                
            case 9:
                Display("Madre", "Con que me dé un abrazo con eso me doy. Pero sí, tal vez en el pueblo alguien le dé unas monedas o un poco de comida. Lo que sea.");
                Menu(
                    (10, "Voy a buscar, ma. No pierda la fe, algo tiene que cambiar…"));
                break;

            case 10:
                Display("Madre", "Lo que me da fuerza eres tú, no la comida. Si regresas conmigo, yo ya tengo todo");
                Menu(
                    (11, "..."));
                break;

            case 11:
                hide(0);
                Display("", "[Con el estómago vacío, pero con el corazón lleno de esperanza, Juanito se despide de su madre y echa a andar por el camino polvoriento que lleva al pueblo]");
                Menu(
                    (12, "..."));
                break;

            case 12:
                SubEscena(1);
                Display("Juanito", "Ora sí… a ver si me sale chamba, aunque sea de cargar costales o barrer el piso. Con tal de llevarle algo a mi ma’, yo me aviento lo que sea.");
                Menu(
                    (13, "..."));
                break;

            case 13:
                Display("", "El sol pega fuerte. Juanito llega al pueblo con los pies polvorientos y el estómago vacío. Las calles están llenas de murmullos");
                Menu(
                    (14, "..."));
                break;

            case 14: // Fin de quion
                SubEscena(2);
                Display("Juanito", "A ver… ¿dónde me hallo una chamba? Aunque sea tantito, con que alcance pa’ la cena.");
                Menu(
                    (0, "..."));
                break;

            case 15: // Inspeccionable senores
                activables[0].SetActive(false);
                puebloint++;
                Display("Señor", "¡Ya no aguantamos más! Los impuestos suben y el patrón nos paga lo mismo de siempre.");
                Menu(
                    (16, "..."));
                break;

            case 16: // Inspeccionable senores
                Display("Señor", "Y Díaz… no hace nada. ¡No hay justicia!");
                Menu(
                    (17, "..."));
                break;

            case 17: // Inspeccionable senores
                Display("Juanito", "Me pregunto que pasara con esos señores.");
                Menu(
                    (27, "..."));
                break;

            case 18: // Inspeccionable mujeres
                activables[1].SetActive(false);
                puebloint++;
                Display("Vendedora", "¡Cinco centavos por esta tortilla! ¡No puedo cobrarle menos!");
                Menu(
                    (19, "..."));
                break;

            case 19: // Inspeccionable mujeres
                Display("Mujer", "No tengo… la vida está dura, siempre sube todo.");
                Menu(
                    (20, "..."));
                break;

            case 20: // Inspeccionable mujeres
                Display("Juanito", "Si hasta la comida es difícil de conseguir… tengo que ayudar a mamá");
                Menu(
                    (27, "..."));
                break;

            case 21: // Inspeccionable morrillos
                activables[2].SetActive(false);
                puebloint++;
                show(6);
                Display("Niño", "¡Compre dulces! Solo un centavo, vea que están ricos.");
                Menu(
                    (22, "..."));
                break;

            case 22: // Inspeccionable morrillos
                Display("Niño", "Tengo hambre…");
                Menu(
                    (23, "..."));
                break;

            case 23: // Inspeccionable morrillos
                hide(6);
                Display("Juanito", "Creo que estamos en la misma situación...");
                Menu(
                    (27, "..."));
                break;

            case 24: // Inspeccionable obreros
                activables[3].SetActive(false);
                puebloint++;
                Display("Obrero", "Seguro Diaz se reelegirá otra vez…");
                Menu(
                    (25, "..."));
                break;

            case 25: // Inspeccionable obreros
                Display("Obrero", "¡Otra vez! ¡No aprendemos nada! Siempre los mismos mandando y nosotros pagando el precio");
                Menu(
                    (26, "..."));
                break;

            case 26: // Inspeccionable obreros
                Display("Juanito", "¿Quién es Díaz? ");
                Menu(
                    (27, "..."));
                break;

            case 27: // Inspeccionable obreros
                if (puebloint < 4)
                {
                    FinDialogo();
                } else
                {                   
                    Display("", "Un hombre robusto, con la camisa sudada y mirada fija, se acerca a Juanito. Su voz profunda resuena en la calle, y su porte imponente hace que el niño se sienta pequeño.");
                    Menu(
                        (28, "..."));
                }
                break;

            case 28:
                show(1);
                Display("Hombre", "Oye, chamaco… ¿quieres ganar unas monedas? Nomás es cargar costales en la fábrica. Trabajo duro, pero rápido.");
                Menu(
                    (29, "..."));
                break;

            case 29: // RAMIFICACION //
                Display("Juanito", "(Si agarro esta chamba, llevo dinero seguro… mi ama estaría orgullosa, aunque no tengo mucha fuerza...)");
                Menu(
                    (30,"Esta bien, yo le ayudo"),
                    (83, "No gracias..."));
                break;

            /////////////////////////////////////// RAMA FABRICA ///////////////////////////////////

            case 30:
                notification("Aceptaste el trabajo en la fabrica");
                Display("Hombre", "¡Eso es! La fábrica queda a dos calles, chamaco. Entra por la puerta grande, pide al capataz y ponte a cargar costales. Si trabajas duro, al final del día te pagan unas monedas");
                Menu(
                    (31, "¿Y… siempre pagan bien?"),
                    (32, "¿Y si no puedo cargar todo?"),
                    (33, "¿Y si me canso mucho, puedo descansar?"));
                break;

            case 31:
                Display("Hombre", "Pagan… lo que dicen que pagan. Tú no preguntes tanto. Nomás haz lo que te digan y saldrás ganando.");
                Menu(
                    (34, "..."));
                break;

            case 32:
                Display("Hombre", "Pues… haz lo que puedas, chamaco. Pero no te quejes.");
                Menu(
                    (34, "..."));
                break;

            case 33:
                Display("Hombre", "Claro, descansarás… cuando te diga el capataz. Él sabe tratar con sus trabajadores.");
                Menu(
                    (34, "..."));
                break;

            case 34:
                Display("Juanito", "Pues no se diga más… a chambear");
                Menu(
                    (35, "..."));
                break;

            case 35:
                Display("Hombre", "¡Así se dice, chamaco! Ánimo, échale ganas… enorgullécete de tu país.");
                Menu(
                    (36, "..."));
                break;

            case 36:
                hide(1);
                Display("", "Juanito se ajusta la camisa sucia y respira profundo. Su corazón late rápido, mezclando nervios con emoción. Cada paso por el camino polvoriento lo acerca a la fábrica y a la puerta de hierro que parece enorme y desafiante.");
                Menu(
                    (37, "..."));
                break;

            case 37:
                Display("", "En su cabeza solo hay una idea: ganar unas monedas para su mamá. Aprieta los puños, respira hondo y sigue adelante, decidido a trabajar duro.");
                Menu(
                    (38, "..."));
                break;

            case 38:
                SubEscena(3);
                Display("", "El aire se vuelve más pesado conforme Juanito se acerca a la fábrica. Desde la entrada, se escuchan golpes metálicos, gritos de capataces y el rechinar de máquinas viejas.");
                Menu(
                    (0, "..."));
                break;

            case 39: // Inspeccionable obrero
                activables[4].SetActive(false);
                show(3);
                Display("Obrero", "Cuida dónde pisas, niño… aquí el suelo siempre está lleno de aceite");
                Menu(
                    (40, "..."));
                break;

            case 40: // Inspeccionable obrero
                hide(3);
                Display("Juanito", "Sí, señor… no quiero resbalar");
                Menu(
                    (0, "..."));
                break;

            case 41: // Inspeccionable lampara
                Display("Juanito", "Ojalá no se caiga… yo no quiero que me aplaste nada aquí.");
                Menu(
                    (0, "..."));
                break;

            case 42: // Inspeccionable aceite
                Display("Juanito", "Uy… si me caigo aquí, me caigo.");
                Menu(
                    (0, "..."));
                break;

            case 43: // Inspeccionable tubo
                Display("", "[Un tubo metalico, parece que esta algo suelto]");
                Menu(
                    (44,"[Moverlo]"),
                    (0, "[Dejarlo]"));
                break;

            case 44: // Inspeccionable tubo
                tubo++;
                if (tubo >= 4)
                {
                    SFX.Play();
                    activables[5].SetActive(false);
                    Display("", "[Juanito tiro el tubo]");
                    Menu(
                        (0, "[Dejarlo]"));
                } else
                {
                    Display("", "[Juanito ha movido el tubo]");
                    Menu(
                        (44, "[Moverlo un poco mas]"),
                        (0, "[Dejarlo]"));
                }

                break;

            case 45: // Inspeccionable oficina
                Display("Juanito", "Esa debe de ser la oficina del capataz");
                Menu(
                    (46, "[Acercarse]"),
                    (0, "[Seguir observando"));
                break;

            case 46: // Inspeccionable oficina
                show(2);
                Display("Capataz", "¿Y este escuincle qué? ¿Tú vienes a trabajar o nomás a mirar?");
                Menu(
                    (47, "..."));
                break;

            case 47: // Inspeccionable oficina
                Display("Juanito", "Trabajo duro, señor, no le saco al esfuerzo… Quiero ganar unas monedas para mi mamá.");
                Menu(
                    (48, "..."));
                break;

            case 48: // Inspeccionable oficina
                Display("Capataz", "¿Monedas eh? Mira, aquí no se habla de dinero. Eso es cosa de hombres. Tú haces lo que yo digo y, si lo haces bien, ganarás lo que mereces. ¿Entendido?");
                Menu(
                    (49, "Si..."));
                break;

            case 49: // Inspeccionable oficina
                Display("Capataz", "Órale pues, chamaco. A cargar costales. ¡Muévete!");
                Menu(
                    (50,"No me apresure..."),
                    (50, "¡Va a ver como trabajo!"));
                break;

            case 50:
                hide(2);
                Display("", "Juanito se esfuerza levantando costales más grandes que él. El sudor le corre por la frente, sus manos tiemblan, pero no se rinde. A su alrededor, hombres jadean, tosen y sueltan maldiciones entre carga y carga.");
                Menu(
                    (51, "..."));
                break;

            case 51:
                Display("Obrero", "[Murmurando] Ja, ese niño se va a partir la espalda antes del mediodía.");
                Menu(
                    (52, "..."));
                break;

            case 52:
                Display("Juanito", "Si sobrevivo a este costal, ya nada me tumba… ni la chancla de mi mamá");
                Menu(
                    (53, "..."));
                break;

            case 53:
                Display("", "Mientras Juanito acomoda un costal, un hombre delgado con mirada cansada se le acerca. Tiene ojeras profundas y una rabia contenida.");
                Menu(
                    (54, "..."));
                break;

            case 54:
                show(3);
                Display("Obrero", "Oye, chamaco… Aquí no pagan lo que prometen. Nos exprimen como naranjas y luego nos botan.");
                Menu(
                    (55, "..."));
                break;

            case 55:
                Display("", "El Obrero mira hacia los lados, cuidando que el capataz no escuche");
                Menu(
                    (56, "..."));
                break;

            case 56:
                Display("Obrero", "Estamos hartos. Hoy mismo vamos a parar la fábrica. Una huelga, ¿me entiendes? Si te unes, puede que consigas más para ti. No mucho, pero algo justo.");
                Menu(
                    (57, "..."));
                break;

            case 57:
                Display("Juanito", "¿Una huelga? Pero… yo solo quiero trabajar, solo quiero llevarle algo a mi ma.");
                Menu(
                    (58, "..."));
                break;

            case 58:
                Display("Obrero", "No se trata solo de ti, niño. Se trata de todos, hasta de tu mama. Si no peleamos, nunca cambiará nada.");
                Menu(
                    (60, "..."));
                break;

            case 60:
                hide(3);
                Display("", "El ruido de las máquinas se siente más fuerte, como si anunciara lo que viene. Por otro lado, Juanito sigue trabajando duro…");
                Menu(
                    (61, "..."));
                break;

            case 61:
                Display("", "2 horas más tarde…");
                Menu(
                    (62, "..."));
                break;

            case 62:
                Display("Juanito", "[Cansado] Si sigo así, podre llevarle algo digno a mi ma...");
                Menu(
                    (63, "..."));
                break;

            case 63:
                SubEscena(5);
                Display("", "De pronto, suena un silbato. Los obreros sueltan los costales y se juntan en el centro de la fábrica. Gritos de “¡Justicia!” y “¡No más abusos!” llenan el aire. El capataz aparece furioso, acompañado de hombres armados con palos.");
                Menu(
                    (64, "..."));
                break;

            case 64:
                show(2);
                Display("Capataz", "¡Todos de regreso al trabajo, bola de flojos! ¡O los saco a patadas!");
                Menu(
                    (65, "..."));
                break;

            case 65:
                hide(2);
                Display("Obrero", "¡Ya no más! ¡Queremos paga justa!");
                Menu(
                    (66, "..."));
                break;

            case 66:
                Display("", "Empiezan los empujones. Palos contra hombres cansados. Polvo, gritos, golpes. Juanito queda atrapado entre la multitud");
                Menu(
                    (67, "..."));
                break;

            case 67:
                Display("Juanito", "¡No! ¡Déjenme pasar! ¡No quiero estar aquí!");
                Menu(
                    (68, "Solo quiero ayudar a mi mamá…"),
                    (68, "Tengo que salir de aquí… rápido"),
                    (68, "[Correr]"));
                break;

            case 68:
                if (desayuno)
                {
                    Display("", "Aunque débil, logra esquivar golpes y escapar entre la multitud. Corre jadeando hacia la salida. La violencia queda atrás, pero el eco de los gritos lo persigue.");
                    Menu(
                        (72, "..."));
                } else
                {
                    Display("", "El hambre y el cansancio lo vencen. Sus ojos se nublan. Tropieza, cae al suelo. El ruido del caos se apaga en sus oídos mientras pierde el conocimiento. Una bota lo pisa, otra lo empuja. Todo se vuelve oscuro.");
                    Menu(
                        (69, "..."));                    
                }
                break;

            case 69:
                Display("Juanito", "No… no cumplí… no llevé nada a casa… mamá…");
                Menu(
                    (70, "..."));
                break;

            case 70: ////////////////// FINAL /////////////////////
                SubEscena(0);
                show(5);
                Display("Madre", "¿Dónde estará mi hijo…? ¿Por qué no regresa?");
                Menu(
                    (888, "..."));
                break;

            case 72:
                Display("Juanito", "¡No… no quiero morir aquí… tengo que llegar con mamá!");
                Menu(
                    (73, "¡No me empujen! ¡No quiero pelear!"),
                    (73, "¡Por favor, déjenme! ¡No hice nada!"),
                    (73, "¡Aléjense! ¡Solo quiero salir de aquí!"),
                    (73, "¡Auxilio! ¡No soy parte de esto!"));
                break;

            case 73:
                Display("Juanito", "Si caigo… ya no me levanto… ¡aguanta, Juanito, aguanta!");
                Menu(
                    (74, "..."));
                break;

            case 74:
                Display("", "Un hombre tropieza frente a él, casi lo arrastra. Juanito se zafa y sigue corriendo, con lágrimas mezcladas con sudor.");
                Menu(
                    (75, "..."));
                break;

            case 75:
                Display("", "En medio de su huida, ve al capataz forcejeando con unos hombres. Una bolsa de monedas se le cae, rodando cerca de Juanito.");
                Menu(
                    (76, "..."));
                break;

            case 76:
                Display("Juanito", "¿Y si… y si con eso ya no pasamos hambre?");
                Menu(
                    (77,"[Tomar la bolsa]"),
                    (78, "[Salir corriendo]"));
                break;

            case 77:
                notification("Decidiste ir por la bolsa");
                Display("", "Juanito se agacha, sus manos tiemblan al tocar las monedas. Brillan en sus dedos, el corazón le late más fuerte. Pero en ese segundo de duda, un guardia lo ve. Se abalanza sobre él. Un golpe seco. Silencio.");
                Menu(
                    (70, "..."));
                break;

            case 78:
                notification("Decidiste ignorar la bolsa");
                Display("Juanito", "¡No! Tengo que seguir… ¡mamá me espera!");
                Menu(
                    (79, "..."));
                break;

            case 79:
                SubEscena(1);
                Display("", "Juanito aprieta los puños, aparta la mirada de las monedas y sigue corriendo. Sangre en su frente, los ojos llenos de lágrimas. Corre hasta perder el aliento y no se detiene hasta que ve el camino de regreso a su casa.");
                Menu(
                    (80, "..."));
                break;

            case 80:
                SubEscena(0);
                Display("Juanito", "Mamá… no traje dinero… pero al menos… sigo aquí contigo…");
                Menu(
                    (81, "..."));
                break;

            case 81:
                show(0);
                Display("Madre", "¡Mijo! ¿Qué te pasó? Ven, deja te curo esas heridas, no pasa nada… aquí está tu mamá…");
                Menu(
                    (82, "..."));
                break;

            case 82: //////////////////////// FINAL //////////////////////////////
                Display("", "La madre lo envuelve en su rebozo, limpiando la sangre de su frente. Juanito cierra los ojos con alivio, sabiendo que al menos logró regresar");
                Menu(
                    (777, "..."));
                break;

            case 83:
                Display("Juanito", "Disculpe, señor… pero no, no quiero entrar ahí, no creo tener la suficiente fuerza.");
                Menu(
                    (84, "..."));
                break;

            case 84:
                Display("Hombre", "¡Ándale chamaco! Nomás es cargar costales, ¿o qué? ¿Ya le tienes miedo al trabajo?");
                Menu(
                    (30,"No... no le tengo miedo"),
                    (85, "¡Ya le dije que no quiero!"),
                    (85, "¡Alguien, auxiliooo, me llevan!"));
                break;

            case 85:
                hide(1);
                notification("No aceptaste el trabajo en la fabrica");
                Display("", "En ese momento, una mujer robusta con rebozo interviene, jalando al niño hacia ella.");
                Menu(
                    (86, "..."));
                break;

            case 86:
                show(4);
                Display("Señora", "¡Oiga, déjelo! ¿No ve que es un chamaco? Si no quiere, no quiere. Váyase con su coraje a otra parte.");
                Menu(
                    (87, "..."));
                break;

            case 87:
                hide(4);
                show(1);
                Display("Hombre", "Bah… mocoso malagradecido, te vas a morir de hambre. [El trabajador se va entre la gente]");
                Menu(
                    (88, "..."));
                break;

            case 88:
                hide(1);
                show(4);
                Display("Señora", "¿Y tú qué haces aquí solo, niño?");
                Menu(
                    (89, "Ando buscando chamba o dinero… aunque sea poquito"),
                    (89, "Pues… pensé que, si ayudaba aquí, ya serviría para la casa."),
                    (89, "¿No tendrá, aunque sea algo doña? No quiero volver sin nada."),
                    (89, "Buscando chamba doña"));
                break;

            case 89:
                Display("Señora", "Ay, criatura… mira, yo no tengo dinero, pero sí ocupación. Vente conmigo a la tienda, me ayudas a acomodar y te doy comida para que te lleves a tu casa, para ti y tu mami. ¿Qué dices?");
                Menu(
                    (90, "¡Sí, doña! Con eso basta, muchas gracias…"));
                break;

            case 90:
                hide(4);
                Display("", "Juanito sigue a la señora por las calles del pueblo, levantando polvo con cada paso. De vez en cuando, mira a los lados, curioso por todo lo que ve: los carros de madera, las personas cargando canastas y los niños que corren sin rumbo fijo.");
                Menu(
                    (91, "..."));
                break;

            case 91:
                Display("", "Aunque todavía siente un poco de miedo por lo que acaba de pasar, una chispa de alivio brilla en su pecho. Por primera vez desde la mañana, sabe que está seguro y que podrá ayudar a su mamá, aunque sea con algo pequeño.");
                Menu(
                    (92, "..."));
                break;

            case 92:
                SubEscena(4);
                Display("", "El bullicio del pueblo se calma cuando Juanito entra en la tiendita de la señora. El olor a maíz recién molido y a pan dulce llena el aire, mezclado con el polvo de los frijoles y el crujido de las canastas de mimbre.");
                Menu(
                    (93, "..."));
                break;

            case 93:
                Display("", "Frascos de vidrio con dulces de colores adornan los estantes, y en un rincón se apilan costales de maíz y azúcar. La señora sonríe detrás del mostrador, mientras Juanito observa todo con curiosidad");
                Menu(
                    (94, "..."));
                break;

            case 94:
                show(4);
                Display("Señora", "¡Ah, chamaco! Qué bueno que no te dejaste llevar por ese señor. ¿Listo para ayudar un ratito?");
                Menu(
                    (95, "Sí, doña… quiero ayudarle."));
                break;

            case 95:
                Display("Señora", "Muy bien, mijo. Empieza por estos frascos, ponlos en orden. Y no te preocupes, si te cansas me avisas. Por cierto, no me dijiste tu nombre");
                Menu(
                    (96, "Me llamo Juan Álvaro, pero me dicen Juanito."));
                break;

            case 96:
                hide(4);
                Display("", "Juanito se pone manos a la obra, moviendo frascos y acomodando los costales. Su corazón todavía late rápido por el encuentro con el trabajador y la tensión del pueblo.");
                Menu(
                    (0, ""));
                break;

            case 97: // Inspeccionable frascos
                activables[6].SetActive(false);
                tiendaint++;
                Display("Juanito", "Doña, ¿puedo acomodar estos frascos para que no se caigan?");
                Menu(
                    (98, "...")
                );
                break;

            case 98: // Inspeccionable frascos
                show(4);
                Display("Señora", "Claro, mijo. Acomódalos de mayor a menor, así no se romperán y será más fácil para los clientes.");
                Menu(
                    (99, "...")
                );
                break;

            case 99: // Inspeccionable frascos
                hide(4);
                Display("Señora", "Muy bien, aprende a organizar mientras ayudas.");
                Menu(
                    (110, "...")
                );
                break;

            // ---------------------------------------------------------

            case 100: // Inspeccionable costales
                activables[7].SetActive(false);
                tiendaint++;
                Display("Juanito", "Doña, ¿quiere que le ayude a apilar los costales de maíz o azúcar?");
                Menu(
                    (101, "...")
                );
                break;

            case 101: // Inspeccionable costales
                show(4);
                Display("Señora", "Sí, mijo. Levanta con cuidado, siempre doblando las rodillas y sin apurarte.");
                Menu(
                    (102, "...")
                );
                break;

            case 102: // Inspeccionable costales
                hide(4);
                Display("Señora", "Eso evita accidentes y los costales quedarán bien firmes.");
                Menu(
                    (110, "...")
                );
                break;

            // ---------------------------------------------------------

            case 103: // Inspeccionable mostrador
                activables[8].SetActive(false);
                tiendaint++;
                Display("Juanito", "Doña, puedo limpiar el polvo del mostrador para que se vea mejor.");
                Menu(
                    (104, "...")
                );
                break;

            case 104: // Inspeccionable mostrador
                show(4);
                Display("Señora", "Muy bien, mijo. Hazlo con movimientos suaves y siempre hacia fuera.");
                Menu(
                    (105, "...")
                );
                break;

            case 105: // Inspeccionable mostrador
                hide(4);
                Display("Señora", "Así el polvo no vuelve a los frascos. Verás cómo mejora todo el lugar con tu cuidado.");
                Menu(
                    (110, "...")
                );
                break;

            // ---------------------------------------------------------

            case 106: // Inspeccionable granos
                activables[9].SetActive(false);
                tiendaint++;
                Display("Juanito", "Doña, ¿quiero ayudar a revisar que los frijoles y el maíz estén bien?");
                Menu(
                    (107, "...")
                );
                break;

            case 107: // Inspeccionable granos
                show(4);
                Display("Señora", "Claro, mijo. Mira bien que no haya granos malos y separa los que estén dañados.");
                Menu(
                    (108, "...")
                );
                break;

            case 108: // Inspeccionable granos
                hide(4);
                Display("Señora", "Aprenderás a cuidar lo que es de valor y a ser detallista.");
                Menu(
                    (110, "...")
                );
                break;

            // ---------------------------------------------------------

            case 109: // Inspeccionable barrer
                activables[10].SetActive(false);
                tiendaint++;
                Display("Juanito", "Bueno… mejor limpio esto antes de que se amontone.");
                Menu(
                    (111, "...")
                );
                break;

            case 111: // Inspeccionable barrer
                Display("", "Mientras barre, Juanito se concentra en no levantar demasiado polvo y en cubrir cada rincón.");
                Menu(
                    (112, "...")
                );
                break;

            case 112: // Inspeccionable barrer
                Display("", "Sus pensamientos vagan hacia su mamá y cómo cada pequeño esfuerzo también es una forma de ayudar.");
                Menu(
                    (113, "...")
                );
                break;

            case 113: // Inspeccionable barrer
                Display("Juanito", "Aunque esto parezca pequeño, ayudar así también cuenta… y mientras limpio, puedo estar seguro y aprender a cuidar las cosas.");
                Menu(
                    (110, "...")
                );
                break;

            // ---------------------------------------------------------

            case 110: // Regreso general
                if (tiendaint < 5)
                {
                    FinDialogo();
                }
                else
                {
                    Display("", "Desde la ventana, Juanito ve cómo los obreros empiezan a juntarse en el centro de la fábrica. Escucha los gritos de “¡Justicia!” y “¡No más abusos!” mezclados con los silbatos del capataz.");
                    Menu(
                        (114, "¿Qué está pasando afuera? ¿Por qué gritan así?"));
                }
                break;

            case 114:
                show(4);
                Display("Señora", "Esos hombres trabajan muy duro, y no siempre les pagan lo justo. Hoy decidieron protestar.");
                Menu(
                    (115, "...")
                );
                break;

            case 115:
                Display("Señora", "No es tu problema, mijo, pero es importante que veas que no siempre la vida es fácil para todos, no con este gobierno.");
                Menu(
                    (116, "...")
                );
                break;

            case 116:
                Display("Juanito", "¿Y… nadie los ayuda?");
                Menu(
                    (117, "...")
                );
                break;

            case 117:
                Display("Señora", "A veces nadie lo hace, y por eso tienen que alzar la voz ellos mismos.");
                Menu(
                    (118, "...")
                );
                break;

            case 118:
                Display("Señora", "Tú ya hiciste bien quedándote aquí, seguro y ayudando. Pero observa, mijo… incluso los niños y los más débiles pueden sentir el peso de la injusticia.");
                Menu(
                    (119, "...")
                );
                break;

            case 119:
                Display("Señora", "Por eso es importante aprender a cuidar de uno mismo y también ayudar a los demás cuando se pueda.");
                Menu(
                    (120, "...")
                );
                break;

            case 120:
                Display("Juanito", "Entonces… aunque no pueda luchar como ellos, puedo ayudar desde aquí, ¿verdad?");
                Menu(
                    (121, "...")
                );
                break;

            case 121:
                Display("Señora", "Exacto. A veces ayudar no significa pelear, sino estar seguro, aprender y luego usar eso para hacer algo bueno en tu casa, en tu familia o en tu comunidad.");
                Menu(
                    (122, "...")
                );
                break;

            case 122:
                if (!desayuno)
                {
                    Display("", "El trabajo le pesa y el calor dentro de la tienda lo hace tambalear. Juanito se detiene, apoya la cabeza contra un costal de maíz y cierra los ojos.");
                    Menu(
                        (123, "Estoy cansado… creo que… me voy a desmayar…")
                    );
                } else
                {
                    indiceGuion = 126;
                    Guion();
                }
                break;

            case 123:
                Display("", "Juanito se desmaya por unos segundos. La señora se acerca rápidamente, lo sujeta y le da un trago de agua y un pedazo de pan.");
                Menu(
                    (124, "...")
                );
                break;

            case 124:
                Display("Señora", "¡Ay, criatura! No te preocupes, mijo, aquí estás seguro. Toma esto y recupérate un poco.");
                Menu(
                    (125, "...")
                );
                break;

            case 125:
                Display("", "Juanito abre los ojos, respirando hondo y comiendo el pan que la señora le da. Su rostro se relaja, el miedo se disipa y siente alivio.");
                Menu(
                    (126, "...")
                );
                break;


            case 126:
                Display("", "Mientras Juanito sigue ayudando, escucha más gritos y rumores sobre la huelga. Ve cómo algunos hombres corren, otros gritan, y el capataz amenaza desde lejos. Todo ocurre sin que él corra peligro, pero la sensación de injusticia queda clara.");
                Menu(
                    (127, "Parece que no importa cuánto se esfuerzan… nadie los escucha"),
                    (127, "Qué injusto… trabajan tanto y casi nada reciben a cambio"),
                    (127, "Creo que el pobre no es pobre porque quiere")
                );
                break;

            case 127:
                Display("Señora", "Mijo, mejor vamos a cerrar la tienda por un momento… no vaya a ser que todo esto nos alcance.");
                Menu(
                    (128, "...")
                );
                break;

            case 128:
                Display("", "La señora corre a asegurar la puerta. Juanito se queda junto a ella, mientras esconden los costales y se apartan de la ventana.");
                Menu(
                    (129, "...")
                );
                break;

            case 129:
                Display("Señora", "Toma, mijo. Llévatelo a tu casa, para ti y tu mamá. Ya hiciste mucho hoy, y además aprendiste algo importante.");
                Menu(
                    (130, "...")
                );
                break;

            case 130:
                Display("Señora", "Recuerda siempre que trabajar con respeto y cuidando a los demás también es luchar por un mundo mejor.");
                Menu(
                    (131, "...")
                );
                break;

            case 131:
                Display("Juanito", "¡Gracias, doña! Esto ayudará mucho…");
                Menu(
                    (132, "...")
                );
                break;

            case 132:
                hide(4);
                Display("", "Se quedan unos segundos más en silencio, escuchando los ecos de la agitación afuera. Aunque la tensión sigue en las calles, ambos sienten alivio por estar a salvo.");
                Menu(
                    (133, "...")
                );
                break;

            case 133:
                Display("", "1 hora después…");
                Menu(
                    (134, "...")
                );
                break;

            case 134:
                SubEscena(1);
                Display("", "Juanito sale de la tienda con la comida, observando a lo lejos la agitación de la fábrica y la huelga.");
                Menu(
                    (135, "...")
                );
                break;

            case 135:
                Display("", "Siente miedo por lo que pasa, pero también satisfacción de haber estado seguro y de poder ayudar a su mamá.");
                Menu(
                    (136, "...")
                );
                break;

            case 136:
                SubEscena(0);
                Display("Juanito", "Mamá… mira, traje comida… gracias a la doña… Y aprendí algo… que a veces ayudar no es solo luchar afuera, también es cuidar a quienes quieres y hacer lo correcto, aunque sea pequeño.");
                Menu(
                    (137, "...")
                );
                break;

            case 137:
                show(0);
                Display("Madre", "¡Mijo! ¡Qué bueno verte! Ven, vamos a cenar… aquí tienes algo de comer…");
                Menu(
                    (138, "...")
                );
                break;

            case 138:
                Display("", "Juanito entrega la comida, sonríe y siente alivio. Aunque la injusticia existe en el pueblo, él aprendió algo y sobrevivió para contarlo. Una pequeña victoria, pero importante.");
                Menu(
                    (999, "...")
                );
                break;

            case 999:
                endit("01_Outro", "Pan y cariño");
                Logros.DesbloquearNormal(2);
                break;

            case 888:
                endit("01_Outro", "El eco de la huelga");
                Logros.DesbloquearNormal(0);
                break;

            case 777:
                endit("01_Outro", "Callos sin causa");
                Logros.DesbloquearNormal(1);
                break;
        }
    }
}
