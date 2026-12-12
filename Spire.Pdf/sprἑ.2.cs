using System;
using System.IO;

// Token: 0x02000B25 RID: 2853
internal class sprἑ : spr៤
{
	// Token: 0x06005978 RID: 22904 RVA: 0x00481474 File Offset: 0x00480474
	public sprἑ(spr\u20DA A_0)
		: base(A_0)
	{
	}

	// Token: 0x06005979 RID: 22905 RVA: 0x00481488 File Offset: 0x00480488
	public sprἑ(spr\u2579 A_0, uint A_1, uint A_2, uint A_3)
		: base(A_0, A_1, A_2, A_3)
	{
	}

	// Token: 0x0600597A RID: 22906 RVA: 0x004814A0 File Offset: 0x004804A0
	internal override void ᜀ(out byte[] A_0, out uint A_1, out uint A_2)
	{
		int num = 1;
		for (;;)
		{
			MemoryStream memoryStream;
			switch (num)
			{
			case 0:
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
							case 2:
								spr_u21CE.ᜀ(this.ᜂ);
								num = 3;
								continue;
							case 3:
								goto IL_00B8;
							}
							if (this.ᜂ != null)
							{
								num = 2;
								continue;
							}
							IL_00B8:
							base.ᜀ(spr_u21CE, memoryStream, out A_0, out A_1, out A_2);
							num = 0;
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
					num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							((IDisposable)memoryStream).Dispose();
							num = 1;
							continue;
						case 1:
							goto IL_0140;
						}
						if (memoryStream == null)
						{
							break;
						}
						num = 0;
					}
					IL_0140:;
				}
				goto IL_0143;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					goto IL_0143;
				}
				break;
			case 3:
				return;
			}
			if (base.ᜤ())
			{
				if (true)
				{
				}
				num = 2;
				continue;
			}
			base.ᜀ(out A_0, out A_1, out A_2);
			num = 3;
			continue;
			IL_0143:
			memoryStream = new MemoryStream();
			num = 0;
		}
	}

	// Token: 0x04003EDC RID: 16092
	public new const string ᜀ = "cvt";

	// Token: 0x04003EDD RID: 16093
	public new const string ᜁ = "cvt";

	// Token: 0x04003EDE RID: 16094
	internal byte[] ᜂ;
}
