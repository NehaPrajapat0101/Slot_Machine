using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    // reference to 3 reel slots
    public ReelController reel1;
    public ReelController reel2;
    public ReelController reel3;

    // Variable for soundmanager script
    public SoundManager sound;

    // variable for popup
    public GameObject popup;
    bool popupOpen = false;

    // ui text reference
    public TMP_Text popupText;
    public TMP_Text resultText;
    public TMP_Text moneyText;

    // bet selections buttons
    public Button bet10;
    public Button bet50;
    public Button bet100;

    // variables for handle images pull effect
    public Image handle;
    public Sprite normalHandle;
    public Sprite pulledHandle;

    // Player's money value sotred in this variable
    int money = 1000;

    // current selected bet
    int currentBet = 10;

    // variable to store if reels are spinning or not
    bool spinning = false;

    // initialize ui at starting of game
    void Start()
    {
        UpdateMoney();
    }

    // start game round if conditions are met
    public void PullHandle()
    {
        if ( spinning || popupOpen )  // block input if reel is spinning or popup is active
            return;

        if (currentBet == 0)  // player must have to choose bet before starting
        {
            resultText.text = "Choose Bet";
            return;
        }

        if (money < currentBet)  // prevent betting if money is not sufficient
        {
            resultText.text = "Not enough money";
            return;
        }

        sound.PlayLever();  // lever pull sound played

        StartCoroutine( SpinRoutine() );  // begins spinning process of reels
    }

    // this fxn handles one full slot machine round
    IEnumerator SpinRoutine()
    {
        spinning = true;

        money -= currentBet; // deduct bet amount

        UpdateMoney();

        resultText.text = "Spinning...";

        sound.StartSpin();  // reel sound starts playing

        yield return StartCoroutine( AnimateHandle() );  // lever pull animation

        handle.sprite = pulledHandle;

        // spin reels with different time stops
        yield return StartCoroutine( reel1.Spin(1.5f));
        yield return StartCoroutine( reel2.Spin(2f));
        yield return StartCoroutine( reel3.Spin(2.5f));

        handle.sprite = normalHandle;

        sound.StopSpin();  // stop reel sound
        CheckResult();  // check result

        spinning = false;
    }

    // compare reel outputs and give reward 
    void CheckResult()
    {
        int a = reel1.GetResult();
        int b = reel2.GetResult();
        int c = reel3.GetResult();

        if (a == b && b == c) // win if all reels show same symbol
        {
            int reward = GetReward(a);

            money += reward;

            sound.PlayWin();

            resultText.text = "WIN";

            popupOpen = true;

            popup.SetActive( true );

            popup.transform.localScale = Vector3.one;

            popupText.text = "YOU WIN\n+$" + reward;
        }
        else
        {
            sound.PlayLose();

            resultText.text = "LOSE";

            popupOpen = true;

            popup.SetActive( true );

            popup.transform.localScale = Vector3.one;

            popupText.text = "TRY AGAIN";
        }

        UpdateMoney();
        ResetBet();  // remove previous selected bet
    }

    // refresh moeny value on screen
    void UpdateMoney()
    {
        moneyText.text = "$ " + money;
    }

    // store selected bet and little highlight the buttion
    public void SetBet(int value)
    {
        if (spinning)
            return;

        currentBet = value;

        resultText.text = "Bet $" + value;

        // reset button state
        bet10.interactable = true;
        bet50.interactable = true;
        bet100.interactable = true;

        // disable selected buttion
        if (value == 10)
            bet10.interactable = false;

        if (value == 50)
            bet50.interactable = false;

        if (value == 100)
            bet100.interactable = false;
    }

    // to simulate lever pull animation
    IEnumerator AnimateHandle()
    {
        handle.sprite = pulledHandle;

        yield return new WaitForSeconds( 0.2f );

        handle.sprite = normalHandle;
    }

    // to diable popup screen
    public void ClosePopup()
    {
        popupOpen = false;

        popup.SetActive( false );
    }

    // to exit game
    public void ExitGame()
    {
        #if UNITY_WEBGL
            Application.OpenURL("about:blank");
        #elif UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    // fxn to handle the resetting of previous selected bets
    void ResetBet()
    {
        currentBet = 0;

        bet10.interactable = true;
        bet50.interactable = true;
        bet100.interactable = true;

        resultText.text = "Choose Bet";
    }

    // giving reward based on symbols
    int GetReward(int symbol)
    {
        switch (symbol)
        {
            case 0:
                return currentBet * 2;

            case 1:
                return currentBet * 3;

            case 2:
                return currentBet * 5;

            case 3:
                return currentBet * 10;

            default:
                return currentBet;
        }
    }
}