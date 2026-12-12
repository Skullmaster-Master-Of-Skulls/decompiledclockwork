using System;
using System.Collections.Generic;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x02000B02 RID: 2818
[DefaultMember("Item")]
internal class sprỳ
{
	// Token: 0x06005840 RID: 22592 RVA: 0x0046AA08 File Offset: 0x00469A08
	public Dictionary<string, object> ᜀ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜀ;
	}

	// Token: 0x06005841 RID: 22593 RVA: 0x0046AA4C File Offset: 0x00469A4C
	public void ᜁ(string A_0, object A_1)
	{
		int num = 3;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_00B6;
			case 2:
				return;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B6;
				default:
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				break;
			case 4:
				if (!this.ᜀ.ContainsKey(A_0))
				{
					num2 = 1;
					continue;
				}
				return;
			}
			if (!string.Equals(A_0, PdfNamedAction.b("톀\uf182\uea84\ue486\uda88\uee8a歷", num)))
			{
				if (true)
				{
				}
				num2 = 3;
				continue;
			}
			break;
			IL_00B6:
			this.ᜀ.Add(A_0, A_1);
			num2 = 2;
		}
	}

	// Token: 0x06005842 RID: 22594 RVA: 0x0046AB14 File Offset: 0x00469B14
	public void ᜀ(string A_0)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.ᜀ.Remove(A_0);
	}

	// Token: 0x06005843 RID: 22595 RVA: 0x0046AB5C File Offset: 0x00469B5C
	public void ᜀ(sprỳ A_0)
	{
		int num = 0;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			}
			break;
		}
		Dictionary<string, object> dictionary = A_0.ᜀ();
		Dictionary<string, object>.Enumerator enumerator = dictionary.GetEnumerator();
		try
		{
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0137;
				case 1:
				{
					string key;
					object value;
					this.ᜀ.Add(key, value);
					num2 = 7;
					continue;
				}
				case 3:
					num2 = 4;
					continue;
				case 4:
				{
					string key;
					if (!this.ᜀ.ContainsKey(key))
					{
						num2 = 1;
						continue;
					}
					break;
				}
				case 5:
					num2 = 0;
					continue;
				case 6:
				{
					string key;
					if (!string.Equals(key, PdfNamedAction.b("\u2e7d\uf27f\ued81\ue783햅\ued87ﺉ", num)))
					{
						num2 = 3;
						continue;
					}
					break;
				}
				case 8:
				{
					if (!enumerator.MoveNext())
					{
						num2 = 5;
						continue;
					}
					KeyValuePair<string, object> keyValuePair = enumerator.Current;
					string key = keyValuePair.Key;
					object value = keyValuePair.Value;
					num2 = 6;
					continue;
				}
				}
				IL_00C8:
				num2 = 8;
				continue;
				goto IL_00C8;
			}
			IL_0137:;
		}
		finally
		{
			if (true)
			{
			}
			((IDisposable)enumerator).Dispose();
		}
	}

	// Token: 0x06005844 RID: 22596 RVA: 0x0046ACC8 File Offset: 0x00469CC8
	public bool ᜁ(string A_0)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜀ.ContainsKey(A_0);
	}

	// Token: 0x06005845 RID: 22597 RVA: 0x0046AD10 File Offset: 0x00469D10
	public object ᜂ(string A_0)
	{
		int num = 14;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002C;
				default:
					goto IL_0052;
				}
				break;
			case 2:
				goto IL_008F;
			case 3:
				if (this.ᜀ.ContainsKey(A_0))
				{
					num2 = 2;
					continue;
				}
				goto IL_00A5;
			}
			goto IL_0029;
			IL_002C:
			if (true)
			{
			}
			num2 = 1;
			continue;
			IL_0029:
			if (A_0 == null)
			{
				goto IL_002C;
			}
			num2 = 3;
		}
		IL_0052:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue78b\ueb8d\ue98f", num));
		IL_008F:
		return this.ᜀ[A_0];
		IL_00A5:
		return null;
	}

	// Token: 0x06005846 RID: 22598 RVA: 0x0046ADC4 File Offset: 0x00469DC4
	public void ᜀ(string A_0, object A_1)
	{
		int num = 11;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_008B;
			case 1:
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00A1;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002C;
				default:
					goto IL_004A;
				}
				break;
			}
			goto IL_0029;
			IL_002C:
			num2 = 3;
			continue;
			IL_0029:
			if (A_1 == null)
			{
				goto IL_002C;
			}
			num2 = 1;
		}
		IL_004A:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("ﾈ\uea8a\ue18c搜\uf490", num));
		IL_008B:
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue288\uee8a\uf48c", num));
		IL_00A1:
		this.ᜀ[A_0] = A_1;
	}

	// Token: 0x06005847 RID: 22599 RVA: 0x0046AE80 File Offset: 0x00469E80
	internal Dictionary<string, object> ᜁ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜀ;
	}

	// Token: 0x04003E35 RID: 15925
	private Dictionary<string, object> ᜀ = new Dictionary<string, object>();
}
