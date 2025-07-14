using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;
using System;

public class IntroCap1 : MonoBehaviour
{
    [SerializeField] GameObject BG;
    [SerializeField] GameObject Madero;
    [SerializeField] GameObject Revolucionarios;
    [SerializeField] GameObject Federales;
    [SerializeField] GameObject[] unrest;

    [SerializeField] Image Fadepanel;
    [SerializeField] Image Whitepanel;

    [SerializeField] Image Static1;
    [SerializeField] Image Static2;
    [SerializeField] Image Static3;

    [SerializeField] TMP_Text Texto;

    [SerializeField] GameHandler GameHandler;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Animacion();
    }

    void Animacion()
    {
        Sequence seq = DOTween.Sequence();
        seq.AppendCallback(() =>
        {
            Introanimation();
        });
        seq.AppendInterval(5f);
        seq.AppendCallback(() =>
        {
            Madero.SetActive(true);
        });
        seq.Append(Madero.transform.DOScale(new Vector3(.25f, .25f, .25f), 2f));
        seq.Join(Madero.transform.DORotate(new Vector3(0, 0, 5), 2f));
        seq.Join(Madero.GetComponent<RectTransform>().DOAnchorPos(new Vector2(-200f, 90f), 2f));
        seq.AppendInterval(5f);
        seq.AppendCallback(() =>
        {
            
            float index = 1f;
            foreach (GameObject image in unrest)
            {
                Sequence unrestseq = DOTween.Sequence();
                unrestseq.AppendInterval(index);
                unrestseq.Append(image.GetComponent<Image>().DOFade(1f, 1f));
                unrestseq.Join(image.transform.DOScale(new Vector2(1.1f,1.1f), 1f));
                index += .5f;
            }
        });
        seq.Append(Madero.GetComponent<Image>().DOFade(0f, 1f));
        seq.AppendInterval(5f);
        seq.AppendCallback(() =>
        {
            foreach (GameObject image in unrest)
            {
                image.GetComponent<Image>().DOFade(0f, 1f);
            }
        });
        seq.AppendCallback(() =>
        {
            Federales.SetActive(true);
        });
        seq.Append(Federales.transform.DOScale(new Vector3(.5f, .5f, .5f), 2f));
        seq.Join(Federales.transform.DORotate(new Vector3(0, 0, 5), 2f));
        seq.Join(Federales.GetComponent<RectTransform>().DOAnchorPos(new Vector2(-100f, 50f), 2f));
        seq.AppendInterval(5f);
        seq.Append(Federales.GetComponent<Image>().DOFade(0f, 1f));
        //26
        seq.Append(BG.transform.DOScale(new Vector2(5f, 5f), 1f));
        seq.Join(Whitepanel.DOFade(1f, 1f));
        seq.AppendInterval(7f);
        seq.Join(Static1.DOFade(1f, 1f));
        seq.AppendInterval(8f);
        seq.Join(Static2.DOFade(1f, 1f));
        seq.AppendInterval(8f);
        seq.Join(Static3.DOFade(1f, 1f));
        seq.AppendInterval(8f);


        seq.InsertCallback(2f,() =>
        {
            Texto.text = "20 de noviembre de 1910";
        });
        seq.InsertCallback(5f, () =>
        {
            Texto.text = "Tras mas de tres décadas de opresión, Francisco I. Madero llama al pueblo a levantarse en armas contra la dictadura de Porfirio Díaz";
        });
        seq.InsertCallback(13f, () =>
        {
            Texto.text = "Campesinos, obreros, jóvenes y veteranos atendieron ese llamado, soñando con justicia, libertad y un nuevo comienzo";
        });
        seq.InsertCallback(18f, () =>
        {
            Texto.text = "El gobierno respondió con dureza. Tropas federales se movilizaron por todo el país, sofocando rebeliones";
        });
        seq.InsertCallback(26f, () =>
        {
            Texto.text = "Entre ellos estaba Julián, hijo mayor de una familia humilde. Dejó atrás a su madre y a su hermano menor, Tomás, con la promesa de volver pronto";
        });
        seq.InsertCallback(34f, () =>
        {
            Texto.text = "Pero los días se volvieron semanas. Y la guerra que no entiende de promesas, lo hizo tardar más de lo esperado";
        });
        seq.InsertCallback(42f, () =>
        {
            Texto.text = "Pronto, la enfermedad y el hambre se instalaron en casa... y Tomás, aún un niño, tuvo que encontrar su propio camino en un país que comenzaba a arder";
        });

        seq.InsertCallback(58f, () =>
        {
            fin();
        });

        seq.OnComplete(() => {
            Debug.Log("La secuencia duró: " + seq.Duration() + " segundos");
        });
    }

    void Introanimation()
    {
        Fadepanel.DOFade(0f, 2f);
        BG.transform.DORotate(new Vector3(0, 0, 10), 26f);
        BG.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 26f);
    }

    public void fin()
    {
        DOTween.KillAll();
        GameHandler.CargarEscena("01_Prologo");
    }
}
