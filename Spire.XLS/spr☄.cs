using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020002FC RID: 764
internal class spr\u2604 : spr\u2496
{
	// Token: 0x06002F10 RID: 12048 RVA: 0x001A4D28 File Offset: 0x001A3D28
	internal spr\u19E8 ᜅ()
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
		return this.ᜂ;
	}

	// Token: 0x06002F11 RID: 12049 RVA: 0x001A4D6C File Offset: 0x001A3D6C
	public spr᱐ ᜍ()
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

	// Token: 0x06002F12 RID: 12050 RVA: 0x001A4DB0 File Offset: 0x001A3DB0
	public spr\u20C3 ᜋ()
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
		return this.ᜆ;
	}

	// Token: 0x06002F13 RID: 12051 RVA: 0x001A4DF4 File Offset: 0x001A3DF4
	internal spr\u23D5 ᜌ()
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
		return this.ᜄ;
	}

	// Token: 0x06002F14 RID: 12052 RVA: 0x001A4E38 File Offset: 0x001A3E38
	internal sprប ᜈ()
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
		return this.ᜃ;
	}

	// Token: 0x06002F15 RID: 12053 RVA: 0x001A4E7C File Offset: 0x001A3E7C
	internal Stream ᜉ()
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
		return this.ᜁ;
	}

	// Token: 0x06002F16 RID: 12054 RVA: 0x001A4EC0 File Offset: 0x001A3EC0
	internal bool ᜄ()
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
		return this.ᜊ;
	}

	// Token: 0x06002F17 RID: 12055 RVA: 0x001A4F04 File Offset: 0x001A3F04
	internal void ᜀ(bool A_0)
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
		this.ᜊ = A_0;
	}

	// Token: 0x06002F18 RID: 12056 RVA: 0x001A4F48 File Offset: 0x001A3F48
	public static void ᜃ()
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			spr\u2604 spr_u = new spr\u2604();
			FileStream fileStream = new FileStream(RecordTableEnumerator.b("爵ȷ昹樻簽Ŀفⵃ❅⑇╉⭋恍⡏㹑❓", num), FileMode.Open, FileAccess.Read, FileShare.Read);
			try
			{
				spr_u.ᜃ(fileStream);
				spr\u20C3 spr_u20C = spr_u.ᜋ();
				spr\u1FDC spr_u1FDC = spr_u20C.ᜁ(RecordTableEnumerator.b("愵圷䠹圻尽⼿ⵁ⽃", num));
				Console.WriteLine(spr_u1FDC.Length);
			}
			finally
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_00C5;
					case 2:
						((IDisposable)fileStream).Dispose();
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C7;
					default:
						if (false)
						{
						}
						if (fileStream == null)
						{
							goto IL_00C7;
						}
						num2 = 2;
						break;
					}
				}
				IL_00C5:
				IL_00C7:;
			}
			return;
		}
		}
	}

	// Token: 0x06002F19 RID: 12057 RVA: 0x001A5038 File Offset: 0x001A4038
	private static void ᜀ(string A_0, spr᱐ A_1)
	{
		int num = 10;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
			{
				string text = Path.Combine(A_0, RecordTableEnumerator.b("\u243f⭁㙃⍅⭇㹉⍋㱍⥏籑⁓⹕ⱗ", num));
				StreamWriter streamWriter = new StreamWriter(text);
				try
				{
					for (;;)
					{
						List<spr\u1DAB> list = A_1.ᜁ();
						int num2 = 0;
						int count = list.Count;
						int num3 = 4;
						for (;;)
						{
							switch (num3)
							{
							case 0:
							{
								if (num2 >= count)
								{
									num3 = 3;
									continue;
								}
								spr\u1DAB spr_u1DAB = list[num2];
								streamWriter.WriteLine(new string('-', 20));
								streamWriter.WriteLine(RecordTableEnumerator.b("Կⱁぃ㑅ㅇ\u0349⡋瑍灏⥑摓⭕", num), spr_u1DAB.ᜁ());
								streamWriter.WriteLine(RecordTableEnumerator.b("฿⍁⥃⍅片橉㝋繍ⵏ繑瑓ፕ㙗⹙⹛❝㑟᭡ᑣ\u0365剧䩩ᝫ彭൯", num), spr_u1DAB.ᜀ(), spr_u1DAB.ᜄ());
								streamWriter.WriteLine(RecordTableEnumerator.b("\u0c3f❁≃㉅片橉㝋繍ⵏ繑瑓ѕㅗ㵙㑛⩝婟䉡ὣ坥ᕧ䙩䱫\u2d6dᡯ\u1b71ᡳት䉷婹ݻ䱽ﵿ", num), spr_u1DAB.ᜈ(), spr_u1DAB.ᜉ(), spr_u1DAB.ᜅ());
								streamWriter.WriteLine(RecordTableEnumerator.b("\u073f㝁ⵃ≅片橉㝋繍ⵏ繑瑓ቕ㥗⹙㥛ᵝ\u125fݡգብ൧偩䱫ᕭ䅯\u0f71塳噵㱷᭹ࡻ᭽쵿\ued81\ue083\uef85\uee87\uf389뚋꺍\ueb8fꂑ\ue993", num), spr_u1DAB.ᜇ(), spr_u1DAB.ᜊ(), spr_u1DAB.ᜂ());
								streamWriter.WriteLine(RecordTableEnumerator.b("ጿ㙁╃㑅㱇᥉⥋ⵍ\u244f㵑♓汕硗⅙汛⍝䱟䉡㝣ཥቧཀྵ噫乭୯䍱ॳ", num), spr_u1DAB.ᜃ(), spr_u1DAB.ᜌ());
								num2++;
								num3 = 1;
								continue;
							}
							case 1:
								goto IL_01A4;
							case 2:
								goto IL_01D2;
							case 3:
								num3 = 2;
								continue;
							case 4:
								goto IL_01A4;
							}
							break;
							IL_01A4:
							num3 = 0;
						}
					}
					IL_01D2:;
				}
				finally
				{
					if (true)
					{
					}
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 1:
							goto IL_0217;
						case 2:
							((IDisposable)streamWriter).Dispose();
							num3 = 1;
							continue;
						}
						if (streamWriter == null)
						{
							break;
						}
						num3 = 2;
					}
					IL_0217:;
				}
				break;
			}
			}
			break;
		}
	}

	// Token: 0x06002F1A RID: 12058 RVA: 0x001A527C File Offset: 0x001A427C
	private static void ᜀ(string A_0, spr\u20C3 A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				string[] array = A_1.ᜁ();
				int num = 0;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00E4;
					case 1:
					{
						try
						{
							string text;
							spr\u20C3 spr_u20C;
							spr\u2604.ᜀ(text, spr_u20C);
							goto IL_012B;
						}
						finally
						{
							num2 = 1;
							for (;;)
							{
								spr\u20C3 spr_u20C;
								switch (num2)
								{
								case 0:
									goto IL_00B4;
								case 2:
									spr_u20C.Dispose();
									num2 = 0;
									continue;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00B6;
								default:
									if (false)
									{
									}
									if (spr_u20C == null)
									{
										goto IL_00B6;
									}
									num2 = 2;
									break;
								}
							}
							IL_00B4:
							IL_00B6:;
						}
						goto IL_00B7;
						IL_012B:
						int num3;
						num3++;
						num2 = 0;
						continue;
					}
					case 2:
						goto IL_00E4;
					case 3:
						goto IL_00B7;
					case 4:
						return;
					case 5:
						goto IL_00B7;
					case 6:
					{
						string[] array2 = A_1.ᜂ();
						int num3 = 0;
						num2 = 2;
						continue;
					}
					case 7:
					{
						int num3;
						string[] array2;
						if (num3 >= array2.Length)
						{
							num2 = 4;
							continue;
						}
						string text2 = array2[num3];
						string text = Path.Combine(A_0, text2);
						Directory.CreateDirectory(text);
						spr\u20C3 spr_u20C = A_1.ᜅ(text2);
						num2 = 1;
						continue;
					}
					case 8:
					{
						if (true)
						{
						}
						if (num >= array.Length)
						{
							num2 = 6;
							continue;
						}
						string text3 = array[num];
						spr\u2604.ᜀ(A_0, text3, A_1);
						num++;
						num2 = 3;
						continue;
					}
					}
					break;
					IL_00B7:
					num2 = 8;
					continue;
					IL_00E4:
					num2 = 7;
				}
			}
			return;
		}
	}

	// Token: 0x06002F1B RID: 12059 RVA: 0x001A542C File Offset: 0x001A442C
	private static void ᜀ(string A_0, string A_1, spr\u20C3 A_2)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			byte[] array = new byte[32768];
			Stream stream = A_2.ᜁ(A_1);
			try
			{
				int num = 1;
				for (;;)
				{
					FileStream fileStream;
					switch (num)
					{
					case 0:
						goto IL_0067;
					case 2:
						try
						{
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									num = 4;
									continue;
								case 2:
								{
									int num2;
									if ((num2 = stream.Read(array, 0, 32768)) <= 0)
									{
										num = 0;
										continue;
									}
									fileStream.Write(array, 0, num2);
									num = 1;
									continue;
								}
								case 4:
									goto IL_0121;
								}
								IL_00DC:
								num = 2;
								continue;
								goto IL_00DC;
							}
							IL_0121:;
						}
						finally
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_015E;
								case 1:
									((IDisposable)fileStream).Dispose();
									num = 0;
									continue;
								}
								if (fileStream == null)
								{
									break;
								}
								num = 1;
							}
							IL_015E:;
						}
						num = 3;
						continue;
					case 3:
						goto IL_016D;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0067;
						default:
							if (false)
							{
							}
							goto IL_0097;
						}
						break;
					}
					if (A_1[0] < ' ')
					{
						num = 0;
						continue;
					}
					goto IL_0097;
					IL_0067:
					A_1 = A_1.Substring(1);
					num = 4;
					continue;
					IL_0097:
					string text = Path.Combine(A_0, A_1);
					fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None);
					num = 2;
				}
				IL_016D:;
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)stream).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_01AA;
					}
					if (stream == null)
					{
						break;
					}
					num = 0;
				}
				IL_01AA:;
			}
			return;
		}
		}
	}

	// Token: 0x06002F1C RID: 12060 RVA: 0x001A5624 File Offset: 0x001A4624
	public spr\u2604()
	{
		this.ᜁ = new MemoryStream();
		this.ᜂ();
	}

	// Token: 0x06002F1D RID: 12061 RVA: 0x001A5648 File Offset: 0x001A4648
	public spr\u2604(Stream A_0)
	{
		this.ᜃ(A_0);
	}

	// Token: 0x06002F1E RID: 12062 RVA: 0x001A5664 File Offset: 0x001A4664
	public spr\u2604(string A_0, bool A_1)
	{
		if (!A_1)
		{
			for (;;)
			{
				using (FileStream fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					this.ᜃ(fileStream);
					break;
				}
			}
		}
		else
		{
			this.ᜁ = new FileStream(A_0, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
			this.ᜂ();
		}
	}

	// Token: 0x06002F1F RID: 12063 RVA: 0x001A56C8 File Offset: 0x001A46C8
	public void ᜃ(Stream A_0)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 2:
				{
					int num3;
					if (num3 >= 0)
					{
						num2 = 3;
						continue;
					}
					return;
				}
				case 3:
				{
					int num3;
					this.ᜇ = new MemoryStream(this.ᜃ.ᜀ(this.ᜁ, num3, this));
					this.ᜈ = new MemoryStream(this.ᜃ.ᜀ(this.ᜁ, this.ᜂ.\u1712(), this));
					this.ᜉ = new sprប(this.ᜇ, this.ᜂ.ᜑ(), this.ᜈ, 0);
					this.ᜃ.ᜅ(num3);
					this.ᜃ.ᜅ(this.ᜂ.\u1712());
					goto IL_010C;
				}
				case 4:
					goto IL_0070;
				}
				if (A_0 != null)
				{
					long position = A_0.Position;
					long length = A_0.Length;
					int num4 = (int)(length - position);
					MemoryStream memoryStream = new MemoryStream(num4);
					memoryStream.SetLength((long)num4);
					A_0.Read(memoryStream.GetBuffer(), 0, num4);
					memoryStream.Position = 0L;
					this.ᜁ = memoryStream;
					this.ᜂ = new spr\u19E8(this.ᜁ);
					this.ᜄ = new spr\u23D5(this.ᜁ, this.ᜂ);
					this.ᜃ = new sprប(this, this.ᜁ, this.ᜄ, this.ᜂ);
					byte[] array = this.ᜃ.ᜀ(this.ᜁ, this.ᜂ.ᜐ(), this);
					this.ᜅ = new spr᱐(array);
					spr\u1DAB spr_u1DAB = this.ᜅ.ᜁ()[0];
					this.ᜆ = new sprឤ(this, spr_u1DAB);
					int num3 = spr_u1DAB.ᜃ();
					num2 = 2;
					continue;
				}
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
					num2 = 4;
					continue;
				}
				IL_010C:
				num2 = 0;
			}
			IL_0070:
			throw new ArgumentNullException(RecordTableEnumerator.b("䤹䠻䰽┿⍁⥃", num));
		}
		}
	}

	// Token: 0x06002F20 RID: 12064 RVA: 0x001A5908 File Offset: 0x001A4908
	private void ᜂ()
	{
		int num = 16;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜅ = new spr᱐();
		this.ᜆ = new sprឤ(this, RecordTableEnumerator.b("ᑅ❇╉㡋湍ᕏ㱑⁓\u2455⅗", num), 0);
		this.ᜁ.SetLength(512L);
		this.ᜂ = new spr\u19E8();
		this.ᜄ = new spr\u23D5();
		spr\u1DAB spr_u1DAB = this.ᜆ.ᜂ();
		spr_u1DAB.ᜀ(spr\u1DAB.EntryType.Root);
		this.ᜅ.ᜀ(spr_u1DAB);
		this.ᜃ = new sprប(this.ᜁ, this.ᜂ.ᜍ(), 512);
	}

	// Token: 0x06002F21 RID: 12065 RVA: 0x001A59DC File Offset: 0x001A49DC
	internal void ᜀ(byte[] A_0, int A_1, int A_2, spr\u19E8 A_3)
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
		ushort num = A_3.ᜍ();
		int num2 = A_3.ᜁ();
		long num3 = spr\u2604.ᜀ(A_2, num);
		this.ᜁ.Position = num3;
		this.ᜁ.Read(A_0, A_1, num2);
	}

	// Token: 0x06002F22 RID: 12066 RVA: 0x001A5A4C File Offset: 0x001A4A4C
	internal Stream ᜀ(spr\u1DAB A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			for (;;)
			{
				sprប sprប;
				Stream stream;
				Stream stream2;
				Stream stream3;
				byte[] array;
				switch (num2)
				{
				case 0:
					num2 = 7;
					continue;
				case 1:
					sprប = this.ᜉ;
					stream = this.ᜇ;
					num2 = 3;
					continue;
				case 2:
					stream2 = new MemoryStream();
					goto IL_0147;
				case 3:
					goto IL_00F2;
				case 4:
					goto IL_00F2;
				case 5:
					return stream3;
				case 6:
					if (true)
					{
					}
					num2 = 14;
					continue;
				case 7:
					if (A_0.ᜌ() < this.ᜂ.ᜉ())
					{
						num2 = 1;
						continue;
					}
					goto IL_0086;
				case 8:
					goto IL_0071;
				case 9:
					IL_0142:
					num2 = 2;
					continue;
				case 10:
					if (A_0.ᜄ() == spr\u1DAB.EntryType.Stream)
					{
						num2 = 6;
						continue;
					}
					return stream3;
				case 11:
					stream2 = new MemoryStream(array);
					goto IL_0147;
				case 13:
					if (array == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 11;
					continue;
				case 14:
					if (this.ᜉ != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_0086;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				stream3 = null;
				num2 = 10;
				continue;
				IL_0086:
				sprប = this.ᜃ;
				stream = this.ᜁ;
				num2 = 4;
				continue;
				IL_00F2:
				array = sprប.ᜀ(stream, A_0.ᜃ(), this);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0142;
				default:
					if (false)
					{
					}
					num2 = 13;
					continue;
				}
				IL_0147:
				stream3 = stream2;
				stream3.SetLength((long)((ulong)A_0.ᜌ()));
				num2 = 5;
			}
			IL_0071:
			throw new ArgumentNullException(RecordTableEnumerator.b("娾⽀㝂㝄㹆", num));
		}
		}
	}

	// Token: 0x06002F23 RID: 12067 RVA: 0x001A5C3C File Offset: 0x001A4C3C
	internal void ᜂ(spr\u1DAB A_0, Stream A_1)
	{
		int num = 16;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_003C;
			case 1:
				goto IL_00CB;
			case 2:
				if (A_1.Length >= (long)((ulong)this.ᜂ.ᜉ()))
				{
					num2 = 3;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					this.ᜀ(A_0, A_1);
					num2 = 1;
					continue;
				}
				break;
			case 3:
				if (true)
				{
				}
				this.ᜁ(A_0, A_1);
				num2 = 5;
				continue;
			case 5:
				goto IL_0060;
			}
			if (A_0 == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("⍅♇㹉㹋㝍", num));
		IL_0060:
		IL_00CB:
		A_0.ᜀ((uint)A_1.Length);
	}

	// Token: 0x06002F24 RID: 12068 RVA: 0x001A5D24 File Offset: 0x001A4D24
	private void ᜁ(spr\u1DAB A_0, Stream A_1)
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
		this.ᜂ.ᜍ();
		int num = this.ᜂ.ᜁ();
		long num2 = (long)((ulong)A_0.ᜌ());
		long length = A_1.Length;
		int num3 = (int)Math.Ceiling((double)num2 / (double)num);
		int num4 = (int)Math.Ceiling((double)length / (double)num);
		this.ᜀ(A_0, num3, num4, this.ᜃ);
		this.ᜀ(this.ᜁ, A_0.ᜃ(), A_1, this.ᜃ);
	}

	// Token: 0x06002F25 RID: 12069 RVA: 0x001A5DC8 File Offset: 0x001A4DC8
	private void ᜀ(spr\u1DAB A_0, Stream A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 1:
					goto IL_0085;
				case 2:
					goto IL_0083;
				case 3:
					if (this.ᜉ == null)
					{
						num = 5;
						continue;
					}
					goto IL_00D9;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						this.ᜇ = new MemoryStream();
						num = 1;
						continue;
					}
					break;
				case 5:
					this.ᜉ = new sprប(this.ᜇ, this.ᜂ.ᜑ(), 0);
					num = 2;
					continue;
				}
				IL_0040:
				if (this.ᜇ == null)
				{
					num = 4;
					continue;
				}
				goto IL_0085;
				goto IL_0040;
				IL_0085:
				num = 3;
			}
			IL_0083:
			IL_00D9:
			this.ᜂ.ᜑ();
			int num2 = this.ᜉ.ᜁ();
			long num3 = (long)((ulong)A_0.ᜌ());
			long length = A_1.Length;
			int num4 = (int)Math.Ceiling((double)num3 / (double)num2);
			int num5 = (int)Math.Ceiling((double)length / (double)num2);
			this.ᜀ(A_0, num4, num5, this.ᜉ);
			this.ᜀ(this.ᜇ, A_0.ᜃ(), A_1, this.ᜉ);
			return;
		}
		}
	}

	// Token: 0x06002F26 RID: 12070 RVA: 0x001A5F18 File Offset: 0x001A4F18
	private void ᜀ(Stream A_0, int A_1, Stream A_2, sprប A_3)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			long position;
			for (;;)
			{
				long num3;
				byte[] array;
				int num5;
				switch (num2)
				{
				case 0:
					goto IL_014B;
				case 2:
					goto IL_00EC;
				case 3:
					num3 = A_3.ᜆ(A_1);
					num2 = 2;
					continue;
				case 4:
					goto IL_0116;
				case 5:
					goto IL_0062;
				case 6:
					if (A_1 >= 0)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					goto IL_014D;
				case 7:
				{
					int num4;
					if ((num4 = A_2.Read(array, 0, num5)) <= 0)
					{
						num2 = 4;
						continue;
					}
					A_0.Position = num3;
					A_0.Write(array, 0, num4);
					A_1 = A_3.ᜂ(A_1);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_014B;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				}
				}
				if (A_2 == null)
				{
					num2 = 5;
					continue;
				}
				num3 = A_3.ᜆ(A_1);
				num5 = A_3.ᜁ();
				array = new byte[num5];
				position = A_2.Position;
				A_2.Position = 0L;
				num2 = 0;
				continue;
				IL_00EC:
				num2 = 7;
				continue;
				IL_014B:
				goto IL_00EC;
			}
			IL_0062:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅁぃ㑅ⵇ⭉⅋", num));
			IL_0116:
			IL_014D:
			A_2.Position = position;
			return;
		}
		}
	}

	// Token: 0x06002F27 RID: 12071 RVA: 0x001A607C File Offset: 0x001A507C
	private void ᜀ(spr\u1DAB A_0, int A_1, int A_2, sprប A_3)
	{
		int num = 1;
		for (;;)
		{
			int num2;
			int num3;
			int num4;
			switch (num)
			{
			case 0:
				if (num2 < 0)
				{
					num = 2;
					continue;
				}
				return;
			case 2:
				A_0.ᜆ(num3);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0084;
				default:
					if (false)
					{
					}
					num = 8;
					continue;
				}
				break;
			case 3:
				goto IL_0084;
			case 4:
				if (A_0.ᜐ < 0)
				{
					num = 6;
					continue;
				}
				num = 7;
				continue;
			case 5:
				return;
			case 6:
				num = 3;
				continue;
			case 7:
				num4 = A_0.ᜐ;
				goto IL_008D;
			case 8:
				return;
			}
			if (A_1 == A_2)
			{
				num = 5;
				continue;
			}
			if (true)
			{
			}
			num = 4;
			continue;
			IL_008D:
			num2 = num4;
			num3 = this.ᜀ(num2, A_1, A_2, A_3);
			num = 0;
			continue;
			IL_0084:
			num4 = A_0.ᜃ();
			goto IL_008D;
		}
	}

	// Token: 0x06002F28 RID: 12072 RVA: 0x001A617C File Offset: 0x001A517C
	private int ᜀ(int A_0, int A_1, int A_2, sprប A_3)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				if (true)
				{
				}
				num = -1;
				int num2 = 18;
				for (;;)
				{
					int num3;
					int num6;
					switch (num2)
					{
					case 0:
						num3 = A_0;
						goto IL_0219;
					case 1:
					{
						if (A_1 < A_2)
						{
							num2 = 2;
							continue;
						}
						int num4 = 0;
						num2 = 6;
						continue;
					}
					case 2:
						num2 = 8;
						continue;
					case 3:
					{
						int num5 = A_3.ᜀ(A_0, A_2 - A_1);
						num2 = 10;
						continue;
					}
					case 4:
						goto IL_00C2;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015E;
						default:
							goto IL_00B7;
						}
						break;
					case 6:
						goto IL_01A3;
					case 7:
					{
						int num5;
						num = num5;
						num2 = 5;
						continue;
					}
					case 8:
						if (A_0 < 0)
						{
							num2 = 17;
							continue;
						}
						num2 = 19;
						continue;
					case 9:
					{
						int num4;
						if (num4 >= A_2 - 1)
						{
							num2 = 13;
							continue;
						}
						A_0 = A_3.ᜂ(A_0);
						num4++;
						num2 = 15;
						continue;
					}
					case 10:
						if (A_0 < 0)
						{
							num2 = 7;
							continue;
						}
						return num;
					case 11:
						num = A_0;
						num2 = 12;
						continue;
					case 12:
						return num;
					case 13:
						goto IL_015E;
					case 14:
						return num;
					case 15:
						goto IL_01A3;
					case 16:
						if (num6 < 0)
						{
							num2 = 3;
							continue;
						}
						A_0 = num6;
						num6 = A_3.ᜂ(A_0);
						num2 = 4;
						continue;
					case 17:
						num2 = 0;
						continue;
					case 18:
						if (A_1 == A_2)
						{
							num2 = 11;
							continue;
						}
						num2 = 1;
						continue;
					case 19:
						num3 = A_3.ᜂ(A_0);
						goto IL_0219;
					case 20:
						goto IL_00C2;
					}
					break;
					IL_00C2:
					num2 = 16;
					continue;
					IL_015E:
					A_3.ᜅ(A_0);
					num2 = 14;
					continue;
					IL_01A3:
					num2 = 9;
					continue;
					IL_0219:
					num6 = num3;
					num2 = 20;
				}
			}
			IL_00B7:
			if (false)
			{
			}
			return num;
		}
		}
	}

	// Token: 0x06002F29 RID: 12073 RVA: 0x001A63B8 File Offset: 0x001A53B8
	[CLSCompliant(false)]
	public static long ᜀ(int A_0, ushort A_1)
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
		return (long)((A_0 << (int)A_1) + 512);
	}

	// Token: 0x06002F2A RID: 12074 RVA: 0x001A6400 File Offset: 0x001A5400
	[CLSCompliant(false)]
	public static long ᜀ(int A_0, ushort A_1, int A_2)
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
		return (long)((A_0 << (int)A_1) + A_2);
	}

	// Token: 0x06002F2B RID: 12075 RVA: 0x001A6444 File Offset: 0x001A5444
	public static bool ᜁ(Stream A_0)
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
		return spr\u19E8.ᜀ(A_0);
	}

	// Token: 0x06002F2C RID: 12076 RVA: 0x001A6488 File Offset: 0x001A5488
	internal spr\u1DAB ᜀ(string A_0, spr\u1DAB.EntryType A_1)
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
		spr\u1DAB spr_u1DAB = new spr\u1DAB(A_0, A_1, this.ᜅ.ᜁ().Count);
		this.ᜅ.ᜀ(spr_u1DAB);
		spr\u1DAB spr_u1DAB2 = spr_u1DAB;
		DateTime now;
		spr_u1DAB.ᜁ(now = DateTime.Now);
		spr_u1DAB2.ᜀ(now);
		return spr_u1DAB;
	}

	// Token: 0x06002F2D RID: 12077 RVA: 0x001A64FC File Offset: 0x001A54FC
	internal void ᜁ(spr\u1DAB A_0)
	{
		int num = 13;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (A_0.ᜄ() == spr\u1DAB.EntryType.Stream)
				{
					num2 = 2;
					continue;
				}
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0030;
				default:
					if (false)
					{
					}
					this.ᜃ.ᜅ(A_0.ᜃ());
					A_0.ᜆ(-1);
					num2 = 3;
					continue;
				}
				break;
			case 3:
				return;
			case 4:
				goto IL_0038;
			}
			goto IL_002D;
			IL_0030:
			num2 = 4;
			continue;
			IL_002D:
			if (A_0 == null)
			{
				goto IL_0030;
			}
			A_0.ᜀ(spr\u1DAB.EntryType.Invalid);
			if (true)
			{
			}
			num2 = 1;
		}
		IL_0038:
		throw new ArgumentNullException(RecordTableEnumerator.b("❂ⱄ㕆ⱈ⡊㥌⁎⍐⩒ၔ㥖ⵘ⥚\u245c", num));
	}

	// Token: 0x06002F2E RID: 12078 RVA: 0x001A65D0 File Offset: 0x001A55D0
	internal int ᜀ(spr\u1DAB A_0, long A_1, byte[] A_2, int A_3)
	{
		int num = 0;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		throw new Exception(RecordTableEnumerator.b("戵倷弹᰻匽┿㙁ⱃ⥅ⱇ橉⍋㱍灏㵑\u2453㍕⩗㭙⡛㝝ཟౡ䑣ཥ᭧䩩ɫŭѯ剱ᵳ᭵ࡷᙹ\u197b\u137d\ue57f\uec81\uf083\ue385\uec87ꒉ", num));
	}

	// Token: 0x06002F2F RID: 12079 RVA: 0x001A6628 File Offset: 0x001A5628
	internal void ᜀ(spr\u1DAB A_0, long A_1, byte[] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
		{
			long num3;
			for (;;)
			{
				if (true)
				{
				}
				this.ᜂ.ᜍ();
				int num = this.ᜂ.ᜁ();
				long num2 = (long)((ulong)A_0.ᜌ());
				num3 = A_1 + (long)A_4;
				int num4 = (int)Math.Ceiling((double)num2 / (double)num);
				int num5 = (int)Math.Ceiling((double)num3 / (double)num);
				int num6 = 6;
				for (;;)
				{
					int num8;
					int num9;
					int num11;
					switch (num6)
					{
					case 0:
						this.ᜀ(A_0, num4, num5, this.ᜃ);
						num6 = 2;
						continue;
					case 1:
					{
						if (A_4 <= 0)
						{
							num6 = 3;
							continue;
						}
						int num7 = Math.Min(A_4, num8 - num9);
						long num10 = this.ᜃ.ᜆ(num11) + (long)num9;
						this.ᜁ.Position = num10;
						this.ᜁ.Write(A_2, A_3, num7);
						num9 = 0;
						A_3 += num7;
						A_4 -= num7;
						num11 = this.ᜃ.ᜂ(num11);
						goto IL_0116;
					}
					case 2:
						goto IL_012E;
					case 3:
						goto IL_01B7;
					case 4:
						goto IL_0197;
					case 5:
						goto IL_0197;
					case 6:
						if (num5 <= num4)
						{
							goto IL_012E;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0116;
						default:
							if (false)
							{
							}
							num6 = 0;
							continue;
						}
						break;
					}
					break;
					IL_0116:
					num6 = 5;
					continue;
					IL_012E:
					num11 = A_0.ᜃ();
					num8 = this.ᜃ.ᜁ();
					int num12 = num8;
					this.ᜀ(A_0, A_1, ref num12, ref num11);
					A_0.ᜐ = num11;
					A_0.ᜑ = num12;
					num9 = (int)(A_1 % (long)num8);
					num6 = 4;
					continue;
					IL_0197:
					num6 = 1;
				}
			}
			IL_01B7:
			A_0.ᜀ((uint)Math.Max((long)((ulong)A_0.ᜌ()), num3));
			return;
		}
		}
	}

	// Token: 0x06002F30 RID: 12080 RVA: 0x001A6804 File Offset: 0x001A5804
	private void ᜀ(spr\u1DAB A_0, long A_1, ref int A_2, ref int A_3)
	{
		for (;;)
		{
			if (true)
			{
			}
			int num = this.ᜃ.ᜁ();
			int num2 = 6;
			for (;;)
			{
				long num3;
				long num5;
				switch (num2)
				{
				case 0:
					num2 = 12;
					continue;
				case 1:
				{
					int num4;
					num3 = A_1 + (long)num - (long)num4;
					goto IL_0138;
				}
				case 2:
					A_2 = A_0.ᜑ;
					A_3 = A_0.ᜐ;
					num2 = 7;
					continue;
				case 3:
					return;
				case 4:
					if ((long)A_2 > A_1)
					{
						num2 = 3;
						continue;
					}
					A_3 = this.ᜃ.ᜂ(A_3);
					A_2 += num;
					num2 = 10;
					continue;
				case 5:
					goto IL_00C8;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0161;
					default:
						if (false)
						{
						}
						if (A_0.ᜐ >= 0)
						{
							num2 = 11;
							continue;
						}
						goto IL_00C8;
					}
					break;
				case 7:
					goto IL_00C8;
				case 8:
					if ((long)A_0.ᜑ <= num5)
					{
						num2 = 2;
						continue;
					}
					Debugger.Break();
					num2 = 5;
					continue;
				case 9:
				{
					int num4;
					if (num4 <= 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_0161;
				}
				case 10:
					goto IL_00C8;
				case 11:
				{
					int num4 = (int)A_1 % num;
					num2 = 9;
					continue;
				}
				case 12:
					num3 = A_1;
					goto IL_0138;
				}
				break;
				IL_00C8:
				num2 = 4;
				continue;
				IL_0138:
				num5 = num3;
				num2 = 8;
				continue;
				IL_0161:
				num2 = 1;
			}
		}
	}

	// Token: 0x06002F31 RID: 12081 RVA: 0x001A6988 File Offset: 0x001A5988
	public spr\u20C3 ᜇ()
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
		return this.ᜆ;
	}

	// Token: 0x06002F32 RID: 12082 RVA: 0x001A69CC File Offset: 0x001A59CC
	public void ᜆ()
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
		this.ᜆ.ᜄ();
		this.ᜁ();
		this.ᜀ();
		this.ᜃ.ᜀ(this.ᜁ, this.ᜄ, this.ᜂ);
		this.ᜄ.ᜀ(this.ᜁ, this.ᜂ);
		this.ᜂ.ᜂ(this.ᜁ);
		this.ᜁ.Position = 0L;
	}

	// Token: 0x06002F33 RID: 12083 RVA: 0x001A6A70 File Offset: 0x001A5A70
	public void ᜂ(Stream A_0)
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
		this.ᜆ();
		this.ᜀ(A_0);
	}

	// Token: 0x06002F34 RID: 12084 RVA: 0x001A6AB8 File Offset: 0x001A5AB8
	private void ᜀ(Stream A_0)
	{
		MemoryStream memoryStream;
		for (;;)
		{
			memoryStream = this.ᜁ as MemoryStream;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					byte[] array;
					int num2;
					if ((num2 = this.ᜁ.Read(array, 0, 32768)) > 0)
					{
						A_0.Write(array, 0, num2);
						num = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0052;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				}
				case 1:
					goto IL_0052;
				case 2:
				{
					if (memoryStream != null)
					{
						num = 4;
						continue;
					}
					byte[] array = new byte[32768];
					if (true)
					{
					}
					num = 3;
					continue;
				}
				case 3:
					goto IL_0079;
				case 4:
					goto IL_003F;
				case 5:
					return;
				}
				break;
				IL_0079:
				num = 0;
				continue;
				IL_0052:
				goto IL_0079;
			}
		}
		IL_003F:
		memoryStream.WriteTo(A_0);
	}

	// Token: 0x06002F35 RID: 12085 RVA: 0x001A6B90 File Offset: 0x001A5B90
	private void ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 1:
					num = 3;
					continue;
				case 2:
					goto IL_0093;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0040;
					default:
						if (false)
						{
						}
						if (this.ᜇ.Length == 0L)
						{
							num = 2;
							continue;
						}
						goto IL_0095;
					}
					break;
				}
				goto IL_0038;
				IL_0040:
				num = 1;
				continue;
				IL_0038:
				if (this.ᜇ != null)
				{
					goto IL_0040;
				}
				break;
			}
			return;
			IL_0093:
			return;
			IL_0095:
			int num2 = (int)Math.Ceiling((double)this.ᜇ.Length / (double)this.ᜂ.ᜁ());
			spr\u1DAB spr_u1DAB = this.ᜅ.ᜁ()[0];
			int num3 = spr_u1DAB.ᜃ();
			int num4 = (int)Math.Ceiling(spr_u1DAB.ᜌ() / (double)this.ᜃ.ᜁ());
			num3 = this.ᜀ(num3, num4, num2, this.ᜃ);
			this.ᜀ(this.ᜁ, num3, this.ᜇ, this.ᜃ);
			spr\u1DAB spr_u1DAB2 = this.ᜅ.ᜁ()[0];
			spr_u1DAB2.ᜆ(num3);
			spr_u1DAB2.ᜀ((uint)this.ᜇ.Length);
			MemoryStream memoryStream = new MemoryStream();
			this.ᜉ.ᜀ(memoryStream, this.ᜂ.ᜁ());
			num2 = (int)Math.Ceiling((double)memoryStream.Length / (double)this.ᜂ.ᜁ());
			num3 = this.ᜀ(this.ᜂ.\u1712(), this.ᜂ.ᜆ(), num2, this.ᜃ);
			this.ᜀ(this.ᜁ, num3, memoryStream, this.ᜃ);
			this.ᜂ.ᜄ(num3);
			this.ᜂ.ᜑ();
			this.ᜂ.ᜆ(num2);
			return;
		}
		}
	}

	// Token: 0x06002F36 RID: 12086 RVA: 0x001A6D78 File Offset: 0x001A5D78
	private void ᜀ()
	{
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream;
			int num;
			int num2;
			for (;;)
			{
				memoryStream = new MemoryStream();
				this.ᜅ.ᜀ(memoryStream);
				num = (int)Math.Ceiling((double)memoryStream.Length / (double)this.ᜂ.ᜁ());
				num2 = this.ᜂ.ᜐ();
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00B2;
					case 1:
						goto IL_00CC;
					case 2:
						if (num2 < 0)
						{
							num3 = 3;
							continue;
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
							num3 = 0;
							continue;
						}
						break;
					case 3:
						if (true)
						{
						}
						num3 = 1;
						continue;
					}
					break;
				}
			}
			IL_00B2:
			int num4 = this.ᜃ.ᜃ(num2);
			goto IL_00CF;
			IL_00CC:
			num4 = 0;
			IL_00CF:
			int num5 = num4;
			int num6;
			this.ᜂ.ᜂ(num6 = this.ᜀ(num2, num5, num, this.ᜃ));
			num2 = num6;
			this.ᜀ(this.ᜁ, num2, memoryStream, this.ᜃ);
			return;
		}
		}
	}

	// Token: 0x06002F37 RID: 12087 RVA: 0x001A6E8C File Offset: 0x001A5E8C
	public void ᜀ(string A_0)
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
		{
			if (false)
			{
			}
			FileStream fileStream = new FileStream(A_0, FileMode.Create, FileAccess.Write, FileShare.None);
			try
			{
				this.ᜂ(fileStream);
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
						((IDisposable)fileStream).Dispose();
						num = 0;
						continue;
					}
					if (fileStream == null)
					{
						break;
					}
					num = 1;
				}
				IL_0070:;
			}
			break;
		}
		}
	}

	// Token: 0x06002F38 RID: 12088 RVA: 0x001A6F28 File Offset: 0x001A5F28
	public void ᜊ()
	{
		int num = 1;
		for (;;)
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
				switch (num)
				{
				case 0:
					return;
				case 2:
					goto IL_005C;
				}
				if (this.ᜆ != null)
				{
					num = 2;
					continue;
				}
				return;
			}
			IL_005C:
			this.ᜆ.ᜃ();
			this.ᜆ = null;
			this.ᜁ.Dispose();
			this.ᜁ = null;
			this.ᜂ = null;
			this.ᜃ = null;
			this.ᜅ = null;
			num = 0;
		}
	}

	// Token: 0x04001523 RID: 5411
	private const string ᜀ = "Root Entry";

	// Token: 0x04001524 RID: 5412
	private Stream ᜁ;

	// Token: 0x04001525 RID: 5413
	private spr\u19E8 ᜂ;

	// Token: 0x04001526 RID: 5414
	private sprប ᜃ;

	// Token: 0x04001527 RID: 5415
	private spr\u23D5 ᜄ;

	// Token: 0x04001528 RID: 5416
	private spr᱐ ᜅ;

	// Token: 0x04001529 RID: 5417
	private sprឤ ᜆ;

	// Token: 0x0400152A RID: 5418
	private Stream ᜇ;

	// Token: 0x0400152B RID: 5419
	private Stream ᜈ;

	// Token: 0x0400152C RID: 5420
	private sprប ᜉ;

	// Token: 0x0400152D RID: 5421
	private bool ᜊ;
}
