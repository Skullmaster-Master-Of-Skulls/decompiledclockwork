using System;
using System.IO;

// Token: 0x020008D7 RID: 2263
internal class sprᢙ : spr៤
{
	// Token: 0x060045DF RID: 17887 RVA: 0x0037D580 File Offset: 0x0037C580
	public sprᢙ(spr\u20DA A_0)
		: base(A_0)
	{
	}

	// Token: 0x060045E0 RID: 17888 RVA: 0x0037D594 File Offset: 0x0037C594
	public sprᢙ(spr\u2579 A_0, uint A_1, uint A_2, uint A_3)
		: base(A_0, A_1, A_2, A_3)
	{
	}

	// Token: 0x060045E1 RID: 17889 RVA: 0x0037D5AC File Offset: 0x0037C5AC
	internal override void ᜀ(out byte[] A_0, out uint A_1, out uint A_2)
	{
		int num = 2;
		for (;;)
		{
			MemoryStream memoryStream;
			switch (num)
			{
			case 0:
				return;
			case 1:
				try
				{
					spr\u21CE spr_u21CE = new spr\u21CE(memoryStream, true);
					try
					{
						num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00CB;
							case 1:
								IL_005C:
								break;
							case 2:
								spr_u21CE.ᜀ(this.ᜂ);
								num = 3;
								continue;
							case 3:
								goto IL_009C;
							}
							if (this.ᜂ != null)
							{
								num = 2;
								continue;
							}
							IL_009C:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_005C;
							default:
								if (false)
								{
								}
								base.ᜀ(spr_u21CE, memoryStream, out A_0, out A_1, out A_2);
								num = 0;
								break;
							}
						}
						IL_00CB:;
					}
					finally
					{
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0104;
							case 1:
								((IDisposable)spr_u21CE).Dispose();
								num = 0;
								continue;
							}
							if (spr_u21CE == null)
							{
								break;
							}
							num = 1;
						}
						IL_0104:;
					}
					return;
				}
				finally
				{
					num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_0140;
						case 2:
							((IDisposable)memoryStream).Dispose();
							num = 1;
							continue;
						}
						if (memoryStream == null)
						{
							break;
						}
						num = 2;
					}
					IL_0140:;
				}
				goto IL_0143;
			case 3:
				goto IL_0143;
			}
			if (true)
			{
			}
			if (base.ᜤ())
			{
				num = 3;
				continue;
			}
			base.ᜀ(out A_0, out A_1, out A_2);
			num = 0;
			continue;
			IL_0143:
			memoryStream = new MemoryStream();
			num = 1;
		}
	}

	// Token: 0x0400327A RID: 12922
	public new const string ᜀ = "prep";

	// Token: 0x0400327B RID: 12923
	public new const string ᜁ = "prep";

	// Token: 0x0400327C RID: 12924
	internal byte[] ᜂ;
}
