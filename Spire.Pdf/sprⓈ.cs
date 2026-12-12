using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020005A1 RID: 1441
internal class spr\u24C8
{
	// Token: 0x060029C2 RID: 10690 RVA: 0x0020A71C File Offset: 0x0020971C
	public static MemoryStream ᜀ(Stream A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			long position;
			MemoryStream memoryStream;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006A;
					default:
						goto IL_00F1;
					}
					break;
				case 2:
					if (num3 < 2048)
					{
						num2 = 1;
						continue;
					}
					goto IL_0053;
				case 3:
					goto IL_0051;
				case 4:
					goto IL_0053;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				position = A_0.Position;
				A_0.Seek(0L, SeekOrigin.Begin);
				memoryStream = new MemoryStream((int)A_0.Length);
				byte[] array = new byte[2048];
				num2 = 4;
				continue;
				IL_006A:
				num2 = 2;
				continue;
				IL_0053:
				num3 = A_0.Read(array, 0, 2048);
				memoryStream.Write(array, 0, num3);
				goto IL_006A;
			}
			IL_0051:
			throw new ArgumentNullException(PdfNamedAction.b("ﺌﮎ\ue390\uf692\uf494殺", num));
			IL_00F1:
			if (false)
			{
			}
			A_0.Seek(position, SeekOrigin.Begin);
			return memoryStream;
		}
		}
	}

	// Token: 0x060029C3 RID: 10691 RVA: 0x0020A82C File Offset: 0x0020982C
	public static void ᜀ(byte A_0, byte A_1, byte A_2, byte A_3, out byte A_4, out byte A_5, out byte A_6)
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
		float num = (float)A_0 / 255f;
		float num2 = (float)A_1 / 255f;
		float num3 = (float)A_2 / 255f;
		float num4 = (float)A_3 / 255f;
		float num5 = num * (1f - num4) + num4;
		float num6 = num2 * (1f - num4) + num4;
		float num7 = num3 * (1f - num4) + num4;
		num5 = (1f - num5) * 255f + 0.5f;
		num6 = (1f - num6) * 255f + 0.5f;
		num7 = (1f - num7) * 255f + 0.5f;
		A_4 = (byte)(num5 * 255f);
		A_5 = (byte)(num6 * 255f);
		A_6 = (byte)(num7 * 255f);
	}
}
