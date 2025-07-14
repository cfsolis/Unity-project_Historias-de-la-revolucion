using Unity.VisualScripting;
using UnityEngine;

public class Prologo : GuionBase
{
    private bool tumama = false;
    private bool vendedor = false;
    private bool marta = false;

    protected override void Start()
    {
        base.Start();
    }

    public override void Guion()
    {
        switch (indiceGuion)
        {
            case 0:
                FinDialogo();
                break;

            case 1:
                if (tumama)
                {
                    Display("Tumama", "No tardes mijo porfavor...");
                    Menu(
                        (0, "No tardare, no te preocupes"));
                    break;
                } else
                {
                    tumama = true;
                    Display("Tumama", "Tomasito... ven siéntate un ratito conmigo.");
                    Menu(
                        (2, "Aquí estoy, ma. ¿Cómo amaneció hoy?"),
                        (2, "Sí, ma. ¿Qué necesita?"));
                }
                break;

            case 2:
                Display("Tumama", "Tengo aquí unos centavitos guardados… quería pedirte que bajes al pueblo, a ver si consigues algo de comer. Un poco de tortillas… o frijol, lo que alcance.");
                Menu(
                    (3, "¿No prefiere esperar a Julián? Tal vez ya regresa."),
                    (4, "Claro, ma. No me tardo."));
                break;

            case 3:
                Display("Tumama", "Ay, hijo… Julián no va a volver tan pronto. Desde que lo llamaron pa'l ejército, uno ya ni sabe dónde anda… Ojalá Dios lo tenga con bien.");
                Menu(
                    (5, " ... "));
                break;

            case 4:
                Display("Tumama", "Eso, hijito. Aunque sea poquito… peor es quedarnos mirando las paredes.");
                Menu(
                    (5, " ... "));
                break;

            case 5:
                Display("Tumama", "¿Sabes, Tomás? Me pesa que tengan que andar en eso… en armas. Tu hermano apenas si sabía montar bien el caballo… y ya lo visten de soldado.");
                Menu(
                    (6, " ... "));
                break;

            case 6:
                Display("Tumama", "Todo el pueblo anda inquieto… dicen que pronto habrá bronca, que los hombres se levantarán. ¿Tú has oído algo?");
                Menu(
                    (7, "Nada claro, ma. Puras habladurías."),
                    (8, "Sí... dicen que están hartos, que ya no aguantan más."));
                break;

            case 7:
                Display("Tumama", "Pues que sea lo que Dios quiera… uno aquí no puede más que rezar.");
                Menu(
                    (9, " ... "));
                break;

            case 8:
                Display("Tumama", "Así empiezan las guerras, hijo… primero palabras, luego balazos.");
                Menu(
                    (9, " ... "));
                break;

            case 9:
                Display("Tumama", "Pero tú... no te me metas en pleitos, ¿sí? Prométeme que harás lo que puedas por quedarte aquí, conmigo.");
                Menu(
                    (10, "Se lo prometo, ma. No la voy a dejar sola."),
                    (10, "Primero Dios… haré lo que pueda."));
                break;

            case 10:
                activables[0].SetActive(true);
                Display("Tumama", "Eso quiero oír, mi niño. Ve entonces, anda… que no se nos haga de noche.");
                Menu(
                    (0, "Adios"));
                break;

            case 11:
                Display("Vendedor", "¿Qué se le ofrece, muchacho?");

                if (vendedor)
                {
                    Menu(
                        (0, "Nada mas, gracias"));
                    break;
                } else
                {
                    vendedor = true;
                    Menu(
                        (12, "Busco un poco de frijol, señor. ¿Cuánto está?"),
                        (13, "¿Tiene algo barato? No traigo mucho."));
                    break;
                }


            case 12:
                Display("Vendedor", "Hoy le toca a cinco centavos la bolsita... caro, lo sé, pero así andamos todos.");
                Menu(
                    (14, "Con lo que traigo, apenas alcanza para el frijol... y me quedaré corto para las tortillas."));
                break;

            case 13:
                Display("Vendedor","Barato, barato ya no hay, hijo. El frijol anda a cinco centavos la bolsita… y eso porque apenas cosechamos algo.");
                Menu(
                    (14, "Con lo que traigo, apenas alcanza para el frijol... y me quedaré corto para las tortillas."));
                break;

            case 14:
                Display("Vendedor", "Si quieres, puedo hacerte el paquete un poquito más grande... Pero me pagas lo demás la próxima vez que vengas, ¿eh? No a todos les hago ese trato.");
                Menu(
                    (15, "Se lo agradezco, señor. Me lo llevo así, y le pago después."),
                    (16, "Mejor solo llevo lo que alcance. No quiero deberle."));
                break;

            case 15:
                Display("Vendedor", "Así me gusta, chamaco de palabra. Ándale, lleva esto.");
                Menu(
                    (17, "..."));
                break;

            case 16:
                Display("Vendedor", "Como gustes. Más vale dormir tranquilo que deber centavos, eso decía mi abuelo.");
                Menu(
                    (17, "..."));
                break;

            case 17:
                Display("", "[El vendedor te entrega un costalito con el frijol que compraste]");
                Menu(
                    (0, "Muchas gracias! [Irse]"));
                break;

            case 18:
                if (marta)
                {
                    Display("Doña Marta", "Ocupas algo mas mijo?");
                    Menu(
                        (0, "Nada mas, gracias"));
                    break;
                }
                else
                {
                    marta = true;
                    Display("Doña Marta", "¡Tomás, mi’jo! Ya te hacía en el monte, persiguiendo iguanas.");
                    Menu(
                        (19, "Esta vez solo persigo comida, doña Marta."),
                        (20, "Hoy no hay tiempo ni para eso… vengo a ver qué me alcanza."));
                    break;
                }

            case 19:
                Display("Doña Marta", "Pues a ver si la comida no se te escapa también, m’hijo.");
                Menu(
                    (21, " ... "));
                break;

            case 20:
                Display("Doña Marta", "Ay, criatura… cómo están las cosas, ¿verdad?");
                Menu(
                    (21, " ... "));
                break;

            case 21:
                Display("", "[Tomás mira las tortillas: pocas, algo resecas ya, pero huelen a hogar]");
                Menu(
                    (22, "Mi madre haría milagros hasta con éstas… si no estuviera tan débil."));
                break;

            case 22:
                Display("Doña Marta", "¿Cómo sigue tu madrecita, Tomás? Hace días que no la veo por aquí.");
                Menu(
                    (23, "Está muy cansada, doña. Apenas se levanta."),
                    (24, "Sigue igual… pero le echa ganas, como siempre."));
                break;

            case 23:
                Display("Doña Marta", "Dios la guarde. Era de las más fuertes del pueblo.");
                Menu(
                    (25, "¿Cuánto por unas cuantas tortillas, doña?"));
                break;

            case 24:
                Display("Doña Marta", "Así son las buenas mujeres: hasta en la enfermedad sacan coraje.");
                Menu(
                    (25, "¿Cuánto por unas cuantas tortillas, doña?"));
                break;

            case 25:
                Display("Doña Marta", "Mira, no son muchas... pero llévate éstas. Me pagas cuando puedas, ¿eh? O me traes un saludo de tu madre, y estamos a mano.");
                Menu(
                    (26, " ... "));
                break;

            case 26:
                Display("Doña Marta", "[Le entrega un pequeño atado de tortillas]");
                Menu(
                    (0, "Muchas gracias! [Irse]"));
                break;

            case 260:
                if(vendedor & marta)
                {
                    Display("", "Con las compras ya hechas, es hora de irse");
                    Menu(
                        (27, "[Irse]"));
                    break;
                } else
                {
                    Display("Tomas", "Deberia terminar de hacer las compras antes de irme...");
                    Menu(
                        (0, "[Volver]"));
                    break;
                }

            case 27:
                SubEscena(2);
                Display("", "[En el camino de regreso, Tomas escucha una conversacion entre dos obreros]");
                Menu(
                    (28, " ... "));
                break;

            case 28:
                Display("Minero 1", "Y que dicen que ya van a meter más gente. ¡Que se les está juntando el trabajo en la veta!");
                Menu(
                    (29, " ... "));
                break;

            case 29:
                Display("Minero 2", "¿Y pa' qué? Si de todos modos el patrón sigue pagando con rayas. Con eso no te alcanza ni pa’ tortillas.");
                Menu(
                    (30, "¿La mina? Dicen que pagan bien... aunque también que es cosa dura."));
                break;

            case 30:
                Display("", "[Parece que no te escucharon, solo siguen caminando hacia el cerro]");
                Menu(
                    (31, "Bueno aunque sea un día... algo le llevo a mamá [Seguirlos]"));
                break;

            case 31:
                SubEscena(3);
                Display("", "[Decides seguirlos, en poco tiempo ya estas en la mina]");
                Menu(
                    (0, " ... "));
                break;

            case 32:
                Display("Capataz", "¡Tú, nuevo! ¿Sabes usar esto? [Te entrega un pico]");
                Menu(
                    (33, "Sí, claro. [Mentir]"),
                    (34, "No, señor... pero aprendo rápido."),
                    (36, "Nunca lo he usado, pero dígame qué hago."));
                break;

            case 33:
                Display("Capataz", "¿Ah sí? Pues veamos cuánto te dura lo valiente.");
                Menu(
                    (38, "[Entrar a la mina]"));
                break;

            case 34:
                Display("Capataz", "Al menos no mientes. Vamos, empieza por aquí.");
                Menu(
                    (38, " ... "));
                break;

            case 35:
                Display("Minero", "Golpea en ángulo, no directo. Si no, te revientas la muñeca");
                Menu(
                    (38, "Entendido [Entrar a la Mina]"));
                break;

            case 36:
                Display("Capataz", "Tienes más cerebro que la mitad de estos. Escucha bien...");
                Menu(
                    (38, "Esto es peor de lo que imaginé... [Entrar a la Mina]"));
                break;

            case 37:
                Display("Capataz", "Tienes más cerebro que la mitad de estos. Escucha bien...");
                Menu(
                    (38, "Esto es peor de lo que imaginé... [Entrar a la Mina]"));
                break;

            case 38:
                SubEscena(4);
                Display("", "[Tomas pasa la jornada de 10 horas en las minas, con la ropa sucia y los músculos adoloridos pero sin parar]");
                Menu(
                    (39, " ... "));
                break;

            case 39:
                SubEscena(5);
                Display("", "[Al acabar la jornada, cansado y jadeando Tomas sale de la mina, se forma con otros trabajadores frente a una mesa donde un hombre anota nombres y reparte bolsitas]");
                Menu(
                    (40, " ... "));
                break;

            case 40:
                Display("Administrador", "Nombre?");
                Menu(
                    (41, "Tomás Morales"));
                break;

            case 41:
                Display("", "[Le lanzan una pequeña bolsa. Tomás la abre y frunce el ceño: son fichas.]");
                Menu(
                    (42, "...¿Y esto qué es"),
                    (44, "¿No me iban a pagar con dinero?"),
                    (46, " ... [Silencio]"));
                break;

            case 42:
                Display("Administrador", "Moneda de raya. Úsala en la tienda del campamento. Cómprate un dulce... si te alcanza");
                Menu(
                    (43, "¿Y si quiero comprar fuera?"));
                break;

            case 43:
                Display("Administrador", "¿Fuera? ¿Y con qué? Esto solo vale aquí, muchacho. Bienvenido [Hace una seña para que te apartes]");
                Menu(
                    (46, "[Ir al campamento]"));
                break;

            case 44:
                Display("Administrador", "Esto es lo que hay. Te pagan en especie... bueno, casi. Sirve en la tienda, sirve para comer. ¿Qué más quieres?");
                Menu(
                    (45, "Quiero poder ahorrar..."));
                break;

            case 45:
                Display("Administrador", "Ni que fuera banco. [Hace una seña para que te apartes]");
                Menu(
                    (46, "[Ir al campamento]"));
                break;

            case 46:
                Display("", "[Tomás camina hacia las barracas. Se sienta junto a un grupo de mineros que lo invitan con un pedazo de tortilla seca y café negro. Entre ellos están Aurelio, un viejo curtido, y Lalo, un joven resentido]");
                Menu(
                    (47, " ... "));
                break;

            case 47:
                Display("Aurelio", "¿Primera jornada, muchacho?");
                Menu(
                    (48, "Sí. Y ya me pagaron... con estas fichas."));
                break;

            case 48:
                Display("Aurelio", "Basura. Ni para el frijol rancio valen.");
                Menu(
                    (50, " ... "));
                break;

            case 50:
                Display("Lalo", "¿Tú crees que es pago eso? Es cadena. Te amarran al campamento. Lo que ganamos vuelve a las manos del patrón.");
                Menu(
                    (51, "¿Siempre ha sido así?"),
                    (52, "¿Y nadie ha hecho nada?"),
                    (54, "¿Qué piensan hacer ustedes?"));
                break;

            case 51:
                Display("Aurelio", "Desde que yo era joven. Pero antes, al menos, se disimulaba un poco. Ahora ya ni eso.");
                Menu(
                    (56, " ... "));
                break;

            case 52:
                Display("Lalo", "Hubo uno, hace meses. Se quejó. Lo encontraron ahogado en el río.");
                Menu(
                    (53, " ... "));
                break;

            case 53:
                Display("Aurelio", "Pobrecito el \"Chilango\". Era derecho. Pero los derechos aquí no valen nada.");
                Menu(
                    (56, " ... "));
                break;

            case 54:
                Display("Aurelio", "[Baja la voz] Hay quienes están hablando de organizarse. Un paro. Una huelga. Pero es peligroso.");
                Menu(
                    (55, " ... "));
                break;

            case 55:
                Display("Lalo", "Yo ya estoy cansado. Si nos callamos, nos comen vivos. Mejor gritar, aunque duela.");
                Menu(
                    (56, " ... "));
                break;

            case 56:
                Display("???????", "¡No es justo! ¡Llevo cuatro días bajando a esa mina y me salen con que me deben horas!");
                Menu(
                    (57, "[Voltear a ver]"));
                break;

            case 57:
                Display("", "[Todos giran la cabeza. Es Jacinto, un obrero de mediana edad, empapado de sudor y furia, que se planta frente al capataz.]");
                Menu(
                    (58, " ... "));
                break;

            case 58:
                Display("Jacinto", "¡Yo firmé por diez jornadas, no por ocho! ¡Y me quieren descontar comida que ni pedí!");
                Menu(
                    (59, " ... "));
                break;

            case 59:
                Display("Capataz", "Te estás poniendo bravo nomas por unas monedas Jacinto. Nadie te obliga a quedarte, ¿eh?");
                Menu(
                    (60, " ... "));
                break;

            case 60:
                Display("Jacinto", "¡Claro! ¡Y me voy sin que me paguen lo justo, ¿verdad?! ¡Qué bonito negocio tienen ustedes!");
                Menu(
                    (61, "¿Quién es ese hombre?"),
                    (62, "¿Así tratan siempre a los que reclaman?"),
                    (63, " ... [Silencio]"));
                break;

            case 61:
                Display("Aurelio", "Jacinto Pérez. Fue zapatero antes de que lo quebrara el patrón del pueblo. Ahora cava por migajas.");
                Menu(
                    (64, " ... "));
                break;

            case 62:
                Display("Aurelio", "No es la primera vez. Pero si lo hace enfrente de todos... eso sí es nuevo.");
                Menu(
                    (64, " ... "));
                break;

            case 63:
                Display("Lalo", "Hoy puede que esto reviente...");
                Menu(
                    (64, " ... "));
                break;

            case 64:
                Display("Capataz", "Mira, Jacinto. Vete a dormir. Mañana hablamos");
                Menu(
                    (65, " ... "));
                break;

            case 65:
                Display("Jacinto", "¡No! ¡Hoy! ¡Porque mañana me van a decir lo mismo! ¡Y otro día más, y otro más...!");
                Menu(
                    (66, " ... "));
                break;

            case 66:
                Display("Jacinto", "¡Aquí tengo todo anotado! ¡Cada hora! ¡Cada carga de mineral! ¡Y ustedes me quieren robar!");
                Menu(
                    (67, " ... "));
                break;

            case 67:
                Display("Capataz", "¡Quítenle esa libreta al loco este y mándenlo a dormir con una cachetada si hace falta!");
                Menu(
                    (68, " ... "));
                break;

            case 68:
                Display("", "[Un guardia corpulento se acerca y trata de arrebatarle la libreta. Jacinto se resiste. Forcejean. La libreta vuela por los aires. Cae abierta al suelo. El guardia empuja a Jacinto, que cae de espaldas.]");
                Menu(
                    (69, " ... "));
                break;

            case 69:
                Display("Jacinto", "¡Esto es lo que hacen! ¡¡Esto es lo que son!! ¡¡Ladrones!!");
                Menu(
                    (70, " ... "));
                break;

            case 70:
                Display("", "[Una piedra golpea el poste cerca del capataz. Nadie vio quién la lanzó. Luego otra... y otra]");
                Menu(
                    (71, " ... "));
                break;

            case 71:
                Display("Obrero", "¡Ya basta! ¡Hasta aqui estuvo bueno!");
                Menu(
                    (72, " ... "));
                break;

            case 72:
                Display("", "[Gritos. Más piedras. Algunos trabajadores alzan sus herramientas. Otros corren a sus carpas.]");
                Menu(
                    (73, " ... "));
                break;

            case 73:
                Display("Capataz", "[¡Guarden la calma! ¡O los despido a todos, carajo!]");
                Menu(
                    (74, "¡Esto se salió de control!"),
                    (74, "¡Tal vez sí es momento de pelear!"),
                    (74, " ... [Silencio]"));
                break;

            case 74:
                Display("", "[Un trabajador lanza una antorcha hacia la oficina del capataz. El techo empieza a arder. La multitud rompe filas. Algunos empujan, otros destruyen el almacén de herramientas.]");
                Menu(
                    (75, " ... "));
                break;

            case 75:
                Display("", "[Tomas apenas y puede moverse, mira como hombres armados a caballo irrumpen en el campamento]");
                Menu(
                    (76, " ... "));
                break;

            case 76:
                Display("Comandante", "¡Por orden del general Díaz, disuélvanse o serán considerados insurrectos!");
                Menu(
                    (77, " ... "));
                break;

            case 77:
                Display("Aurelio", "¡Corre, hijo, corre! ¡Llegaron los federales!");
                Menu(
                    (78, "¡Yo no soy parte de esto!"),
                    (78, "[Correr]"));
                break;

            case 78:
                Display("", "[Soldados irrumpen desde los costados, armados con rifles y bayonetas. Hombres caen. Disparos al aire.]");
                Menu(
                    (79, " ... "));
                break;

            case 79:
                Display("Soldado", "¡Tú, al suelo! ¡Con las manos donde pueda verlas!");
                Menu(
                    (81, "[Levantar las manos...]"),
                    (80, "[Seguir corriendo]"));
                break;

            case 80:
                Display("", "[Tomas escucha el sonido de cascos de caballos detras de el, avanza apenas dos pasos antes de recibir un fuerte golpe en la cabeza- ]");
                Menu(
                    (81, "[ ... ]"));
                break;

            case 81:
                FinDialogo();
                gameHandler.setprogreso(1);
                endit("01_Outro");
                break;

            // Inspeccionables - Escena: Casa
            case 201:
                Display("", "Solo quedan unos frijoles quemados del día anterior. Mamá dice que rendirán con tantita agua… otra vez.");
                Menu((0, " ... "));
                break;

            // Inspeccionables - Escena: Mercado
            case 202:
                Display("", "Doña Marta vende las tortillas más calientes del mercado. También es la que más rápido grita si no le pagan a tiempo.");
                Menu((0, " ... "));
                break;

            case 203:
                Display("", "Un soldado porfirista observa el lugar sin moverse. Sus botas relucen. Su rifle también. El uniforme parece más nuevo que el pueblo.");
                Menu((0, " ... "));
                break;

            case 204:
                Display("", "‘Orden y progreso’. Es el lema que repiten todos los días... aunque aquí solo veamos hambre y silencio.");
                Menu((0, " ... "));
                break;

            // Inspeccionables - Escena: Mina
            case 205:
                Display("", "Hay una cruz a la entrada de la mina, tiene un nombre y una fecha. Nadie quiere hablar más del tema.");
                Menu((0, " ... "));
                break;

        }
    }
}
