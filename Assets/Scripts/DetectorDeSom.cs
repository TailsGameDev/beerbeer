using UnityEngine;

public class DetectorDeSom : MonoBehaviour
{
    private GerenciamentoDeAudio gerenciadorDeAudioDoJogador;

    [SerializeField] private bool personagemProximo = false;

    [SerializeField] private int indiceNotaCliqueEsquerdo;
    [SerializeField] private int indiceNotaCliqueDireito;
    [SerializeField] private int indiceNotaBarraEspaco;

    void Update()
    {
        if (personagemProximo && gerenciadorDeAudioDoJogador != null)
        {
            if (Input.GetMouseButtonDown(0))
            {
                gerenciadorDeAudioDoJogador.TocarNota(indiceNotaCliqueEsquerdo, this.transform.position);
            }

            if (Input.GetMouseButtonDown(1))
            {
                gerenciadorDeAudioDoJogador.TocarNota(indiceNotaCliqueDireito, this.transform.position);
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                gerenciadorDeAudioDoJogador.TocarNota(indiceNotaBarraEspaco, this.transform.position);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            personagemProximo = true;
            gerenciadorDeAudioDoJogador = collision.gameObject.GetComponent<GerenciamentoDeAudio>();

            // TODO: Bring logs back if needed
            // if (gerenciadorDeAudioDoJogador == null)
            // {
            //     Debug.LogError("O Player n�o possui o script 'GerenciamentoDeAudio' anexado!");
            // }
            // else
            // {
            //     Debug.Log("Player entrou na �rea de detec��o do t�mulo '" + this.gameObject.name + "'!");
            // }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            personagemProximo = false;
            gerenciadorDeAudioDoJogador = null;
            // TODO: Bring logs back if needed
            // Debug.Log("Player saiu da �rea de detec��o do t�mulo '" + this.gameObject.name + "'!");
        }
    }
}
