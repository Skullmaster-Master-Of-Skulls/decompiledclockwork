using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Telerik.Web.UI.Barcode
{
	/// <summary>
	/// TODO: Update summary.
	/// </summary>
	// Token: 0x020009E1 RID: 2529
	internal class CP437_DOSLatinUS : ECIBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.Barcode.CP437_DOSLatinUS" /> class.
		/// </summary>
		// Token: 0x060060C8 RID: 24776 RVA: 0x0012C8CC File Offset: 0x0012AACC
		public CP437_DOSLatinUS()
		{
			base.EncodedValues = new List<string>
			{
				"00", "01", "02", "03", "04", "05", "06", "07", "08", "09",
				"0a", "0b", "0c", "0d", "0e", "0f", "10", "11", "12", "13",
				"14", "15", "16", "17", "18", "19", "1a", "1b", "1c", "1d",
				"1e", "1f", "20", "21", "22", "23", "24", "25", "26", "27",
				"28", "29", "2a", "2b", "2c", "2d", "2e", "2f", "30", "31",
				"32", "33", "34", "35", "36", "37", "38", "39", "3a", "3b",
				"3c", "3d", "3e", "3f", "40", "41", "42", "43", "44", "45",
				"46", "47", "48", "49", "4a", "4b", "4c", "4d", "4e", "4f",
				"50", "51", "52", "53", "54", "55", "56", "57", "58", "59",
				"5a", "5b", "5c", "5d", "5e", "5f", "60", "61", "62", "63",
				"64", "65", "66", "67", "68", "69", "6a", "6b", "6c", "6d",
				"6e", "6f", "70", "71", "72", "73", "74", "75", "76", "77",
				"78", "79", "7a", "7b", "7c", "7d", "7e", "7f", "80", "81",
				"82", "83", "84", "85", "86", "87", "88", "89", "8a", "8b",
				"8c", "8d", "8e", "8f", "90", "91", "92", "93", "94", "95",
				"96", "97", "98", "99", "9a", "9b", "9c", "9d", "9e", "9f",
				"a0", "a1", "a2", "a3", "a4", "a5", "a6", "a7", "a8", "a9",
				"aa", "ab", "ac", "ad", "ae", "af", "b0", "b1", "b2", "b3",
				"b4", "b5", "b6", "b7", "b8", "b9", "ba", "bb", "bc", "bd",
				"be", "bf", "c0", "c1", "c2", "c3", "c4", "c5", "c6", "c7",
				"c8", "c9", "ca", "cb", "cc", "cd", "ce", "cf", "d0", "d1",
				"d2", "d3", "d4", "d5", "d6", "d7", "d8", "d9", "da", "db",
				"dc", "dd", "de", "df", "e0", "e1", "e2", "e3", "e4", "e5",
				"e6", "e7", "e8", "e9", "ea", "eb", "ec", "ed", "ee", "ef",
				"f0", "f1", "f2", "f3", "f4", "f5", "f6", "f7", "f8", "f9",
				"fa", "fb", "fc", "fd", "fe", "ff"
			};
			base.UnicodeValues = new List<string>
			{
				"0000", "0001", "0002", "0003", "0004", "0005", "0006", "0007", "0008", "0009",
				"000a", "000b", "000c", "000d", "000e", "000f", "0010", "0011", "0012", "0013",
				"0014", "0015", "0016", "0017", "0018", "0019", "001a", "001b", "001c", "001d",
				"001e", "001f", "0020", "0021", "0022", "0023", "0024", "0025", "0026", "0027",
				"0028", "0029", "002a", "002b", "002c", "002d", "002e", "002f", "0030", "0031",
				"0032", "0033", "0034", "0035", "0036", "0037", "0038", "0039", "003a", "003b",
				"003c", "003d", "003e", "003f", "0040", "0041", "0042", "0043", "0044", "0045",
				"0046", "0047", "0048", "0049", "004a", "004b", "004c", "004d", "004e", "004f",
				"0050", "0051", "0052", "0053", "0054", "0055", "0056", "0057", "0058", "0059",
				"005a", "005b", "005c", "005d", "005e", "005f", "0060", "0061", "0062", "0063",
				"0064", "0065", "0066", "0067", "0068", "0069", "006a", "006b", "006c", "006d",
				"006e", "006f", "0070", "0071", "0072", "0073", "0074", "0075", "0076", "0077",
				"0078", "0079", "007a", "007b", "007c", "007d", "007e", "007f", "00c7", "00fc",
				"00e9", "00e2", "00e4", "00e0", "00e5", "00e7", "00ea", "00eb", "00e8", "00ef",
				"00ee", "00ec", "00c4", "00c5", "00c9", "00e6", "00c6", "00f4", "00f6", "00f2",
				"00fb", "00f9", "00ff", "00d6", "00dc", "00a2", "00a3", "00a5", "20a7", "0192",
				"00e1", "00ed", "00f3", "00fa", "00f1", "00d1", "00aa", "00ba", "00bf", "2310",
				"00ac", "00bd", "00bc", "00a1", "00ab", "00bb", "2591", "2592", "2593", "2502",
				"2524", "2561", "2562", "2556", "2555", "2563", "2551", "2557", "255d", "255c",
				"255b", "2510", "2514", "2534", "252c", "251c", "2500", "253c", "255e", "255f",
				"255a", "2554", "2569", "2566", "2560", "2550", "256c", "2567", "2568", "2564",
				"2565", "2559", "2558", "2552", "2553", "256b", "256a", "2518", "250c", "2588",
				"2584", "258c", "2590", "2580", "03b1", "00df", "0393", "03c0", "03a3", "03c3",
				"00b5", "03c4", "03a6", "0398", "03a9", "03b4", "221e", "03c6", "03b5", "2229",
				"2261", "00b1", "2265", "2264", "2320", "2321", "00f7", "2248", "00b0", "2219",
				"00b7", "221a", "207f", "00b2", "25a0", "00a0"
			};
		}

		// Token: 0x060060C9 RID: 24777 RVA: 0x0012DEFC File Offset: 0x0012C0FC
		public Dictionary<int, string> EncodeData(string dataToEncode)
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			for (int i = 0; i < dataToEncode.Length; i++)
			{
				int num = base.UnicodeValues.IndexOf(Convert.ToString((int)dataToEncode[i], 16).ToUpper().PadLeft(4, '0'));
				if (num != -1)
				{
					int num2 = int.Parse(base.EncodedValues[num], NumberStyles.HexNumber);
					dictionary.Add(i, Convert.ToString(num2, 2).PadLeft(8, '0'));
				}
			}
			return dictionary;
		}

		// Token: 0x060060CA RID: 24778 RVA: 0x0012DF7C File Offset: 0x0012C17C
		public string ValidateData(string valueToValidate)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < valueToValidate.Length; i++)
			{
				int num = (int)valueToValidate[i];
				if (base.UnicodeValues.Contains(Convert.ToString(num, 16).ToUpper().PadLeft(4, '0')))
				{
					stringBuilder.Append(valueToValidate[i]);
				}
			}
			return stringBuilder.ToString();
		}
	}
}
