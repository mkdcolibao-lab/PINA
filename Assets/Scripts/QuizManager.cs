using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class QuizManager : MonoBehaviour
{
    [System.Serializable]
    public class Question
    {
        public string question;

        public string answerA;
        public string answerB;
        public string answerC;
        public string answerD;

        [Range(0, 3)]
        public int correctAnswer;

        [TextArea(3, 5)]
        public string explanation;
    }

    [Header("QUESTION POOL")]
    public Question[] allQuestions;

    [Header("QUIZ SETTINGS")]
    public int questionsToShow = 15;

    private List<Question> selectedQuestions = new List<Question>();

    [Header("PANELS")]
    public GameObject quizPanel;
    public GameObject resultPanel;
    public GameObject thankYouPanel;

    [Header("QUIZ UI")]
    public TMP_Text questionText;

    public TMP_Text textA;
    public TMP_Text textB;
    public TMP_Text textC;
    public TMP_Text textD;

    public Button buttonA;
    public Button buttonB;
    public Button buttonC;
    public Button buttonD;

    [Header("RESULT UI")]
    public TMP_Text resultText;

    [Header("RESULT BUTTONS")]
    public GameObject retryButton;
    public GameObject finishButton;

    [Header("FEEDBACK UI")]
    public GameObject correctOverlay;
    public TMP_Text correctFeedbackText;

    public GameObject wrongOverlay;

    public GameObject wrongAnswerPanel;
    public TMP_Text correctAnswerText;
    public TMP_Text explanationText;
    public Button nextQuestionButton;

    private int currentQuestion = 0;
    private int score = 0;

    private bool canClick = true;
    private bool isFinished = false;

    void Start()
    {
        SetupButtons();

        if (nextQuestionButton != null)
        {
            nextQuestionButton.onClick.RemoveAllListeners();
            nextQuestionButton.onClick.AddListener(NextQuestion);
        }

        StartQuiz();
    }

    void StartQuiz()
    {
        ResetQuiz();

        GenerateRandomQuestions();

        if (quizPanel != null)
            quizPanel.SetActive(true);

        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (thankYouPanel != null)
            thankYouPanel.SetActive(false);

        if (correctOverlay != null)
            correctOverlay.SetActive(false);

        if (wrongOverlay != null)
            wrongOverlay.SetActive(false);

        if (wrongAnswerPanel != null)
            wrongAnswerPanel.SetActive(false);

        ShowQuestion();
    }

    void SetupButtons()
    {
        buttonA.onClick.RemoveAllListeners();
        buttonB.onClick.RemoveAllListeners();
        buttonC.onClick.RemoveAllListeners();
        buttonD.onClick.RemoveAllListeners();

        buttonA.onClick.AddListener(() => SelectAnswer(0));
        buttonB.onClick.AddListener(() => SelectAnswer(1));
        buttonC.onClick.AddListener(() => SelectAnswer(2));
        buttonD.onClick.AddListener(() => SelectAnswer(3));
    }

    void GenerateRandomQuestions()
    {
        selectedQuestions.Clear();

        List<Question> temp = new List<Question>(allQuestions);
        ShuffleList(temp);

        int count = Mathf.Min(questionsToShow, temp.Count);

        for (int i = 0; i < count; i++)
        {
            selectedQuestions.Add(temp[i]);
        }
    }

    void ShuffleList(List<Question> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Question temp = list[i];
            int rand = Random.Range(i, list.Count);
            list[i] = list[rand];
            list[rand] = temp;
        }
    }

    void ShowQuestion()
    {
        if (currentQuestion >= selectedQuestions.Count)
        {
            FinishQuiz();
            return;
        }

        Question q = selectedQuestions[currentQuestion];

        questionText.text = q.question;
        textA.text = q.answerA;
        textB.text = q.answerB;
        textC.text = q.answerC;
        textD.text = q.answerD;
    }

    void SelectAnswer(int index)
    {
        if (!canClick || isFinished)
            return;

        canClick = false;

        Question current = selectedQuestions[currentQuestion];

        if (index == current.correctAnswer)
        {
            score++;
            StartCoroutine(ShowCorrectFeedback());
        }
        else
        {
            StartCoroutine(ShowWrongFeedback(current));
        }
    }

    IEnumerator ShowCorrectFeedback()
    {
        if (correctOverlay != null)
            correctOverlay.SetActive(true);

        if (correctFeedbackText != null)
            correctFeedbackText.text = "TAMA!";

        yield return new WaitForSecondsRealtime(1f);

        if (correctOverlay != null)
            correctOverlay.SetActive(false);

        MoveToNextQuestion();
    }

    IEnumerator ShowWrongFeedback(Question q)
    {
        if (wrongOverlay != null)
            wrongOverlay.SetActive(true);

        yield return new WaitForSecondsRealtime(1f);

        if (wrongOverlay != null)
            wrongOverlay.SetActive(false);

        if (wrongAnswerPanel != null)
            wrongAnswerPanel.SetActive(true);

        string[] answers =
        {
            q.answerA,
            q.answerB,
            q.answerC,
            q.answerD
        };

        if (correctAnswerText != null)
            correctAnswerText.text = "Tamang Sagot:\n\n" + answers[q.correctAnswer];

        if (explanationText != null)
            explanationText.text = q.explanation;
    }

    public void NextQuestion()
    {
        MoveToNextQuestion();
    }

    void MoveToNextQuestion()
    {
        if (wrongAnswerPanel != null)
            wrongAnswerPanel.SetActive(false);

        currentQuestion++;

        if (currentQuestion >= selectedQuestions.Count)
        {
            FinishQuiz();
        }
        else
        {
            ShowQuestion();
        }

        canClick = true;
    }

    void FinishQuiz()
    {
        isFinished = true;

        if (quizPanel != null)
            quizPanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(true);

        float percent = (float)score / selectedQuestions.Count;

        bool passed = percent >= 0.7f;

        if (resultText != null)
        {
            resultText.text = "Score: " + score + "/" + selectedQuestions.Count;

            if (passed)
                resultText.text = "YOU PASSED!\n" + resultText.text;
            else
                resultText.text = "YOU FAILED!\n" + resultText.text;
        }
    }

    public void RetryQuiz()
    {
        StartQuiz();
    }

    void ResetQuiz()
    {
        score = 0;
        currentQuestion = 0;
        canClick = true;
        isFinished = false;
    }
}