using UnityEngine;

public class Juarez : GuionBase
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
            case 0:
                FinDialogo();
                break;

            case 1:
                Display("Santos", "¿Nombre y propósito?");
                Menu(
                    (2, "Soldado Julián Morales. Refuerzos... Traigo la orden firmada.")
                );
                break;

            case 2:
                Display("Santos", "...Disculpe, mi cabo. Pase. Dios nos agarre confesados.");
                Menu(
                    (3, "¿Qué está pasando aquí?"),
                    (4, "[Seguir sin decir nada]")
                );
                break;

            case 3:
                // Este diálogo solo se activa si eliges preguntar (opcional: puedes marcarlo con una variable bool para evitar repetir)
                Display("Santos", "Los rebeldes han desobedecido a Madero y han atacado el día anterior. Las trincheras al este están comprometidas, muchacho.");
                Menu(
                    (4, " ... ")
                );
                break;

            case 4:
                // El jugador se pierde esa información (continúa directamente al cuartel)
                FinDialogo();
                SubEscena(1);
                break;

            case 5:
                Display("Almaraz", "No hay tiempo para presentaciones. Los rebeldes presionan por el este. Te toca reforzar la segunda trinchera. Te asigno a Esteban y a “El Mudo”. No me hagas repetirlo.");
                Menu(
                    (6, "¿Con quién, mi capitán? ¿Está seguro?"),
                    (7, "[Asentir en silencio]")
                );
                break;

            case 6:
                Display("Almaraz", "¿Quieres morir aquí discutiendo o peleando? ¡Fuera!");
                Menu(
                    (7, " ... ")
                );
                break;

            case 7:
                SubEscena(2);
                Display("", "[Julián sale del cuartel rumbo a la segunda trinchera, entre el polvo y el eco de disparos lejanos.]");
                Menu(
                    (8, " ... ")
                );
                break;

            case 8:
                Display("", "[Las calles están en ruinas. Civiles asoman desde ventanas rotas. Escombros y casquillos vacíos crujen bajo sus botas. La escuadra avanza en silencio.]");
                Menu(
                    (9, " ... ")
                );
                break;

            case 9:
                Display("", "[Esteban arrastra los pies. El 'Mudo' camina con la mirada perdida. Beto observa todo con los ojos muy abiertos.]");
                Menu(
                    (10, " ... ")
                );
                break;

            case 10:
                Display("", "[Mariano y Chato se integran más atrás. Mariano, alto y curtido; Chato, flaco y persignándose una y otra vez.]");
                Menu(
                    (11, " ... ")
                );
                break;

            case 11:
                Display("Mariano", "¿Primera vez en el frente? No te preocupes... a todos nos tiemblan las piernas al principio.");
                Menu(
                    (12, "Si, primera vez")
                );
                break;

            case 12:
                Display("Chato", "Santa María, madre de Dios, ruega por nosotros, pecadores...");
                Menu(
                    (13, " ... ")
                );
                break;

            case 13:
                Display("Esteban", "Muchachos jóvenes... no aguantan ni un balazo. Esto no es guerra, es matadero. Ese Villa no se anda con juegos.");
                Menu(
                    (14, " ... ")
                );
                break;

            case 14:
                SubEscena(3);
                Display("", "[La trinchera es una zanja mal hecha, con sacos rotos y sangre seca en el suelo. Hombres sucios y demacrados ocupan posiciones.]");
                Menu(
                    (15, " ... ")
                );
                break;

            case 15:
                Display("", "[Apenas llegas, te lanzas al suelo. El aire está cargado de pólvora y ansiedad. Las ametralladoras federales mastican el aire a lo lejos.]");
                Menu(
                    (16, " ... ")
                );
                break;

            case 16:
                Display("Teniente", "¡Cubran el flanco izquierdo! ¡No dejen pasar a esos perros!");
                Menu(
                    (17, " ... ")
                );
                break;

            case 17:
                Display("", "[Beto, tirado a tu lado, tiembla. No puede ni levantar su rifle.]");
                Menu(
                    (18, "¡Levanta eso o te mueres aquí mismo!")
                );
                break;

            case 18:
                Display("", "[Beto solloza, apuntando temblorosamente hacia la nada.]");
                Menu(
                    (21, "¡Dispara, maldita sea!"),
                    (21, "...Quédate abajo, sólo vive.")
                );
                break;

            case 21:
                Display("", "[Chato sigue rezando entre dientes. El aire huele a metal y miedo. Las primeras balas vuelan sobre sus cabezas.]");
                Menu(
                    (22, "Rezar con Chato."),
                    (23, "[Quedarse callado, vigilando el frente.]")
                );
                break;

            case 22:
                Display("", "[Te unes al rezo. Tal vez no ayude mucho, pero da algo de consuelo entre el caos.]");
                // Aquí puedes sumar moral al grupo.
                Menu(
                    (24, " ... ")
                );
                break;

            case 23:
                Display("", "[Te mantienes callado, mirando al frente. Cada segundo parece eterno.]");
                // Aquí se mantiene la tensión y el enfoque militar.
                Menu(
                    (24, " ... ")
                );
                break;

            case 24:
                SubEscena(4);
                Display("", "[Entre la niebla de pólvora y los gritos, ves una figura montada a lo lejos. Es Pancho Villa, dando órdenes como una sombra sobre su caballo.]");
                Menu(
                    (25, " ... ")
                );
                break;

            case 25:
                SubEscena(5);
                Display("", "[Un cañonazo revienta cerca de la trinchera. Esteban cae con un balazo en el pecho, jadeando.]");
                Menu(
                    (26, " ... ")
                );
                break;

            case 26:
                Display("Esteban", "No... no me dejes aquí...");
                Menu(
                    (27, "¡Aguanta! Voy por ti."),
                    (28, "[Cubrir la línea.]")
                );
                break;

            case 27:
                logros.increaseHeroico();
                Display("", "[Sales de la trinchera. Cada paso se siente como una sentencia de muerte. El fuego enemigo ruge a tu alrededor.]");
                // Aquí puedes lanzar una secuencia tipo minijuego o simplemente
                Menu(
                    (29, " ... "));
                break;

            case 28:
                Display("", "[Te quedas cubriendo la línea. Ves cómo la sangre de Esteban se mezcla con el lodo.]");
                Menu(
                    (29, " ... ")
                );
                break;

            case 29:
                Display("Beto", "¡Nos rodean! ¡Nos rodean!");
                Menu(
                    (30, " ... ")
                );
                break;

            case 30:
                Display("", "[El 'Mudo' recibe un balazo en el hombro pero sigue disparando con la otra mano. Nadie retrocede. Todos saben que esto apenas empieza.]");
                Menu(
                    (31, " ... ")
                );
                break;

            case 31:
                SubEscena(6);
                Display("", "[Al final de la tarde. El humo se disipa un poco. El sol cae rojo sobre ruinas y cuerpos. A lo lejos se escucha el llanto de algún sobreviviente.]");
                Menu(
                    (32, " ... ")
                );
                break;

            case 32:
                Display("", "[Los pocos soldados que quedan se reúnen tras una barricada improvisada. Julián está exhausto. Su uniforme es ya sólo trapos sucios y ensangrentados.]");
                Menu(
                    (33, " ... ")
                );
                break;

            case 33:
                Display("Mariano", "Hoy sí nos llevó el diablo, compadre... ¿Viste a Villa? Parecía un demonio sobre su caballo...");
                Menu(
                    (34, " ... ")
                );
                break;

            case 34:
                Display("Chato", "Dios nos dio un respiro. Pero... ¿por cuánto tiempo?");
                Menu(
                    (35, " ... ")
                );
                break;

            case 35:
                Display("", "[De pronto, una mujer civil cubierta de polvo y lágrimas aparece corriendo entre los escombros.]");
                Menu(
                    (36, " ... ")
                );
                break;

            case 36:
                Display("Mujer", "¡Mi esposo! ¡Era cocinero del batallón! ¡No lo encuentro! ¡Ayúdenme, por favor!");
                Menu(
                    (37, " ... ")
                );
                break;

            case 37:
                Display("Mujer", "¡Te lo ruego! ¡Se llama Ernesto! ¡Debió estar aquí!");
                Menu(
                    (38, "[Ayudarla a buscarlo entre los cuerpos.]"),
                    (44, "No podemos arriesgarnos. Por favor, escóndase.")
                );
                break;

            // Opción A: Ayudar a la mujer
            case 38:
                logros.increaseHeroico();
                Display("", "[Tú y Mariano caminan entre cuerpos amontonados. El zumbido de las moscas es constante. El hedor es insoportable.]");
                Menu(
                    (39, " ... ")
                );
                break;

            case 39:
                Display("Mariano", "Si no es por las balas, va a ser por las enfermedades que nos maten...");
                Menu(
                    (40, " ... ")
                );
                break;

            case 40:
                Display("", "[Encuentran al cocinero debajo de un cadáver. Está herido, pero respira.]");
                Menu(
                    (41, " ... ")
                );
                break;

            case 41:
                Display("Mujer", "¡No, mi amor, sigues vivo!");
                Menu(
                    (42, " ... ")
                );
                break;

            case 42:
                Display("Mariano", "El amor existe, compadre... hasta en el infierno.");
                Menu(
                    (47, " ... ")
                );
                break;

            case 43:
                // Continuar historia...
                break;

            // Opción B: No ayudar a la mujer
            case 44:
                Display("Mujer", "¡Maldito cobarde! ¡Ojalá te mueras tú también!");
                Menu(
                    (45, " ... ")
                );
                break;

            case 45:
                Display("", "[La mujer corre hacia los escombros sola, sollozando. Algunos soldados bajan la mirada.]");
                Menu(
                    (47, " ... ")
                );
                break;

            case 46:
                // Continuar historia...
                break;

            case 47:
                SubEscena(7);
                Display("", "[Anochecer. La trinchera se ilumina apenas con hogueras lejanas. Algunos soldados cantan bajito para ahuyentar el miedo.]");
                Menu((48, "..."));
                break;

            case 48:
                Display("", "[Un mensajero llega galopando, desciende y entrega una carta sellada al Capitán Almaraz.]");
                Menu((49, "..."));
                break;

            case 49:
                Display("", "[El Capitán reúne a los oficiales y sargentos, entre ellos a Julián.]");
                Menu((50, "..."));
                break;

            case 50:
                Display("Almaraz", "Orden de Navarro: \"No se rendirán bajo ninguna circunstancia. Resistirán hasta el último hombre.\"");
                Menu((51, "..."));
                break;

            case 51:
                Display("Mariano", "(en voz baja) Viejo testarudo... nos va a enterrar aquí.");
                Menu((52, "..."));
                break;

            case 52:
                Display("", "[Después, Almaraz llama aparte a Julián, en voz baja.]");
                Menu((53, "..."));
                break;

            case 53:
                Display("Almaraz", "Escúchame bien, hijo.");
                Menu((54, "..."));
                break;

            case 54:
                Display("", "[Lo mira con seriedad.]");
                Menu((55, "..."));
                break;

            case 55:
                Display("Almaraz", "Esto ya está perdido. Mañana no habrá ni trincheras, ni federales, ni gloria.");
                Menu((56, "..."));
                break;

            case 56:
                Display("Almaraz", "Si mañana sobrevives... no seas héroe. Sobrevive, ¿me entiendes? Tú decides.");
                Menu(
                    (57, "Seguiré las órdenes de Navarro hasta el final."),
                    (60, "Si todo falla, intentaré escapar.")
                );
                break;

            // Opción A: Ser heroico
            case 57:
                Display("Julián", "Seguiré en la línea, cueste lo que cueste.");
                Menu((58, "..."));
                break;

            case 58:
                Display("", "[Julián siente un peso en el pecho. Sabe que puede ser su última noche.]");
                Menu((63, "..."));
                break;

            case 59:
                // Continuación para opción heroica
                break;

            // Opción B: Buscar sobrevivir
            case 60:
                Display("Julián", "...Si veo que todo se viene abajo, buscaré una salida.");
                Menu((61, "..."));
                break;

            case 61:
                Display("", "[Almaraz lo mira en silencio, luego asiente con cansancio.]");
                Menu((63, "..."));
                break;

            case 62:
                // Continuación para opción de escapar
                break;

            case 63:
                SubEscena(8);
                Display("", "[Amanecer del 10 de mayo. Explosiones, humo denso. Gritos desgarradores. La ciudad tiembla bajo los cañones revolucionarios.]");
                Menu((64, "..."));
                break;

            case 64:
                Display("", "[La ofensiva de Villa es brutal. Los techos se vienen abajo, los muros tiemblan, las trincheras se llenan de polvo y terror.]");
                Menu((65, "..."));
                break;

            case 65:
                Display("Mariano", "¡Nos flanquean! ¡Por el este!");
                Menu((66, "..."));
                break;

            case 66:
                Display("Chato", "¡Dios mío, protégeme! ¡Protege a mi madre!");
                Menu((67, "..."));
                break;

            case 67:
                Display("El Mudo", "...no... rendirse...");
                Menu((68, "..."));
                break;

            case 68:
                Display("", "[Julián no puede creerlo. El Mudo ha hablado. Su voz es áspera, dolorosa.]");
                Menu((69, "..."));
                break;

            case 69:
                Display("", "[En el caos, Beto corre hacia una posición mejor... pero una bala le atraviesa el cuello. Cae de inmediato.]");
                Menu((70, "..."));
                break;

            case 70:
                Display("Julián", "¡Beto! ¡No!");
                Menu(
                    (71, "Correr al cuartel improvisado con los sobrevivientes."),
                    (75, "Cubrir la retirada para ganarles tiempo.")
                );
                break;

            case 71:
                Display("", "[Julián corre con Mariano y El Mudo hacia el cuartel improvisado. Detrás de ellos, el infierno se desata.]");
                Menu((72, "..."));
                break;

            case 72:
                Display("", "[Se arrastran entre escombros, disparos y cadáveres. Llegan jadeando, cubiertos de polvo y sangre.]");
                Menu((78, "..."));
                break;

            case 73:
                Display("Mariano", "¡Cierra esa puerta, carajo!");
                Menu((74, "..."));
                break;

            case 74:
                // Salto a escena de rendición
                //currentCase = 78;
                //Next();
                break;

            case 75:
                logros.increaseHeroico();
                Display("", "[Julián se queda cubriendo la retirada. Dispara hacia las sombras, hacia los gritos. A su lado, El Mudo dispara con él.]");
                Menu((76, "..."));
                break;

            case 76:
                Display("", "[Las balas silban. Julián cae una vez, se levanta. Dispara hasta quedarse sin munición. El humo lo envuelve todo.]");
                Menu((78, "..."));
                break;

            case 77:
                // Salto a escena de rendición
                //currentCase = 78;
                //Next();
                break;

            case 78:
                SubEscena(9);
                Display("", "[A las 11:30 de la mañana, entre el estruendo de los disparos, una bandera blanca aparece sobre el cuartel.]");
                Menu((79, "..."));
                break;

            case 79:
                Display("", "[Navarro se ha rendido. La lucha termina.]");
                Menu((80, "..."));
                break;

            case 80:
                Display("", "[Julián cae de rodillas en el lodo, herido, respirando con dificultad. A su lado, El Mudo se desploma, inconsciente pero vivo.]");
                Menu((81, "..."));
                break;

            case 81:
                Display("", "[Los hombres no celebran. No hay gritos de victoria, sólo silencio. Miedo. Vergüenza.]");
                Menu((82, "..."));
                break;

            case 82:
                Display("Mariano", "Sobrevivimos, Julián... pero ¿para qué?");
                Menu((83, "..."));
                break;

            case 83:
                FinDialogo();
                gameHandler.setprogreso(2);
                endit("02_Outro");
                break;

        }
    }
}
