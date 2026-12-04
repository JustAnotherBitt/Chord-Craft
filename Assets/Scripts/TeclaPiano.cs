using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TeclaPiano : MonoBehaviour
{
    [Header("Configuração da Nota")]
    public string nomeNota;
    public bool estaSelecionada = false;
    public bool modoLivre = false; // Quando ativo, a tecla só pisca ao tocar

    [Header("Cores Visuais")]
    public Color corNormal = Color.white;
    public Color corSelecionada = new Color(0.25f, 0.75f, 1f);

    private Image imagemBotao;
    private Button botao;
    private AudioSource audioSource;

    void Awake()
    {
        imagemBotao = GetComponent<Image>();
        botao = GetComponent<Button>();
        audioSource = GetComponent<AudioSource>();

        if (botao != null)
        {
            botao.onClick.AddListener(AlternarTecla);
        }
    }

    public void AlternarTecla()
    {
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.PlayOneShot(audioSource.clip);
        }

        if (modoLivre)
        {
            // No modo livre, não fica pintada: apenas pisca a cor por 0.2s
            StopAllCoroutines();
            StartCoroutine(PiscarTecla());
        }
        else
        {
            // Durante o desafio, alterna seleção normalmente
            estaSelecionada = !estaSelecionada;
            AtualizarVisual();
        }
    }

    IEnumerator PiscarTecla()
    {
        if (imagemBotao != null) imagemBotao.color = corSelecionada;
        yield return new WaitForSeconds(0.2f);
        if (imagemBotao != null) imagemBotao.color = corNormal;
    }

    public void TocarSomTecla()
    {
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.PlayOneShot(audioSource.clip);
        }
    }

    public void ResetarTecla()
    {
        estaSelecionada = false;
        AtualizarVisual();
    }

    void AtualizarVisual()
    {
        if (imagemBotao != null)
        {
            imagemBotao.color = estaSelecionada ? corSelecionada : corNormal;
        }
    }
}