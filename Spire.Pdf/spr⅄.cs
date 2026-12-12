using System;
using System.Collections;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;

// Token: 0x02000A22 RID: 2594
internal class spr\u2144 : spr\u1AD0
{
	// Token: 0x06005027 RID: 20519 RVA: 0x0040B9F4 File Offset: 0x0040A9F4
	internal spr\u2144(spr\u244F A_0)
		: base(A_0)
	{
	}

	// Token: 0x06005028 RID: 20520 RVA: 0x0040BA08 File Offset: 0x0040AA08
	internal static spr\u2144 ᜁ(sprត A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u2144 spr_u;
			for (;;)
			{
				spr_u = new spr\u2144(A_0.ᜇ());
				IEnumerator enumerator = A_0.ᜃ();
				if (true)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0150;
					case 1:
						goto IL_007F;
						try
						{
							for (;;)
							{
								IL_007F:
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0106;
									case 1:
									{
										if (!enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										sprត sprត = (sprត)enumerator.Current;
										spr_u.ᜀ(sprត);
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_007F;
										default:
											if (false)
											{
											}
											num = 4;
											continue;
										}
										break;
									}
									case 3:
										num = 0;
										continue;
									}
									IL_00E1:
									num = 1;
									continue;
									goto IL_00E1;
								}
							}
							IL_0106:
							goto IL_004D;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_014D;
									case 1:
										if (disposable != null)
										{
											num = 2;
											continue;
										}
										goto IL_014F;
									case 2:
										disposable.Dispose();
										num = 0;
										continue;
									}
									break;
								}
							}
							IL_014D:
							IL_014F:;
						}
						goto IL_0150;
						IL_004D:
						num = 2;
						continue;
					case 2:
						if (spr_u.ᜇ().ᜀ(FormatAttributeEnum.LeftMargin))
						{
							num = 0;
							continue;
						}
						return spr_u;
					case 3:
						return spr_u;
					}
					break;
					IL_0150:
					spr_u.ᜇ().ᜁ(FormatAttributeEnum.LeftMargin);
					num = 3;
				}
			}
			return spr_u;
		}
		}
	}

	// Token: 0x040039E1 RID: 14817
	private new int ᜀ;
}
