using System;
using System.IO;

namespace Novell.Directory.Ldap.Utilclass
{
	// Token: 0x020000FB RID: 251
	public class SchemaTokenCreator
	{
		// Token: 0x06000630 RID: 1584 RVA: 0x0001E930 File Offset: 0x0001D930
		private void Initialise()
		{
			this.ctype = new sbyte[256];
			this.buf = new char[20];
			this.peekchar = int.MaxValue;
			this.WordCharacters(97, 122);
			this.WordCharacters(65, 90);
			this.WordCharacters(160, 255);
			this.WhitespaceCharacters(0, 32);
			this.CommentCharacter(47);
			this.QuoteCharacter(34);
			this.QuoteCharacter(39);
			this.parseNumbers();
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0001E9B0 File Offset: 0x0001D9B0
		public SchemaTokenCreator(Stream instream)
		{
			this.Initialise();
			if (instream == null)
			{
				throw new NullReferenceException();
			}
			this.input = instream;
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0001EA14 File Offset: 0x0001DA14
		public SchemaTokenCreator(StreamReader r)
		{
			this.Initialise();
			if (r == null)
			{
				throw new NullReferenceException();
			}
			this.reader = r;
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0001EA78 File Offset: 0x0001DA78
		public SchemaTokenCreator(StringReader r)
		{
			this.Initialise();
			if (r == null)
			{
				throw new NullReferenceException();
			}
			this.sreader = r;
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0001EADC File Offset: 0x0001DADC
		public void pushBack()
		{
			this.pushedback = true;
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0001EAF0 File Offset: 0x0001DAF0
		public int CurrentLine
		{
			get
			{
				return this.linenumber;
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001EB08 File Offset: 0x0001DB08
		public string ToStringValue()
		{
			int num = this.lastttype;
			string text;
			switch (num)
			{
			case -5:
				text = this.StringValue;
				break;
			case -4:
			case -2:
				text = "n=" + this.NumberValue;
				break;
			case -3:
				text = this.StringValue;
				break;
			case -1:
				text = "EOF";
				break;
			default:
				if (num != 10)
				{
					if (this.lastttype < 256 && (this.ctype[this.lastttype] & 8) != 0)
					{
						text = this.StringValue;
					}
					else
					{
						char[] array = new char[3];
						array[0] = (array[2] = '\'');
						array[1] = (char)this.lastttype;
						text = new string(array);
					}
				}
				else
				{
					text = "EOL";
				}
				break;
			}
			return text;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0001EBD0 File Offset: 0x0001DBD0
		public void WordCharacters(int min, int max)
		{
			if (min < 0)
			{
				min = 0;
			}
			if (max >= this.ctype.Length)
			{
				max = this.ctype.Length - 1;
			}
			while (min <= max)
			{
				sbyte[] array;
				IntPtr intPtr;
				(array = this.ctype)[(int)(intPtr = (IntPtr)(min++))] = array[(int)intPtr] | 4;
			}
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0001EC18 File Offset: 0x0001DC18
		public void WhitespaceCharacters(int min, int max)
		{
			if (min < 0)
			{
				min = 0;
			}
			if (max >= this.ctype.Length)
			{
				max = this.ctype.Length - 1;
			}
			while (min <= max)
			{
				this.ctype[min++] = 1;
			}
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0001EC58 File Offset: 0x0001DC58
		public void OrdinaryCharacters(int min, int max)
		{
			if (min < 0)
			{
				min = 0;
			}
			if (max >= this.ctype.Length)
			{
				max = this.ctype.Length - 1;
			}
			while (min <= max)
			{
				this.ctype[min++] = 0;
			}
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0001EC98 File Offset: 0x0001DC98
		public void OrdinaryCharacter(int ch)
		{
			if (ch >= 0 && ch < this.ctype.Length)
			{
				this.ctype[ch] = 0;
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0001ECC0 File Offset: 0x0001DCC0
		public void CommentCharacter(int ch)
		{
			if (ch >= 0 && ch < this.ctype.Length)
			{
				this.ctype[ch] = 16;
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0001ECE8 File Offset: 0x0001DCE8
		public void InitTable()
		{
			int num = this.ctype.Length;
			while (--num >= 0)
			{
				this.ctype[num] = 0;
			}
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001ED14 File Offset: 0x0001DD14
		public void QuoteCharacter(int ch)
		{
			if (ch >= 0 && ch < this.ctype.Length)
			{
				this.ctype[ch] = 8;
			}
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0001ED3C File Offset: 0x0001DD3C
		public void parseNumbers()
		{
			sbyte[] array;
			for (int i = 48; i <= 57; i++)
			{
				IntPtr intPtr;
				(array = this.ctype)[(int)(intPtr = (IntPtr)i)] = array[(int)intPtr] | 2;
			}
			(array = this.ctype)[46] = array[46] | 2;
			(array = this.ctype)[45] = array[45] | 2;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0001ED90 File Offset: 0x0001DD90
		private int read()
		{
			int num;
			if (this.sreader != null)
			{
				num = this.sreader.Read();
			}
			else if (this.reader != null)
			{
				num = this.reader.Read();
			}
			else
			{
				if (this.input == null)
				{
					throw new SystemException();
				}
				num = this.input.ReadByte();
			}
			return num;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0001EDE8 File Offset: 0x0001DDE8
		public int nextToken()
		{
			int num;
			if (this.pushedback)
			{
				this.pushedback = false;
				num = this.lastttype;
			}
			else
			{
				this.StringValue = null;
				int num2 = this.peekchar;
				if (num2 < 0)
				{
					num2 = int.MaxValue;
				}
				if (num2 == 2147483646)
				{
					num2 = this.read();
					if (num2 < 0)
					{
						return this.lastttype = -1;
					}
					if (num2 == 10)
					{
						num2 = int.MaxValue;
					}
				}
				if (num2 == 2147483647)
				{
					num2 = this.read();
					if (num2 < 0)
					{
						return this.lastttype = -1;
					}
				}
				this.lastttype = num2;
				this.peekchar = int.MaxValue;
				int num3 = (int)((num2 < 256) ? this.ctype[num2] : 4);
				while ((num3 & 1) != 0)
				{
					if (num2 == 13)
					{
						this.linenumber++;
						if (this.iseolsig)
						{
							this.peekchar = 2147483646;
							return this.lastttype = 10;
						}
						num2 = this.read();
						if (num2 == 10)
						{
							num2 = this.read();
						}
					}
					else
					{
						if (num2 == 10)
						{
							this.linenumber++;
							if (this.iseolsig)
							{
								return this.lastttype = 10;
							}
						}
						num2 = this.read();
					}
					if (num2 < 0)
					{
						return this.lastttype = -1;
					}
					num3 = (int)((num2 < 256) ? this.ctype[num2] : 4);
				}
				if ((num3 & 2) != 0)
				{
					bool flag = false;
					if (num2 == 45)
					{
						num2 = this.read();
						if (num2 != 46 && (num2 < 48 || num2 > 57))
						{
							this.peekchar = num2;
							return this.lastttype = 45;
						}
						flag = true;
					}
					double num4 = 0.0;
					int i = 0;
					int num5 = 0;
					for (;;)
					{
						if (num2 == 46 && num5 == 0)
						{
							num5 = 1;
						}
						else
						{
							if (48 > num2 || num2 > 57)
							{
								break;
							}
							num4 = num4 * 10.0 + (double)(num2 - 48);
							i += num5;
						}
						num2 = this.read();
					}
					this.peekchar = num2;
					if (i != 0)
					{
						double num6 = 10.0;
						for (i--; i > 0; i--)
						{
							num6 *= 10.0;
						}
						num4 /= num6;
					}
					this.NumberValue = (flag ? (-num4) : num4);
					num = (this.lastttype = -2);
				}
				else if ((num3 & 4) != 0)
				{
					int num7 = 0;
					do
					{
						if (num7 >= this.buf.Length)
						{
							char[] array = new char[this.buf.Length * 2];
							Array.Copy(this.buf, 0, array, 0, this.buf.Length);
							this.buf = array;
						}
						this.buf[num7++] = (char)num2;
						num2 = this.read();
						num3 = (int)((num2 < 0) ? 1 : ((num2 < 256) ? this.ctype[num2] : 4));
					}
					while ((num3 & 6) != 0);
					this.peekchar = num2;
					this.StringValue = new string(this.buf, 0, num7);
					if (this.cidtolower)
					{
						this.StringValue = this.StringValue.ToLower();
					}
					num = (this.lastttype = -3);
				}
				else if ((num3 & 8) != 0)
				{
					this.lastttype = num2;
					int num8 = 0;
					int num9 = this.read();
					while (num9 >= 0 && num9 != this.lastttype && num9 != 10 && num9 != 13)
					{
						if (num9 == 92)
						{
							num2 = this.read();
							int num10 = num2;
							if (num2 < 48 || num2 > 55)
							{
								int num11 = num2;
								if (num11 <= 102)
								{
									switch (num11)
									{
									case 97:
										num2 = 7;
										break;
									case 98:
										num2 = 8;
										break;
									default:
										if (num11 == 102)
										{
											num2 = 12;
										}
										break;
									}
								}
								else if (num11 != 110)
								{
									switch (num11)
									{
									case 114:
										num2 = 13;
										break;
									case 116:
										num2 = 9;
										break;
									case 118:
										num2 = 11;
										break;
									}
								}
								else
								{
									num2 = 10;
								}
								IL_0429:
								num9 = this.read();
								goto IL_0431;
								goto IL_0429;
							}
							num2 -= 48;
							int num12 = this.read();
							if (48 <= num12 && num12 <= 55)
							{
								num2 = (num2 << 3) + (num12 - 48);
								num12 = this.read();
								if (48 <= num12 && num12 <= 55 && num10 <= 51)
								{
									num2 = (num2 << 3) + (num12 - 48);
									num9 = this.read();
								}
								else
								{
									num9 = num12;
								}
							}
							else
							{
								num9 = num12;
							}
							IL_0431:;
						}
						else
						{
							num2 = num9;
							num9 = this.read();
						}
						if (num8 >= this.buf.Length)
						{
							char[] array2 = new char[this.buf.Length * 2];
							Array.Copy(this.buf, 0, array2, 0, this.buf.Length);
							this.buf = array2;
						}
						this.buf[num8++] = (char)num2;
					}
					this.peekchar = ((num9 == this.lastttype) ? int.MaxValue : num9);
					this.StringValue = new string(this.buf, 0, num8);
					num = this.lastttype;
				}
				else if (num2 == 47 && (this.cppcomments || this.ccomments))
				{
					num2 = this.read();
					if (num2 == 42 && this.ccomments)
					{
						int num13 = 0;
						while ((num2 = this.read()) != 47 || num13 != 42)
						{
							if (num2 == 13)
							{
								this.linenumber++;
								num2 = this.read();
								if (num2 == 10)
								{
									num2 = this.read();
								}
							}
							else if (num2 == 10)
							{
								this.linenumber++;
								num2 = this.read();
							}
							if (num2 < 0)
							{
								return this.lastttype = -1;
							}
							num13 = num2;
						}
						num = this.nextToken();
					}
					else if (num2 == 47 && this.cppcomments)
					{
						while ((num2 = this.read()) != 10 && num2 != 13 && num2 >= 0)
						{
						}
						this.peekchar = num2;
						num = this.nextToken();
					}
					else if ((this.ctype[47] & 16) != 0)
					{
						while ((num2 = this.read()) != 10 && num2 != 13 && num2 >= 0)
						{
						}
						this.peekchar = num2;
						num = this.nextToken();
					}
					else
					{
						this.peekchar = num2;
						num = (this.lastttype = 47);
					}
				}
				else if ((num3 & 16) != 0)
				{
					while ((num2 = this.read()) != 10 && num2 != 13 && num2 >= 0)
					{
					}
					this.peekchar = num2;
					num = this.nextToken();
				}
				else
				{
					num = (this.lastttype = num2);
				}
			}
			return num;
		}

		// Token: 0x040004AE RID: 1198
		private string basestring;

		// Token: 0x040004AF RID: 1199
		private bool cppcomments = false;

		// Token: 0x040004B0 RID: 1200
		private bool ccomments = false;

		// Token: 0x040004B1 RID: 1201
		private bool iseolsig = false;

		// Token: 0x040004B2 RID: 1202
		private bool cidtolower;

		// Token: 0x040004B3 RID: 1203
		private bool pushedback;

		// Token: 0x040004B4 RID: 1204
		private int peekchar;

		// Token: 0x040004B5 RID: 1205
		private sbyte[] ctype;

		// Token: 0x040004B6 RID: 1206
		private int linenumber = 1;

		// Token: 0x040004B7 RID: 1207
		private int ichar = 1;

		// Token: 0x040004B8 RID: 1208
		private char[] buf;

		// Token: 0x040004B9 RID: 1209
		private StreamReader reader = null;

		// Token: 0x040004BA RID: 1210
		private StringReader sreader = null;

		// Token: 0x040004BB RID: 1211
		private Stream input = null;

		// Token: 0x040004BC RID: 1212
		public string StringValue;

		// Token: 0x040004BD RID: 1213
		public double NumberValue;

		// Token: 0x040004BE RID: 1214
		public int lastttype;
	}
}
