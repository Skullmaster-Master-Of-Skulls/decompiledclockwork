using System;
using Spire.Pdf.Actions;

// Token: 0x02000AEE RID: 2798
internal class sprᜅ
{
	// Token: 0x06005785 RID: 22405 RVA: 0x0045EED0 File Offset: 0x0045DED0
	private sprᜅ()
	{
	}

	// Token: 0x06005786 RID: 22406 RVA: 0x0045EEE4 File Offset: 0x0045DEE4
	public static Guid ᜀ(params object[] A_0)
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
		return Guid.NewGuid();
	}

	// Token: 0x06005787 RID: 22407 RVA: 0x0045EF24 File Offset: 0x0045DF24
	private static int ᜀ(object A_0)
	{
		int num = 1;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			num2 = 3;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (true)
				{
				}
				byte[] array = (byte[])A_0;
				A_0 = sprὊ.ᜀ(array, 0, Math.Min(256, array.Length));
				num2 = 2;
				continue;
			}
			case 1:
				goto IL_00B9;
			case 2:
				goto IL_0094;
			case 4:
				goto IL_0092;
			case 5:
				if (A_0 is Enum)
				{
					num2 = 8;
					continue;
				}
				goto IL_0118;
			case 6:
				if (A_0 is int)
				{
					num2 = 4;
					continue;
				}
				num2 = 5;
				continue;
			case 7:
				if (A_0 is string)
				{
					num2 = 1;
					continue;
				}
				num2 = 6;
				continue;
			case 8:
				goto IL_010A;
			}
			if (A_0 is byte[])
			{
				num2 = 0;
				continue;
			}
			IL_0094:
			num2 = 7;
		}
		IL_0092:
		return (int)A_0;
		IL_00B9:
		return sprᤝ.ᜀ((string)A_0);
		IL_010A:
		return (int)A_0;
		IL_0118:
		throw new NotImplementedException(PdfNamedAction.b("⭾\uf880\uf382\ue084Ꞇ\ue688\ued8a권\ue08e\uf390漣\uf094\uf496\ued98뮚\uf49c\uec9e膠춢쪤펦覨\ud8aa\ud8ac\udfae솰\udcb2잴쎶\udcb8\udfba鎼", num));
	}
}
