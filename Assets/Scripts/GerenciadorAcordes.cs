using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class CardAcorde
{
    public string nomeAcorde;
    public List<string> notasBaseCorretas;
    [TextArea(2, 3)]
    public string dica;
}

public class GerenciadorAcordes : MonoBehaviour
{
    [Header("Lista de Desafios")]
    public List<CardAcorde> cards;
    private int indiceAtual = 0;
    private int errosNoCard = 0;
    private int pontuacao = 0;

    [Header("Referências da Cena")]
    public TeclaPiano[] todasAsTeclas;
    public GameObject cardAcordeObjeto;   // Arraste o CardAcorde normal aqui
    public GameObject cardFimDeJogo;      // Arraste o novo CardFimDeJogo aqui
    public TextMeshProUGUI textoCardAcorde;
    public TextMeshProUGUI textoFimDeJogo; // Arraste o Texto (TMP) de dentro do CardFimDeJogo aqui
    public TextMeshProUGUI textoFeedback;
    public TextMeshProUGUI textoPontuacao;

    [Header("Tamanhos do Bloco do Card")]
    public Vector2 tamanhoCardNormal = new Vector2(50f, 50f);
    public Vector2 tamanhoCardFimDeJogo = new Vector2(260f, 50f);

    [Header("Telas de Interface (Painéis)")]
    public GameObject painelMenu;
    public GameObject painelPausa;
    public GameObject painelComoJogar;
    public GameObject botaoVerificar;
    public GameObject textoPianoLiberado;

    [Header("Áudios de Feedback")]
    public AudioClip somAcerto;
    public AudioClip somErro;
    public AudioClip somBotao;
    public AudioClip musicaMenu;
    [Range(0f, 1f)]
    public float volumeMusica = 0.4f; // Controle deslizante no Inspector

    private AudioSource canalAudio;
    private AudioSource canalMusica;

    void Awake()
    {
        canalAudio = GetComponent<AudioSource>();
        if (canalAudio == null)
            canalAudio = gameObject.AddComponent<AudioSource>();

        canalAudio.playOnAwake = false;
        canalAudio.spatialBlend = 0f;

        // Segundo canal exclusivo para a música de fundo em loop
        canalMusica = gameObject.AddComponent<AudioSource>();
        canalMusica.playOnAwake = false;
        canalMusica.spatialBlend = 0f;
        canalMusica.loop = true;
        canalMusica.clip = musicaMenu;
    }

    void Start()
    {
        if (painelMenu != null) painelMenu.SetActive(true);
        if (painelPausa != null) painelPausa.SetActive(false);
        if (painelComoJogar != null) painelComoJogar.SetActive(false);
        if (textoPianoLiberado != null) textoPianoLiberado.SetActive(false);

        if (musicaMenu != null && canalMusica != null)
        {
            canalMusica.clip = musicaMenu;
            canalMusica.volume = volumeMusica;
            canalMusica.Play(); // Começa do zero apenas na primeira vez que o jogo abre
        }
    }

    void TocarMusicaMenu()
    {
        if (canalMusica != null && musicaMenu != null && !canalMusica.isPlaying)
        {
            canalMusica.volume = volumeMusica;
            canalMusica.UnPause(); // Continua exatamente de onde parou
        }
    }

    void PararMusicaMenu()
    {
        if (canalMusica != null && canalMusica.isPlaying)
        {
            canalMusica.Pause(); // Pausa guardando a posição atual da música
        }
    }

    public void TocarSomBotao()
    {
        if (somBotao != null && canalAudio != null)
            canalAudio.PlayOneShot(somBotao);
    }

    public void AbrirComoJogar()
    {
        if (painelComoJogar != null) painelComoJogar.SetActive(true);
    }

    public void FecharComoJogar()
    {
        if (painelComoJogar != null) painelComoJogar.SetActive(false);
    }

    public void IniciarJogo()
    {
        pontuacao = 0;
        indiceAtual = 0;
        AtualizarTextoPontuacao();

        if (cardAcordeObjeto != null) cardAcordeObjeto.SetActive(true);
        if (cardFimDeJogo != null) cardFimDeJogo.SetActive(false);
        DefinirModoLivrePiano(false);

        if (painelMenu != null) painelMenu.SetActive(false);
        if (painelComoJogar != null) painelComoJogar.SetActive(false);
        if (botaoVerificar != null) botaoVerificar.SetActive(true);
        if (textoPianoLiberado != null) textoPianoLiberado.SetActive(false);

        EmbaralharCards();
        CarregarCard();
        PararMusicaMenu();
    }

    public void PausarJogo()
    {
        if (painelPausa != null) painelPausa.SetActive(true);
        TocarMusicaMenu();
    }

    public void ContinuarJogo()
    {
        if (painelPausa != null) painelPausa.SetActive(false);
        PararMusicaMenu();
    }

    public void SairDoJogo()
    {
        if (painelPausa != null) painelPausa.SetActive(false);
        PararMusicaMenu();
        if (painelMenu != null) painelMenu.SetActive(true);
        TocarMusicaMenu();

        if (cardAcordeObjeto != null) cardAcordeObjeto.SetActive(true);
        if (cardFimDeJogo != null) cardFimDeJogo.SetActive(false);
        if (textoPianoLiberado != null) textoPianoLiberado.SetActive(false);
        DefinirModoLivrePiano(false);
        ResetarPiano();

        Application.Quit();
    }

    void DefinirModoLivrePiano(bool ativo)
    {
        foreach (var tecla in todasAsTeclas)
        {
            if (tecla != null)
                tecla.modoLivre = ativo;
        }
    }

    void AtualizarTextoPontuacao()
    {
        if (textoPontuacao != null)
            textoPontuacao.text = "Pontos: " + pontuacao;
    }

    void EmbaralharCards()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            CardAcorde temp = cards[i];
            int randomIndex = Random.Range(i, cards.Count);
            cards[i] = cards[randomIndex];
            cards[randomIndex] = temp;
        }
    }

    public void CarregarCard()
    {
        if (indiceAtual >= cards.Count)
        {
            if (cardAcordeObjeto != null) cardAcordeObjeto.SetActive(false);
            if (cardFimDeJogo != null) cardFimDeJogo.SetActive(true);
            if (textoFimDeJogo != null) textoFimDeJogo.text = "Fim de Jogo!";

            textoFeedback.text = $"Você concluiu todos os cards! Pontuação final: {pontuacao} de {cards.Count}.";
            if (botaoVerificar != null) botaoVerificar.SetActive(false);
            if (textoPianoLiberado != null) textoPianoLiberado.SetActive(true);

            ResetarPiano();
            DefinirModoLivrePiano(true);
            return;
        }

        errosNoCard = 0;
        ResetarPiano();
        textoCardAcorde.text = cards[indiceAtual].nomeAcorde;
        textoFeedback.text = "Monte o acorde nas teclas e clique em Verificar.";
    }

    public void ResetarPiano()
    {
        foreach (var tecla in todasAsTeclas)
        {
            if (tecla != null)
                tecla.ResetarTecla();
        }
    }

    string ObterNotaPura(string notaComOitava)
    {
        if (string.IsNullOrWhiteSpace(notaComOitava)) return "";

        string notaLimpa = notaComOitava.ToUpper().Trim();
        if (notaLimpa.Length > 1 && char.IsDigit(notaLimpa[notaLimpa.Length - 1]))
        {
            notaLimpa = notaLimpa.Substring(0, notaLimpa.Length - 1);
        }

        switch (notaLimpa)
        {
            case "DB": return "C#";
            case "EB": return "D#";
            case "GB": return "F#";
            case "AB": return "G#";
            case "BB": return "A#";
            case "CB": return "B";
            case "FB": return "E";
            case "E#": return "F";
            case "B#": return "C";
            // Dobrados bemóis e sustenidos comuns em teoria
            case "EBB": return "D";
            case "BBB": return "A";
            case "ABB": return "G";
            case "DBB": return "C";
            case "GBB": return "F";
            case "F##": return "G";
            case "C##": return "D";
            case "G##": return "A";
            default: return notaLimpa;
        }
    }

    public void VerificarAcorde()
    {
        if (indiceAtual >= cards.Count) return;

        CardAcorde cardAtual = cards[indiceAtual];
        List<string> notasSelecionadasPuras = new List<string>();

        foreach (var tecla in todasAsTeclas)
        {
            if (tecla.estaSelecionada)
            {
                notasSelecionadasPuras.Add(ObterNotaPura(tecla.nomeNota));
            }
        }

        List<string> corretasPuras = new List<string>();
        foreach (string n in cardAtual.notasBaseCorretas)
        {
            corretasPuras.Add(ObterNotaPura(n));
        }

        bool acertou = (notasSelecionadasPuras.Count == corretasPuras.Count);

        if (acertou)
        {
            foreach (string nota in corretasPuras)
            {
                if (!notasSelecionadasPuras.Contains(nota))
                {
                    acertou = false;
                    break;
                }
            }
        }

        if (acertou)
        {
            pontuacao++;
            AtualizarTextoPontuacao();

            textoFeedback.text = "Excelente! Acorde formado corretamente (+1 ponto).";
            indiceAtual++;

            StartCoroutine(SequenciaAcerto());
        }
        else
        {
            errosNoCard++;

            if (errosNoCard == 1)
            {
                textoFeedback.text = "Ops! Acorde incorreto. Tente novamente.";
                if (somErro != null && canalAudio != null) canalAudio.PlayOneShot(somErro);
                ResetarPiano();
            }
            else if (errosNoCard == 2)
            {
                textoFeedback.text = "Última chance! Dica: " + cardAtual.dica;
                if (somErro != null && canalAudio != null) canalAudio.PlayOneShot(somErro);
                ResetarPiano();
            }
            else
            {
                textoFeedback.text = "Suas chances acabaram! Próximo acorde...";
                if (somErro != null && canalAudio != null) canalAudio.PlayOneShot(somErro);
                ResetarPiano();
                indiceAtual++;
                Invoke("CarregarCard", 1.8f);
            }
        }

        foreach (var tecla in todasAsTeclas)
        {
            if (tecla != null && tecla.estaSelecionada)
            {
                notasSelecionadasPuras.Add(ObterNotaPura(tecla.nomeNota));
            }
        }
    }

    IEnumerator SequenciaAcerto()
    {
        foreach (var tecla in todasAsTeclas)
        {
            if (tecla != null && tecla.estaSelecionada)
            {
                tecla.TocarSomTecla();
            }
        }

        yield return new WaitForSeconds(1.2f);

        if (somAcerto != null && canalAudio != null)
        {
            canalAudio.PlayOneShot(somAcerto);
        }

        yield return new WaitForSeconds(0.9f);

        CarregarCard();
    }
}