using System;
using System.Collections;

// Token: 0x02000618 RID: 1560
internal class sprᜆ : IComparer
{
	// Token: 0x06002CAC RID: 11436 RVA: 0x002265C8 File Offset: 0x002255C8
	int IComparer.ᜀ(object A_0, object A_1)
	{
		string text;
		string text2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			text = (string)A_0;
			text2 = (string)A_1;
			int num = text.Length.CompareTo(text2.Length);
			if (num != 0)
			{
				return num;
			}
			break;
		}
		}
		return string.CompareOrdinal(text.ToUpper(), text2.ToUpper());
	}
}
