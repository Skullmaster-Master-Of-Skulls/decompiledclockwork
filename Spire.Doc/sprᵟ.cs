using System;
using System.Drawing;
using System.IO;
using Spire.CompoundFile.Doc;
using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields.Shape;
using Spire.Pdf.General.Paper.Base;

// Token: 0x020002CD RID: 717
internal class spr\u1D5F
{
	// Token: 0x060026B4 RID: 9908 RVA: 0x002633B0 File Offset: 0x002623B0
	internal spr\u1D5F(Document A_0, spr\u227F A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x060026B5 RID: 9909 RVA: 0x002633D4 File Offset: 0x002623D4
	internal void ᜀ(Image A_0)
	{
		int num = 15;
		int num2 = 0;
		for (;;)
		{
			MemoryStream memoryStream;
			switch (num2)
			{
			case 1:
				goto IL_0042;
			case 2:
				try
				{
					spr\u2091.ᜀ(A_0, memoryStream);
					this.ᜁ(memoryStream);
					return;
				}
				finally
				{
					for (;;)
					{
						IL_0054:
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_00A7;
							case 2:
								((IDisposable)memoryStream).Dispose();
								num2 = 0;
								continue;
							}
							if (memoryStream == null)
							{
								goto IL_00A9;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0054;
							default:
								if (false)
								{
								}
								num2 = 2;
								break;
							}
						}
					}
					IL_00A7:
					IL_00A9:;
				}
				goto IL_00AA;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			IL_00AA:
			memoryStream = new MemoryStream();
			num2 = 2;
		}
		IL_0042:
		throw new ArgumentNullException(ClipboardData.b("ᱴ\u1a76ᡸᱺ\u187c", num));
	}

	// Token: 0x060026B6 RID: 9910 RVA: 0x002634C4 File Offset: 0x002624C4
	internal void ᜁ(Stream A_0)
	{
		int num = 17;
		if (A_0 == null)
		{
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
				throw new ArgumentNullException(ClipboardData.b("Ѷ൸ॺ\u187cṾ\uec80", num));
			}
		}
		this.ᜃ(spr\u1CC6.ᜀ(A_0));
	}

	// Token: 0x060026B7 RID: 9911 RVA: 0x00263530 File Offset: 0x00262530
	internal void ᜂ(string A_0)
	{
		int num = 3;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u1CC6.ᜁ(A_0, ClipboardData.b("ཨɪŬ੮㽰ቲᡴቶ", num));
		this.ᜃ(this.ᜅ(A_0));
	}

	// Token: 0x060026B8 RID: 9912 RVA: 0x00263598 File Offset: 0x00262598
	internal Image ᜅ()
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
		return spr\u2091.ᜀ(this.ᜊ());
	}

	// Token: 0x060026B9 RID: 9913 RVA: 0x002635E0 File Offset: 0x002625E0
	internal Stream ᜊ()
	{
		byte[] array = this.ᜋ();
		if (sprὊ.ᜀ(array))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				Stream stream;
				return stream;
			}
			default:
				if (false)
				{
				}
				break;
			}
		}
		else
		{
			try
			{
				return new MemoryStream(this.ᜅ(this.ᜁ.ᜀ()));
			}
			catch (Exception)
			{
				return spr\u1CC6.ᜂ();
			}
		}
		if (true)
		{
		}
		return new MemoryStream(array);
	}

	// Token: 0x060026BA RID: 9914 RVA: 0x00263668 File Offset: 0x00262668
	internal byte[] ᜆ()
	{
		byte[] array = this.ᜋ();
		if (!sprὊ.ᜀ(array))
		{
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
				return this.ᜀ();
			}
		}
		return array;
	}

	// Token: 0x060026BB RID: 9915 RVA: 0x002636BC File Offset: 0x002626BC
	internal void ᜀ(Stream A_0)
	{
		int num = 4;
		int num2 = 1;
		for (;;)
		{
			Stream stream;
			switch (num2)
			{
			case 0:
				goto IL_003A;
			case 2:
				try
				{
					spr\u1CC6.ᜀ(stream, A_0);
					return;
				}
				finally
				{
					for (;;)
					{
						IL_004B:
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_00A6;
							case 1:
								((IDisposable)stream).Dispose();
								num2 = 0;
								continue;
							}
							if (true)
							{
							}
							if (stream == null)
							{
								goto IL_00A8;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_004B;
							default:
								if (false)
								{
								}
								num2 = 1;
								break;
							}
						}
					}
					IL_00A6:
					IL_00A8:;
				}
				goto IL_00A9;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			IL_00A9:
			stream = this.ᜊ();
			num2 = 2;
		}
		IL_003A:
		throw new ArgumentNullException(ClipboardData.b("ᥩᡫᱭᕯ፱ᥳ", num));
	}

	// Token: 0x060026BC RID: 9916 RVA: 0x002637AC File Offset: 0x002627AC
	internal void ᜃ(string A_0)
	{
		int num = 17;
		spr\u1CC6.ᜁ(A_0, ClipboardData.b("ᅶၸ\u177a\u187cㅾ\ue080\uee82\ue084", num));
		Stream stream = File.Create(A_0);
		try
		{
			this.ᜀ(stream);
		}
		finally
		{
			for (;;)
			{
				IL_002F:
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						((IDisposable)stream).Dispose();
						num2 = 2;
						continue;
					case 2:
						goto IL_0082;
					}
					if (stream == null)
					{
						goto IL_0084;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002F;
					default:
						if (false)
						{
						}
						num2 = 1;
						break;
					}
				}
			}
			IL_0082:
			IL_0084:;
		}
		if (true)
		{
		}
	}

	// Token: 0x060026BD RID: 9917 RVA: 0x00263860 File Offset: 0x00262860
	internal void ᜄ(byte[] A_0)
	{
		try
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0055:
				this.ᜂ(A_0);
				num = 2;
				break;
			default:
				if (false)
				{
				}
				num = 1;
				break;
			}
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_0053;
				case 2:
					goto IL_0066;
				case 3:
					goto IL_0075;
				}
				if (spr\u1D5F.ᜃ != null)
				{
					num = 0;
					continue;
				}
				IL_0066:
				this.ᜃ(A_0);
				num = 3;
			}
			IL_0053:
			goto IL_0055;
			IL_0075:;
		}
		catch
		{
		}
	}

	// Token: 0x060026BE RID: 9918 RVA: 0x00263904 File Offset: 0x00262904
	private void ᜂ(byte[] A_0)
	{
		int num = 6;
		try
		{
			switch (0)
			{
			default:
			{
				int num2 = 2;
				for (;;)
				{
					Stream stream;
					switch (num2)
					{
					case 0:
						goto IL_00D2;
					case 1:
						goto IL_018D;
					case 3:
						Directory.CreateDirectory(spr\u1D5F.ᜃ);
						num2 = 0;
						continue;
					case 4:
						try
						{
							stream.Write(A_0, 0, A_0.Length);
							stream.Flush();
							goto IL_0181;
						}
						finally
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_00B5;
								case 1:
									IL_00A2:
									((IDisposable)stream).Dispose();
									num2 = 0;
									continue;
								}
								if (stream != null)
								{
									num2 = 1;
									continue;
								}
								IL_00B5:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00A2;
								default:
									goto IL_00CB;
								}
							}
							IL_00CB:
							if (false)
							{
							}
						}
						goto IL_00D2;
						IL_0181:
						num2 = 1;
						continue;
					}
					if (true)
					{
					}
					if (!Directory.Exists(spr\u1D5F.ᜃ))
					{
						num2 = 3;
						continue;
					}
					IL_00D2:
					string text = string.Concat(new object[]
					{
						spr\u1D5F.ᜃ,
						Path.DirectorySeparatorChar,
						Path.GetFileName(this.ᜀ.FileName),
						ClipboardData.b("䉫", num),
						++spr\u1D5F.ᜄ,
						ClipboardData.b("䉫", num),
						spr\u17D1.ᜁ(spr\u2075.\u171B(A_0))
					});
					stream = File.Create(text);
					num2 = 4;
				}
				IL_018D:
				break;
			}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	// Token: 0x060026BF RID: 9919 RVA: 0x00263AEC File Offset: 0x00262AEC
	internal byte[] ᜁ()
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
		return this.ᜅ(this.ᜁ.ᜀ());
	}

	// Token: 0x060026C0 RID: 9920 RVA: 0x00263B38 File Offset: 0x00262B38
	internal byte[] ᜅ(string A_0)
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
		return this.ᜁ(A_0);
	}

	// Token: 0x060026C1 RID: 9921 RVA: 0x00263B80 File Offset: 0x00262B80
	private byte[] ᜁ(string A_0)
	{
		byte[] array = null;
		try
		{
			Stream stream = spr\u1DA1.ᜁ(A_0);
			try
			{
				array = spr\u1CC6.ᜀ(stream);
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_004F;
					case 2:
						IL_003D:
						((IDisposable)stream).Dispose();
						num = 0;
						continue;
					}
					if (stream != null)
					{
						num = 2;
						continue;
					}
					IL_004F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003D;
					default:
						goto IL_0065;
					}
				}
				IL_0065:
				if (false)
				{
				}
			}
		}
		catch
		{
		}
		if (true)
		{
		}
		return array;
	}

	// Token: 0x060026C2 RID: 9922 RVA: 0x00263C30 File Offset: 0x00262C30
	private byte[] ᜀ()
	{
		byte[] array = this.ᜁ();
		if (array == null)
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
				if (false)
				{
				}
				return spr\u1CC6.ᜁ();
			}
		}
		return array;
	}

	// Token: 0x060026C3 RID: 9923 RVA: 0x00263C80 File Offset: 0x00262C80
	internal string ᜉ()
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
		return this.ᜁ.ᜀ();
	}

	// Token: 0x060026C4 RID: 9924 RVA: 0x00263CC8 File Offset: 0x00262CC8
	internal void ᜄ(string A_0)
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
		this.ᜁ.ᜀ(A_0);
	}

	// Token: 0x060026C5 RID: 9925 RVA: 0x00263D10 File Offset: 0x00262D10
	internal byte[] ᜋ()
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
		return this.ᜁ.ᜁ();
	}

	// Token: 0x060026C6 RID: 9926 RVA: 0x00263D58 File Offset: 0x00262D58
	internal void ᜃ(byte[] A_0)
	{
		this.ᜂ = null;
		if (!sprὊ.ᜀ(A_0))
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
				if (true)
				{
				}
				this.ᜁ.ᜀ(null);
				return;
			}
		}
		this.ᜁ.ᜀ(spr\u1D5F.ᜁ(A_0));
	}

	// Token: 0x060026C7 RID: 9927 RVA: 0x00263DC4 File Offset: 0x00262DC4
	internal static byte[] ᜁ(byte[] A_0)
	{
		int num = 5;
		for (;;)
		{
			spr\u2091 spr_u;
			switch (num)
			{
			case 0:
				A_0 = spr\u2075.ᜀ(A_0, spr\u2075.\u1712(A_0));
				num = 1;
				continue;
			case 1:
				return A_0;
			case 2:
				try
				{
					MemoryStream memoryStream = new MemoryStream();
					try
					{
						spr_u.ᜀ(memoryStream, Spire.Pdf.General.Paper.Base.FileFormat.Png);
						A_0 = spr\u1CC6.ᜀ(memoryStream);
					}
					finally
					{
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
								goto IL_009B;
							case 2:
								IL_0089:
								((IDisposable)memoryStream).Dispose();
								num = 1;
								continue;
							}
							if (memoryStream != null)
							{
								num = 2;
								continue;
							}
							IL_009B:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0089;
							default:
								goto IL_00B1;
							}
						}
						IL_00B1:
						if (false)
						{
						}
					}
					return A_0;
				}
				finally
				{
					num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							((IDisposable)spr_u).Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_00F4;
						}
						if (spr_u == null)
						{
							break;
						}
						num = 0;
					}
					IL_00F4:;
				}
				goto IL_00F7;
			case 3:
				if (spr\u2075.ᜆ(A_0))
				{
					num = 0;
					continue;
				}
				return A_0;
			case 4:
				num = 3;
				continue;
			case 5:
				if (true)
				{
				}
				break;
			}
			if (spr\u1D5F.ᜀ(A_0))
			{
				num = 4;
				continue;
			}
			IL_00F7:
			spr_u = new spr\u2091(A_0);
			num = 2;
		}
		return A_0;
	}

	// Token: 0x060026C8 RID: 9928 RVA: 0x00263F44 File Offset: 0x00262F44
	internal bool ᜂ()
	{
		if (!this.ᜄ())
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
				if (true)
				{
				}
				return this.ᜇ();
			}
		}
		return true;
	}

	// Token: 0x060026C9 RID: 9929 RVA: 0x00263F94 File Offset: 0x00262F94
	internal ImageSize ᜍ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0089;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008B;
				default:
					if (false)
					{
					}
					this.ᜂ = (this.ᜄ() ? new ImageSize(spr\u2075.\u171A(this.ᜋ())) : new ImageSize(0, 0));
					num = 1;
					continue;
				}
				break;
			case 3:
				num = 2;
				continue;
			}
			if (this.ᜂ != null)
			{
				break;
			}
			num = 3;
		}
		IL_0089:
		IL_008B:
		if (true)
		{
		}
		return this.ᜂ;
	}

	// Token: 0x060026CA RID: 9930 RVA: 0x00264044 File Offset: 0x00263044
	internal ImageType ᜌ()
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
		return spr\u1D5F.ᜁ(this.ᜃ());
	}

	// Token: 0x060026CB RID: 9931 RVA: 0x0026408C File Offset: 0x0026308C
	internal bool ᜇ()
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
		return spr\u1CC6.ᜋ(this.ᜁ.ᜀ());
	}

	// Token: 0x060026CC RID: 9932 RVA: 0x002640D8 File Offset: 0x002630D8
	internal bool ᜈ()
	{
		if (this.ᜇ())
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
				if (true)
				{
				}
				return !this.ᜄ();
			}
		}
		return false;
	}

	// Token: 0x060026CD RID: 9933 RVA: 0x00264128 File Offset: 0x00263128
	internal bool ᜄ()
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
		return sprὊ.ᜀ(this.ᜋ());
	}

	// Token: 0x060026CE RID: 9934 RVA: 0x00264170 File Offset: 0x00263170
	internal Spire.Pdf.General.Paper.Base.FileFormat ᜃ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_005C;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009B;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				goto IL_009B;
			case 3:
				if (this.ᜇ())
				{
					num = 2;
					continue;
				}
				return Spire.Pdf.General.Paper.Base.FileFormat.Unknown;
			case 4:
				if (this.ᜁ.ᜀ().Length > 0)
				{
					num = 5;
					continue;
				}
				return Spire.Pdf.General.Paper.Base.FileFormat.Unknown;
			case 5:
				goto IL_0081;
			}
			if (this.ᜄ())
			{
				num = 0;
				continue;
			}
			num = 3;
			continue;
			IL_009B:
			num = 4;
		}
		IL_005C:
		return spr\u2075.\u171B(this.ᜋ());
		IL_0081:
		return spr\u2075.ᜁ(this.ᜁ.ᜀ());
	}

	// Token: 0x060026CF RID: 9935 RVA: 0x00264244 File Offset: 0x00263244
	internal static ImageType ᜁ(Spire.Pdf.General.Paper.Base.FileFormat A_0)
	{
		ImageType imageType;
		for (;;)
		{
			imageType = ImageType.NoImage;
			int num = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return imageType;
					default:
						if (false)
						{
						}
						switch (A_0)
						{
						case Spire.Pdf.General.Paper.Base.FileFormat.Emf:
						case Spire.Pdf.General.Paper.Base.FileFormat.Wmf:
							imageType = ImageType.Metafile;
							num = 5;
							continue;
						case Spire.Pdf.General.Paper.Base.FileFormat.Pict:
							imageType = ImageType.Pict;
							num = 4;
							continue;
						case Spire.Pdf.General.Paper.Base.FileFormat.Jpeg:
							imageType = ImageType.Jpeg;
							num = 7;
							continue;
						case Spire.Pdf.General.Paper.Base.FileFormat.Png:
							imageType = ImageType.Pict;
							num = 2;
							continue;
						case Spire.Pdf.General.Paper.Base.FileFormat.Bmp:
							imageType = ImageType.Bitmap;
							num = 1;
							continue;
						default:
							num = 8;
							continue;
						}
						break;
					}
					break;
				case 1:
					return imageType;
				case 2:
					return imageType;
				case 3:
					num = 6;
					continue;
				case 4:
					return imageType;
				case 5:
					return imageType;
				case 6:
					return imageType;
				case 7:
					return imageType;
				case 8:
					num = 9;
					continue;
				case 9:
					switch (A_0)
					{
					case Spire.Pdf.General.Paper.Base.FileFormat.XamlFixed:
					case Spire.Pdf.General.Paper.Base.FileFormat.XamlFlow:
					case Spire.Pdf.General.Paper.Base.FileFormat.XamlFlowPack:
						imageType = ImageType.Xaml;
						num = 10;
						continue;
					default:
						num = 3;
						continue;
					}
					break;
				case 10:
					return imageType;
				}
				break;
			}
		}
		return imageType;
	}

	// Token: 0x060026D0 RID: 9936 RVA: 0x00264384 File Offset: 0x00263384
	private static bool ᜀ(byte[] A_0)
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
		return spr\u1D5F.ᜀ(spr\u2075.\u171B(A_0));
	}

	// Token: 0x060026D1 RID: 9937 RVA: 0x002643CC File Offset: 0x002633CC
	private static bool ᜀ(Spire.Pdf.General.Paper.Base.FileFormat A_0)
	{
		for (;;)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0090;
				case 1:
					if (A_0 != Spire.Pdf.General.Paper.Base.FileFormat.Svg)
					{
						num = 4;
						continue;
					}
					goto IL_0090;
				case 2:
					if (true)
					{
					}
					switch (A_0)
					{
					case Spire.Pdf.General.Paper.Base.FileFormat.Emf:
					case Spire.Pdf.General.Paper.Base.FileFormat.Wmf:
					case Spire.Pdf.General.Paper.Base.FileFormat.Pict:
					case Spire.Pdf.General.Paper.Base.FileFormat.Jpeg:
					case Spire.Pdf.General.Paper.Base.FileFormat.Png:
						return true;
					case Spire.Pdf.General.Paper.Base.FileFormat.Bmp:
					case Spire.Pdf.General.Paper.Base.FileFormat.Tiff:
					case Spire.Pdf.General.Paper.Base.FileFormat.Gif:
						goto IL_0090;
					default:
						num = 3;
						continue;
					}
					break;
				case 3:
					num = 1;
					continue;
				case 4:
					num = 0;
					continue;
				}
				break;
				IL_0090:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00A6;
				}
			}
		}
		return true;
		IL_00A6:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x060026D2 RID: 9938 RVA: 0x00264488 File Offset: 0x00263488
	internal static void ᜀ(string A_0)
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
		spr\u1D5F.ᜃ = A_0;
	}

	// Token: 0x04002288 RID: 8840
	private readonly Document ᜀ;

	// Token: 0x04002289 RID: 8841
	private readonly spr\u227F ᜁ;

	// Token: 0x0400228A RID: 8842
	private ImageSize ᜂ;

	// Token: 0x0400228B RID: 8843
	private static string ᜃ;

	// Token: 0x0400228C RID: 8844
	private static int ᜄ;
}
