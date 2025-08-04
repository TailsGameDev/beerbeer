// TODO: Trazer novamente se voltarem as NotasMusicais

// using UnityEngine;
// using TMPro; // Importa o namespace do TextMeshPro
//
// public class NotasMusicais : MonoBehaviour
// {
//     [SerializeField] private float velocidadeDeSubida = 2f;
//     [SerializeField] private float alturaDoArco = 1.5f;
//     [SerializeField] private float duracao = 1.5f;
//
//     private float tempoDecorrido;
//     private Vector3 posicaoInicial;
//     private float alturaAtual;
//     private TextMeshPro textoDaNota;
//
//     void Awake()
//     {
//         Debug.Log("O script NotasMusicais iniciou.");
//
//         textoDaNota = GetComponent<TextMeshPro>();
//         if (textoDaNota == null)
//         {
//             Debug.LogError("O script NotasMusicais precisa de um componente TextMeshPro no mesmo objeto!");
//         }
//         else
//         {
//             Debug.Log("Componente TextMeshPro encontrado!");
//
//         }
//
//         posicaoInicial = transform.position;
//     }
//
//     void Update()
//     {
//         tempoDecorrido += Time.deltaTime;
//         float porcentagem = tempoDecorrido / duracao;
//
//         if (porcentagem >= 1f)
//         {
//             Destroy(gameObject);
//             return;
//         }
//
//         float novaPosicaoY = posicaoInicial.y + (velocidadeDeSubida * tempoDecorrido);
//         alturaAtual = alturaDoArco * (1f - Mathf.Pow(2f * porcentagem - 1f, 2f));
//
//         transform.position = new Vector3(posicaoInicial.x, novaPosicaoY, transform.position.z) + (Vector3.up * alturaAtual);
//     }
//
//     public void DefinirNota(string nota)
//     {
//         if (textoDaNota != null)
//         {
//             textoDaNota.text = nota;
//         }
//     }
// }