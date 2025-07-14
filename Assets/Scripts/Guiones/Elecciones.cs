using UnityEngine;

public class Elecciones : GuionBase
{


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void Guion()
    {
        switch (indiceGuion)
        {
            case 1:
                Display("", "[La cámara se abre con el rostro de Gabriel bajando del tranvía. Lleva una libreta en la mano, el sombrero ladeado y la mirada inquieta. Ciudad de México, 1911.]");
                Menu((2, "..."));
                break;

            case 2:
                Display("Gabriel (pensando)", "Primer día aquí… ¿Por dónde se empieza cuando todo el país se está cayendo a pedazos? Tal vez por donde siempre: donde la gente se junta a hablar.");
                Menu((3, "..."));
                break;

            case 3:
                Display("", "[Camina hacia la plaza principal. Hay bancas ocupadas por ancianos, vendedores de periódico, y dos o tres niños corriendo con una pelota de trapo.]");
                Menu((4, "..."));
                break;

            case 4:
                Display("", "[Se detiene frente a una fuente descuidada.]");
                Menu((5, "..."));
                break;

            case 5:
                Display("Gabriel (pensando)", "Me acuerdo cuando niño jugaba cerca de una como esta. Mi madre decía que si me acercaba mucho, me caería y me abriría la cabeza. Pero nunca me caí… nomás me empapé.");
                Menu((6, "..."));
                break;

            case 6:
                Display("", "[Una mujer mayor está vendiendo tamales al pie de la fuente. Un viejo con bastón le habla con tono bajo. Gabriel se acerca a una banca.]");
                Menu((7, "..."));
                break;

            case 7:
                Display("Vendedor de periódico", "¡Últimas noticias! ¡¡Revueltas en el norte!! ¡¡¡Traición en el sur!!!");
                Menu((8, "..."));
                break;

            case 8:
                Display("Gabriel (pensando)", "Más fácil vender miedo que vender verdad…");
                Menu((9, "..."));
                break;

            case 9:
                Display("", "[Una niña se le queda viendo. Tiene la cara sucia y una trenza rota. Gabriel le sonríe y saca una moneda de su bolsillo.]");
                Menu((10, "Le das la moneda a la niña."), (13, "Te la guardas. “No vine a repartir limosna.”"));
                break;

            case 10:
                Display("Gabriel", "Ten. Y no se la des a nadie más, ¿eh?");
                Menu((11, "..."));
                break;

            case 11:
                Display("", "[La niña asiente y corre feliz.]");
                Menu((15, "..."));
                break;

            case 12:
                //currentCase = 15;
                //Next();
                break;

            case 13:
                Display("Gabriel", "Con un centavo no se cambia un país…");
                Menu((15, "..."));
                break;

            case 14:
                //currentCase = 15;
                //Next();
                break;

            case 15:
                Display("", "[Pasa un músico con una guitarra mal afinada tocando una tonada vieja. Gabriel anota algo en su libreta.]");
                Menu((16, "..."));
                break;

            case 16:
                Display("Gabriel (pensando)", "Hoy: plaza pública. Calor. Gente con hambre. El país respira, pero con un pulmón herido.");
                Menu((17, "..."));
                break;

            case 17:
                Display("", "[Se pone de pie, mira al horizonte.]");
                Menu((18, "..."));
                break;

            case 18:
                Display("Gabriel (pensando)", "Hora de seguir. En los mercados uno aprende más de política que en cualquier congreso.");
                Menu((19, "..."));
                break;

            case 19:
                Display("", "[Callejones estrechos llenos de olores: chiles, sangre, pan, sudor. Gente vociferando precios. El bullicio del país comprimido en un solo lugar.]");
                Menu((20, "..."));
                break;

            case 20:
                Display("Gabriel", "Huele a vida… y también a desesperación.");
                Menu((21, "..."));
                break;

            case 21:
                Display("", "[Una mujer grita que vende naranjas, otro ofrece carne. Un tipo con sombrero ancho intenta vender botones como si fueran joyas.]");
                Menu((22, "..."));
                break;

            case 22:
                Display("Vendedor", "¡Botones importados! ¡Ni Porfirio tiene de estos!");
                Menu((23, "..."));
                break;

            case 23:
                Display("", "[Gabriel sonríe. Se detiene junto a un puesto de pan. El panadero, un hombre rollizo con mandil sucio, lo saluda con la cabeza.]");
                Menu((24, "..."));
                break;

            case 24:
                Display("Panadero", "¿Periodista, verdad? Se le nota en la cara. Tienen cara de querer arreglar el mundo con palabras.\n—¿Qué busca? ¿Verdades o pan?");
                Menu((25, "“Verdades, pero un pan no cae mal.”"), (28, "“Busco historias. Las verdades ya nadie las compra.”"), (31, "“Busco una razón para quedarme.”"));
                break;

            case 25:
                Display("Gabriel", "Verdades, pero un pan no cae mal.");
                Menu((26, "..."));
                break;

            case 26:
                Display("Panadero", "Bien dicho. Le regalo uno. Si lo escribe, póngale que el panadero aún cree en la gente.");
                Menu((34, "..."));
                break;

            case 27:
                //currentCase = 34;
                //Next();
                break;

            case 28:
                Display("Gabriel", "Busco historias. Las verdades ya nadie las compra.");
                Menu((29, "..."));
                break;

            case 29:
                Display("Panadero", "Válgame... uno más que se cansa. Pues mire, aquí las historias se cuecen a fuego lento. Como mi pan.");
                Menu((34, "..."));
                break;

            case 30:
                //currentCase = 34;
                //Next();
                break;

            case 31:
                Display("Gabriel", "Busco una razón para quedarme.");
                Menu((32, "..."));
                break;

            case 32:
                Display("Panadero", "Ah, caray. Pues búsquela rápido, que aquí uno se pierde fácil.");
                Menu((34, "..."));
                break;

            case 33:
                //currentCase = 34;
                //Next();
                break;

            case 34:
                Display("Gabriel (pensando)", "¿Qué busco realmente? ¿Una historia que me dé fama? ¿Una verdad que cambie algo? ¿O solo estoy huyendo de no saber qué soy?");
                Menu((35, "..."));
                break;

            case 35:
                Display("", "[Camina por el pasillo del mercado. Ve un par de hombres discutiendo por una moneda de ralla. Uno lanza un golpe, pero se detienen al ver que hay miradas.]");
                Menu((36, "..."));
                break;

            case 36:
                Display("", "[Una mujer mayor le sonríe y le ofrece un rosario.]");
                Menu((37, "..."));
                break;

            case 37:
                Display("Vendedora", "Pa’ que no lo agarre el diablo.");
                Menu((38, "..."));
                break;

            case 38:
                Display("Gabriel", "Demasiado tarde, señora. Pero gracias.");
                Menu((39, "..."));
                break;

            case 39:
                Display("", "[Sigue caminando, esquivando gallinas sueltas y el eco de un niño llorando por un juguete.]");
                Menu((40, "..."));
                break;

            case 40:
                Display("Gabriel (pensando)", "El país se cae a pedazos… pero aquí, entre tortillas y regateos, sigue latiendo.");
                Menu((41, "..."));
                break;

            case 41:
                Display("", "[Al salir del mercado, un joven tropieza con él y sigue corriendo.]");
                Menu((42, "..."));
                break;

            case 42:
                Display("Joven", "¡Van a encerrar a otro en la cárcel por robar pan!");
                Menu((43, "..."));
                break;

            case 43:
                Display("Gabriel (pensando)", "Otra cárcel. Otro pobre. Otra historia que nadie contará.");
                Menu((44, "..."));
                break;

            case 44:
                Display("", "[Va caminando por calles de tierra apisonada. Casas de adobe, algunas con carteles medio rotos de partidos políticos.]");
                Menu((45, "..."));
                break;

            case 45:
                Display("Gabriel (leyendo)", "“Por la patria… ¿cuál patria? La de los que mandan o la de los que sobreviven comiendo lo que sobra.”");
                Menu((46, "..."));
                break;

            case 46:
                Display("", "[Se sienta en una banqueta frente a una tiendita. El dueño le ofrece un vaso de agua. A lo lejos se escucha el sonido de una campana de iglesia.]");
                Menu((47, "..."));
                break;

            case 47:
                Display("", "[Unos niños juegan a “federales y rebeldes”. Uno finge estar muerto con los ojos cerrados.]");
                Menu((48, "..."));
                break;

            case 48:
                Display("Gabriel (mirándolos)", "“Los niños entienden el país mejor que los adultos. Saben que hay que elegir un bando para no caer en medio.”");
                Menu((49, "..."));
                break;

            case 49:
                Display("", "[Una señora barre su entrada y murmura algo sobre “otro arresto en la mina”.]");
                Menu((50, "..."));
                break;

            case 50:
                Display("Gabriel (escucha)", "¿La mina?");
                Menu((51, "..."));
                break;

            case 51:
                Display("Gabriel", "[Anota en su libreta: “Investigar: Cárcel, arrestos en la mina, obreros.”]");
                Menu((52, "..."));
                break;

            case 52:
                Display("", "[Gabriel se pone de pie y mira al fondo de la calle, donde se ve un edificio gris, rodeado de alambre de púas y guardias mal vestidos.]");
                Menu((53, "..."));
                break;

            case 53:
                Display("Gabriel (pensando)", "Hora de escuchar a los que ya no tienen voz.");
                Menu((54, "..."));
                break;

            // Escena 4 – Afuera de la prisión

            case 54:
                Display("", "[Gabriel se detiene frente a un edificio con muros agrietados. No parece una cárcel; parece una bodega abandonada con custodia de hombres armados.]");
                Menu((55, "..."));
                break;

            case 55:
                Display("", "[Un par de guardias están sentados en una caja de madera, riendo de algo que uno dibujó en la tierra con un palo.]");
                Menu((56, "..."));
                break;

            case 56:
                Display("Gabriel (pensando)", "Así se custodia la justicia en México… con sueño, calor y aburrimiento.");
                Menu((57, "..."));
                break;

            case 57:
                Display("Gabriel", "Buen día, caballeros. Vengo de parte de *El Norte*. Estoy haciendo un reportaje sobre las condiciones en las prisiones del país. Me interesa hablar con uno de los detenidos recientes.");
                Menu((58, "..."));
                break;

            case 58:
                Display("Guardia 1", "¿Y por qué un periódico va a querer saber de estos muertos de hambre?");
                Menu(
                    (59, "Porque los muertos de hambre también votan."),
                    (60, "Porque contar sus historias es lo único que me queda."),
                    (61, "Porque si nadie los ve, los matan sin que nadie se entere.")
                );
                break;

            case 59:
                Display("Gabriel", "Porque los muertos de hambre también votan.");
                Menu((62, "..."));
                break;

            case 60:
                Display("Gabriel", "Porque contar sus historias es lo único que me queda.");
                Menu((62, "..."));
                break;

            case 61:
                Display("Gabriel", "Porque si nadie los ve, los matan sin que nadie se entere.");
                Menu((62, "..."));
                break;

            case 62:
                Display("Guardia 2", "Está bien, está bien… Pero nada de grabar ni escribir nombres.");
                Menu((63, "..."));
                break;

            case 63:
                Display("Guardia 2", "Pásele, nomás no tarde, que aquí los gritos bajan la moral.");
                Menu((64, "..."));
                break;

            case 64:
                Display("Gabriel (pensando)", "Típico: no les importa lo que hagas, mientras no pongas nombres. No hay nada que aterre más que ser señalado.");
                Menu((65, "..."));
                break;

            case 65:
                Display("", "[El aire en la celda está viciado, las paredes mohosas y las rejas suenan con cada paso que da Gabriel.]");
                Menu((66, "..."));
                break;

            case 66:
                Display("", "[Un pasillo largo, poco iluminado, con celdas que apenas permiten el paso de luz. En una de ellas, un joven está sentado en el suelo, encogido, con la mirada fija en el suelo. Gabriel se acerca y observa.]");
                Menu((67, "..."));
                break;

            case 67:
                Display("Gabriel (pensando)", "Un chico demasiado joven para estar aquí. ¿Qué lo trajo hasta este infierno?");
                Menu((68, "..."));
                break;

            case 68:
                Display("", "[Gabriel se detiene frente a los barrotes.]");
                Menu((69, "..."));
                break;

            case 69:
                Display("Gabriel", "Hola, soy Gabriel, periodista. ¿Te puedo hacer unas preguntas?");
                Menu((70, "..."));
                break;

            case 70:
                Display("", "[El joven levanta la mirada lentamente. Su rostro es cansado, pero aún conserva un aire de incredulidad.]");
                Menu((71, "..."));
                break;

            case 71:
                Display("Joven", "¿De qué te sirve saber? ¿Vas a contarme lo que ya sé?");
                Menu((72, "..."));
                break;

            case 72:
                Display("Gabriel", "Solo quiero entender qué pasó.");
                Menu((73, "..."));
                break;

            case 73:
                Display("", "[El joven suspira, dejando caer los hombros.]");
                Menu((74, "..."));
                break;

            case 74:
                Display("Joven", "Yo… solo estaba buscando algo de dinero. Fui a la mina ese día, pensaba que si trabajaba un poco podría ganar lo suficiente para comprar algo de medicina para mi madre. Nada más. Pero… pues, no contaba con que se descontrolaría todo");
                Menu((500, "..."));
                break;

            case 500:
                Display("Joven", "Se quejaron y empezaron a pelear porque nos pagaron con fichas, una miseria. Yo ni siquiera estaba en la pelea, solo estaba ahí, como todos los demás. Pero, como siempre, nos metieron a todos en el mismo saco. Y aquí estoy.");
                Menu((75, "..."));
                break;

            case 75:
                Display("Gabriel (pensando)", "Solo quería ayudar a su madre. No buscaba ser héroe, ni levantarse contra nadie. Solo… sobrevivir.");
                Menu((76, "..."));
                break;

            case 76:
                Display("Gabriel", "¿Te puedo hacer otra pregunta?");
                Menu(
                    (77, "¿Te arrestaron por estar ahí?"),
                    (78, "¿Nunca pensaste en irte?"),
                    (79, "¿Cómo era la situación en la mina?")
                );
                break;

            case 77:
                Display("Gabriel", "¿Te arrestaron por estar ahí?");
                Menu((80, "..."));
                break;

            case 78:
                Display("Gabriel", "¿Nunca pensaste en irte?");
                Menu((80, "..."));
                break;

            case 79:
                Display("Gabriel", "¿Cómo era la situación en la mina?");
                Menu((80, "..."));
                break;

            case 80:
                Display("Joven", "No es que quisiera quedarme, pero… ¿qué más iba a hacer? No tenía dinero, no tenía trabajo. Vi la mina y vi una oportunidad.");
                Menu((501, "..."));
                break;

            case 501:
                Display("Joven", "Pero no tenía idea de que todo iba a explotar así. Yo ni siquiera vi bien qué pasó, solo escuché los gritos y las órdenes. Pero me arrestaron igual. ¿Por qué? No sé. A veces solo pasa.");
                Menu((81, "..."));
                break;

            case 81:
                Display("Gabriel (pensando)", "Un chaval atrapado por el hambre, la desesperación. No es diferente a tantos otros.");
                Menu((82, "..."));
                break;

            case 82:
                Display("Gabriel", "¿Cómo te llamas?");
                Menu((83, "..."));
                break;

            case 83:
                Display("Joven", "Tomás.");
                Menu((84, "..."));
                break;

            case 84:
                Display("Gabriel (pensando)", "Tomás. Un nombre más entre miles. Pero hoy, su historia se cruza con la mía.");
                Menu((85, "..."));
                break;

            case 85:
                Display("Gabriel", "No prometo nada, Tomás. Pero si logro contar tu historia, tal vez alguien se dé cuenta de lo que está pasando aquí.");
                Menu((86, "..."));
                break;

            case 86:
                Display("", "[Tomás guarda silencio. Gabriel se da media vuelta y se aleja, dejando al joven atrás en la celda. El sonido de las rejas se aleja a medida que se aleja del lugar.]");
                Menu((87, "..."));
                break;

            case 87:
                Display("", "Gabriel sale de la prisión con el rostro tenso. La luz del mediodía le pega directo a la cara y entrecierra los ojos. El sol quema, pero el aire es frío.");
                Menu((502, "..."));
                break;

            case 502:
                Display("", "Se detiene en la banqueta, saca un cigarro arrugado del bolsillo y lo enciende con una cerilla que chispea antes de lograrlo. Inhala, largo. Exhala, despacio.");
                Menu((88, "..."));
                break;

            case 88:
                Display("Gabriel (pensando)", "¿De qué sirve escribir si nadie lee? ¿De qué sirve gritar si nadie escucha?");
                Menu((89, "..."));
                break;

            case 89:
                Display("", "Se sienta en una banca de piedra frente a la cárcel. El cigarro le tiembla en los dedos. Mira su libreta, que tiene las esquinas dobladas y manchas de sudor. La hojea. Garabatos, frases incompletas, nombres de personas que probablemente ya no están vivas.");
                Menu((90, "..."));
                break;

            case 90:
                Display("Gabriel (pensando)", "Pero si me callo… entonces sí, se los traga el olvido. A Tomás. A su madre. A todos.");
                Menu((91, "..."));
                break;

            case 91:
                Display("", "Levanta la vista. Unos niños cruzan la calle corriendo, riendo. Uno de ellos lleva una bandera mal dibujada en la espalda. Lo siguen dos perros flacos. Una mujer grita su nombre desde la esquina. Gabriel se queda viendo.");
                Menu((92, "..."));
                break;

            case 92:
                Display("Gabriel (pensando)", "Todavía hay vida aquí. Incluso entre tanta basura.");
                Menu((93, "..."));
                break;

            case 93:
                Display("", "Guarda su cuaderno con lentitud. Se pone de pie, da un paso, pero se detiene. Algo en el fondo de la calle le llama la atención.");
                Menu((94, "..."));
                break;

            case 94:
                Display("", "Una fila. Larga. Desordenada, pero constante. Personas formadas frente a un edificio con ventanas altas y rejas negras. Algunos conversan en voz baja. Otros solo esperan.");
                Menu((95, "..."));
                break;

            case 95:
                Display("", "Gabriel camina hacia la esquina, sin prisa. Se apoya contra un poste de luz y observa.");
                Menu((96, "..."));
                break;

            case 96:
                Display("Gabriel (pensando)", "¿Votaciones? No lo parece. No hay banderas, ni gritos, ni promesas. Solo… gente. Como si todos supieran que no cambiará nada, pero aun así vienen.");
                Menu((97, "..."));
                break;

            case 97:
                Display("", "Ve a un joven en la fila leyendo un panfleto. Otro discute con alguien sobre candidatos, con un gesto más resignado que apasionado.");
                Menu((98, "..."));
                break;

            case 98:
                Display("Gabriel (pensando)", "Aunque sea una mentira… es una mentira que quieren creer. Tal vez no sea tan diferente a mí.");
                Menu((99, "..."));
                break;

            case 99:
                Display("Gabriel (pensando)", "Tal vez yo también pueda creer. Aunque sea hoy. Aunque me arrepienta mañana.");
                Menu((100, "..."));
                break;

            case 100:
                Display("", "Camina lentamente hacia la fila. Nadie lo detiene. Nadie lo empuja. Se forma detrás de un campesino de espalda encorvada. Mira el edificio, como si lo viera por primera vez.");
                Menu((101, "..."));
                break;

            case 101:
                Display("Gabriel (pensando)", "Vamos a ver si todavía tengo algo que decir con el voto. O si todo esto es solo otra historia más para la libreta.");
                Menu((102, "..."));
                break;

            case 102:
                Display("", "El viento sopla suave, agitando su saco polvoriento. El sonido de la ciudad le llega lejano: pasos, voces, un perro ladrando a lo lejos.\nLa fila avanza.");
                // Aquí puedes colocar Menu((103, "...")); si continúa, o cerrar la escena.
                Menu((103, "..."));
                break;

            case 103:
                FinDialogo();
                gameHandler.setprogreso(3);
                endit("03_Outro");
                break;

        }
    }

}
