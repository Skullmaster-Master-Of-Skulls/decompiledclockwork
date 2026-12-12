using System;
using System.IO;

// Token: 0x02000961 RID: 2401
internal class sprᦗ : spr៤
{
	// Token: 0x060049B1 RID: 18865 RVA: 0x003B3988 File Offset: 0x003B2988
	public sprᦗ(spr\u20DA A_0)
		: base(A_0)
	{
	}

	// Token: 0x060049B2 RID: 18866 RVA: 0x003B399C File Offset: 0x003B299C
	public sprᦗ(spr\u2579 A_0, uint A_1, uint A_2, uint A_3)
		: base(A_0, A_1, A_2, A_3)
	{
	}

	// Token: 0x060049B3 RID: 18867 RVA: 0x003B39B4 File Offset: 0x003B29B4
	internal override void ᜀ(out byte[] A_0, out uint A_1, out uint A_2)
	{
		int num = 2;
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
						num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								spr_u21CE.ᜀ(this.ᜂ);
								num = 1;
								continue;
							case 1:
								goto IL_009C;
							case 2:
								goto IL_00AF;
							}
							if (this.ᜂ != null)
							{
								num = 0;
								continue;
							}
							IL_009C:
							base.ᜀ(spr_u21CE, memoryStream, out A_0, out A_1, out A_2);
							num = 2;
						}
						IL_00AF:;
					}
					finally
					{
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
								goto IL_00DA;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00DA;
								default:
									goto IL_00FE;
								}
								break;
							}
							if (spr_u21CE != null)
							{
								num = 1;
								continue;
							}
							goto IL_0106;
							IL_00DA:
							((IDisposable)spr_u21CE).Dispose();
							num = 2;
						}
						IL_00FE:
						if (false)
						{
						}
						IL_0106:;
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
							((IDisposable)memoryStream).Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_0140;
						}
						if (memoryStream == null)
						{
							break;
						}
						num = 1;
					}
					IL_0140:;
				}
				goto IL_0143;
			case 1:
				return;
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
			num = 1;
			continue;
			IL_0143:
			memoryStream = new MemoryStream();
			num = 0;
		}
	}

	// Token: 0x04003533 RID: 13619
	public new const string ᜀ = "fpgm";

	// Token: 0x04003534 RID: 13620
	public new const string ᜁ = "fpgm";

	// Token: 0x04003535 RID: 13621
	internal byte[] ᜂ;
}
