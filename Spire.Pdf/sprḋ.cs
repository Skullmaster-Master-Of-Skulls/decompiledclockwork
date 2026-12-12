using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Xml;
using Spire.Pdf.Actions;

// Token: 0x02000A71 RID: 2673
internal class sprḋ
{
	// Token: 0x06005339 RID: 21305 RVA: 0x004328BC File Offset: 0x004318BC
	public sprḋ(Stream A_0, Encoding A_1, bool A_2)
	{
		if (A_1.CodePage == 65000)
		{
			byte[] array = A_1.GetPreamble();
			if (array.Length == 0)
			{
				array = spr\u1934.ᜌ;
				A_0.Write(array, 0, array.Length);
			}
		}
		this.ᜀ = sprល.ᜀ(A_0, A_1);
		this.ᜁ = new StringBuilder(2048);
		this.ᜀ.Namespaces = false;
		if (A_2)
		{
			this.ᜀ.Formatting = Formatting.Indented;
			this.ᜀ.Indentation = 1;
			this.ᜀ.IndentChar = '\t';
		}
	}

	// Token: 0x0600533A RID: 21306 RVA: 0x00432954 File Offset: 0x00431954
	public sprḋ(Stream A_0, bool A_1)
		: this(A_0, Encoding.UTF8, A_1)
	{
	}

	// Token: 0x0600533B RID: 21307 RVA: 0x00432970 File Offset: 0x00431970
	public XmlTextWriter ᜇ()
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
		return this.ᜀ;
	}

	// Token: 0x0600533C RID: 21308 RVA: 0x004329B4 File Offset: 0x004319B4
	public void ᜇ(string A_0)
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
		this.ᜀ.WriteStartDocument(true);
		this.ᜉ(A_0);
	}

	// Token: 0x0600533D RID: 21309 RVA: 0x00432A04 File Offset: 0x00431A04
	public void ᜆ()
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
		this.ᜀ.WriteEndElement();
		this.ᜀ.WriteEndDocument();
		this.ᜀ.Flush();
	}

	// Token: 0x0600533E RID: 21310 RVA: 0x00432A60 File Offset: 0x00431A60
	public void ᜉ(string A_0)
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
		this.ᜀ.WriteStartElement(A_0);
	}

	// Token: 0x0600533F RID: 21311 RVA: 0x00432AA8 File Offset: 0x00431AA8
	public void ᜈ()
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
		this.ᜀ.WriteEndElement();
	}

	// Token: 0x06005340 RID: 21312 RVA: 0x00432AF0 File Offset: 0x00431AF0
	public void ᜆ(string A_0)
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
		this.ᜀ.WriteEndElement();
	}

	// Token: 0x06005341 RID: 21313 RVA: 0x00432B38 File Offset: 0x00431B38
	public void ᜅ()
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
		this.ᜀ.WriteFullEndElement();
	}

	// Token: 0x06005342 RID: 21314 RVA: 0x00432B80 File Offset: 0x00431B80
	public void ᜅ(string A_0)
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
		this.ᜀ.WriteFullEndElement();
	}

	// Token: 0x06005343 RID: 21315 RVA: 0x00432BC8 File Offset: 0x00431BC8
	public void ᜊ(string A_0)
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
		this.ᜀ.WriteRaw(A_0);
	}

	// Token: 0x06005344 RID: 21316 RVA: 0x00432C10 File Offset: 0x00431C10
	public void ᜋ(string A_0)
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
		this.ᜆ(A_0, null);
	}

	// Token: 0x06005345 RID: 21317 RVA: 0x00432C54 File Offset: 0x00431C54
	public void ᜆ(string A_0, string A_1)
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
		this.ᜉ(A_0);
		this.ᜄ(A_1);
		this.ᜈ();
	}

	// Token: 0x06005346 RID: 21318 RVA: 0x00432CA4 File Offset: 0x00431CA4
	public void ᜇ(string A_0, string A_1)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return;
			case 2:
				goto IL_005C;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005C:
				this.ᜆ(A_0, A_1);
				num = 1;
				break;
			default:
				if (false)
				{
				}
				if (!spr\u1CC6.ᜋ(A_1))
				{
					return;
				}
				num = 2;
				break;
			}
		}
	}

	// Token: 0x06005347 RID: 21319 RVA: 0x00432D20 File Offset: 0x00431D20
	public void ᜀ(string A_0, DateTime A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_005E;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005E:
				this.ᜆ(A_0, sprᜌ.ᜃ(A_1));
				num = 0;
				break;
			default:
				if (false)
				{
				}
				if (A_1.Year <= 1)
				{
					return;
				}
				num = 1;
				break;
			}
		}
	}

	// Token: 0x06005348 RID: 21320 RVA: 0x00432DA4 File Offset: 0x00431DA4
	public void ᜃ(string A_0, int A_1)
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
		this.ᜆ(A_0, sprᜌ.ᜍ(A_1));
	}

	// Token: 0x06005349 RID: 21321 RVA: 0x00432DEC File Offset: 0x00431DEC
	public void ᜄ(string A_0)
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
		this.ᜀ.WriteString(this.ᜈ(A_0));
	}

	// Token: 0x0600534A RID: 21322 RVA: 0x00432E3C File Offset: 0x00431E3C
	public void ᜃ(string A_0, string A_1, string A_2)
	{
		if (true)
		{
		}
		if (A_1 == A_2)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			if (false)
			{
			}
			return;
		}
		this.ᜅ(A_0, A_1);
	}

	// Token: 0x0600534B RID: 21323 RVA: 0x00432E8C File Offset: 0x00431E8C
	public void ᜅ(string A_0, string A_1)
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
		this.ᜀ.WriteAttributeString(A_0, this.ᜈ(A_1));
	}

	// Token: 0x0600534C RID: 21324 RVA: 0x00432EDC File Offset: 0x00431EDC
	public void ᜀ(Stream A_0)
	{
		if (A_0 is MemoryStream)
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
					continue;
				}
				break;
			}
			if (false)
			{
			}
			this.ᜀ(((MemoryStream)A_0).GetBuffer(), 0, (int)A_0.Length);
			return;
		}
		this.ᜀ(spr\u1CC6.ᜀ(A_0), 0, (int)A_0.Length);
	}

	// Token: 0x0600534D RID: 21325 RVA: 0x00432F50 File Offset: 0x00431F50
	public void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 4;
		for (;;)
		{
			IL_0021:
			sprឈ sprឈ = new sprឈ(A_0, A_1, A_2);
			for (;;)
			{
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0034;
					case 1:
						goto IL_0056;
					case 2:
						if (sprឈ.ᜁ())
						{
							num2 = 1;
							continue;
						}
						this.ᜄ(sprឈ.ᜀ());
						this.ᜀ.WriteWhitespace(PdfNamedAction.b("辁躃", num));
						num2 = 0;
						continue;
					case 3:
						goto IL_0034;
					}
					goto IL_0021;
					IL_0034:
					num2 = 2;
				}
				IL_0056:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_009D;
				}
			}
		}
		IL_009D:
		if (false)
		{
		}
		if (true)
		{
		}
	}

	// Token: 0x0600534E RID: 21326 RVA: 0x00433008 File Offset: 0x00432008
	public string ᜈ(string A_0)
	{
		int num = 0;
		for (;;)
		{
			if (true)
			{
			}
			IEnumerator enumerator;
			switch (num)
			{
			case 1:
				return A_0;
			case 2:
				try
				{
					num = 5;
					for (;;)
					{
						switch (num)
						{
						case 1:
							num = 2;
							continue;
						case 2:
							goto IL_00DB;
						case 3:
						{
							int num2;
							this.ᜁ.Append(sprᝅ.ᜂ(num2));
							num = 0;
							continue;
						}
						case 4:
						{
							int num2;
							if (sprḋ.ᜂ(num2))
							{
								num = 3;
								continue;
							}
							break;
						}
						case 6:
						{
							if (!enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							int num2 = (int)enumerator.Current;
							num = 4;
							continue;
						}
						}
						IL_009A:
						num = 6;
						continue;
						goto IL_009A;
					}
					IL_00DB:
					goto IL_0167;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable.Dispose();
								num = 2;
								continue;
							case 1:
								if (disposable != null)
								{
									num = 0;
									continue;
								}
								goto IL_0120;
							case 2:
								goto IL_0120;
							}
							break;
							IL_0120:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0136;
							}
						}
					}
					IL_0136:
					if (false)
					{
					}
				}
				goto IL_013D;
			}
			if (!sprḋ.ᜃ(A_0))
			{
				num = 1;
				continue;
			}
			IL_013D:
			this.ᜁ.Length = 0;
			enumerator = new spr\u2333(A_0).ᜂ();
			num = 2;
		}
		return A_0;
		IL_0167:
		return this.ᜁ.ToString();
	}

	// Token: 0x0600534F RID: 21327 RVA: 0x00433198 File Offset: 0x00432198
	private static bool ᜃ(string A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_0040;
				case 2:
					goto IL_0166;
				}
				if (!spr\u1CC6.ᜋ(A_0))
				{
					num = 1;
				}
				else
				{
					IEnumerator enumerator = new spr\u2333(A_0).ᜂ();
					num = 2;
				}
			}
			IL_0040:
			IL_0142:
			if (true)
			{
			}
			return false;
			IL_0166:
			try
			{
				num = 5;
				bool flag;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						IEnumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						int num2 = (int)enumerator.Current;
						num = 1;
						continue;
					}
					case 1:
					{
						int num2;
						if (!sprḋ.ᜂ(num2))
						{
							num = 6;
							continue;
						}
						break;
					}
					case 2:
						num = 4;
						continue;
					case 3:
						goto IL_00A6;
					case 4:
						goto IL_00DF;
					case 6:
						flag = true;
						num = 3;
						continue;
					}
					IL_007F:
					num = 0;
					continue;
					goto IL_007F;
				}
				IL_00A6:
				return flag;
				IL_00DF:
				return false;
			}
			finally
			{
				for (;;)
				{
					IEnumerator enumerator;
					IDisposable disposable = enumerator as IDisposable;
					num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0125;
						case 1:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_0125;
						case 2:
							disposable.Dispose();
							num = 0;
							continue;
						}
						break;
						IL_0125:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_013B;
						}
					}
				}
				IL_013B:
				if (false)
				{
				}
			}
			goto IL_0142;
		}
		}
	}

	// Token: 0x06005350 RID: 21328 RVA: 0x00433324 File Offset: 0x00432324
	private static bool ᜂ(int A_0)
	{
		int num = 14;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 3;
				continue;
			case 1:
				num = 4;
				continue;
			case 2:
				goto IL_0152;
			case 3:
				if (A_0 > 65533)
				{
					num = 11;
					continue;
				}
				return true;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0152;
				default:
					if (false)
					{
					}
					if (A_0 != 10)
					{
						num = 9;
						continue;
					}
					return true;
				}
				break;
			case 5:
				if (A_0 >= 57344)
				{
					num = 0;
					continue;
				}
				goto IL_0062;
			case 6:
				if (A_0 != 13)
				{
					num = 12;
					continue;
				}
				return true;
			case 7:
				if (A_0 >= 65536)
				{
					num = 15;
					continue;
				}
				return false;
			case 8:
				if (A_0 > 55295)
				{
					if (true)
					{
					}
					num = 2;
					continue;
				}
				return true;
			case 9:
				num = 6;
				continue;
			case 10:
				if (A_0 >= 32)
				{
					num = 13;
					continue;
				}
				goto IL_007F;
			case 11:
				goto IL_0062;
			case 12:
				num = 10;
				continue;
			case 13:
				num = 8;
				continue;
			case 15:
				goto IL_007D;
			}
			if (A_0 != 9)
			{
				num = 1;
				continue;
			}
			return true;
			IL_0062:
			num = 7;
			continue;
			IL_007F:
			num = 5;
			continue;
			IL_0152:
			goto IL_007F;
		}
		IL_007D:
		return A_0 <= 1114111;
	}

	// Token: 0x06005351 RID: 21329 RVA: 0x004334B4 File Offset: 0x004324B4
	public static IDictionary ᜀ(spr\u2438 A_0)
	{
		int num = 8;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			IDictionary dictionary = null;
			StringBuilder stringBuilder = new StringBuilder(1024);
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num2 = 5;
				for (;;)
				{
					string text;
					string text2;
					int num3;
					switch (num2)
					{
					case 0:
						num2 = 11;
						continue;
					case 1:
						if (!dictionary.Contains(text))
						{
							num2 = 4;
							continue;
						}
						goto IL_0176;
					case 2:
						goto IL_01D1;
					case 4:
						dictionary.Add(text2, text);
						num2 = 3;
						continue;
					case 6:
						if (!A_0.ᜁ(text))
						{
							num2 = 12;
							continue;
						}
						goto IL_0176;
					case 8:
						if (!enumerator.MoveNext())
						{
							num2 = 0;
							continue;
						}
						text2 = (string)enumerator.Current;
						num2 = 13;
						continue;
					case 9:
						goto IL_00A6;
					case 10:
						num2 = 15;
						continue;
					case 11:
						goto IL_0202;
					case 12:
						num2 = 1;
						continue;
					case 13:
						if (!sprḋ.ᜂ(text2))
						{
							num2 = 10;
							continue;
						}
						break;
					case 14:
						if (num3 >= 1000)
						{
							num2 = 7;
							continue;
						}
						num2 = 6;
						continue;
					case 15:
						if (dictionary == null)
						{
							num2 = 16;
							continue;
						}
						goto IL_01D1;
					case 16:
						dictionary = sprᡕ.ᜀ();
						num2 = 2;
						continue;
					case 17:
						goto IL_00A6;
					}
					goto IL_0090;
					IL_00A6:
					num2 = 14;
					continue;
					IL_00FA:
					num2 = 8;
					continue;
					IL_0090:
					goto IL_00FA;
					IL_0176:
					string text3;
					text = string.Format(PdfNamedAction.b("ﶅ뢇\uf789펋\uf58dꆏ\uef91", num), text3, num3);
					num3++;
					num2 = 9;
					continue;
					IL_01D1:
					sprḋ.ᜀ(text2, stringBuilder);
					text3 = stringBuilder.ToString();
					text = text3;
					num3 = 1;
					num2 = 17;
				}
				IL_0202:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_024C;
						case 1:
							disposable.Dispose();
							num2 = 0;
							continue;
						case 2:
							if (disposable != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_024C;
						}
						break;
						IL_024C:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0262;
						}
					}
				}
				IL_0262:
				if (false)
				{
				}
			}
			return dictionary;
		}
		}
	}

	// Token: 0x06005352 RID: 21330 RVA: 0x00433754 File Offset: 0x00432754
	private static bool ᜂ(string A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0180;
				case 2:
					return false;
				}
				if (!spr\u1CC6.ᜋ(A_0))
				{
					num = 2;
				}
				else
				{
					if (true)
					{
					}
					bool flag = true;
					IEnumerator enumerator = new spr\u2333(A_0).ᜂ();
					num = 0;
				}
			}
			return false;
			IL_0180:
			try
			{
				num = 0;
				bool flag2;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_00F4;
					case 2:
					{
						bool flag;
						int num2;
						if (!sprḋ.ᜀ(num2, flag))
						{
							num = 7;
							continue;
						}
						flag = false;
						num = 6;
						continue;
					}
					case 3:
						num = 1;
						continue;
					case 4:
					{
						IEnumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						int num2 = (int)enumerator.Current;
						num = 2;
						continue;
					}
					case 5:
						goto IL_00B7;
					case 7:
						flag2 = false;
						num = 5;
						continue;
					}
					IL_0090:
					num = 4;
					continue;
					goto IL_0090;
				}
				IL_00B7:
				return flag2;
				IL_00F4:
				return true;
			}
			finally
			{
				for (;;)
				{
					IEnumerator enumerator;
					IDisposable disposable = enumerator as IDisposable;
					num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_013D;
						case 1:
							disposable.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_013D;
						}
						break;
						IL_013D:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0153;
						}
					}
				}
				IL_0153:
				if (false)
				{
				}
			}
			return false;
		}
		}
	}

	// Token: 0x06005353 RID: 21331 RVA: 0x004338F8 File Offset: 0x004328F8
	private static void ᜀ(string A_0, StringBuilder A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_1.Length = 0;
				int num = 2;
				for (;;)
				{
					IEnumerator enumerator;
					bool flag;
					string text;
					switch (num)
					{
					case 0:
						return;
					case 1:
						try
						{
							num = 5;
							for (;;)
							{
								switch (num)
								{
								case 1:
								{
									if (!enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									int num2 = (int)enumerator.Current;
									num = 4;
									continue;
								}
								case 2:
									num = 3;
									continue;
								case 3:
									goto IL_00E9;
								case 4:
								{
									int num2;
									A_1.Append(sprḋ.ᜀ(num2, flag) ? sprᝅ.ᜂ(num2) : text);
									flag = false;
									num = 0;
									continue;
								}
								}
								IL_00A6:
								num = 1;
								continue;
								goto IL_00A6;
							}
							IL_00E9:
							goto IL_017B;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0135;
									case 1:
										if (disposable != null)
										{
											num = 2;
											continue;
										}
										goto IL_0135;
									case 2:
										disposable.Dispose();
										num = 0;
										continue;
									}
									break;
									IL_0135:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										goto IL_014B;
									}
								}
							}
							IL_014B:
							if (false)
							{
							}
						}
						goto IL_0152;
					case 2:
						if (!spr\u1CC6.ᜋ(A_0))
						{
							num = 0;
							continue;
						}
						goto IL_0152;
					}
					break;
					IL_0152:
					text = new string('_', 1);
					flag = true;
					enumerator = new spr\u2333(A_0).ᜂ();
					num = 1;
				}
			}
			return;
			IL_017B:
			if (true)
			{
			}
			return;
		}
	}

	// Token: 0x06005354 RID: 21332 RVA: 0x00433A98 File Offset: 0x00432A98
	private static bool ᜀ(int A_0, bool A_1)
	{
		if (A_1)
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
				return sprḋ.ᜁ(A_0);
			}
		}
		return sprḋ.ᜀ(A_0);
	}

	// Token: 0x06005355 RID: 21333 RVA: 0x00433AE8 File Offset: 0x00432AE8
	private static bool ᜁ(int A_0)
	{
		int num = 52;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_013C;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			case 1:
				if (A_0 > 767)
				{
					num = 3;
					continue;
				}
				return true;
			case 2:
				num = 30;
				continue;
			case 3:
				goto IL_03B2;
			case 4:
				num = 6;
				continue;
			case 5:
				if (A_0 >= 11264)
				{
					num = 12;
					continue;
				}
				goto IL_010B;
			case 6:
				if (A_0 > 214)
				{
					num = 42;
					continue;
				}
				return true;
			case 7:
				goto IL_020A;
			case 8:
				goto IL_0131;
			case 9:
				goto IL_0505;
			case 10:
				num = 32;
				continue;
			case 11:
				if (A_0 > 8191)
				{
					num = 44;
					continue;
				}
				return true;
			case 12:
				num = 25;
				continue;
			case 13:
				goto IL_03FB;
			case 14:
				num = 34;
				continue;
			case 15:
				if (A_0 >= 248)
				{
					num = 0;
					continue;
				}
				goto IL_03B2;
			case 16:
				goto IL_02FA;
			case 17:
				goto IL_01E9;
			case 18:
				num = 31;
				continue;
			case 19:
				if (A_0 != 95)
				{
					num = 18;
					continue;
				}
				return true;
			case 20:
				goto IL_013C;
			case 21:
				if (A_0 >= 12289)
				{
					num = 43;
					continue;
				}
				goto IL_045D;
			case 22:
				if (A_0 >= 65536)
				{
					num = 7;
					continue;
				}
				return false;
			case 23:
				if (A_0 > 8591)
				{
					num = 9;
					continue;
				}
				return true;
			case 24:
				if (A_0 > 64975)
				{
					num = 48;
					continue;
				}
				return true;
			case 25:
				if (A_0 > 12271)
				{
					num = 29;
					continue;
				}
				return true;
			case 26:
				goto IL_045D;
			case 27:
				goto IL_038C;
			case 28:
				if (A_0 > 8205)
				{
					num = 8;
					continue;
				}
				return true;
			case 29:
				goto IL_010B;
			case 30:
				if (A_0 > 893)
				{
					num = 27;
					continue;
				}
				return true;
			case 31:
				if (A_0 >= 97)
				{
					num = 41;
					continue;
				}
				goto IL_02FA;
			case 32:
				if (A_0 > 246)
				{
					num = 13;
					continue;
				}
				return true;
			case 33:
				if (A_0 >= 216)
				{
					num = 10;
					continue;
				}
				goto IL_03FB;
			case 34:
				if (A_0 > 90)
				{
					num = 39;
					continue;
				}
				return true;
			case 35:
				if (A_0 > 65533)
				{
					num = 17;
					continue;
				}
				return true;
			case 36:
				if (A_0 >= 895)
				{
					num = 38;
					continue;
				}
				goto IL_04A6;
			case 37:
				if (A_0 > 122)
				{
					num = 16;
					continue;
				}
				return true;
			case 38:
				num = 11;
				continue;
			case 39:
				goto IL_04CC;
			case 40:
				if (A_0 >= 880)
				{
					num = 2;
					continue;
				}
				goto IL_038C;
			case 41:
				num = 37;
				continue;
			case 42:
				goto IL_02D4;
			case 43:
				num = 50;
				continue;
			case 44:
				goto IL_04A6;
			case 45:
				num = 28;
				continue;
			case 46:
				num = 35;
				continue;
			case 47:
				num = 23;
				continue;
			case 48:
				goto IL_017D;
			case 49:
				if (A_0 >= 63744)
				{
					num = 51;
					continue;
				}
				goto IL_017D;
			case 50:
				if (A_0 > 55295)
				{
					num = 26;
					continue;
				}
				return true;
			case 51:
				num = 24;
				continue;
			case 53:
				if (A_0 >= 65008)
				{
					num = 46;
					continue;
				}
				goto IL_01E9;
			case 54:
				if (A_0 >= 8204)
				{
					num = 45;
					continue;
				}
				goto IL_0131;
			case 55:
				if (A_0 >= 192)
				{
					num = 4;
					continue;
				}
				goto IL_02D4;
			}
			if (A_0 >= 65)
			{
				num = 14;
				continue;
			}
			goto IL_04CC;
			IL_010B:
			num = 21;
			continue;
			IL_0131:
			num = 20;
			continue;
			IL_013C:
			if (A_0 >= 8304)
			{
				num = 47;
				continue;
			}
			goto IL_0505;
			IL_017D:
			num = 53;
			continue;
			IL_01E9:
			num = 22;
			continue;
			IL_02D4:
			num = 33;
			continue;
			IL_02FA:
			num = 55;
			continue;
			IL_038C:
			num = 36;
			continue;
			IL_03B2:
			num = 40;
			continue;
			IL_03FB:
			num = 15;
			continue;
			IL_045D:
			num = 49;
			continue;
			IL_04A6:
			num = 54;
			continue;
			IL_04CC:
			num = 19;
			continue;
			IL_0505:
			num = 5;
		}
		IL_020A:
		if (true)
		{
		}
		return A_0 <= 983039;
	}

	// Token: 0x06005356 RID: 21334 RVA: 0x00434024 File Offset: 0x00433024
	private static bool ᜀ(int A_0)
	{
		int num = 7;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0 != 45)
				{
					num = 15;
					continue;
				}
				return true;
			case 1:
				if (true)
				{
				}
				num = 4;
				continue;
			case 2:
				if (A_0 != 46)
				{
					num = 1;
					continue;
				}
				return true;
			case 3:
				goto IL_006D;
			case 4:
				IL_014E:
				if (A_0 >= 48)
				{
					num = 12;
					continue;
				}
				goto IL_0160;
			case 5:
				goto IL_0160;
			case 6:
				if (A_0 > 879)
				{
					num = 3;
					continue;
				}
				return true;
			case 8:
				if (A_0 >= 768)
				{
					num = 17;
					continue;
				}
				goto IL_006D;
			case 9:
				if (A_0 >= 8255)
				{
					num = 11;
					continue;
				}
				return false;
			case 10:
				num = 8;
				continue;
			case 11:
				goto IL_0088;
			case 12:
				num = 14;
				continue;
			case 13:
				if (A_0 != 183)
				{
					num = 10;
					continue;
				}
				return true;
			case 14:
				if (A_0 > 57)
				{
					num = 5;
					continue;
				}
				return true;
			case 15:
				num = 2;
				continue;
			case 16:
				num = 0;
				continue;
			case 17:
				num = 6;
				continue;
			}
			if (!sprḋ.ᜁ(A_0))
			{
				num = 16;
				continue;
			}
			return true;
			IL_006D:
			num = 9;
			continue;
			IL_0160:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_014E;
			default:
				if (false)
				{
				}
				num = 13;
				break;
			}
		}
		IL_0088:
		return A_0 <= 8256;
	}

	// Token: 0x06005357 RID: 21335 RVA: 0x004341DC File Offset: 0x004331DC
	[Conditional("DEBUG")]
	private static void ᜀ()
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
	}

	// Token: 0x06005358 RID: 21336 RVA: 0x00434218 File Offset: 0x00433218
	[Conditional("DEBUG")]
	private static void ᜁ(string A_0)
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
	}

	// Token: 0x06005359 RID: 21337 RVA: 0x00434254 File Offset: 0x00433254
	[Conditional("DEBUG")]
	private static void ᜀ(string A_0)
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
	}

	// Token: 0x04003BDE RID: 15326
	private readonly XmlTextWriter ᜀ;

	// Token: 0x04003BDF RID: 15327
	private readonly StringBuilder ᜁ;
}
