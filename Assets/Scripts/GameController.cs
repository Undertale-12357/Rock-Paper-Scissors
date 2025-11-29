// GameController.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro; // For TextMeshPro

public class GameController : MonoBehaviour
{
    // 3 Options Only: Rock = 0, Paper = 1, Scissors = 2
    public enum Move { Rock, Paper, Scissors }

    // UI References
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI scoreText;
    public Image computerChoiceImage;

    // Sprites (Drag your assets into these slots in the Inspector)
    public Sprite rockSprite;
    public Sprite paperSprite;
    public Sprite scissorsSprite;
    public Sprite unknownSprite; // The default placeholder

    private int playerScore = 0;

    void Start()
    {
        // Set the default sprite when the game starts
        computerChoiceImage.sprite = unknownSprite;
        UpdateScoreDisplay();
    }

    // Public function called by the 3 choice buttons
    public void MakePlayerMove(int playerMoveIndex)
    {
        Move playerMove = (Move)playerMoveIndex;
        Move computerMove = GetRandomComputerMove();

        // Display the computer's choice immediately
        DisplayComputerMove(computerMove);

        int result = DetermineWinner(playerMove, computerMove);

        UpdateGameState(result, playerMove, computerMove);
    }

    private Move GetRandomComputerMove()
    {
        // 0, 1, or 2
        return (Move)Random.Range(0, 3);
    }

    private void DisplayComputerMove(Move computerMove)
    {
        // Switch the computer's placeholder image to the result sprite
        switch (computerMove)
        {
            case Move.Rock:
                computerChoiceImage.sprite = rockSprite;
                break;
            case Move.Paper:
                computerChoiceImage.sprite = paperSprite;
                break;
            case Move.Scissors:
                computerChoiceImage.sprite = scissorsSprite;
                break;
        }
    }

    private int DetermineWinner(Move player, Move computer)
    {
        if (player == computer) return 0; // Draw

        // Winning logic: (Player + 1) % 3 == Computer OR (Player + 4) % 3 == Computer
        // A simpler way: Paper (1) beats Rock (0); Scissors (2) beats Paper (1); Rock (0) beats Scissors (2)
        if ((player == Move.Rock && computer == Move.Scissors) ||
            (player == Move.Paper && computer == Move.Rock) ||
            (player == Move.Scissors && computer == Move.Paper))
        {
            return 1; // Win
        }

        return -1; // Lose
    }

    private void UpdateGameState(int result, Move playerMove, Move computerMove)
    {
        string resultMessage = $"{playerMove} vs {computerMove}. ";

        if (result == 1)
        {
            playerScore++;
            resultText.text = resultMessage + "YOU WIN!";
        }
        else if (result == -1)
        {
            resultText.text = resultMessage + "YOU LOSE!";
            // Trigger Game Over Scene on Loss
            SceneManager.LoadScene("03_GameOverScene");
        }
        else
        {
            resultText.text = resultMessage + "DRAW!";
        }
        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        scoreText.text = "Score: " + playerScore.ToString();
    }
}