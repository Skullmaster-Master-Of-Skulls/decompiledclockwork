using System;
using System.IO;

// Token: 0x02000A67 RID: 2663
internal class sprᡅ
{
	// Token: 0x06005305 RID: 21253 RVA: 0x0042A45C File Offset: 0x0042945C
	internal int ᜀ()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜁ == 16)
				{
					num = 5;
					continue;
				}
				goto IL_00F0;
			case 1:
				goto IL_00AB;
			case 2:
				if (this.ᜄ == 3U)
				{
					num = 11;
					continue;
				}
				goto IL_00F0;
			case 4:
				num = 0;
				continue;
			case 5:
				goto IL_00D6;
			case 6:
				num = 9;
				continue;
			case 7:
				if (this.ᜃ == 0U)
				{
					if (true)
					{
					}
					num = 6;
					continue;
				}
				num = 1;
				continue;
			case 8:
				return 0;
			case 9:
				goto IL_00E3;
			case 10:
				if (this.ᜁ > 8)
				{
					num = 8;
					continue;
				}
				num = 7;
				continue;
			case 11:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D6;
				default:
					goto IL_012D;
				}
				break;
			}
			if (this.ᜁ != 32)
			{
				num = 4;
				continue;
			}
			IL_0082:
			num = 2;
			continue;
			IL_00D6:
			goto IL_0082;
			IL_00F0:
			num = 10;
		}
		IL_00AB:
		int num2 = (int)this.ᜃ;
		goto IL_0136;
		IL_00E3:
		num2 = 1 << (int)this.ᜁ;
		goto IL_0136;
		IL_012D:
		if (false)
		{
		}
		return 12;
		IL_0136:
		int num3 = num2;
		return num3 * 4;
	}

	// Token: 0x06005306 RID: 21254 RVA: 0x0042A5A4 File Offset: 0x004295A4
	internal void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			this.ᜇ = A_0.ReadInt32();
			int num = this.ᜇ;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CA;
					default:
						goto IL_00B2;
					}
					break;
				case 2:
					if (num != 40)
					{
						goto IL_00CA;
					}
					goto IL_00D7;
				case 3:
					if (num != 12)
					{
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					goto IL_0058;
				case 4:
					num2 = 2;
					continue;
				}
				break;
				IL_00CA:
				num2 = 0;
			}
		}
		IL_0058:
		this.ᜇ = 40;
		this.ᜉ = (int)A_0.ReadUInt16();
		this.ᜅ = (int)A_0.ReadUInt16();
		this.ᜆ = A_0.ReadUInt16();
		this.ᜁ = A_0.ReadUInt16();
		return;
		IL_00B2:
		if (false)
		{
		}
		IL_00D7:
		this.ᜉ = A_0.ReadInt32();
		this.ᜅ = A_0.ReadInt32();
		this.ᜆ = A_0.ReadUInt16();
		this.ᜁ = A_0.ReadUInt16();
		this.ᜄ = A_0.ReadUInt32();
		this.ᜈ = A_0.ReadUInt32();
		this.ᜊ = A_0.ReadInt32();
		this.ᜋ = A_0.ReadInt32();
		this.ᜃ = A_0.ReadUInt32();
		this.ᜂ = A_0.ReadUInt32();
	}

	// Token: 0x06005307 RID: 21255 RVA: 0x0042A700 File Offset: 0x00429700
	internal void ᜀ(BinaryWriter A_0)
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
		A_0.Write(this.ᜇ);
		A_0.Write(this.ᜉ);
		A_0.Write(this.ᜅ);
		A_0.Write((short)this.ᜆ);
		A_0.Write((short)this.ᜁ);
		A_0.Write((int)this.ᜄ);
		A_0.Write((int)this.ᜈ);
		A_0.Write(this.ᜊ);
		A_0.Write(this.ᜋ);
		A_0.Write((int)this.ᜃ);
		A_0.Write((int)this.ᜂ);
	}

	// Token: 0x04003B46 RID: 15174
	internal const int ᜀ = 40;

	// Token: 0x04003B47 RID: 15175
	internal ushort ᜁ;

	// Token: 0x04003B48 RID: 15176
	internal uint ᜂ;

	// Token: 0x04003B49 RID: 15177
	internal uint ᜃ;

	// Token: 0x04003B4A RID: 15178
	internal uint ᜄ;

	// Token: 0x04003B4B RID: 15179
	internal int ᜅ;

	// Token: 0x04003B4C RID: 15180
	internal ushort ᜆ;

	// Token: 0x04003B4D RID: 15181
	internal int ᜇ = 40;

	// Token: 0x04003B4E RID: 15182
	internal uint ᜈ;

	// Token: 0x04003B4F RID: 15183
	internal int ᜉ;

	// Token: 0x04003B50 RID: 15184
	internal int ᜊ;

	// Token: 0x04003B51 RID: 15185
	internal int ᜋ;
}
