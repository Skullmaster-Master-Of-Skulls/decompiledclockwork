using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;

// Token: 0x02000463 RID: 1123
[DefaultMember("Item")]
internal class spr\u2094
{
	// Token: 0x06001CC9 RID: 7369 RVA: 0x0015F0C4 File Offset: 0x0015E0C4
	internal spr\u2094()
	{
	}

	// Token: 0x06001CCA RID: 7370 RVA: 0x0015F0E4 File Offset: 0x0015E0E4
	internal spr\u2094(Stream A_0)
	{
		A_0.Position = 0L;
		this.ᜀ(A_0, (int)A_0.Length / 4);
	}

	// Token: 0x06001CCB RID: 7371 RVA: 0x0015F11C File Offset: 0x0015E11C
	internal uint ᜀ(uint A_0)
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
		return (uint)this.ᜀ[(int)A_0];
	}

	// Token: 0x06001CCC RID: 7372 RVA: 0x0015F168 File Offset: 0x0015E168
	internal void ᜀ(uint A_0, uint A_1)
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
		this.ᜀ[(int)A_0] = A_1;
	}

	// Token: 0x06001CCD RID: 7373 RVA: 0x0015F1B8 File Offset: 0x0015E1B8
	internal int ᜃ()
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return this.ᜀ.Count;
	}

	// Token: 0x06001CCE RID: 7374 RVA: 0x0015F200 File Offset: 0x0015E200
	internal void ᜀ(Stream A_0, int A_1)
	{
		for (;;)
		{
			IL_0034:
			BinaryReader binaryReader = new BinaryReader(A_0, Encoding.Unicode);
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_004C;
					case 1:
						return;
					case 2:
						if (num >= A_1)
						{
							num2 = 1;
							continue;
						}
						this.ᜀ.Add(binaryReader.ReadUInt32());
						num++;
						if (true)
						{
						}
						num2 = 3;
						continue;
					case 3:
						goto IL_004C;
					}
					goto IL_0034;
					IL_004C:
					num2 = 2;
					break;
				}
			}
		}
	}

	// Token: 0x06001CCF RID: 7375 RVA: 0x0015F2AC File Offset: 0x0015E2AC
	internal MemoryStream ᜄ()
	{
		MemoryStream memoryStream;
		for (;;)
		{
			IL_0034:
			memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.Unicode);
			uint num = 0U;
			int num2 = 1;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return memoryStream;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						if ((ulong)num >= (ulong)((long)this.ᜀ.Count))
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						binaryWriter.Write(this.ᜀ(num));
						num += 1U;
						num2 = 3;
						continue;
					case 1:
						goto IL_0052;
					case 2:
						return memoryStream;
					case 3:
						goto IL_0052;
					}
					goto IL_0034;
					IL_0052:
					num2 = 0;
					break;
				}
			}
		}
		return memoryStream;
	}

	// Token: 0x06001CD0 RID: 7376 RVA: 0x0015F360 File Offset: 0x0015E360
	internal void ᜁ(uint A_0)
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
		this.ᜀ.Add(A_0);
	}

	// Token: 0x04001975 RID: 6517
	private readonly ArrayList ᜀ = new ArrayList();
}
