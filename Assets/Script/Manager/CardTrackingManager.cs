using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class CardTrackingManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text expressionText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text statusText;

    [Header("Camera Reference")]
    [SerializeField] private Transform cameraReference;

    private class TrackedCard
    {
        public string cardName;
        public string token;
        public Vector3 position;
    }

    private readonly Dictionary<string, TrackedCard> trackedCards =
        new Dictionary<string, TrackedCard>();

    private string lastExpression = "";

    private void Start()
    {
        RefreshExpression();
    }

    // Menerima kartu dari CardTargetReporter
    public void UpdateCard(string cardName, Vector3 position)
    {
        string token = GetToken(cardName);

        if (string.IsNullOrEmpty(token))
        {
            Debug.LogWarning(
                $"Nama kartu tidak dikenali: {cardName}"
            );

            return;
        }

        trackedCards[cardName] = new TrackedCard
        {
            cardName = cardName,
            token = token,
            position = position
        };

        RefreshExpression();
    }

    // Menghapus kartu ketika tracking hilang
    public void RemoveCard(string cardName)
    {
        if (trackedCards.Remove(cardName))
        {
            RefreshExpression();
        }
    }

    // Mengubah nama kartu menjadi nilai atau operator
    private string GetToken(string cardName)
    {
        switch (cardName)
        {
            // Number Cards
            case "Image_Number_01": return "1";
            case "Image_Number_02": return "2";
            case "Image_Number_03": return "3";
            case "Image_Number_04": return "4";
            case "Image_Number_05": return "5";
            case "Image_Number_06": return "6";
            case "Image_Number_07": return "7";
            case "Image_Number_08": return "8";
            case "Image_Number_09": return "9";

            // Operator Cards
            case "Image_op_tambah": return "+";
            case "Image_op_kurang": return "-";
            case "Image_op_kali": return "*";
            case "Image_op_bagi": return "/";

            default: return null;
        }
    }

    // Memeriksa apakah kartu merupakan operator
    private bool IsOperator(string token)
    {
        return token == "+" ||
               token == "-" ||
               token == "*" ||
               token == "/";
    }

    // Memperbarui ekspresi berdasarkan posisi kartu
    private void RefreshExpression()
    {
        Vector3 sortAxis = cameraReference != null
            ? cameraReference.right
            : Vector3.right;

        List<TrackedCard> sortedCards = trackedCards.Values
            .OrderBy(card =>
                Vector3.Dot(card.position, sortAxis))
            .ToList();

        string expression = string.Join(
            " ",
            sortedCards.Select(card => card.token)
        );

        if (expression == lastExpression)
        {
            return;
        }

        lastExpression = expression;

        // Belum ada tiga kartu
        if (sortedCards.Count != 3)
        {
            SetUI(
                expression,
                "--",
                "Menunggu 3 kartu..."
            );

            return;
        }

        string first = sortedCards[0].token;
        string op = sortedCards[1].token;
        string second = sortedCards[2].token;

        // Validasi kartu pertama
        if (!double.TryParse(first, out double number1))
        {
            SetUI(
                expression,
                "--",
                "Kartu pertama harus berupa angka."
            );

            return;
        }

        // Validasi operator
        if (!IsOperator(op))
        {
            SetUI(
                expression,
                "--",
                "Kartu kedua harus berupa operator."
            );

            return;
        }

        // Validasi kartu ketiga
        if (!double.TryParse(second, out double number2))
        {
            SetUI(
                expression,
                "--",
                "Kartu ketiga harus berupa angka."
            );

            return;
        }

        Calculate(number1, number2, op, expression);
    }

    // Mesin perhitungan aritmatika
    private void Calculate(
        double number1,
        double number2,
        string op,
        string expression)
    {
        double result = 0;

        switch (op)
        {
            case "+":
                result = number1 + number2;
                break;

            case "-":
                result = number1 - number2;
                break;

            case "*":
                result = number1 * number2;
                break;

            case "/":
                if (number2 == 0)
                {
                    SetUI(
                        expression,
                        "--",
                        "Tidak dapat membagi dengan nol."
                    );

                    return;
                }

                result = number1 / number2;
                break;
        }

        string formattedResult = result.ToString("0.##");

        SetUI(
            expression,
            formattedResult,
            "Operasi berhasil!"
        );

        Debug.Log(
            $"Perhitungan: {expression} = {formattedResult}"
        );
    }

    // Memperbarui tampilan UI
    private void SetUI(
        string expression,
        string result,
        string status)
    {
        if (expressionText != null)
        {
            expressionText.text = expression;
        }

        if (resultText != null)
        {
            resultText.text = result;
        }

        if (statusText != null)
        {
            statusText.text = status;
        }
    }
}
