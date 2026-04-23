using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; 
using UnityEngine.UI; 
using UnityEngine.Networking;
using Newtonsoft.Json.Linq; 
using UnityEngine.SceneManagement;

public class QuizzManager : MonoBehaviour
{
    [Header("Paneles de la Interfaz")]
    public GameObject panelDifficulty;
    public GameObject panelQuestion;

    [Header("Textos en Pantalla")]
    public TextMeshProUGUI txtQuestion;
    public TextMeshProUGUI txtScore;

    [Header("Botones de Respuesta")]
    public Button[] answerButtons; 

    [Header("Colores de Feedback")]
    public Color colorNormal = Color.white;
    public Color colorCorrect = new Color(0.2f, 0.8f, 0.2f); // Verde
    public Color colorIncorrect = new Color(0.8f, 0.2f, 0.2f); // Rojo

    [Header("Configuración Groq (Llama 3)")]
    public string apiKey = "CLAVE_API";
    private string apiURL = "https://api.groq.com/openai/v1/chat/completions"; 

    [Header("Botones y Candados")]
    public Button btnMedium;
    public GameObject lockIconMedium;
  
    public Button btnHard;
    public GameObject lockIconHard;

    // --- VARIABLES INTERNAS ---
    private int currentScore = 0;
    private int questionsAnswered = 0;
    private int maxQuestionsPerLevel = 10; 
    private int currentCorrectAnswerIndex = -1;
    private float timeElapsed = 0f;
    private bool isTimerRunning = false;
    private string currentDifficulty = "";

    void Start()
    {
        panelQuestion.SetActive(false);
        panelDifficulty.SetActive(true);
        CheckUnlocks();
    }

    void Update()
    {
        if (isTimerRunning) timeElapsed += Time.deltaTime;
    }

    private void CheckUnlocks()
    {
        // Comprobamos el nivel Medio
        int easyCleared = PlayerPrefs.GetInt("EasyCleared", 0);
        bool isMediumUnlocked = easyCleared >= 1;
        btnMedium.interactable = isMediumUnlocked;
        if (lockIconMedium != null) lockIconMedium.SetActive(!isMediumUnlocked);

        // NUEVO: Comprobamos el nivel Difícil
        int mediumCleared = PlayerPrefs.GetInt("MediumCleared", 0);
        bool isHardUnlocked = mediumCleared >= 1;
        if (btnHard != null) btnHard.interactable = isHardUnlocked;
        if (lockIconHard != null) lockIconHard.SetActive(!isHardUnlocked);
    }

    public void StartLevel(string difficultyLevel)
    {
        currentDifficulty = difficultyLevel;
        currentScore = 0;
        questionsAnswered = 0;
        timeElapsed = 0f; 
        
        panelDifficulty.SetActive(false);
        panelQuestion.SetActive(true);
        isTimerRunning = true;

        UpdateScoreUI();
        StartCoroutine(GetQuestionFromGroq());
    }

    private IEnumerator GetQuestionFromGroq()
    {
        txtQuestion.text = "Consultando a las estrellas a velocidad luz...";
        
        foreach (var btn in answerButtons) 
        {
            btn.interactable = false;
            btn.GetComponent<Image>().color = colorNormal;
        }

        string[] subtemas = { "planetas", "galaxias", "astronautas famosos", "el Sol", "la Luna", "misiones espaciales", "cometas y asteroides", "Agujeros negros" };
        string temaElegido = subtemas[Random.Range(0, subtemas.Length)];
        int semillaAleatoria = Random.Range(1, 10000);

        // NUEVO: Ajustamos los avisos de dificultad para Fácil y Medio
        string avisoDificultad = "";
        if (currentDifficulty == "Fácil") avisoDificultad = "Haz una pregunta MUY básica y sencilla, de cultura general. ";
        else if (currentDifficulty == "Medio") avisoDificultad = "Haz una pregunta de nivel escolar intermedio. ";

        string promptText = $"Genera una nueva pregunta de trivia sobre el espacio. Dificultad: {currentDifficulty}. " +
                            avisoDificultad + 
                            $"Tema específico: {temaElegido}. (Código de semilla: {semillaAleatoria} - pregunta única). " +
                            "Responde ÚNICAMENTE con un objeto JSON que tenga esta estructura exacta: " +
                            "{\"pregunta\": \"texto\", \"opciones\": [\"opcion1\", \"opcion2\", \"opcion3\", \"opcion4\"], \"respuesta_correcta\": 0}. " +
                            "IMPORTANTE: El campo 'respuesta_correcta' DEBE ser estrictamente un número (0, 1, 2 o 3) que indique en qué posición exacta de tu array está la correcta.";

        string safePrompt = promptText.Replace("\"", "\\\"");

        string jsonPayload = "{\"model\": \"llama-3.3-70b-versatile\", " +
                             "\"messages\": [{\"role\": \"user\", \"content\": \"" + safePrompt + "\"}], " +
                             "\"response_format\": {\"type\": \"json_object\"}, " +
                             "\"temperature\": 0.9}"; 

        using (UnityWebRequest request = new UnityWebRequest(apiURL, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonPayload);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", "Bearer " + apiKey.Trim());

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error Groq: " + request.error);
                txtQuestion.text = "Error de conexión espacial.";
            }
            else
            {
                ParseGroqResponse(request.downloadHandler.text);
            }
        }
    }

    private void ParseGroqResponse(string rawJson)
    {
        try
        {
            JObject data = JObject.Parse(rawJson);
            string aiResponseText = data["choices"][0]["message"]["content"].ToString();
            QuestionData q = JsonUtility.FromJson<QuestionData>(aiResponseText);

            txtQuestion.text = q.pregunta;
            currentCorrectAnswerIndex = q.respuesta_correcta;

            for (int i = 0; i < answerButtons.Length; i++)
            {
                answerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = q.opciones[i];
                answerButtons[i].interactable = true;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error al procesar JSON de Groq: " + e.Message);
            StartCoroutine(GetQuestionFromGroq()); 
        }
    }

    public void OnAnswerSelected(int index)
    {
        foreach (var btn in answerButtons) btn.interactable = false;
        StartCoroutine(ShowFeedbackAndNext(index));
    }

    private IEnumerator ShowFeedbackAndNext(int index)
    {
        questionsAnswered++;

        if (index == currentCorrectAnswerIndex)
        {
            currentScore++;
            answerButtons[index].GetComponent<Image>().color = colorCorrect;
        }
        else
        {
            answerButtons[index].GetComponent<Image>().color = colorIncorrect;
            answerButtons[currentCorrectAnswerIndex].GetComponent<Image>().color = colorCorrect;
        }

        UpdateScoreUI();

        yield return new WaitForSeconds(1.5f);

        if (questionsAnswered >= maxQuestionsPerLevel) EndLevel();
        else StartCoroutine(GetQuestionFromGroq());
    }

    public void EndLevel()
    {
        isTimerRunning = false;
        
        // Lógica de guardado para Fácil (>=8) y Medio (>=7)
        if (currentDifficulty == "Fácil" && currentScore >= 8) 
        {
            PlayerPrefs.SetInt("EasyCleared", 1);
            PlayerPrefs.Save();
        }
        else if (currentDifficulty == "Medio" && currentScore >= 7)
        {
            PlayerPrefs.SetInt("MediumCleared", 1);
            PlayerPrefs.Save();
        }

        string jsonPartida = "{\"dificultad\":\"" + currentDifficulty + "\",\"aciertos\":" + currentScore + ",\"tiempo\":" + timeElapsed + "}";
        Debug.Log("ENVIANDO AL SERVIDOR: " + jsonPartida);

        panelQuestion.SetActive(false);
        panelDifficulty.SetActive(true);
        CheckUnlocks(); // Corregido: Faltaba el punto y coma aquí
    }

    private void UpdateScoreUI()
    {
        txtScore.text = $"Aciertos: {currentScore} / {maxQuestionsPerLevel}";
    }

    // Metodo temporal para borrar progresos (Click derecho en el componente)
    [ContextMenu("Resetear Progreso de Niveles")]
    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey("EasyCleared");
        // NUEVO: También borramos el progreso del nivel medio
        PlayerPrefs.DeleteKey("MediumCleared"); 
        PlayerPrefs.Save();
        Debug.Log("¡Progreso borrado! El nivel Medio y Difícil volverán a estar bloqueados.");
        
        CheckUnlocks(); 
    }

    // Este método limpia la partida actual y regresa al selector de dificultad
    public void AbortAndBackToMenu()
{
    // 1. Detenemos el cronómetro y el proceso de la IA
    isTimerRunning = false;
    StopAllCoroutines(); // Detiene la carga de preguntas si estaba en curso

    // 2. Reseteamos las variables de la partida actual
    currentScore = 0;
    questionsAnswered = 0;
    timeElapsed = 0f;

    // 3. Limpiamos la UI
    UpdateScoreUI();
    foreach (var btn in answerButtons)
    {
        btn.GetComponent<Image>().color = colorNormal;
        btn.interactable = true;
    }

    // 4. Cambiamos de paneles
    panelQuestion.SetActive(false);
    panelDifficulty.SetActive(true);

    // 5. Actualizamos los candados por si acaso
    CheckUnlocks();
    
    Debug.Log("Partida abortada. Progreso reseteado.");
}


    public void ExitToMainMenu()
    {
            isTimerRunning = false;
            StopAllCoroutines();

            Debug.Log("Saliendo de la escena del Quiz...");
            SceneManager.LoadScene(0);
    }
}

[System.Serializable]
public class QuestionData
{
    public string pregunta;
    public string[] opciones;
    public int respuesta_correcta;
}