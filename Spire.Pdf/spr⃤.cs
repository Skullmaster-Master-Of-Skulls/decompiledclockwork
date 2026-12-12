using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x02000B16 RID: 2838
internal class spr\u20E4 : sprត
{
	// Token: 0x060058EC RID: 22764 RVA: 0x00478BD8 File Offset: 0x00477BD8
	internal spr\u20E4(float A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x060058ED RID: 22765 RVA: 0x00478BF4 File Offset: 0x00477BF4
	internal override void ᜀ(sprត A_0)
	{
		int num = 8;
		while (A_0 is spr\u243F)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				base.ᜀ(A_0);
				return;
			}
		}
		throw new ArgumentException(PdfNamedAction.b("쎅\uf087\ue989\ue98bﺍ\ue48fﮑﮓ\uf895뚗몙", num));
	}

	// Token: 0x060058EE RID: 22766 RVA: 0x00478C60 File Offset: 0x00477C60
	internal override void ᜀ(sprᢢ A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_00F1;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_0.ᜀ(this.ᜀ, base.ᜇ());
		IEnumerator enumerator = base.ᜃ();
		try
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 3;
					continue;
				case 1:
				{
					if (!enumerator.MoveNext())
					{
						num = 0;
						continue;
					}
					sprត sprត = (sprត)enumerator.Current;
					sprត.ᜀ(A_0);
					num = 2;
					continue;
				}
				case 3:
					goto IL_00AE;
				}
				IL_008C:
				num = 1;
				continue;
				goto IL_008C;
			}
			IL_00AE:;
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
						goto IL_00EE;
					case 1:
						if (disposable != null)
						{
							num = 2;
							continue;
						}
						goto IL_00F0;
					case 2:
						disposable.Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
			IL_00EE:
			IL_00F0:;
		}
		IL_00F1:
		A_0.ᜇ();
	}

	// Token: 0x04003E91 RID: 16017
	private new readonly float ᜀ;
}
