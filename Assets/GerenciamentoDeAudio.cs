using UnityEngine;

public class GerenciamentoDeAudio : MonoBehaviour
{
    private AudioSource audioSource;

    [SerializeField] private AudioClip[] notasMusicais;
    [SerializeField] private string[] nomesDasNotas;

    [SerializeField] private GameObject notaVisualPrefab;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            // Debug.Log("o script do gerenciamento de audio precisa de um audioSource");
        }
    }

    public void TocarNota(int indiceDaNota, Vector3 posicaoDoTumulo)
    {

        // Debug.Log("M�todo TocarNota chamado. �ndice: " + indiceDaNota);

        if (indiceDaNota >= 0 && indiceDaNota < notasMusicais.Length)
        {
            AudioClip clipParaTocar = notasMusicais[indiceDaNota];

            GameObject tempAudioObject = new GameObject("Audio_" + clipParaTocar.name);
            AudioSource audioSource = tempAudioObject.AddComponent<AudioSource>();
            
            // TODO: Remover caso queira o som novamente
            audioSource.volume = 0.0f;
            
            audioSource.clip = clipParaTocar;
            audioSource.playOnAwake = false;
            audioSource.Play();
            Destroy(tempAudioObject, clipParaTocar.length);

            if (notaVisualPrefab != null && indiceDaNota < nomesDasNotas.Length)
            {
                Vector3 posicaoVisual = new Vector3(posicaoDoTumulo.x, posicaoDoTumulo.y, -1f);

                GameObject notaVisual = Instantiate(notaVisualPrefab, posicaoDoTumulo, Quaternion.identity);
                // Debug.Log("Instanciando a nota visual '" + nomesDasNotas[indiceDaNota] + "' na posi��o " + posicaoDoTumulo);
                
                // TODO: Trazer novamente se voltarem as NotasMusicais
                // NotasMusicais scriptDaNota = notaVisual.GetComponent<NotasMusicais>();
                // if (scriptDaNota != null)
                // {
                //     scriptDaNota.DefinirNota(nomesDasNotas[indiceDaNota]);
                // }
                // else
                // {
                //     Debug.LogError("O objeto notaVisualPrefab n�o tem o script 'NotasMusicais' anexado!");
                // }
            }
        }
        else
        {
            // Debug.LogWarning("�ndice de nota inv�lido.");
        }
    }
}