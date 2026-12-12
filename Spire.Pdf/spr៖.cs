using System;
using System.Collections;
using System.IO;

// Token: 0x02000B4C RID: 2892
internal class spr\u17D6
{
	// Token: 0x06005AA9 RID: 23209 RVA: 0x0048B390 File Offset: 0x0048A390
	public spr\u17D6(int A_0)
	{
		this.ᜀ = A_0;
		this.ᜁ = new spr\u177C(true);
	}

	// Token: 0x06005AAA RID: 23210 RVA: 0x0048B3B8 File Offset: 0x0048A3B8
	public void ᜀ(string A_0, byte[] A_1)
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
		this.ᜁ.Add(A_0, A_1);
	}

	// Token: 0x06005AAB RID: 23211 RVA: 0x0048B400 File Offset: 0x0048A400
	public byte[] ᜀ()
	{
		MemoryStream memoryStream = new MemoryStream();
		byte[] array;
		try
		{
			if (true)
			{
			}
			this.ᜀ(memoryStream);
			array = memoryStream.ToArray();
		}
		finally
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					((IDisposable)memoryStream).Dispose();
					num = 1;
					continue;
				case 1:
					goto IL_0073;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				if (memoryStream == null)
				{
					break;
				}
				num = 0;
			}
			IL_0073:;
		}
		return array;
	}

	// Token: 0x06005AAC RID: 23212 RVA: 0x0048B4A0 File Offset: 0x0048A4A0
	public void ᜀ(Stream A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u24E2 spr_u24E = new spr\u24E2(A_0);
			new sprἜ
			{
				ᜃ = this.ᜀ,
				ᜂ = (ushort)this.ᜁ.Count
			}.ᜀ(spr_u24E);
			uint num = (uint)(A_0.Position + (long)(16 * this.ᜁ.Count));
			long num2 = A_0.Position;
			IDictionaryEnumerator enumerator = this.ᜁ.GetEnumerator();
			try
			{
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num3 = 3;
							continue;
						}
						DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
						A_0.Position = num2;
						byte[] array = (byte[])dictionaryEntry.Value;
						new spr\u22EB
						{
							ᜄ = (string)dictionaryEntry.Key,
							ᜂ = (uint)array.Length,
							ᜃ = num,
							ᜁ = spr\u22EB.ᜀ(array)
						}.ᜀ(spr_u24E);
						num2 = A_0.Position;
						A_0.Position = (long)((ulong)num);
						spr_u24E.ᜀ(array, 0, array.Length);
						this.ᜀ(spr_u24E);
						num = (uint)A_0.Position;
						num3 = 1;
						continue;
					}
					case 3:
						num3 = 4;
						continue;
					case 4:
						goto IL_016A;
					}
					IL_0138:
					num3 = 2;
					continue;
					goto IL_0138;
				}
				IL_016A:;
			}
			finally
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01CE;
					default:
					{
						if (false)
						{
						}
						IDisposable disposable = enumerator as IDisposable;
						int num3 = 0;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								if (disposable != null)
								{
									num3 = 2;
									continue;
								}
								goto IL_01D0;
							case 1:
								goto IL_01CE;
							case 2:
								disposable.Dispose();
								num3 = 1;
								continue;
							}
							break;
						}
						break;
					}
					}
				}
				IL_01CE:
				IL_01D0:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06005AAD RID: 23213 RVA: 0x0048B6A0 File Offset: 0x0048A6A0
	private void ᜀ(spr\u24E2 A_0)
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
		spr\u1CC6.ᜁ(A_0.ᜀ(), 4);
	}

	// Token: 0x04003F54 RID: 16212
	private readonly int ᜀ;

	// Token: 0x04003F55 RID: 16213
	private readonly spr\u177C ᜁ;
}
