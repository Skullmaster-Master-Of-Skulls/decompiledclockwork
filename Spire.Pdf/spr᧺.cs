using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x02000A0F RID: 2575
internal class spr\u19FA
{
	// Token: 0x06004F85 RID: 20357 RVA: 0x004018EC File Offset: 0x004008EC
	private spr\u19FA()
	{
	}

	// Token: 0x06004F86 RID: 20358 RVA: 0x00401900 File Offset: 0x00400900
	public static void ᜁ(object[] A_0, IDictionary A_1, IDictionary A_2)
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
		spr\u19FA.ᜀ(A_0, A_1, A_2, false);
	}

	// Token: 0x06004F87 RID: 20359 RVA: 0x00401944 File Offset: 0x00400944
	public static void ᜀ(object[] A_0, IDictionary A_1, IDictionary A_2)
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
		spr\u19FA.ᜀ(A_0, A_1, A_2, true);
	}

	// Token: 0x06004F88 RID: 20360 RVA: 0x00401988 File Offset: 0x00400988
	private static void ᜀ(object[] A_0, IDictionary A_1, IDictionary A_2, bool A_3)
	{
		for (;;)
		{
			int num = A_0.Length / 2;
			int num2 = 0;
			int num3 = 5;
			for (;;)
			{
				object obj;
				switch (num3)
				{
				case 0:
					return;
				case 1:
					A_2.Add(A_0[num2 * 2 + 1], A_0[num2 * 2]);
					num3 = 6;
					continue;
				case 2:
					obj = ((string)obj).ToLower();
					num3 = 9;
					continue;
				case 3:
					if (A_3)
					{
						num3 = 11;
						continue;
					}
					goto IL_0069;
				case 4:
					if (num2 >= num)
					{
						num3 = 0;
						continue;
					}
					obj = A_0[num2 * 2];
					num3 = 3;
					continue;
				case 5:
					goto IL_00B9;
				case 6:
					goto IL_00F6;
				case 7:
					if (A_2 != null)
					{
						num3 = 1;
						continue;
					}
					goto IL_00F6;
				case 8:
					if (obj is string)
					{
						num3 = 2;
						continue;
					}
					goto IL_0069;
				case 9:
					goto IL_0069;
				case 10:
					goto IL_00B9;
				case 11:
					num3 = 8;
					continue;
				}
				break;
				for (;;)
				{
					IL_00F6:
					num2++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0110;
					}
				}
				IL_0110:
				if (true)
				{
				}
				if (false)
				{
				}
				num3 = 10;
				continue;
				IL_0069:
				A_1.Add(obj, A_0[num2 * 2 + 1]);
				num3 = 7;
				continue;
				IL_00B9:
				num3 = 4;
			}
		}
	}

	// Token: 0x06004F89 RID: 20361 RVA: 0x00401ADC File Offset: 0x00400ADC
	public static object ᜀ(IDictionary A_0, object A_1, object A_2)
	{
		int num = 16;
		int num2 = 3;
		object obj;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return A_2;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0069;
				}
				break;
			case 2:
				if (A_2 != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00A5;
			case 4:
				obj = A_0[A_1];
				num2 = 5;
				continue;
			case 5:
				if (obj != null)
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				goto IL_003E;
			}
			IL_0031:
			if (A_1 != null)
			{
				num2 = 4;
				continue;
			}
			goto IL_003E;
			goto IL_0031;
			IL_003E:
			num2 = 2;
		}
		return A_2;
		IL_0069:
		if (false)
		{
		}
		return obj;
		IL_00A5:
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("춍\uf18fﲑ望秊\uec97몙ﾛ\uf19d캟풡솣풥\udca7誩讫햭肯쾱鎳颵", num), A_1));
	}

	// Token: 0x06004F8A RID: 20362 RVA: 0x00401BA8 File Offset: 0x00400BA8
	public static object ᜀ(IDictionary A_0, string A_1, object A_2)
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
		return spr\u19FA.ᜀ(A_0, A_1.ToLower(), A_2);
	}

	// Token: 0x06004F8B RID: 20363 RVA: 0x00401BF0 File Offset: 0x00400BF0
	public static object ᜁ(IDictionary A_0, object A_1)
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
		return spr\u19FA.ᜀ(A_0, A_1, null);
	}

	// Token: 0x06004F8C RID: 20364 RVA: 0x00401C34 File Offset: 0x00400C34
	public static object ᜀ(IDictionary A_0, object A_1)
	{
		while (A_1 == null)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				return null;
			}
		}
		return A_0[A_1];
	}
}
