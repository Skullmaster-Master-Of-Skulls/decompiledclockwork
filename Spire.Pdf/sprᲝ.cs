using System;
using System.IO;

// Token: 0x020004C9 RID: 1225
internal class sprᲝ
{
	// Token: 0x060020D5 RID: 8405 RVA: 0x00198E3C File Offset: 0x00197E3C
	public byte[] ᜀ(spr\u2497 A_0, sprὨ A_1)
	{
		switch (0)
		{
		default:
		{
			for (;;)
			{
				sprᦋ sprᦋ = new sprᦋ(A_1.ᜄ());
				int num = 0;
				if (true)
				{
				}
				int num2 = 1;
				for (;;)
				{
					MemoryStream memoryStream;
					switch (num2)
					{
					case 0:
						try
						{
							spr\u2232 spr_u = new spr\u2232(memoryStream);
							sprᴡ sprᴡ = new sprᴡ(spr_u);
							sprᴡ.ᜀ(sprᦋ.ᜀ(), 0L);
							memoryStream.Close();
							return memoryStream.ToArray();
						}
						finally
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)memoryStream).Dispose();
									goto IL_00B9;
								case 2:
									goto IL_00C4;
								}
								if (memoryStream != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_00C4;
								IL_00B9:
								num2 = 2;
								continue;
								IL_00C4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00B9;
								default:
									goto IL_00DA;
								}
							}
							IL_00DA:
							if (false)
							{
							}
						}
						goto IL_00E1;
					case 1:
						goto IL_0189;
					case 2:
						goto IL_0189;
					case 3:
						goto IL_00E1;
					case 4:
					{
						if (num >= A_1.ᜅ())
						{
							num2 = 3;
							continue;
						}
						int num3;
						int num4;
						A_1.ᜀ(num, out num3, out num4);
						spr\u25E0 spr_u25E = new spr\u25E0();
						sprῥ sprῥ = new sprῥ(spr_u25E, new spr\u2361(), true);
						sprῥ.ᜀ(A_0);
						spr_u25E.ᜀ(sprῥ);
						spr_u25E.ᜁ(new spr\u19DF(A_1.ᜀ(), num3, num4));
						sprῥ.ᜂ().Seek(0L, SeekOrigin.Begin);
						sprῥ.ᜂ().Close();
						sprᦋ.ᜀ(sprῥ.ᜂ().ToArray());
						num++;
						num2 = 2;
						continue;
					}
					}
					break;
					IL_00E1:
					memoryStream = new MemoryStream();
					num2 = 0;
					continue;
					IL_0189:
					num2 = 4;
				}
			}
			byte[] array;
			return array;
		}
		}
	}
}
