using System;
using System.IO;
using System.Text;
using Spire.CompoundFile.Doc;

// Token: 0x020001F5 RID: 501
internal class sprᧅ : TextReader
{
	// Token: 0x060015F6 RID: 5622 RVA: 0x00162FCC File Offset: 0x00161FCC
	public sprᧅ(Stream A_0, Encoding A_1)
	{
		if (A_1 == null)
		{
			A_1 = Encoding.UTF8;
		}
		if (!A_0.CanSeek)
		{
			A_0 = sprᧅ.ᜀ(A_0);
		}
		this.ᜂ = A_0;
		this.ᜃ = new byte[16384];
		this.ᜅ = A_0.Read(this.ᜃ, 0, 4);
		this.ᜈ = new char[16384];
		this.ᜇ = sprᧅ.ᜀ(this.ᜃ, ref this.ᜄ, this.ᜅ);
		int num = this.ᜄ;
		if (this.ᜇ == null)
		{
			this.ᜇ = A_1.GetDecoder();
			this.ᜅ += A_0.Read(this.ᜃ, 4, 16380);
			this.ᜆ();
			Decoder decoder = this.ᜊ();
			if (decoder != null)
			{
				this.ᜇ = decoder;
			}
		}
		this.ᜂ.Seek(0L, SeekOrigin.Begin);
		this.ᜊ = (this.ᜉ = 0);
		if (num > 0)
		{
			A_0.Read(this.ᜃ, 0, num);
		}
		this.ᜄ = (this.ᜅ = 0);
	}

	// Token: 0x060015F7 RID: 5623 RVA: 0x00163104 File Offset: 0x00162104
	public Encoding ᜇ()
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

	// Token: 0x060015F8 RID: 5624 RVA: 0x00163148 File Offset: 0x00162148
	private static Stream ᜀ(Stream A_0)
	{
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream;
			for (;;)
			{
				IL_0031:
				int num = 100000;
				byte[] array = new byte[num];
				memoryStream = new MemoryStream();
				for (;;)
				{
					IL_0044:
					if (true)
					{
					}
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							int num3;
							if ((num3 = A_0.Read(array, 0, num)) <= 0)
							{
								num2 = 2;
								continue;
							}
							memoryStream.Write(array, 0, num3);
							num2 = 1;
							continue;
						}
						case 1:
							goto IL_0057;
						case 2:
							goto IL_0096;
						case 3:
							goto IL_0057;
						}
						goto IL_0031;
						IL_0057:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0044;
						default:
							if (false)
							{
							}
							num2 = 0;
							break;
						}
					}
				}
			}
			IL_0096:
			memoryStream.Seek(0L, SeekOrigin.Begin);
			A_0.Close();
			return memoryStream;
		}
		}
	}

	// Token: 0x060015F9 RID: 5625 RVA: 0x00163218 File Offset: 0x00162218
	internal void ᜆ()
	{
		int num = 3;
		for (;;)
		{
			int charCount;
			int num2;
			switch (num)
			{
			case 0:
			{
				char[] array = new char[this.ᜈ.Length + charCount];
				Array.Copy(this.ᜈ, this.ᜊ, array, 0, this.ᜉ - this.ᜊ);
				this.ᜈ = array;
				num = 5;
				continue;
			}
			case 1:
				if (num2 < charCount)
				{
					num = 0;
					continue;
				}
				goto IL_0176;
			case 2:
				goto IL_004A;
			case 4:
				goto IL_009B;
			case 5:
				goto IL_0176;
			case 6:
				Array.Copy(this.ᜈ, this.ᜊ, this.ᜈ, 0, this.ᜉ - this.ᜊ);
				if (true)
				{
				}
				num = 4;
				continue;
			case 7:
				num = 8;
				continue;
			case 8:
				if (this.ᜊ < this.ᜉ)
				{
					num = 6;
					continue;
				}
				goto IL_009B;
			}
			if (this.ᜊ > 0)
			{
				num = 7;
				continue;
			}
			IL_004A:
			charCount = this.ᜇ.GetCharCount(this.ᜃ, this.ᜄ, this.ᜅ - this.ᜄ);
			num2 = this.ᜈ.Length - this.ᜉ;
			num = 1;
			continue;
			IL_0176:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_004A;
			default:
				goto IL_018C;
			}
			IL_009B:
			this.ᜉ -= this.ᜊ;
			this.ᜊ = 0;
			num = 2;
		}
		IL_018C:
		if (false)
		{
		}
		this.ᜉ = this.ᜊ + this.ᜇ.GetChars(this.ᜃ, this.ᜄ, this.ᜅ - this.ᜄ, this.ᜈ, this.ᜊ);
		this.ᜄ = this.ᜅ;
	}

	// Token: 0x060015FA RID: 5626 RVA: 0x00163400 File Offset: 0x00162400
	internal static Decoder ᜀ(byte[] A_0, ref int A_1, int A_2)
	{
		int num = 22;
		for (;;)
		{
			uint num4;
			switch (num)
			{
			case 0:
				num = 13;
				continue;
			case 1:
				num = 23;
				continue;
			case 2:
			{
				uint num2;
				if (num2 != 60U)
				{
					num = 14;
					continue;
				}
				goto IL_026E;
			}
			case 3:
				goto IL_019D;
			case 4:
			{
				uint num3;
				if (num3 <= 15360U)
				{
					num = 25;
					continue;
				}
				num = 24;
				continue;
			}
			case 5:
			{
				uint num2;
				if (num2 != 4278189823U)
				{
					num = 12;
					continue;
				}
				goto IL_01B5;
			}
			case 6:
				num = 3;
				continue;
			case 7:
				num = 17;
				continue;
			case 8:
			{
				uint num2;
				if (num2 != 1006632960U)
				{
					goto IL_0104;
				}
				goto IL_01B5;
			}
			case 9:
			{
				uint num2;
				if (num2 > 1006632960U)
				{
					num = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0104;
				default:
					if (false)
					{
					}
					num = 21;
					continue;
				}
				break;
			}
			case 10:
			{
				if (true)
				{
				}
				uint num3;
				if (num3 != 60U)
				{
					num = 1;
					continue;
				}
				goto IL_01A2;
			}
			case 11:
				num = 18;
				continue;
			case 12:
				num = 26;
				continue;
			case 13:
			{
				uint num3;
				if (num3 != 65534U)
				{
					num = 6;
					continue;
				}
				goto IL_01A2;
			}
			case 14:
				num = 8;
				continue;
			case 15:
				num = 19;
				continue;
			case 16:
				goto IL_016A;
			case 17:
				goto IL_00A5;
			case 18:
				goto IL_0145;
			case 19:
				goto IL_0145;
			case 20:
			{
				if (num4 == 15711167U)
				{
					num = 16;
					continue;
				}
				num4 >>= 8;
				uint num3 = num4;
				num = 4;
				continue;
			}
			case 21:
				num = 2;
				continue;
			case 23:
			{
				uint num3;
				if (num3 != 15360U)
				{
					num = 7;
					continue;
				}
				goto IL_0134;
			}
			case 24:
			{
				uint num3;
				if (num3 != 65279U)
				{
					num = 0;
					continue;
				}
				goto IL_0134;
			}
			case 25:
				num = 10;
				continue;
			case 26:
			{
				uint num2;
				if (num2 != 4294901758U)
				{
					num = 11;
					continue;
				}
				goto IL_026E;
			}
			case 27:
			{
				num4 = (uint)(((int)A_0[A_1] << 24) | ((int)A_0[A_1 + 1] << 16) | ((int)A_0[A_1 + 2] << 8) | (int)A_0[A_1 + 3]);
				uint num2 = num4;
				num = 9;
				continue;
			}
			}
			if (4 <= A_2 - A_1)
			{
				num = 27;
				continue;
			}
			break;
			IL_0104:
			num = 15;
			continue;
			IL_0145:
			num4 >>= 8;
			num = 20;
		}
		IL_00A5:
		goto IL_0301;
		IL_0134:
		A_1 += 2;
		return Encoding.BigEndianUnicode.GetDecoder();
		IL_016A:
		A_1 += 3;
		return Encoding.UTF8.GetDecoder();
		IL_019D:
		goto IL_0301;
		IL_01A2:
		A_1 += 2;
		return new UnicodeEncoding(false, false).GetDecoder();
		IL_01B5:
		A_1 += 4;
		return new spr\u241B();
		IL_026E:
		A_1 += 4;
		return new sprḦ();
		IL_0301:
		return null;
	}

	// Token: 0x060015FB RID: 5627 RVA: 0x00163710 File Offset: 0x00162710
	private int ᜃ()
	{
		if (this.ᜊ < this.ᜉ)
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
				return (int)this.ᜈ[this.ᜊ++];
			}
		}
		return -1;
	}

	// Token: 0x060015FC RID: 5628 RVA: 0x00163778 File Offset: 0x00162778
	private int ᜂ()
	{
		int num;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0047:
			if (num == -1)
			{
				return num;
			}
			num2 = 1;
			break;
		default:
			if (false)
			{
			}
			goto IL_0038;
		}
		for (;;)
		{
			IL_001E:
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_0075;
			case 1:
				this.ᜊ--;
				num2 = 0;
				continue;
			case 2:
				goto IL_0047;
			}
			goto IL_0038;
		}
		IL_0075:
		return num;
		IL_0038:
		num = this.ᜃ();
		num2 = 2;
		goto IL_001E;
	}

	// Token: 0x060015FD RID: 5629 RVA: 0x00163800 File Offset: 0x00162800
	private bool ᜂ(string A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_005B:
				int num = this.ᜂ();
				int num2 = 0;
				for (;;)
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
						switch (num2)
						{
						case 0:
						{
							if (num != (int)A_0[0])
							{
								if (true)
								{
								}
								num2 = 7;
								continue;
							}
							int num3 = 0;
							int length = A_0.Length;
							num2 = 2;
							continue;
						}
						case 1:
						{
							int num3;
							int length;
							if (num3 >= length)
							{
								num2 = 4;
								continue;
							}
							num = this.ᜃ();
							char c = A_0[num3];
							num2 = 6;
							continue;
						}
						case 2:
							goto IL_00DD;
						case 3:
							return false;
						case 4:
							goto IL_00D9;
						case 5:
							num2 = 1;
							continue;
						case 6:
						{
							char c;
							if (num != (int)c)
							{
								num2 = 3;
								continue;
							}
							int num3;
							num3++;
							num2 = 9;
							continue;
						}
						case 7:
							return false;
						case 8:
							goto IL_00E9;
						case 9:
							goto IL_00DD;
						}
						goto IL_005B;
						IL_00DD:
						num2 = 8;
						continue;
					}
					IL_00E9:
					if (num == -1)
					{
						return true;
					}
					num2 = 5;
				}
			}
			return false;
			IL_00D9:
			return true;
		}
	}

	// Token: 0x060015FE RID: 5630 RVA: 0x0016393C File Offset: 0x0016293C
	private void ᜁ()
	{
		for (;;)
		{
			char c = (char)this.ᜂ();
			int num = 3;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					if (c != '\t')
					{
						num = 17;
						continue;
					}
					goto IL_00F3;
				case 2:
					if (c != '\n')
					{
						num = 4;
						continue;
					}
					goto IL_00F3;
				case 3:
					goto IL_0127;
				case 4:
					return;
				case 5:
					if (true)
					{
					}
					num = 14;
					continue;
				case 6:
					if (c != ' ')
					{
						num = 5;
						continue;
					}
					goto IL_0127;
				case 7:
					num = 15;
					continue;
				case 8:
					num = 11;
					continue;
				case 9:
					if (c != '\r')
					{
						num = 16;
						continue;
					}
					goto IL_00F3;
				case 10:
					if (c != ' ')
					{
						num = 0;
						continue;
					}
					goto IL_00F3;
				case 11:
					if (c != '\n')
					{
						num = 12;
						continue;
					}
					goto IL_0127;
				case 12:
					this.ᜊ = num2;
					num = 13;
					continue;
				case 13:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						goto IL_0127;
					}
					break;
				case 14:
					if (c != '\t')
					{
						num = 7;
						continue;
					}
					goto IL_0127;
				case 15:
					if (c != '\r')
					{
						num = 8;
						continue;
					}
					goto IL_0127;
				case 16:
					num = 2;
					continue;
				case 17:
					num = 9;
					continue;
				}
				break;
				IL_00F3:
				num2 = this.ᜊ;
				c = (char)this.ᜃ();
				num = 6;
				continue;
				IL_0127:
				num = 10;
			}
		}
	}

	// Token: 0x060015FF RID: 5631 RVA: 0x00163AEC File Offset: 0x00162AEC
	private string ᜀ()
	{
		int num3;
		for (;;)
		{
			int num = this.ᜂ();
			int num2 = 6;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
					goto IL_007A;
				case 1:
					if (true)
					{
					}
					if (this.ᜊ <= num3)
					{
						num2 = 0;
						continue;
					}
					goto IL_00CA;
				case 2:
					goto IL_0104;
				case 3:
					goto IL_0104;
				case 4:
					if (num4 != -1)
					{
						num2 = 11;
						continue;
					}
					goto IL_0059;
				case 5:
					goto IL_00E1;
				case 6:
					if (num != 39)
					{
						num2 = 5;
						continue;
					}
					goto IL_009E;
				case 7:
					goto IL_0059;
				case 8:
					if (num4 == num)
					{
						num2 = 7;
						continue;
					}
					num4 = this.ᜃ();
					num2 = 2;
					continue;
				case 9:
					if (num == 34)
					{
						num2 = 10;
						continue;
					}
					goto IL_0156;
				case 10:
					goto IL_009E;
				case 11:
					num2 = 8;
					continue;
				}
				break;
				IL_0059:
				num2 = 1;
				continue;
				IL_009E:
				this.ᜃ();
				num3 = this.ᜊ;
				num4 = this.ᜃ();
				num2 = 3;
				continue;
				IL_00E1:
				num2 = 9;
				continue;
				IL_0104:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E1;
				default:
					if (false)
					{
					}
					num2 = 4;
					break;
				}
			}
		}
		IL_007A:
		return "";
		IL_00CA:
		return new string(this.ᜈ, num3, this.ᜊ - num3 - 1);
		IL_0156:
		return null;
	}

	// Token: 0x06001600 RID: 5632 RVA: 0x00163C50 File Offset: 0x00162C50
	private string ᜁ(string A_0)
	{
		int num = 19;
		for (;;)
		{
			this.ᜁ();
			string text = this.ᜉ();
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.ᜁ();
					num2 = 2;
					continue;
				case 1:
					goto IL_00B4;
				case 2:
					if (!this.ᜂ(ClipboardData.b("䑸", num)))
					{
						goto IL_00B6;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004A;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 3:
					if (string.Equals(A_0, text, StringComparison.OrdinalIgnoreCase))
					{
						num2 = 0;
						continue;
					}
					goto IL_00B6;
				}
				break;
			}
		}
		IL_004A:
		this.ᜁ();
		return this.ᜀ();
		IL_00B4:
		goto IL_004A;
		IL_00B6:
		return null;
	}

	// Token: 0x06001601 RID: 5633 RVA: 0x00163D14 File Offset: 0x00162D14
	private string ᜀ(out string A_0)
	{
		int num = 16;
		for (;;)
		{
			this.ᜁ();
			A_0 = this.ᜉ();
			int num2 = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					this.ᜁ();
					num2 = 1;
					continue;
				case 1:
					if (!this.ᜂ(ClipboardData.b("䭵", num)))
					{
						goto IL_00B1;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0057;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 2:
					goto IL_00AF;
				case 3:
					if (A_0 != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00B1;
				}
				break;
			}
		}
		IL_0057:
		this.ᜁ();
		return this.ᜀ();
		IL_00AF:
		goto IL_0057;
		IL_00B1:
		return null;
	}

	// Token: 0x06001602 RID: 5634 RVA: 0x00163DD4 File Offset: 0x00162DD4
	private void ᜀ(string A_0)
	{
		for (;;)
		{
			int num;
			int num2;
			int num3;
			int length;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00E6:
				if ((int)A_0[num] == num2)
				{
					num3 = 1;
				}
				else
				{
					num = 0;
					num3 = 10;
				}
				break;
			default:
				if (false)
				{
				}
				num2 = this.ᜃ();
				num = 0;
				length = A_0.Length;
				num3 = 9;
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (true)
					{
					}
					goto IL_00FD;
				case 1:
					num++;
					num3 = 4;
					continue;
				case 2:
					return;
				case 3:
					goto IL_00E6;
				case 4:
					if (num == length)
					{
						num3 = 2;
						continue;
					}
					goto IL_006D;
				case 5:
					return;
				case 6:
					if (num2 == -1)
					{
						num3 = 5;
						continue;
					}
					num3 = 3;
					continue;
				case 7:
					if (num < length)
					{
						num3 = 8;
						continue;
					}
					return;
				case 8:
					num3 = 6;
					continue;
				case 9:
					goto IL_00FD;
				case 10:
					goto IL_006D;
				}
				break;
				IL_006D:
				num2 = this.ᜃ();
				num3 = 0;
				continue;
				IL_00FD:
				num3 = 7;
			}
		}
	}

	// Token: 0x06001603 RID: 5635 RVA: 0x00163EFC File Offset: 0x00162EFC
	internal Decoder ᜊ()
	{
		int num = 5;
		switch (0)
		{
		default:
			for (;;)
			{
				Decoder decoder = null;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						string text;
						if (text != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_0092;
					}
					case 1:
					{
						string text = this.ᜁ(ClipboardData.b("\u0e6a\u036c౮Ṱ\u1772ᱴ\u1976Ṹ", num));
						num2 = 0;
						continue;
					}
					case 2:
					{
						string text2;
						if (text2 != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0078;
					}
					case 3:
						goto IL_008D;
					case 4:
						goto IL_0078;
					case 5:
						if (this.ᜂ(ClipboardData.b("坪剬ᝮᱰὲ", num)))
						{
							num2 = 6;
							continue;
						}
						goto IL_0078;
					case 6:
					{
						if (true)
						{
						}
						string text2 = this.ᜁ(ClipboardData.b("ᵪ\u086cᵮɰ\u1a72\u1a74\u1976", num));
						num2 = 2;
						continue;
					}
					case 7:
						if (decoder == null)
						{
							num2 = 3;
							continue;
						}
						goto IL_00E6;
					case 8:
					{
						Decoder decoder2;
						try
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								IL_0176:
								num2 = 2;
								break;
							default:
								if (false)
								{
								}
								goto IL_0163;
							}
							Encoding encoding;
							for (;;)
							{
								IL_014C:
								switch (num2)
								{
								case 0:
									goto IL_0199;
								case 1:
									goto IL_01A4;
								case 2:
									this.ᜆ = encoding;
									decoder2 = encoding.GetDecoder();
									num2 = 0;
									continue;
								case 3:
									if (encoding != null)
									{
										goto IL_0176;
									}
									num2 = 1;
									continue;
								}
								goto IL_0163;
							}
							IL_0199:
							return decoder2;
							IL_01A4:
							goto IL_0092;
							IL_0163:
							string text;
							encoding = Encoding.GetEncoding(text);
							num2 = 3;
							goto IL_014C;
						}
						catch (ArgumentException)
						{
							goto IL_0092;
						}
						return decoder2;
					}
					}
					break;
					IL_0078:
					num2 = 7;
					continue;
					IL_0092:
					this.ᜀ(ClipboardData.b("啪", num));
					num2 = 4;
				}
			}
			IL_008D:
			return this.ᜈ();
			IL_00E6:
			return null;
		}
	}

	// Token: 0x06001604 RID: 5636 RVA: 0x001640CC File Offset: 0x001630CC
	internal Decoder ᜈ()
	{
		int num = 3;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = this.ᜃ();
				int num3 = 29;
				for (;;)
				{
					string text;
					int num4;
					string text2;
					string text3;
					int num5;
					string text4;
					switch (num3)
					{
					case 0:
						num4 = text.IndexOf(ClipboardData.b("੨\u036a౬ᵮɰᙲŴ", num));
						goto IL_00F0;
					case 1:
						if (sprἿ.ᜀ(text2, ClipboardData.b("ŨὪᥬὮ屰ᙲѴɶၸൺ", num)))
						{
							num3 = 18;
							continue;
						}
						num3 = 22;
						continue;
					case 2:
						num4 = text.IndexOf(ClipboardData.b("周", num), num4);
						num3 = 6;
						continue;
					case 3:
						num3 = 15;
						continue;
					case 4:
						try
						{
							Encoding encoding = Encoding.GetEncoding(text3);
							this.ᜆ = encoding;
							return encoding.GetDecoder();
						}
						catch (ArgumentException)
						{
							goto IL_025B;
						}
						goto IL_0337;
					case 5:
						goto IL_011F;
					case 6:
						if (num4 >= 0)
						{
							num3 = 9;
							continue;
						}
						goto IL_025B;
					case 7:
						text2 = this.ᜉ();
						num3 = 20;
						continue;
					case 8:
						goto IL_01C6;
					case 9:
						num4++;
						num5 = text.IndexOf(ClipboardData.b("剨", num), num4);
						num3 = 27;
						continue;
					case 10:
						goto IL_0337;
					case 11:
						text = text4;
						num3 = 5;
						continue;
					case 12:
						if (sprἿ.ᜀ(text2, ClipboardData.b("Ѩ\u0e6aᥬ\u0e6e", num)))
						{
							num3 = 21;
							continue;
						}
						goto IL_025B;
					case 13:
						num3 = 12;
						continue;
					case 14:
					{
						string text5;
						if (text5 != null)
						{
							num3 = 16;
							continue;
						}
						goto IL_025B;
					}
					case 15:
						if (text != null)
						{
							num3 = 0;
							continue;
						}
						goto IL_025B;
					case 16:
						num3 = 28;
						continue;
					case 17:
					{
						if (num2 == -1)
						{
							num3 = 23;
							continue;
						}
						char c = (char)num2;
						num3 = 30;
						continue;
					}
					case 18:
					{
						string text5 = text4;
						num3 = 24;
						continue;
					}
					case 19:
						if (num4 >= 0)
						{
							num3 = 2;
							continue;
						}
						goto IL_025B;
					case 20:
						if (text2 != null)
						{
							num3 = 13;
							continue;
						}
						goto IL_025B;
					case 21:
					{
						string text5 = null;
						text = null;
						num3 = 25;
						continue;
					}
					case 22:
						if (sprἿ.ᜀ(text2, ClipboardData.b("੨Ѫ\u036c\u1b6eᑰᵲŴ", num)))
						{
							num3 = 11;
							continue;
						}
						goto IL_011F;
					case 23:
						goto IL_01ED;
					case 24:
						goto IL_011F;
					case 25:
						goto IL_011F;
					case 26:
						if (text2 != null)
						{
							num3 = 32;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F0;
						default:
							if (false)
							{
							}
							num3 = 14;
							continue;
						}
						break;
					case 27:
						if (num5 < 0)
						{
							num3 = 31;
							continue;
						}
						goto IL_0337;
					case 28:
					{
						string text5;
						if (sprἿ.ᜀ(text5, ClipboardData.b("੨Ѫ\u036c\u1b6eᑰᵲŴ婶൸ɺർ\u1a7e", num)))
						{
							num3 = 3;
							continue;
						}
						goto IL_025B;
					}
					case 29:
						goto IL_01C6;
					case 30:
					{
						char c;
						if (c == '<')
						{
							num3 = 7;
							continue;
						}
						goto IL_025B;
					}
					case 31:
						num5 = text.Length;
						num3 = 10;
						continue;
					case 32:
						num3 = 1;
						continue;
					}
					break;
					IL_00F0:
					num3 = 19;
					continue;
					IL_011F:
					text4 = this.ᜀ(out text2);
					num3 = 26;
					continue;
					IL_01C6:
					if (true)
					{
					}
					num3 = 17;
					continue;
					IL_025B:
					num2 = this.ᜃ();
					num3 = 8;
					continue;
					IL_0337:
					text3 = text.Substring(num4, num5 - num4).Trim();
					num3 = 4;
				}
			}
			IL_01ED:
			return null;
		}
	}

	// Token: 0x06001605 RID: 5637 RVA: 0x00164510 File Offset: 0x00163510
	internal string ᜉ()
	{
		switch (0)
		{
		default:
		{
			int num3;
			for (;;)
			{
				int num = this.ᜂ();
				int num2 = 2;
				for (;;)
				{
					char c;
					switch (num2)
					{
					case 0:
						goto IL_014C;
					case 1:
						if (this.ᜊ < this.ᜉ - 1)
						{
							num2 = 4;
							continue;
						}
						goto IL_00DC;
					case 2:
						if (num == -1)
						{
							num2 = 5;
							continue;
						}
						c = (char)num;
						num3 = this.ᜊ;
						num2 = 0;
						continue;
					case 3:
						if (!char.IsLetterOrDigit(c))
						{
							num2 = 6;
							continue;
						}
						goto IL_0179;
					case 4:
						num2 = 3;
						continue;
					case 5:
						goto IL_007E;
					case 6:
						num2 = 12;
						continue;
					case 7:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0094;
						default:
							if (false)
							{
							}
							if (num3 == this.ᜊ)
							{
								num2 = 9;
								continue;
							}
							goto IL_01C5;
						}
						break;
					case 8:
						if (c != ':')
						{
							goto IL_0094;
						}
						goto IL_0179;
					case 9:
						goto IL_0124;
					case 10:
						if (c != '_')
						{
							num2 = 14;
							continue;
						}
						goto IL_0179;
					case 11:
						goto IL_00DC;
					case 12:
						if (c != '-')
						{
							num2 = 15;
							continue;
						}
						goto IL_0179;
					case 13:
						goto IL_014C;
					case 14:
						num2 = 8;
						continue;
					case 15:
						num2 = 10;
						continue;
					}
					break;
					IL_0094:
					num2 = 11;
					continue;
					IL_00DC:
					num2 = 7;
					continue;
					IL_014C:
					num2 = 1;
					continue;
					IL_0179:
					c = this.ᜈ[++this.ᜊ];
					num2 = 13;
				}
			}
			IL_007E:
			return null;
			IL_0124:
			return null;
			IL_01C5:
			return new string(this.ᜈ, num3, this.ᜊ - num3);
		}
		}
	}

	// Token: 0x06001606 RID: 5638 RVA: 0x001646F8 File Offset: 0x001636F8
	internal void ᜋ()
	{
		for (;;)
		{
			char c = (char)this.ᜂ();
			int num = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (this.ᜊ < this.ᜉ - 1)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					return;
				case 2:
					goto IL_00E0;
				case 3:
					goto IL_00E0;
				case 4:
					num = 5;
					continue;
				case 5:
					if (c != ' ')
					{
						num = 8;
						continue;
					}
					goto IL_009D;
				case 6:
					num = 7;
					continue;
				case 7:
					if (c != '\n')
					{
						num = 1;
						continue;
					}
					goto IL_009D;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num = 9;
						continue;
					}
					break;
				case 9:
					if (c != '\r')
					{
						num = 6;
						continue;
					}
					goto IL_009D;
				}
				break;
				IL_009D:
				c = this.ᜈ[++this.ᜊ];
				num = 3;
				continue;
				IL_00E0:
				num = 0;
			}
		}
	}

	// Token: 0x06001607 RID: 5639 RVA: 0x0016481C File Offset: 0x0016381C
	internal void ᜀ(char A_0)
	{
		for (;;)
		{
			char c = (char)this.ᜂ();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					if (c == A_0)
					{
						num = 3;
						continue;
					}
					c = this.ᜈ[++this.ᜊ];
					num = 4;
					continue;
				case 2:
					goto IL_0052;
				case 3:
					return;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						goto IL_0052;
					}
					break;
				case 5:
					if (this.ᜊ < this.ᜉ - 1)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
				IL_0052:
				num = 5;
			}
		}
	}

	// Token: 0x06001608 RID: 5640 RVA: 0x001648E8 File Offset: 0x001638E8
	internal string ᜅ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0079;
		}
		if (false)
		{
		}
		int num2;
		for (;;)
		{
			this.ᜀ('=');
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜊ++;
					this.ᜋ();
					num = 5;
					continue;
				case 1:
					goto IL_00EC;
				case 2:
				{
					char c = this.ᜈ[this.ᜊ];
					this.ᜊ++;
					num2 = this.ᜊ;
					this.ᜀ(c);
					num = 4;
					continue;
				}
				case 3:
					if (true)
					{
					}
					if (this.ᜊ < this.ᜉ)
					{
						num = 0;
						continue;
					}
					goto IL_012B;
				case 4:
					if (this.ᜊ < this.ᜉ)
					{
						num = 1;
						continue;
					}
					goto IL_012B;
				case 5:
					if (this.ᜊ < this.ᜉ)
					{
						num = 2;
						continue;
					}
					goto IL_012B;
				}
				break;
			}
		}
		IL_00EC:
		goto IL_0079;
		IL_012B:
		return null;
		IL_0079:
		string text = new string(this.ᜈ, num2, this.ᜊ - num2);
		this.ᜊ++;
		return text;
	}

	// Token: 0x06001609 RID: 5641 RVA: 0x00164A24 File Offset: 0x00163A24
	public virtual int ᜎ()
	{
		int num;
		for (;;)
		{
			IL_0014:
			num = this.Read();
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0047;
				case 1:
					this.ᜊ--;
					num2 = 0;
					continue;
				case 2:
					if (num != -1)
					{
						num2 = 1;
						continue;
					}
					goto IL_006F;
				}
				goto IL_0014;
			}
			IL_0047:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_005D;
			}
		}
		IL_005D:
		if (false)
		{
		}
		IL_006F:
		if (true)
		{
		}
		return num;
	}

	// Token: 0x0600160A RID: 5642 RVA: 0x00164AAC File Offset: 0x00163AAC
	public virtual int ᜌ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0070:
			if (this.ᜊ >= this.ᜉ)
			{
				return -1;
			}
			num = 3;
			break;
		default:
			if (false)
			{
			}
			if (true)
			{
			}
			num = 1;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜅ = this.ᜂ.Read(this.ᜃ, 0, this.ᜃ.Length);
				this.ᜄ = 0;
				num = 4;
				continue;
			case 2:
				return -1;
			case 3:
				goto IL_0090;
			case 4:
				if (this.ᜅ == 0)
				{
					num = 2;
					continue;
				}
				this.ᜆ();
				num = 6;
				continue;
			case 5:
				goto IL_0070;
			case 6:
				goto IL_0068;
			}
			if (this.ᜊ == this.ᜉ)
			{
				num = 0;
				continue;
			}
			IL_0068:
			num = 5;
		}
		IL_0090:
		return (int)this.ᜈ[this.ᜊ++];
	}

	// Token: 0x0600160B RID: 5643 RVA: 0x00164BC0 File Offset: 0x00163BC0
	public virtual int ᜂ(char[] A_0, int A_1, int A_2)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0068:
			if (this.ᜊ >= this.ᜉ)
			{
				return 0;
			}
			num = 3;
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
			switch (num)
			{
			case 0:
				this.ᜅ = this.ᜂ.Read(this.ᜃ, 0, this.ᜃ.Length);
				this.ᜄ = 0;
				num = 2;
				continue;
			case 2:
				if (this.ᜅ == 0)
				{
					num = 6;
					continue;
				}
				this.ᜆ();
				num = 4;
				continue;
			case 3:
				goto IL_008B;
			case 4:
				if (true)
				{
				}
				goto IL_0060;
			case 5:
				goto IL_0068;
			case 6:
				return -1;
			}
			if (this.ᜊ == this.ᜉ)
			{
				num = 0;
				continue;
			}
			IL_0060:
			num = 5;
		}
		IL_008B:
		A_2 = Math.Min(this.ᜉ - this.ᜊ, A_2);
		Array.Copy(this.ᜈ, this.ᜊ, A_0, A_1, A_2);
		this.ᜊ += A_2;
		return A_2;
	}

	// Token: 0x0600160C RID: 5644 RVA: 0x00164CF8 File Offset: 0x00163CF8
	public virtual int ᜀ(char[] A_0, int A_1, int A_2)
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
		return this.Read(A_0, A_1, A_2);
	}

	// Token: 0x0600160D RID: 5645 RVA: 0x00164D3C File Offset: 0x00163D3C
	public int ᜁ(char[] A_0, int A_1, int A_2)
	{
		int num;
		for (;;)
		{
			if (true)
			{
			}
			num = 0;
			int num2 = this.ᜃ();
			int num3 = 5;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num2 != 10)
					{
						num3 = 11;
						continue;
					}
					return num;
				case 1:
					if (this.ᜂ() == 10)
					{
						num3 = 10;
						continue;
					}
					return num;
				case 2:
					if (num2 == -1)
					{
						num3 = 9;
						continue;
					}
					A_0[num + A_1] = (char)num2;
					num++;
					num3 = 6;
					continue;
				case 3:
					num3 = 4;
					continue;
				case 4:
					if (num2 == 13)
					{
						num3 = 8;
						continue;
					}
					num3 = 0;
					continue;
				case 5:
					goto IL_00DC;
				case 6:
					if (num + A_1 != A_2)
					{
						num3 = 3;
						continue;
					}
					return num;
				case 7:
					return num;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num3 = 1;
						continue;
					}
					break;
				case 9:
					return num;
				case 10:
					num2 = this.ᜃ();
					A_0[num + A_1] = (char)num2;
					num++;
					num3 = 7;
					continue;
				case 11:
					num2 = this.ᜃ();
					num3 = 12;
					continue;
				case 12:
					goto IL_00DC;
				}
				break;
				IL_00DC:
				num3 = 2;
			}
		}
		return num;
	}

	// Token: 0x0600160E RID: 5646 RVA: 0x00164EA4 File Offset: 0x00163EA4
	public virtual string ᜍ()
	{
		StringBuilder stringBuilder;
		for (;;)
		{
			char[] array = new char[100000];
			stringBuilder = new StringBuilder();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int num2;
					if ((num2 = this.Read(array, 0, array.Length)) <= 0)
					{
						num = 1;
						continue;
					}
					stringBuilder.Append(array, 0, num2);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0090;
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
				}
				case 1:
					goto IL_0055;
				case 2:
					goto IL_0035;
				case 3:
					goto IL_0090;
				}
				break;
				IL_0035:
				num = 0;
				continue;
				IL_0090:
				goto IL_0035;
			}
		}
		IL_0055:
		return stringBuilder.ToString();
	}

	// Token: 0x0600160F RID: 5647 RVA: 0x00164F54 File Offset: 0x00163F54
	public virtual void ᜄ()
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
		this.ᜂ.Close();
	}

	// Token: 0x040019FA RID: 6650
	private const int ᜀ = 16384;

	// Token: 0x040019FB RID: 6651
	private const int ᜁ = -1;

	// Token: 0x040019FC RID: 6652
	private Stream ᜂ;

	// Token: 0x040019FD RID: 6653
	private byte[] ᜃ;

	// Token: 0x040019FE RID: 6654
	private int ᜄ;

	// Token: 0x040019FF RID: 6655
	private int ᜅ;

	// Token: 0x04001A00 RID: 6656
	private Encoding ᜆ;

	// Token: 0x04001A01 RID: 6657
	private Decoder ᜇ;

	// Token: 0x04001A02 RID: 6658
	private char[] ᜈ;

	// Token: 0x04001A03 RID: 6659
	private int ᜉ;

	// Token: 0x04001A04 RID: 6660
	private int ᜊ;
}
