using System;
using System.Collections;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;

// Token: 0x02000B81 RID: 2945
internal class sprẵ : sprត
{
	// Token: 0x06005C3B RID: 23611 RVA: 0x0049D1A8 File Offset: 0x0049C1A8
	internal override void ᜀ(sprត A_0)
	{
		int num = 1;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0091;
			case 1:
			{
				float num3 = (float)base.ᜇ().ᜂ(FormatAttributeEnum.LeftMargin);
				goto IL_012E;
			}
			case 2:
				goto IL_0093;
			case 3:
				A_0.ᜇ().ᜀ(FormatAttributeEnum.HorizontalAlignment, base.ᜇ().ᜂ(FormatAttributeEnum.HorizontalAlignment));
				num2 = 2;
				continue;
			case 5:
				if (base.ᜇ().ᜀ(FormatAttributeEnum.HorizontalAlignment))
				{
					num2 = 3;
					continue;
				}
				goto IL_0093;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_012E;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					float num3;
					spr\u243F spr_u243F = new spr\u243F(num3, false);
					A_0.ᜀ(spr_u243F);
					num2 = 0;
					continue;
				}
				}
				break;
			case 7:
			{
				float num3;
				if (num3 != 0f)
				{
					num2 = 6;
					continue;
				}
				goto IL_00EA;
			}
			case 8:
				if (base.ᜇ().ᜀ(FormatAttributeEnum.LeftMargin))
				{
					num2 = 1;
					continue;
				}
				goto IL_00EA;
			case 9:
				num2 = 5;
				continue;
			}
			if (A_0 is spr\u20E4)
			{
				num2 = 9;
				continue;
			}
			goto IL_0151;
			IL_0093:
			num2 = 8;
			continue;
			IL_012E:
			num2 = 7;
		}
		IL_0091:
		IL_00EA:
		base.ᜀ(A_0);
		return;
		IL_0151:
		throw new ArgumentException(PdfNamedAction.b("⭾\ue080\ue182\ue984\ue286꺈\uf88a권\uea8e\ufd90\uf692\uf894\uf296\uf798\uef9a붜爵펠톢쪤햦螨", num));
	}

	// Token: 0x06005C3C RID: 23612 RVA: 0x0049D31C File Offset: 0x0049C31C
	internal override void ᜀ(sprᢢ A_0)
	{
		A_0.ᜁ(base.ᜇ());
		IEnumerator enumerator = base.ᜃ();
		try
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A8;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 2:
					goto IL_00A8;
				case 3:
				{
					if (!enumerator.MoveNext())
					{
						num = 1;
						continue;
					}
					sprត sprត = (sprត)enumerator.Current;
					sprត.ᜀ(A_0);
					num = 4;
					continue;
				}
				}
				IL_0062:
				num = 3;
				continue;
				goto IL_0062;
			}
			IL_00A8:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00E8;
					case 1:
						if (disposable != null)
						{
							num = 2;
							continue;
						}
						goto IL_00EA;
					case 2:
						disposable.Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
			IL_00E8:
			IL_00EA:;
		}
		A_0.ᜆ();
	}
}
