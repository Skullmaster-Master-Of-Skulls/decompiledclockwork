using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;

// Token: 0x020008B3 RID: 2227
internal class sprᡀ : sprត
{
	// Token: 0x06004529 RID: 17705 RVA: 0x00377068 File Offset: 0x00376068
	internal sprᡀ(spr\u244F A_0)
		: base(A_0)
	{
	}

	// Token: 0x0600452A RID: 17706 RVA: 0x0037707C File Offset: 0x0037607C
	internal override void ᜀ(sprᢢ A_0)
	{
		int num = 19;
		int num2 = 1;
		for (;;)
		{
			IEnumerator enumerator;
			switch (num2)
			{
			case 0:
				num2 = 3;
				continue;
			case 2:
				goto IL_0106;
			case 3:
				if (base.ᜇ().ᜀ(FormatAttributeEnum.Height))
				{
					num2 = 6;
					continue;
				}
				goto IL_0217;
			case 4:
				try
				{
					num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 2:
							num2 = 3;
							continue;
						case 3:
							goto IL_00C0;
						case 4:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 2;
								continue;
							}
							sprត sprត = (sprត)enumerator.Current;
							sprត.ᜀ(A_0);
							num2 = 1;
							continue;
						}
						}
						IL_009E:
						num2 = 4;
						continue;
						goto IL_009E;
					}
					IL_00C0:
					goto IL_0167;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								disposable.Dispose();
								num2 = 1;
								continue;
							case 1:
								goto IL_0103;
							case 2:
								if (disposable != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_0105;
							}
							break;
						}
					}
					IL_0103:
					IL_0105:;
				}
				goto IL_0106;
			case 5:
				if (base.ᜇ().ᜀ(FormatAttributeEnum.TopMargin))
				{
					num2 = 7;
					continue;
				}
				A_0.ᜀ((float)base.ᜇ().ᜂ(FormatAttributeEnum.Width), (float)base.ᜇ().ᜂ(FormatAttributeEnum.Height));
				num2 = 8;
				continue;
			case 6:
				IL_0195:
				num2 = 5;
				continue;
			case 7:
				A_0.ᜀ((float)base.ᜇ().ᜂ(FormatAttributeEnum.Width), (float)base.ᜇ().ᜂ(FormatAttributeEnum.Height), base.ᜇ());
				num2 = 2;
				continue;
			case 8:
				goto IL_0106;
			}
			if (base.ᜇ().ᜀ(FormatAttributeEnum.Width))
			{
				num2 = 0;
				continue;
			}
			goto IL_0217;
			IL_0106:
			if (true)
			{
			}
			enumerator = base.ᜃ();
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0195;
			default:
				if (false)
				{
				}
				num2 = 4;
				break;
			}
		}
		IL_0167:
		A_0.ᜂ();
		return;
		IL_0217:
		throw new ArgumentException(PdfNamedAction.b("손\uf292\uf294\uf296릘\ue89a\uf49c\ue59e쒠莢쮤좦\udda8讪즬쪮ힰ\udab2\udbb4튶\uddb8鮺풼톾\ue1c0", num) + this.ToString());
	}

	// Token: 0x0600452B RID: 17707 RVA: 0x003772D0 File Offset: 0x003762D0
	internal SizeF ᜀ()
	{
		int num = 13;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00BB;
			case 1:
				goto IL_0097;
			case 3:
				if (base.ᜇ().ᜀ(FormatAttributeEnum.Height))
				{
					num2 = 0;
					continue;
				}
				goto IL_00BD;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0097:
				num2 = 3;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				if (!base.ᜇ().ᜀ(FormatAttributeEnum.Width))
				{
					goto IL_00BD;
				}
				num2 = 1;
				break;
			}
		}
		IL_00BB:
		return new SizeF((float)base.ᜇ().ᜂ(FormatAttributeEnum.Width), (float)base.ᜇ().ᜂ(FormatAttributeEnum.Height));
		IL_00BD:
		throw new ArgumentException(PdfNamedAction.b("\udb8a\uec8c\ue88e\uf490뎒\uf194\uf896ﲘ\ue89a붜\uf19e캠힢薤쒦욨얪\ud9ac캮\ud8b0\uddb2閴쒶킸솺\ud8bc龾ꃀ럂뇄뗆ꃈ꧊료믎듐ꃒﯔ", num));
	}
}
