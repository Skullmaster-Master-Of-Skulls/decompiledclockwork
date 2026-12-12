using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;

// Token: 0x02000465 RID: 1125
[DefaultMember("Item")]
internal class sprᜤ
{
	// Token: 0x06001CD5 RID: 7381 RVA: 0x0015F92C File Offset: 0x0015E92C
	internal spr\u20E0 ᜀ(uint A_0)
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
		return (spr\u20E0)this.ᜀ[(int)A_0];
	}

	// Token: 0x06001CD6 RID: 7382 RVA: 0x0015F978 File Offset: 0x0015E978
	internal void ᜀ(uint A_0, spr\u20E0 A_1)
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

	// Token: 0x06001CD7 RID: 7383 RVA: 0x0015F9C0 File Offset: 0x0015E9C0
	internal int ᜀ()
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

	// Token: 0x06001CD8 RID: 7384 RVA: 0x0015FA08 File Offset: 0x0015EA08
	internal void ᜀ(spr\u20E0 A_0)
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
		this.ᜀ.Add(A_0);
	}

	// Token: 0x06001CD9 RID: 7385 RVA: 0x0015FA50 File Offset: 0x0015EA50
	internal spr\u20E0 ᜀ(string A_0)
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
		spr\u20E0 spr_u20E = this.ᜀ(this.ᜀ(0U), this.ᜀ(0U).ᜅ);
		return this.ᜀ(spr_u20E, A_0);
	}

	// Token: 0x06001CDA RID: 7386 RVA: 0x0015FAB0 File Offset: 0x0015EAB0
	private spr\u20E0 ᜀ(spr\u20E0 A_0, string A_1)
	{
		spr\u20E0 spr_u20E2;
		spr\u20E0 spr_u20E;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00E8:
			spr_u20E = this.ᜀ(spr_u20E2, A_1);
			num = 8;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num = 0;
				break;
			}
			break;
		}
		for (;;)
		{
			spr\u20E0 spr_u20E4;
			switch (num)
			{
			case 1:
			{
				spr\u20E0 spr_u20E3;
				if (spr_u20E3 != null)
				{
					num = 7;
					continue;
				}
				goto IL_007D;
			}
			case 2:
			{
				spr\u20E0 spr_u20E3 = this.ᜀ(spr_u20E4, A_1);
				num = 1;
				continue;
			}
			case 3:
				return spr_u20E;
			case 4:
				if (spr_u20E2 != null)
				{
					num = 5;
					continue;
				}
				goto IL_013A;
			case 5:
				goto IL_00AB;
			case 6:
				if (spr_u20E4 != null)
				{
					num = 2;
					continue;
				}
				goto IL_007D;
			case 7:
			{
				spr\u20E0 spr_u20E3;
				return spr_u20E3;
			}
			case 8:
				if (spr_u20E != null)
				{
					num = 3;
					continue;
				}
				goto IL_013A;
			case 9:
				return A_0;
			}
			if (A_0.ᜍ == A_1)
			{
				num = 9;
				continue;
			}
			spr_u20E4 = this.ᜀ(A_0, A_0.ᜋ);
			num = 6;
			continue;
			IL_007D:
			if (true)
			{
			}
			spr_u20E2 = this.ᜀ(A_0, A_0.ᜎ);
			num = 4;
		}
		return A_0;
		IL_00AB:
		goto IL_00E8;
		IL_013A:
		return null;
	}

	// Token: 0x06001CDB RID: 7387 RVA: 0x0015FBF8 File Offset: 0x0015EBF8
	internal spr\u20E0 ᜀ(spr\u20E0 A_0, uint A_1)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007F;
				default:
					if (false)
					{
					}
					num = 7;
					continue;
				}
				break;
			case 1:
				if (A_1 >= 0U)
				{
					num = 4;
					continue;
				}
				goto IL_00D4;
			case 2:
				if ((ulong)A_1 < (ulong)((long)this.ᜀ.Count))
				{
					num = 0;
					continue;
				}
				goto IL_00D4;
			case 4:
				num = 2;
				continue;
			case 5:
				num = 1;
				continue;
			case 6:
				goto IL_007F;
			case 7:
				if (A_0 != this.ᜀ(A_1))
				{
					num = 6;
					continue;
				}
				goto IL_00D4;
			}
			if (A_1 == 4294967295U)
			{
				goto IL_00D4;
			}
			num = 5;
		}
		IL_007F:
		return this.ᜀ(A_1);
		IL_00D4:
		return null;
	}

	// Token: 0x06001CDC RID: 7388 RVA: 0x0015FCDC File Offset: 0x0015ECDC
	internal MemoryStream ᜁ()
	{
		MemoryStream memoryStream;
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					memoryStream = new MemoryStream();
					BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.Unicode);
					uint num = 0U;
					int num2 = 6;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if ((ulong)num >= (ulong)((long)this.ᜀ.Count))
							{
								num2 = 1;
								continue;
							}
							this.ᜀ(num).ᜀ(binaryWriter);
							num += 1U;
							num2 = 3;
							continue;
						case 1:
						{
							spr\u20E0 spr_u20E = new spr\u20E0();
							num2 = 4;
							continue;
						}
						case 2:
							goto IL_009B;
						case 3:
							goto IL_00F7;
						case 4:
							goto IL_009B;
						case 5:
						{
							if (memoryStream.Length % 512L == 0L)
							{
								num2 = 7;
								continue;
							}
							spr\u20E0 spr_u20E;
							spr_u20E.ᜀ(binaryWriter);
							num2 = 2;
							continue;
						}
						case 6:
							goto IL_00F7;
						case 7:
							return memoryStream;
						}
						break;
						IL_009B:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						IL_00F7:
						num2 = 0;
					}
				}
				break;
			}
		}
		return memoryStream;
	}

	// Token: 0x04001978 RID: 6520
	private readonly ArrayList ᜀ = new ArrayList();
}
