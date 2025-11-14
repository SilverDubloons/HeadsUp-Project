using UnityEngine;

public class Menu : MonoBehaviour
{
	public bool soundOn;
	public bool musicOn;
	public float soundVolume;
	public float musicVolume;
	public bool muteOnFocusLost;
	public bool fiveSecondWarning;
	public bool myTurnSound;
	
	public GameObject menuObject;
	public GameObject interactionBlocker;
	public GameObject errorDisplayObject;
	public Label errorLabel;
	
	public MovingButton disconnectButton;
	
	public void DisplayError(string errorMessage)
	{
		menuObject.SetActive(false);
		interactionBlocker.SetActive(true);
		errorDisplayObject.SetActive(true);
		LocalInterface.instance.UpdateLoadingSpinner(false);
		errorLabel.ChangeText(errorMessage);
	}
	
	public void UpdateOptionsFile()
	{
		
	}
}
