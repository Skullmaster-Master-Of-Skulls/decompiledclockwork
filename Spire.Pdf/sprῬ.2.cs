using System;
using System.IO;
using Spire.Pdf.General.Paper.Drawing.Fonts.EmbeddedOpenType.LzComp;

// Token: 0x02000BBD RID: 3005
internal class sprῬ
{
	// Token: 0x06005E33 RID: 24115 RVA: 0x004B0D84 File Offset: 0x004AFD84
	public sprῬ()
	{
		this.ᜂ = RleDecoderState.Initial;
	}

	// Token: 0x06005E34 RID: 24116 RVA: 0x004B0DA0 File Offset: 0x004AFDA0
	public byte[] ᜀ(byte A_0)
	{
		for (;;)
		{
			RleDecoderState rleDecoderState = this.ᜂ;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch (rleDecoderState)
					{
					case RleDecoderState.Initial:
						goto IL_009F;
					case RleDecoderState.Normal:
						num = 1;
						continue;
					case RleDecoderState.SeenEscape:
						num = 6;
						continue;
					case RleDecoderState.NeedBytes:
						goto IL_00EF;
					default:
						num = 4;
						continue;
					}
					break;
				case 1:
					if (A_0 == this.ᜁ)
					{
						num = 2;
						continue;
					}
					goto IL_0096;
				case 2:
					goto IL_0133;
				case 3:
					goto IL_00D2;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E2;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 5:
					goto IL_00ED;
				case 6:
					if (A_0 == 0)
					{
						goto IL_00E2;
					}
					goto IL_00B3;
				}
				break;
				IL_00E2:
				num = 5;
			}
		}
		IL_0096:
		return this.ᜀ(A_0, 1);
		IL_009F:
		this.ᜁ = A_0;
		this.ᜂ = RleDecoderState.Normal;
		return sprὊ.ᜀ;
		IL_00B3:
		this.ᜀ = (int)A_0;
		this.ᜂ = RleDecoderState.NeedBytes;
		return sprὊ.ᜀ;
		IL_00D2:
		return sprὊ.ᜀ;
		IL_00ED:
		this.ᜂ = RleDecoderState.Normal;
		return this.ᜀ(this.ᜁ, 1);
		IL_00EF:
		this.ᜂ = RleDecoderState.Normal;
		return this.ᜀ(A_0, this.ᜀ);
		IL_0133:
		this.ᜂ = RleDecoderState.SeenEscape;
		return sprὊ.ᜀ;
	}

	// Token: 0x06005E35 RID: 24117 RVA: 0x004B0EE8 File Offset: 0x004AFEE8
	private byte[] ᜀ(byte A_0, int A_1)
	{
		byte[] array;
		for (;;)
		{
			IL_0018:
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_007F:
				goto IL_0059;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				array = new byte[A_1];
				num = 0;
				num2 = 1;
				break;
			}
			for (;;)
			{
				IL_0002:
				switch (num2)
				{
				case 0:
					if (num >= A_1)
					{
						num2 = 3;
						continue;
					}
					array[num] = A_0;
					num++;
					num2 = 2;
					continue;
				case 1:
					goto IL_0057;
				case 2:
					goto IL_007F;
				case 3:
					return array;
				}
				goto IL_0018;
			}
			IL_0057:
			IL_0059:
			num2 = 0;
			goto IL_0002;
		}
		return array;
	}

	// Token: 0x06005E36 RID: 24118 RVA: 0x004B0F78 File Offset: 0x004AFF78
	public static byte[] ᜀ(byte[] A_0)
	{
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream = new MemoryStream();
			byte[] array2;
			try
			{
				for (;;)
				{
					sprῬ sprῬ = new sprῬ();
					int num = 0;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							byte[] array;
							if (array.Length > 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_00A9;
						}
						case 1:
							goto IL_0076;
						case 2:
							goto IL_00A9;
						case 3:
						{
							byte[] array;
							memoryStream.Write(array, 0, array.Length);
							num2 = 2;
							continue;
						}
						case 4:
							goto IL_00CF;
						case 5:
						{
							if (num >= A_0.Length)
							{
								num2 = 6;
								continue;
							}
							byte[] array = sprῬ.ᜀ(A_0[num]);
							num2 = 0;
							continue;
						}
						case 6:
							array2 = memoryStream.ToArray();
							num2 = 4;
							continue;
						case 7:
							goto IL_0076;
						}
						break;
						IL_0076:
						num2 = 5;
						continue;
						IL_00A9:
						num++;
						num2 = 7;
					}
				}
				IL_00CF:;
			}
			finally
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_010E;
					case 2:
						goto IL_00FD;
					}
					if (memoryStream != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_010E;
					IL_00FD:
					((IDisposable)memoryStream).Dispose();
					num2 = 1;
					continue;
					IL_010E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00FD;
					default:
						goto IL_0124;
					}
				}
				IL_0124:
				if (false)
				{
				}
			}
			if (true)
			{
			}
			return array2;
		}
		}
	}

	// Token: 0x0400407F RID: 16511
	private int ᜀ;

	// Token: 0x04004080 RID: 16512
	private byte ᜁ;

	// Token: 0x04004081 RID: 16513
	private RleDecoderState ᜂ;
}
