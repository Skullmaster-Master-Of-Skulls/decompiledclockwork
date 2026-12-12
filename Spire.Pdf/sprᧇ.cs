using System;
using System.IO;
using System.Text;
using Spire.Compression;
using Spire.Pdf;
using Spire.Pdf.Actions;

// Token: 0x020008A7 RID: 2215
internal class sprᧇ : spr\u1718
{
	// Token: 0x0600447C RID: 17532 RVA: 0x0036DD78 File Offset: 0x0036CD78
	public sprᧇ()
	{
		this.ᜂ = PdfCompressionLevel.Normal;
	}

	// Token: 0x0600447D RID: 17533 RVA: 0x0036DD94 File Offset: 0x0036CD94
	public sprᧇ(PdfCompressionLevel A_0)
		: this()
	{
		this.ᜂ = A_0;
	}

	// Token: 0x0600447E RID: 17534 RVA: 0x0036DDB0 File Offset: 0x0036CDB0
	public string ᜂ()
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
		return sprᧇ.ᜁ;
	}

	// Token: 0x0600447F RID: 17535 RVA: 0x0036DDF0 File Offset: 0x0036CDF0
	public CompressionType ᜃ()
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
		return CompressionType.Zlib;
	}

	// Token: 0x06004480 RID: 17536 RVA: 0x0036DE2C File Offset: 0x0036CE2C
	public Encoding ᜀ()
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
		return Encoding.UTF8;
	}

	// Token: 0x06004481 RID: 17537 RVA: 0x0036DE6C File Offset: 0x0036CE6C
	public PdfCompressionLevel ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x06004482 RID: 17538 RVA: 0x0036DEB0 File Offset: 0x0036CEB0
	public void ᜀ(PdfCompressionLevel A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				IL_0037:
				this.ᜂ = A_0;
				num = 2;
				continue;
			case 2:
				if (true)
				{
				}
				goto IL_0052;
			}
			if (this.ᜂ != A_0)
			{
				num = 0;
				continue;
			}
			IL_0052:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0037;
			default:
				goto IL_0068;
			}
		}
		IL_0068:
		if (false)
		{
		}
	}

	// Token: 0x06004483 RID: 17539 RVA: 0x0036DF2C File Offset: 0x0036CF2C
	public byte[] ᜀ(byte[] A_0)
	{
		int num = 5;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00EE:
			num2 = 0;
			break;
		default:
			if (false)
			{
			}
			num2 = 1;
			break;
		}
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_00F9;
			case 2:
				goto IL_0057;
			}
			if (A_0 != null)
			{
				goto IL_00E5;
			}
			num2 = 2;
		}
		IL_0057:
		throw new ArgumentNullException(PdfNamedAction.b("\ue782\ue484\uf386\ue888", num));
		IL_00E5:
		byte[] array = null;
		MemoryStream memoryStream = new MemoryStream(A_0);
		goto IL_00EE;
		IL_00F9:
		try
		{
			Stream stream = this.ᜀ(memoryStream);
			try
			{
				array = sprᩏ.ᜁ(stream);
			}
			finally
			{
				num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00A6;
					case 2:
						((IDisposable)stream).Dispose();
						num2 = 0;
						continue;
					}
					if (stream == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_00A6:;
			}
			return array;
		}
		finally
		{
			num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					((IDisposable)memoryStream).Dispose();
					num2 = 2;
					continue;
				case 2:
					goto IL_00E2;
				}
				if (memoryStream == null)
				{
					break;
				}
				num2 = 1;
			}
			IL_00E2:;
		}
		goto IL_00E5;
	}

	// Token: 0x06004484 RID: 17540 RVA: 0x0036E074 File Offset: 0x0036D074
	public Stream ᜀ(Stream A_0)
	{
		int num = 9;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			if (A_0 != null)
			{
				MemoryStream memoryStream = new MemoryStream();
				PdfCompressionLevel pdfCompressionLevel = this.ᜁ();
				CompressionLevel compressionLevel = (CompressionLevel)pdfCompressionLevel;
				spr\u21F6 spr_u21F = new spr\u21F6(memoryStream, compressionLevel, false);
				byte[] array = new byte[A_0.Length];
				A_0.Position = 0L;
				A_0.Read(array, 0, array.Length);
				spr_u21F.ᜂ(array, 0, array.Length, true);
				return memoryStream;
			}
			break;
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uee86\ue788ﮊ\uf88cﮎ슐\ue792\ue794\uf296\uf898\uf69a", num));
	}

	// Token: 0x06004485 RID: 17541 RVA: 0x0036E11C File Offset: 0x0036D11C
	public byte[] ᜀ(string A_0)
	{
		int num = 16;
		for (;;)
		{
			switch (0)
			{
			default:
			{
				int num2 = 0;
				for (;;)
				{
					MemoryStream memoryStream;
					byte[] array;
					switch (num2)
					{
					case 1:
						goto IL_0044;
					case 2:
						try
						{
							Stream stream = this.ᜀ(memoryStream);
							try
							{
								if (true)
								{
								}
								array = sprᩏ.ᜁ(stream);
							}
							finally
							{
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 1:
										((IDisposable)stream).Dispose();
										num2 = 2;
										continue;
									case 2:
										goto IL_00BB;
									}
									if (stream == null)
									{
										break;
									}
									num2 = 1;
								}
								IL_00BB:;
							}
							return array;
						}
						finally
						{
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_00FE;
								case 2:
									((IDisposable)memoryStream).Dispose();
									num2 = 1;
									continue;
								}
								if (memoryStream == null)
								{
									break;
								}
								num2 = 2;
							}
							IL_00FE:;
						}
						goto IL_0101;
					}
					if (A_0 == null)
					{
						num2 = 1;
						continue;
					}
					IL_0101:
					array = null;
					byte[] bytes = this.ᜀ().GetBytes(A_0);
					memoryStream = new MemoryStream(bytes);
					num2 = 2;
				}
				IL_0044:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_005A;
				}
				break;
			}
			}
		}
		IL_005A:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uea8d\uf18f\ue691\uf593", num));
	}

	// Token: 0x06004486 RID: 17542 RVA: 0x0036E28C File Offset: 0x0036D28C
	public byte[] ᜁ(string A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num2 = 0;
				for (;;)
				{
					MemoryStream memoryStream;
					byte[] array;
					switch (num2)
					{
					case 1:
						goto IL_004C;
					case 2:
						try
						{
							Stream stream = this.ᜁ(memoryStream);
							try
							{
								array = sprᩏ.ᜁ(stream);
							}
							finally
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										((IDisposable)stream).Dispose();
										num2 = 1;
										continue;
									case 1:
										goto IL_00C5;
									}
									if (stream == null)
									{
										break;
									}
									num2 = 0;
								}
								IL_00C5:;
							}
							return array;
						}
						finally
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)memoryStream).Dispose();
									num2 = 1;
									continue;
								case 1:
									goto IL_0105;
								}
								if (memoryStream == null)
								{
									break;
								}
								num2 = 0;
							}
							IL_0105:;
						}
						goto IL_0108;
					}
					if (A_0 == null)
					{
						num2 = 1;
						continue;
					}
					IL_0108:
					array = null;
					byte[] bytes = this.ᜀ().GetBytes(A_0);
					memoryStream = new MemoryStream(bytes);
					num2 = 2;
				}
				IL_004C:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				goto Block_2;
			}
			}
		}
		Block_2:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("᭾\ue080\uf782\ue484", num));
	}

	// Token: 0x06004487 RID: 17543 RVA: 0x0036E3FC File Offset: 0x0036D3FC
	public byte[] ᜁ(byte[] A_0)
	{
		int num = 15;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_0.Length == 0)
				{
					num2 = 1;
					continue;
				}
				byte[] array = null;
				MemoryStream memoryStream = new MemoryStream(A_0);
				num2 = 3;
				continue;
			}
			case 1:
				goto IL_0121;
			case 3:
				goto IL_0141;
			case 4:
				goto IL_003B;
			}
			if (A_0 == null)
			{
				num2 = 4;
			}
			else
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
			}
		}
		IL_003B:
		throw new ArgumentNullException(PdfNamedAction.b("\ue98c\uee8e\ue590\uf292", num));
		IL_0121:
		return A_0;
		IL_0141:
		try
		{
			MemoryStream memoryStream;
			Stream stream = this.ᜁ(memoryStream);
			byte[] array;
			try
			{
				if (true)
				{
				}
				array = sprᩏ.ᜁ(stream);
			}
			finally
			{
				num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0092;
					case 1:
						((IDisposable)stream).Dispose();
						num2 = 0;
						continue;
					}
					if (stream == null)
					{
						break;
					}
					num2 = 1;
				}
				IL_0092:;
			}
			return array;
		}
		finally
		{
			num2 = 2;
			for (;;)
			{
				MemoryStream memoryStream;
				switch (num2)
				{
				case 0:
					goto IL_00D1;
				case 1:
					((IDisposable)memoryStream).Dispose();
					num2 = 0;
					continue;
				}
				if (memoryStream == null)
				{
					break;
				}
				num2 = 1;
			}
			IL_00D1:;
		}
		return A_0;
	}

	// Token: 0x06004488 RID: 17544 RVA: 0x0036E56C File Offset: 0x0036D56C
	public Stream ᜁ(Stream A_0)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				spr\u21D3 spr_u21D;
				byte[] array;
				MemoryStream memoryStream;
				switch (num2)
				{
				case 1:
				{
					int num3;
					if ((num3 = spr_u21D.ᜀ(array, 0, array.Length)) > 0)
					{
						memoryStream.Write(array, 0, num3);
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0075;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				}
				case 2:
					return memoryStream;
				case 3:
					if (true)
					{
					}
					goto IL_00A9;
				case 4:
					goto IL_004D;
				case 5:
					goto IL_00A9;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				IL_0075:
				memoryStream = new MemoryStream();
				spr_u21D = new spr\u21D3(A_0);
				array = new byte[32];
				num2 = 5;
				continue;
				IL_00A9:
				num2 = 1;
			}
			IL_004D:
			throw new ArgumentNullException(PdfNamedAction.b("\ue68eﾐ\ue392\ue094\ue396쪘\uef9a\uef9c爵삠캢", num));
		}
		}
	}

	// Token: 0x06004489 RID: 17545 RVA: 0x0036E66C File Offset: 0x0036D66C
	// Note: this type is marked as 'beforefieldinit'.
	static sprᧇ()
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
		sprᧇ.ᜁ = StreamFilters.FlateDecode.ToString();
	}

	// Token: 0x04003167 RID: 12647
	private const int ᜀ = 32;

	// Token: 0x04003168 RID: 12648
	private static string ᜁ;

	// Token: 0x04003169 RID: 12649
	private PdfCompressionLevel ᜂ;
}
