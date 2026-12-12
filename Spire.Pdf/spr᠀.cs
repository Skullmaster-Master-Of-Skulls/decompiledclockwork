using System;
using System.IO;
using Spire.Pdf.General.Paper.Base.Zip;

// Token: 0x02000BC0 RID: 3008
internal class spr\u1800 : Stream
{
	// Token: 0x06005E44 RID: 24132 RVA: 0x004B18B0 File Offset: 0x004B08B0
	public spr\u1800(Stream A_0, spr\u1AE9 A_1, CryptoMode A_2)
	{
		this.ᜀ = A_1;
		this.ᜂ = A_0;
		this.ᜁ = A_2;
	}

	// Token: 0x06005E45 RID: 24133 RVA: 0x004B18D8 File Offset: 0x004B08D8
	public virtual bool ᜀ()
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
		return this.ᜁ == CryptoMode.Decrypt;
	}

	// Token: 0x06005E46 RID: 24134 RVA: 0x004B191C File Offset: 0x004B091C
	public virtual bool ᜁ()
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
		return false;
	}

	// Token: 0x06005E47 RID: 24135 RVA: 0x004B1958 File Offset: 0x004B0958
	public virtual bool ᜂ()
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
		return this.ᜁ == CryptoMode.Encrypt;
	}

	// Token: 0x06005E48 RID: 24136 RVA: 0x004B199C File Offset: 0x004B099C
	public virtual long ᜅ()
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
		throw new NotImplementedException();
	}

	// Token: 0x06005E49 RID: 24137 RVA: 0x004B19DC File Offset: 0x004B09DC
	public virtual long ᜃ()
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
		throw new NotImplementedException();
	}

	// Token: 0x06005E4A RID: 24138 RVA: 0x004B1A1C File Offset: 0x004B0A1C
	public virtual void ᜀ(long A_0)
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
		throw new NotImplementedException();
	}

	// Token: 0x06005E4B RID: 24139 RVA: 0x004B1A5C File Offset: 0x004B0A5C
	public virtual int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			for (;;)
			{
				int num2;
				int num3;
				byte[] array;
				switch (num)
				{
				case 0:
					if (num2 >= num3)
					{
						num = 4;
						continue;
					}
					A_0[A_1 + num2] = array[num2];
					num2++;
					num = 3;
					continue;
				case 1:
					goto IL_005B;
				case 3:
					goto IL_00CA;
				case 4:
					return num3;
				case 5:
					goto IL_00CA;
				}
				if (this.ᜁ == CryptoMode.Encrypt)
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				byte[] array2 = new byte[A_2];
				num3 = this.ᜂ.Read(array2, 0, A_2);
				array = this.ᜀ.ᜁ(array2, num3);
				num2 = 0;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C4;
				default:
					if (false)
					{
					}
					num = 5;
					continue;
				}
				IL_00CA:
				num = 0;
			}
			IL_005B:
			IL_00C4:
			throw new NotImplementedException();
		}
		}
	}

	// Token: 0x06005E4C RID: 24140 RVA: 0x004B1B54 File Offset: 0x004B0B54
	public virtual void ᜁ(byte[] A_0, int A_1, int A_2)
	{
		int num = 1;
		byte[] array;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				array = new byte[A_2];
				int num2 = 0;
				goto IL_0072;
			}
			case 2:
			{
				int num2;
				if (num2 >= A_2)
				{
					num = 9;
					continue;
				}
				array[num2] = A_0[A_1 + num2];
				num2++;
				if (true)
				{
				}
				num = 11;
				continue;
			}
			case 3:
				goto IL_00D8;
			case 4:
				if (A_2 == 0)
				{
					num = 7;
					continue;
				}
				num = 5;
				continue;
			case 5:
				if (A_1 == 0)
				{
					array = A_0;
					num = 3;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0072;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			case 6:
				goto IL_00A2;
			case 7:
				return;
			case 8:
				goto IL_0053;
			case 9:
				num = 6;
				continue;
			case 10:
				goto IL_0051;
			case 11:
				goto IL_0053;
			}
			if (this.ᜁ == CryptoMode.Decrypt)
			{
				num = 10;
				continue;
			}
			num = 4;
			continue;
			IL_0053:
			num = 2;
			continue;
			IL_0072:
			num = 8;
		}
		IL_0051:
		throw new NotImplementedException();
		IL_00A2:
		IL_00D8:
		byte[] array2 = this.ᜀ.ᜀ(array, A_2);
		this.ᜂ.Write(array2, 0, array2.Length);
	}

	// Token: 0x06005E4D RID: 24141 RVA: 0x004B1CA0 File Offset: 0x004B0CA0
	public virtual void ᜄ()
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
	}

	// Token: 0x06005E4E RID: 24142 RVA: 0x004B1CDC File Offset: 0x004B0CDC
	public virtual long ᜀ(long A_0, SeekOrigin A_1)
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
		throw new NotImplementedException();
	}

	// Token: 0x06005E4F RID: 24143 RVA: 0x004B1D1C File Offset: 0x004B0D1C
	public virtual void ᜁ(long A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		throw new NotImplementedException();
	}

	// Token: 0x04004087 RID: 16519
	private readonly spr\u1AE9 ᜀ;

	// Token: 0x04004088 RID: 16520
	private readonly CryptoMode ᜁ;

	// Token: 0x04004089 RID: 16521
	private readonly Stream ᜂ;
}
