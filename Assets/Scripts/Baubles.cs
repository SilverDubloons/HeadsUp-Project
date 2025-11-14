using UnityEngine;
using System;
using System.Collections.Generic;

public class Baubles : MonoBehaviour
{
    public TextAsset baubleSpreadsheet;
	public Sprite[] baubleImages;
	
	void Start()
	{
		ImportBaublesFromSpreadsheet();
	}
	
	public Bauble GetBaubleByTag(string tag)
	{
		return baubles[baubleIdsByTag[tag]];
	}
	
	[System.Serializable]
	public struct Bauble
	{
		public string tag;
		public string name;
		public string description;
		public int maxQuantity;
		public int baseCost;
		public int costScalingAdditive;
		public int impact1;
		public int impact2;
		public int category;
		public Sprite sprite;
		public byte id;
		public Bauble(string tag, string name, string description, int maxQuantity, int baseCost, int costScalingAdditive, int impact1, int impact2, int category, Sprite sprite, byte id)
		{
			this.tag = tag;
			this.name = name;
			this.description = description;
			this.maxQuantity = maxQuantity;
			this.baseCost = baseCost;
			this.costScalingAdditive = costScalingAdditive;
			this.impact1 = impact1;
			this.impact2 = impact2;
			this.category = category;
			this.sprite = sprite;
			this.id = id;
		}
	}
	
	public Bauble[] baubles;
	public Dictionary<string, byte> baubleIdsByTag = new Dictionary<string, byte>();
	
	public Sprite GetSpriteFromCoordinates(string coords)
	{
		string rowString = coords.Substring(0, 1).ToUpper();
		char rowChar = char.Parse(rowString);
		int rowInt = rowChar - 'A';
		string columnString = coords.Substring(1);
		int columnInt = int.Parse(columnString);
		int imageIndex = rowInt * 16 + columnInt;
		return baubleImages[imageIndex];
	}
	
	public void ImportBaublesFromSpreadsheet()
	{
		string[] rows = baubleSpreadsheet.text.Split('\n');
		baubles = new Bauble[rows.Length - 1];
		for(int i = 1; i < rows.Length; i++)
		{
			string[] columns = rows[i].Split(',');
			baubles[i - 1] = new Bauble(columns[0], columns[1], columns[2].Replace("COMMA", ","), int.Parse(columns[3]), int.Parse(columns[4]), int.Parse(columns[5]), int.Parse(columns[6]), int.Parse(columns[7]), int.Parse(columns[8]), GetSpriteFromCoordinates(columns[9]), (byte)(i - 1));
			baubleIdsByTag.Add(columns[0], (byte)(i - 1));
		}
	}
}
