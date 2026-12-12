using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;

// Token: 0x020005B4 RID: 1460
internal class spr\u2246 : sprត
{
	// Token: 0x06002A35 RID: 10805 RVA: 0x0021244C File Offset: 0x0021144C
	internal spr\u2246(spr\u244F A_0)
		: base(A_0)
	{
		this.ᜀ = new RectangleF((float)A_0.ᜂ(FormatAttributeEnum.X), (float)A_0.ᜂ(FormatAttributeEnum.Y), (float)A_0.ᜂ(FormatAttributeEnum.Width), (float)A_0.ᜂ(FormatAttributeEnum.Height));
	}

	// Token: 0x06002A36 RID: 10806 RVA: 0x0021249C File Offset: 0x0021149C
	internal override void ᜀ(sprᢢ A_0)
	{
		A_0.ᜀ(this.ᜀ);
		IEnumerator enumerator = base.ᜃ();
		try
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 4;
					continue;
				case 1:
					goto IL_0060;
				case 3:
				{
					if (!enumerator.MoveNext())
					{
						num = 0;
						continue;
					}
					sprត sprត = (sprត)enumerator.Current;
					sprត.ᜀ(A_0);
					num = 1;
					continue;
				}
				case 4:
					goto IL_0082;
				}
				goto IL_0039;
				IL_0060:
				num = 3;
				continue;
				IL_0039:
				if (true)
				{
				}
				goto IL_0060;
			}
			IL_0082:;
		}
		finally
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00DE;
						case 1:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_00E0;
						case 2:
							disposable.Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_00DE:
				break;
			}
			IL_00E0:;
		}
		A_0.ᜄ();
	}

	// Token: 0x0400218B RID: 8587
	private new RectangleF ᜀ;
}
