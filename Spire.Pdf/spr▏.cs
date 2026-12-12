using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base.Zip;
using Spire.Pdf.General.Paper.Drawing.Ps;

// Token: 0x020004F6 RID: 1270
internal class spr\u258F
{
	// Token: 0x060021EB RID: 8683 RVA: 0x001A13F0 File Offset: 0x001A03F0
	private spr\u258F()
	{
	}

	// Token: 0x060021EC RID: 8684 RVA: 0x001A1404 File Offset: 0x001A0404
	public static byte[] ᜀ(byte[] A_0, int A_1, PsZipMethod A_2)
	{
		byte[] array;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return array;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		MemoryStream memoryStream = new MemoryStream(A_0);
		try
		{
			array = spr\u258F.ᜀ(memoryStream, A_1, A_2);
		}
		finally
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					((IDisposable)memoryStream).Dispose();
					num = 2;
					continue;
				case 2:
					goto IL_0079;
				}
				if (memoryStream == null)
				{
					break;
				}
				num = 0;
			}
			IL_0079:;
		}
		return array;
	}

	// Token: 0x060021ED RID: 8685 RVA: 0x001A14A0 File Offset: 0x001A04A0
	public static byte[] ᜀ(Stream A_0, int A_1, PsZipMethod A_2)
	{
		int num = 2;
		MemoryStream memoryStream;
		for (;;)
		{
			Stream stream;
			switch (num)
			{
			case 0:
				try
				{
					spr\u1CC6.ᜀ(stream, memoryStream);
					goto IL_00D4;
				}
				finally
				{
					num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							((IDisposable)stream).Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_0078;
						}
						if (stream == null)
						{
							break;
						}
						num = 1;
					}
					IL_0078:;
				}
				goto IL_007B;
			case 1:
				if (true)
				{
				}
				A_1 = (int)A_0.Length;
				num = 3;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D4;
				default:
					if (false)
					{
					}
					goto IL_007B;
				}
				break;
			}
			if (A_1 == 0)
			{
				num = 1;
				continue;
			}
			IL_007B:
			memoryStream = new MemoryStream(A_1);
			stream = spr\u258F.ᜀ(A_2, A_0, CompressionMode.Decompress);
			num = 0;
		}
		IL_00D4:
		return memoryStream.ToArray();
	}

	// Token: 0x060021EE RID: 8686 RVA: 0x001A1598 File Offset: 0x001A0598
	public static byte[] ᜀ(byte[] A_0, PsZipMethod A_1)
	{
		byte[] array;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return array;
		}
		if (false)
		{
		}
		MemoryStream memoryStream = new MemoryStream(A_0);
		try
		{
			array = spr\u258F.ᜀ(memoryStream, A_1);
		}
		finally
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0070;
				case 1:
					((IDisposable)memoryStream).Dispose();
					num = 0;
					continue;
				}
				if (memoryStream == null)
				{
					goto IL_007A;
				}
				num = 1;
			}
			IL_0070:
			if (true)
			{
			}
			IL_007A:;
		}
		return array;
	}

	// Token: 0x060021EF RID: 8687 RVA: 0x001A1634 File Offset: 0x001A0634
	public static byte[] ᜀ(Stream A_0, PsZipMethod A_1)
	{
		byte[] array;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return array;
		}
		if (false)
		{
		}
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			if (true)
			{
			}
			spr\u258F.ᜀ(A_0, memoryStream, A_1);
			array = memoryStream.ToArray();
		}
		finally
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007F;
				case 2:
					((IDisposable)memoryStream).Dispose();
					num = 0;
					continue;
				}
				if (memoryStream == null)
				{
					break;
				}
				num = 2;
			}
			IL_007F:;
		}
		return array;
	}

	// Token: 0x060021F0 RID: 8688 RVA: 0x001A16D4 File Offset: 0x001A06D4
	public static int ᜀ(Stream A_0, MemoryStream A_1, PsZipMethod A_2)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0084;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		int num = (int)A_1.Position;
		Stream stream = spr\u258F.ᜀ(A_2, A_1, CompressionMode.Compress);
		try
		{
			spr\u1CC6.ᜀ(A_0, stream);
		}
		finally
		{
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					((IDisposable)stream).Dispose();
					num2 = 1;
					continue;
				case 1:
					goto IL_0081;
				}
				if (stream == null)
				{
					break;
				}
				num2 = 0;
			}
			IL_0081:;
		}
		IL_0084:
		return (int)A_1.Position - num;
	}

	// Token: 0x060021F1 RID: 8689 RVA: 0x001A1780 File Offset: 0x001A0780
	public static int ᜀ(byte[] A_0, int A_1, int A_2, Stream A_3, PsZipMethod A_4)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0087;
		}
		if (false)
		{
		}
		int num = (int)A_3.Position;
		Stream stream = spr\u258F.ᜀ(A_4, A_3, CompressionMode.Compress);
		try
		{
			if (true)
			{
			}
			stream.Write(A_0, A_1, A_2);
		}
		finally
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					((IDisposable)stream).Dispose();
					num2 = 2;
					continue;
				case 2:
					goto IL_0084;
				}
				if (stream == null)
				{
					break;
				}
				num2 = 0;
			}
			IL_0084:;
		}
		IL_0087:
		return (int)A_3.Position - num;
	}

	// Token: 0x060021F2 RID: 8690 RVA: 0x001A1830 File Offset: 0x001A0830
	private static Stream ᜀ(PsZipMethod A_0, Stream A_1, CompressionMode A_2)
	{
		int num = 1;
		for (;;)
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0027;
				case 1:
					num2 = 2;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0027;
					default:
						goto IL_0079;
					}
					break;
				}
				break;
				IL_0027:
				switch (A_0)
				{
				case PsZipMethod.Deflate:
					goto IL_0052;
				case PsZipMethod.Zlib:
					goto IL_003F;
				default:
					num2 = 1;
					break;
				}
			}
		}
		IL_003F:
		return new sprᾃ(A_1, A_2, true);
		IL_0052:
		return new sprῪ(A_1, A_2, true);
		IL_0079:
		if (true)
		{
		}
		if (false)
		{
		}
		throw new InvalidOperationException(PdfNamedAction.b("⩾\uef80\ue882\ueb84\ue886ﺈ\ue58a권\uec8eﺐﺒ\ue594\ue596ﲘ\ue89a\uee9c\uf69e캠춢薤쪦첨\udfaa얬삮햰鎲운잶\udcb8\ud8ba풼\ud9be\ua8c0ꛂꇄ\ue9c6", num));
	}
}
