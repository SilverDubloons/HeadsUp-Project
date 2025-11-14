using UnityEngine;

public class HandPower : MonoBehaviour
{
	public RectTransform rt;
	
    public Label[] baseValueLabels;
	public Label[] multiplierLabels;
	
	public void UpdateHandPowerLabels(float[] baseValues, float[] multipliers)
	{
		for(int i = 0; i < 4; i++)
		{
			if(baseValues[i] < LocalInterface.instance.epsilon || multipliers[i] < LocalInterface.instance.epsilon)
			{
				baseValueLabels[i].ChangeText(string.Empty);
				multiplierLabels[i].ChangeText(string.Empty);
			}
			else
			{
				baseValueLabels[i].ChangeText(LocalInterface.instance.ConvertFloatToString(baseValues[i]));
				multiplierLabels[i].ChangeText(LocalInterface.instance.ConvertFloatToString(multipliers[i]));
			}
		}
	}
	
	public void ClearHandPowerLabels()
	{
		for(int i = 0; i < 4; i++)
		{
			baseValueLabels[i].ChangeText(string.Empty);
			multiplierLabels[i].ChangeText(string.Empty);
		}
	}
	
	public void ResetHandPowerLabelColors()
	{
		for(int i = 0; i < 4; i++)
		{
			baseValueLabels[i].ChangeColor(LocalInterface.instance.defaultTextColor);
			multiplierLabels[i].ChangeColor(LocalInterface.instance.defaultTextColor);
		}
	}
}
