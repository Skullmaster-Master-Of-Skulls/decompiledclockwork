using System;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x020003D2 RID: 978
internal class sprᬔ
{
	// Token: 0x06001711 RID: 5905 RVA: 0x00117104 File Offset: 0x00116104
	public BinaryReader ᜂ()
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
		return this.ᜅ;
	}

	// Token: 0x06001712 RID: 5906 RVA: 0x00117148 File Offset: 0x00116148
	public void ᜀ(BinaryReader A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x06001713 RID: 5907 RVA: 0x0011718C File Offset: 0x0011618C
	public Stream ᜈ()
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
		return this.ᜅ.BaseStream;
	}

	// Token: 0x06001714 RID: 5908 RVA: 0x001171D4 File Offset: 0x001161D4
	public sprᬔ(BinaryReader A_0)
	{
		int num = 5;
		this.ᜄ = Encoding.GetEncoding(1252);
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uf182\ue084\ue686\ued88\uee8aﾌ", num));
		}
		this.ᜅ = A_0;
	}

	// Token: 0x06001715 RID: 5909 RVA: 0x00117220 File Offset: 0x00116220
	public void ᜁ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00BE:
			this.ᜅ.BaseStream.Close();
			num = 5;
			break;
		default:
			if (false)
			{
			}
			num = 2;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 1;
				continue;
			case 1:
				if (true)
				{
				}
				if (this.ᜅ.BaseStream != null)
				{
					num = 3;
					continue;
				}
				goto IL_0056;
			case 3:
				goto IL_00BE;
			case 4:
				return;
			case 5:
				goto IL_0056;
			}
			if (this.ᜅ != null)
			{
				num = 0;
				continue;
			}
			break;
			IL_0056:
			this.ᜅ.Close();
			this.ᜅ = null;
			num = 4;
		}
	}

	// Token: 0x06001716 RID: 5910 RVA: 0x001172F0 File Offset: 0x001162F0
	public void ᜁ(long A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_005B;
			case 2:
				this.ᜅ.BaseStream.Position = A_0;
				num = 1;
				continue;
			}
			if (!this.ᜅ.BaseStream.CanSeek)
			{
				return;
			}
			num = 2;
		}
		IL_005B:
		if (true)
		{
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			break;
		}
	}

	// Token: 0x06001717 RID: 5911 RVA: 0x00117380 File Offset: 0x00116380
	public void ᜀ(long A_0)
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
		this.ᜁ(this.ᜅ.BaseStream.Position + A_0);
	}

	// Token: 0x06001718 RID: 5912 RVA: 0x001173D4 File Offset: 0x001163D4
	public byte[] ᜀ(byte[] A_0)
	{
		int num = 10;
		if (A_0 == null)
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002C;
				}
			}
			IL_002C:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uea87ﾉ\uea8b\ue88d\uf58f\ue091", num));
		}
		Array.Reverse(A_0);
		return A_0;
	}

	// Token: 0x06001719 RID: 5913 RVA: 0x00117438 File Offset: 0x00116438
	public long ᜀ()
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
		byte[] array = this.ᜅ.ReadBytes(8);
		array = this.ᜀ(array);
		return BitConverter.ToInt64(array, 0);
	}

	// Token: 0x0600171A RID: 5914 RVA: 0x00117494 File Offset: 0x00116494
	public ulong ᜅ()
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
		byte[] array = this.ᜅ.ReadBytes(8);
		array = this.ᜀ(array);
		return BitConverter.ToUInt64(array, 0);
	}

	// Token: 0x0600171B RID: 5915 RVA: 0x001174F0 File Offset: 0x001164F0
	public int ᜇ()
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
		byte[] array = this.ᜅ.ReadBytes(4);
		array = this.ᜀ(array);
		return BitConverter.ToInt32(array, 0);
	}

	// Token: 0x0600171C RID: 5916 RVA: 0x0011754C File Offset: 0x0011654C
	public uint ᜉ()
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
		byte[] array = this.ᜅ.ReadBytes(4);
		array = this.ᜀ(array);
		return BitConverter.ToUInt32(array, 0);
	}

	// Token: 0x0600171D RID: 5917 RVA: 0x001175A8 File Offset: 0x001165A8
	public short ᜄ()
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
		byte[] array = this.ᜅ.ReadBytes(2);
		array = this.ᜀ(array);
		return BitConverter.ToInt16(array, 0);
	}

	// Token: 0x0600171E RID: 5918 RVA: 0x00117604 File Offset: 0x00116604
	public ushort ᜊ()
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
		byte[] array = this.ᜅ.ReadBytes(2);
		array = this.ᜀ(array);
		return BitConverter.ToUInt16(array, 0);
	}

	// Token: 0x0600171F RID: 5919 RVA: 0x00117660 File Offset: 0x00116660
	public byte ᜃ()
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
		return this.ᜅ.ReadByte();
	}

	// Token: 0x06001720 RID: 5920 RVA: 0x001176A8 File Offset: 0x001166A8
	public float ᜆ()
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
		byte[] array = this.ᜅ.ReadBytes(2);
		array = this.ᜀ(array);
		short num = BitConverter.ToInt16(array, 0);
		array = this.ᜅ.ReadBytes(2);
		array = this.ᜀ(array);
		short num2 = BitConverter.ToInt16(array, 0);
		float num3 = (float)num2 / 16384f;
		return (float)num + num3;
	}

	// Token: 0x06001721 RID: 5921 RVA: 0x00117730 File Offset: 0x00116730
	public byte[] ᜁ(int A_0)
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
		return this.ᜅ.ReadBytes(A_0);
	}

	// Token: 0x06001722 RID: 5922 RVA: 0x00117778 File Offset: 0x00116778
	public string ᜀ(int A_0)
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
		return this.ᜀ(A_0, false);
	}

	// Token: 0x06001723 RID: 5923 RVA: 0x001177C0 File Offset: 0x001167C0
	public string ᜀ(int A_0, bool A_1)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0049:
			num = 0;
			break;
		default:
			if (false)
			{
			}
			goto IL_0034;
		}
		string text;
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
			{
				byte[] array = this.ᜁ(A_0);
				text = Encoding.BigEndianUnicode.GetString(array, 0, array.Length);
				num = 3;
				continue;
			}
			case 1:
			{
				if (A_1)
				{
					goto IL_0049;
				}
				byte[] array2 = this.ᜁ(A_0);
				text = this.ᜄ.GetString(array2, 0, array2.Length);
				num = 2;
				continue;
			}
			case 2:
				return text;
			case 3:
				return text;
			}
			goto IL_0034;
		}
		return text;
		IL_0034:
		if (true)
		{
		}
		text = null;
		num = 1;
		goto IL_001E;
	}

	// Token: 0x06001724 RID: 5924 RVA: 0x00117874 File Offset: 0x00116874
	public int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 8;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (false)
			{
			}
			int num2 = 4;
			int num3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num3 >= A_2)
					{
						num2 = 2;
						continue;
					}
					goto IL_0060;
				case 1:
					goto IL_005E;
				case 2:
					goto IL_008B;
				case 3:
					goto IL_0060;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num3 = 0;
				num2 = 3;
				continue;
				IL_0060:
				int num4 = this.ᜅ.Read(A_0, A_1 + num3, A_2 - num3);
				num3 += num4;
				num2 = 0;
			}
			IL_005E:
			break;
			IL_008B:
			if (true)
			{
			}
			return num3;
		}
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue485ﶇ\uec89\uea8b\ueb8d\ue28f", num));
	}

	// Token: 0x04001728 RID: 5928
	internal const int ᜀ = 4;

	// Token: 0x04001729 RID: 5929
	internal const int ᜁ = 2;

	// Token: 0x0400172A RID: 5930
	internal const int ᜂ = 8;

	// Token: 0x0400172B RID: 5931
	private const float ᜃ = 16384f;

	// Token: 0x0400172C RID: 5932
	private readonly Encoding ᜄ;

	// Token: 0x0400172D RID: 5933
	private BinaryReader ᜅ;
}
