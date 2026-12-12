using System;
using System.IO;
using System.Text;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;

// Token: 0x02000A12 RID: 2578
internal class sprᩓ : spr\u1718
{
	// Token: 0x06004FAB RID: 20395 RVA: 0x00403498 File Offset: 0x00402498
	public sprᩓ()
	{
		this.ᜄ = new uint[] { 52200625U, 614125U, 7225U, 85U, 1U };
	}

	// Token: 0x06004FAC RID: 20396 RVA: 0x004034DC File Offset: 0x004024DC
	public CompressionType ᜂ()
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
		return CompressionType.ASCII85;
	}

	// Token: 0x06004FAD RID: 20397 RVA: 0x00403518 File Offset: 0x00402518
	public void ᜀ(byte[] A_0, Stream A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				for (;;)
				{
					int num2 = 0;
					bool flag = false;
					int num3 = 0;
					int num4 = 13;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							goto IL_0328;
						case 1:
							if (num2 != 0)
							{
								num4 = 5;
								continue;
							}
							this.ᜂ[0] = 0;
							this.ᜂ[1] = 0;
							this.ᜂ[2] = 0;
							this.ᜂ[3] = 0;
							A_1.Write(this.ᜂ, 0, this.ᜂ.Length);
							flag = false;
							num4 = 22;
							continue;
						case 2:
							goto IL_00BF;
						case 3:
							goto IL_024B;
						case 4:
							num4 = 1;
							continue;
						case 5:
							goto IL_013A;
						case 6:
							goto IL_0328;
						case 7:
							num4 = 19;
							continue;
						case 8:
						{
							int num5;
							if (num5 >= num2)
							{
								num4 = 14;
								continue;
							}
							A_1.WriteByte(this.ᜂ[num5]);
							num5++;
							num4 = 15;
							continue;
						}
						case 9:
							goto IL_01B9;
						case 10:
							num4 = 17;
							continue;
						case 11:
						{
							if (true)
							{
							}
							num2--;
							this.ᜃ += this.ᜄ[num2];
							this.ᜀ(num2);
							int num5 = 0;
							num4 = 3;
							continue;
						}
						case 12:
						{
							char c;
							this.ᜃ += (uint)(c - '!') * this.ᜄ[num2];
							num2++;
							num4 = 24;
							continue;
						}
						case 13:
							goto IL_01B9;
						case 14:
							return;
						case 15:
							goto IL_024B;
						case 16:
							num4 = 21;
							continue;
						case 17:
							if (num2 != 0)
							{
								num4 = 11;
								continue;
							}
							return;
						case 18:
							if (flag)
							{
								num4 = 12;
								continue;
							}
							goto IL_00BF;
						case 19:
						{
							char c2;
							switch (c2)
							{
							case '\b':
							case '\t':
							case '\n':
							case '\f':
							case '\r':
								goto IL_0318;
							case '\v':
								goto IL_0201;
							default:
								num4 = 16;
								continue;
							}
							break;
						}
						case 20:
						{
							if (num3 >= A_0.Length)
							{
								num4 = 10;
								continue;
							}
							byte b = A_0[num3];
							char c = Convert.ToChar(b);
							char c2 = c;
							num4 = 23;
							continue;
						}
						case 21:
						{
							char c2;
							if (c2 == 'z')
							{
								num4 = 4;
								continue;
							}
							goto IL_0201;
						}
						case 22:
							goto IL_0328;
						case 23:
						{
							char c2;
							if (c2 != '\0')
							{
								num4 = 7;
								continue;
							}
							goto IL_0318;
						}
						case 24:
							if (num2 == this.ᜁ.Length)
							{
								num4 = 25;
								continue;
							}
							goto IL_00BF;
						case 25:
							this.ᜀ();
							A_1.Write(this.ᜂ, 0, this.ᜂ.Length);
							this.ᜃ = 0U;
							num2 = 0;
							num4 = 2;
							continue;
						}
						break;
						IL_00BF:
						num3++;
						num4 = 9;
						continue;
						IL_01B9:
						num4 = 20;
						continue;
						IL_0201:
						flag = true;
						num4 = 6;
						continue;
						IL_024B:
						num4 = 8;
						continue;
						IL_0318:
						flag = false;
						num4 = 0;
						continue;
						IL_0328:
						num4 = 18;
					}
				}
				return;
			}
			IL_013A:
			throw new PdfException(PdfNamedAction.b("푿\uea81\ue183ꚅ\ueb87\ue289\ued8bﲍ\uf18f\uf191\ue093\uf395\uea97몙뮛\ue49d螟芡춣향袧쎩슫\ud8ad톯\udeb1\uddb3튵颷펹튻춽\ua9bfꛁꇃ\ue6c5꧇\ua4c9\ueccb迍菏金鷓鿕\ue0d7\uefd9ﳛ볝賟跡蟣跥웧", num));
		}
	}

	// Token: 0x06004FAE RID: 20398 RVA: 0x004038A8 File Offset: 0x004028A8
	public string ᜁ()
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
		return null;
	}

	// Token: 0x06004FAF RID: 20399 RVA: 0x004038E4 File Offset: 0x004028E4
	public byte[] ᜀ(byte[] A_0)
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
		return null;
	}

	// Token: 0x06004FB0 RID: 20400 RVA: 0x00403920 File Offset: 0x00402920
	public byte[] ᜀ(string A_0)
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
		return null;
	}

	// Token: 0x06004FB1 RID: 20401 RVA: 0x0040395C File Offset: 0x0040295C
	public Stream ᜀ(Stream A_0)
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
		return null;
	}

	// Token: 0x06004FB2 RID: 20402 RVA: 0x00403998 File Offset: 0x00402998
	public byte[] ᜁ(string A_0)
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
		byte[] bytes = Encoding.UTF8.GetBytes(A_0);
		MemoryStream memoryStream = new MemoryStream();
		this.ᜀ(bytes, memoryStream);
		byte[] array = new byte[memoryStream.Length];
		memoryStream.Position = 0L;
		memoryStream.Read(array, 0, (int)memoryStream.Length - 1);
		return array;
	}

	// Token: 0x06004FB3 RID: 20403 RVA: 0x00403A18 File Offset: 0x00402A18
	public byte[] ᜁ(byte[] A_0)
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
		MemoryStream memoryStream = new MemoryStream();
		this.ᜀ(A_0, memoryStream);
		byte[] array = new byte[memoryStream.Length];
		memoryStream.Position = 0L;
		memoryStream.Read(array, 0, (int)memoryStream.Length - 1);
		return array;
	}

	// Token: 0x06004FB4 RID: 20404 RVA: 0x00403A8C File Offset: 0x00402A8C
	public Stream ᜁ(Stream A_0)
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
		MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[A_0.Length];
		A_0.Position = 0L;
		A_0.Read(array, 0, (int)A_0.Length - 1);
		this.ᜀ(array, memoryStream);
		return memoryStream;
	}

	// Token: 0x06004FB5 RID: 20405 RVA: 0x00403B00 File Offset: 0x00402B00
	private void ᜀ()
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
		this.ᜀ(this.ᜂ.Length);
	}

	// Token: 0x06004FB6 RID: 20406 RVA: 0x00403B4C File Offset: 0x00402B4C
	private void ᜀ(int A_0)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_002C;
				case 1:
					goto IL_002C;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005E;
					default:
						goto IL_0056;
					}
					break;
				case 3:
					if (num >= A_0)
					{
						num2 = 2;
						continue;
					}
					goto IL_005E;
				}
				break;
				IL_002C:
				num2 = 3;
				continue;
				IL_005E:
				this.ᜂ[num] = (byte)(this.ᜃ >> 24 - num * 8);
				num++;
				num2 = 1;
			}
		}
		IL_0056:
		if (false)
		{
		}
	}

	// Token: 0x0400397C RID: 14716
	private const int ᜀ = 33;

	// Token: 0x0400397D RID: 14717
	private byte[] ᜁ = new byte[5];

	// Token: 0x0400397E RID: 14718
	private byte[] ᜂ = new byte[4];

	// Token: 0x0400397F RID: 14719
	private uint ᜃ;

	// Token: 0x04003980 RID: 14720
	private uint[] ᜄ;
}
