using System;
using System.Collections;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000259 RID: 601
	public class Table_name : OpenTypeTable
	{
		// Token: 0x06000FD8 RID: 4056 RVA: 0x000E3024 File Offset: 0x000E2024
		public Table_name(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x000E303C File Offset: 0x000E203C
		protected static string DecodeString(ushort PlatID, ushort EncID, byte[] EncodedStringBuf)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				string text;
				string text2;
				for (;;)
				{
					text = null;
					int num2 = 27;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (EncID != 0)
							{
								num2 = 17;
								continue;
							}
							goto IL_011C;
						case 1:
							if (EncID >= 2)
							{
								num2 = 18;
								continue;
							}
							return text;
						case 2:
							goto IL_02C5;
						case 3:
							goto IL_019E;
						case 4:
						{
							int num3 = Table_name.MacEncIdToCodePage(EncID);
							if (true)
							{
							}
							num2 = 9;
							continue;
						}
						case 5:
							text2 = PdfNamedAction.b("ﺊﺌꊎ\uf090\ue092\uf694ﺖ\uf098", num);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return text;
							default:
								if (false)
								{
								}
								num2 = 21;
								continue;
							}
							break;
						case 6:
							goto IL_00B0;
						case 7:
							if (EncID <= 6)
							{
								num2 = 3;
								continue;
							}
							return text;
						case 8:
							if (PlatID == 1)
							{
								num2 = 4;
								continue;
							}
							num2 = 16;
							continue;
						case 9:
						{
							int num3;
							if (num3 != -1)
							{
								num2 = 19;
								continue;
							}
							return text;
						}
						case 10:
							if (PlatID == 3)
							{
								num2 = 26;
								continue;
							}
							return text;
						case 11:
							goto IL_0321;
						case 12:
							text2 = PdfNamedAction.b("슊\ude8c삎벐ꮒ궔ꊖꂘ뚚겜", num);
							num2 = 20;
							continue;
						case 13:
							goto IL_0117;
						case 14:
							text2 = PdfNamedAction.b("슊\ude8c삎벐ꮒ궔ꊖꂘ뚚겜", num);
							num2 = 11;
							continue;
						case 15:
							text2 = PdfNamedAction.b("슊\ude8c삎벐ꊒꖔꆖ궘궚난쪞\ue2a0\uf0a2袤閦", num);
							num2 = 23;
							continue;
						case 16:
							if (PlatID == 2)
							{
								num2 = 12;
								continue;
							}
							num2 = 10;
							continue;
						case 17:
							num2 = 24;
							continue;
						case 18:
							num2 = 7;
							continue;
						case 19:
						{
							int num3;
							text = Table_name.GetUnicodeStrFromCodePageBuf(EncodedStringBuf, num3);
							num2 = 13;
							continue;
						}
						case 20:
							if (EncID == 0)
							{
								num2 = 5;
								continue;
							}
							num2 = 25;
							continue;
						case 21:
							goto IL_022B;
						case 22:
							if (EncID == 2)
							{
								num2 = 14;
								continue;
							}
							goto IL_02CA;
						case 23:
							goto IL_01BB;
						case 24:
							if (EncID == 1)
							{
								num2 = 2;
								continue;
							}
							num2 = 1;
							continue;
						case 25:
							if (EncID == 1)
							{
								num2 = 15;
								continue;
							}
							num2 = 22;
							continue;
						case 26:
							num2 = 0;
							continue;
						case 27:
							if (PlatID == 0)
							{
								num2 = 6;
								continue;
							}
							num2 = 8;
							continue;
						}
						break;
					}
				}
				IL_00B0:
				UnicodeEncoding unicodeEncoding = new UnicodeEncoding(true, false);
				return unicodeEncoding.GetString(EncodedStringBuf);
				IL_0117:
				return text;
				IL_011C:
				UnicodeEncoding unicodeEncoding2 = new UnicodeEncoding(true, false);
				return unicodeEncoding2.GetString(EncodedStringBuf);
				IL_019E:
				int num4 = Table_name.MSEncIdToCodePage(EncID);
				return Table_name.GetUnicodeStrFromCodePageBuf(EncodedStringBuf, num4);
				IL_01BB:
				IL_022B:
				goto IL_02CA;
				IL_02C5:
				goto IL_011C;
				IL_02CA:
				return Encoding.GetEncoding(text2).GetString(EncodedStringBuf);
				IL_0321:
				goto IL_02CA;
			}
			}
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x000E3370 File Offset: 0x000E2370
		protected static byte[] EncodeString(string s, ushort PlatID, ushort EncID)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				byte[] array;
				string text;
				for (;;)
				{
					array = null;
					int num2 = 11;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							goto IL_00E3;
						case 1:
							if (true)
							{
							}
							num2 = 10;
							continue;
						case 2:
							text = PdfNamedAction.b("쎉\udf8b속붏ꎑ꒓ꂕ겗겙놛쮝\ue39f\uf1a1覣钥", num);
							num2 = 24;
							continue;
						case 3:
							if (PlatID == 3)
							{
								num2 = 7;
								continue;
							}
							return array;
						case 4:
							goto IL_02B6;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01BF;
							default:
								if (false)
								{
								}
								if (num3 != -1)
								{
									num2 = 8;
									continue;
								}
								return array;
							}
							break;
						case 6:
							if (EncID == 0)
							{
								num2 = 13;
								continue;
							}
							num2 = 27;
							continue;
						case 7:
							num2 = 18;
							continue;
						case 8:
							array = Table_name.GetCodePageBufFromUnicodeStr(s, num3);
							num2 = 29;
							continue;
						case 9:
							num2 = 15;
							continue;
						case 10:
							if (EncID == 1)
							{
								num2 = 0;
								continue;
							}
							num2 = 26;
							continue;
						case 11:
							if (PlatID == 0)
							{
								num2 = 12;
								continue;
							}
							num2 = 22;
							continue;
						case 12:
							goto IL_00BF;
						case 13:
							text = PdfNamedAction.b("ﾉﾋꎍ\uf18f\ue191\uf793ﾕ\uf197", num);
							num2 = 4;
							continue;
						case 14:
							text = PdfNamedAction.b("쎉\udf8b속붏ꪑ겓ꎕꆗ랙궛", num);
							num2 = 20;
							continue;
						case 15:
							if (EncID <= 6)
							{
								num2 = 28;
								continue;
							}
							return array;
						case 16:
						{
							int num4;
							if (num4 != -1)
							{
								num2 = 17;
								continue;
							}
							return array;
						}
						case 17:
						{
							int num4;
							array = Table_name.GetCodePageBufFromUnicodeStr(s, num4);
							num2 = 19;
							continue;
						}
						case 18:
							if (EncID != 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_02DF;
						case 19:
							goto IL_026A;
						case 20:
							goto IL_032C;
						case 21:
						{
							int num4 = Table_name.MacEncIdToCodePage(EncID);
							num2 = 16;
							continue;
						}
						case 22:
							if (PlatID == 1)
							{
								num2 = 21;
								continue;
							}
							num2 = 23;
							continue;
						case 23:
							if (PlatID == 2)
							{
								goto IL_01BF;
							}
							num2 = 3;
							continue;
						case 24:
							goto IL_030C;
						case 25:
							text = PdfNamedAction.b("쎉\udf8b속붏ꪑ겓ꎕꆗ랙궛", num);
							num2 = 6;
							continue;
						case 26:
							if (EncID < 2)
							{
								num2 = 9;
								continue;
							}
							goto IL_01D0;
						case 27:
							if (EncID == 1)
							{
								num2 = 2;
								continue;
							}
							num2 = 30;
							continue;
						case 28:
							goto IL_01D0;
						case 29:
							return array;
						case 30:
							if (EncID == 2)
							{
								num2 = 14;
								continue;
							}
							goto IL_00E8;
						}
						break;
						IL_01BF:
						num2 = 25;
						continue;
						IL_01D0:
						num3 = Table_name.MSEncIdToCodePage(EncID);
						num2 = 5;
					}
				}
				IL_00BF:
				UnicodeEncoding unicodeEncoding = new UnicodeEncoding(true, false);
				return unicodeEncoding.GetBytes(s);
				IL_00E3:
				goto IL_02DF;
				IL_00E8:
				return Encoding.GetEncoding(text).GetBytes(s);
				IL_026A:
				return array;
				IL_02B6:
				goto IL_00E8;
				IL_02DF:
				UnicodeEncoding unicodeEncoding2 = new UnicodeEncoding(true, false);
				return unicodeEncoding2.GetBytes(s);
				IL_030C:
				IL_032C:
				goto IL_00E8;
			}
			}
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x000E36F4 File Offset: 0x000E26F4
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0066;
				case 1:
					this.m_cache = new Table_name.name_cache(this);
					if (true)
					{
					}
					num = 0;
					continue;
				}
				if (this.m_cache != null)
				{
					break;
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
					num = 1;
					break;
				}
			}
			IL_0066:
			return this.m_cache;
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x000E377C File Offset: 0x000E277C
		protected static byte[] GetCodePageBufFromUnicodeStr(string sNameString, int nCodepage)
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
			return Encoding.GetEncoding(nCodepage).GetBytes(sNameString);
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x000E37C4 File Offset: 0x000E27C4
		public byte[] GetEncodedString(Table_name.NameRecord nr)
		{
			byte[] array;
			for (;;)
			{
				IL_0014:
				array = null;
				int num = (int)(this.OffsetToStrings + nr.StringOffset);
				for (;;)
				{
					IL_0024:
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if ((long)(num + (int)nr.StringLength - 1) > (long)((ulong)this.m_bufTable.GetLength()))
							{
								return array;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0024;
							default:
								if (false)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						case 1:
							return array;
						case 2:
							if (true)
							{
							}
							array = new byte[(int)nr.StringLength];
							Buffer.BlockCopy(this.m_bufTable.GetBuffer(), num, array, 0, (int)nr.StringLength);
							num2 = 1;
							continue;
						}
						goto IL_0014;
					}
				}
			}
			return array;
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x000E3884 File Offset: 0x000E2884
		public Table_name.NameRecord GetNameRecord(uint i)
		{
			Table_name.NameRecord nameRecord;
			for (;;)
			{
				nameRecord = null;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						uint num2 = 6U + i * 12U;
						goto IL_007F;
					}
					case 1:
						if (i < (uint)this.NumberNameRecords)
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						return nameRecord;
					case 2:
					{
						uint num2;
						nameRecord = new Table_name.NameRecord((ushort)num2, this.m_bufTable);
						num = 4;
						continue;
					}
					case 3:
					{
						uint num2;
						if (num2 + 12U < this.m_bufTable.GetLength())
						{
							num = 2;
							continue;
						}
						return nameRecord;
					}
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007F;
						default:
							goto IL_0070;
						}
						break;
					}
					break;
					IL_007F:
					num = 3;
				}
			}
			IL_0070:
			if (false)
			{
			}
			return nameRecord;
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x000E3944 File Offset: 0x000E2944
		public string GetNameString()
		{
			string text = null;
			string text2;
			try
			{
				for (;;)
				{
					text = this.GetString(3, ushort.MaxValue, 1033, 4);
					int num = 2;
					for (;;)
					{
						int num2;
						switch (num)
						{
						case 0:
							num = 11;
							continue;
						case 1:
							if (text == null)
							{
								num = 15;
								continue;
							}
							goto IL_0159;
						case 2:
							if (text == null)
							{
								num = 24;
								continue;
							}
							goto IL_00D3;
						case 3:
							if (text[num2 + 1] >= '\udc00')
							{
								num = 12;
								continue;
							}
							goto IL_011A;
						case 4:
							num = 7;
							continue;
						case 5:
							goto IL_02AB;
						case 6:
							num = 10;
							continue;
						case 7:
							if (text[num2 + 1] >= '\udc00')
							{
								num = 13;
								continue;
							}
							goto IL_00C1;
						case 8:
							goto IL_00CE;
						case 9:
							goto IL_0159;
						case 10:
							if (text[num2] <= '\udbff')
							{
								num = 4;
								continue;
							}
							goto IL_02AB;
						case 11:
							if (text[num2] > '\udbff')
							{
								num = 21;
								continue;
							}
							goto IL_011A;
						case 12:
							num = 23;
							continue;
						case 13:
							num = 17;
							continue;
						case 14:
							goto IL_0196;
						case 15:
							text = this.GetString(1, 0, 0, 4);
							num = 9;
							continue;
						case 16:
							if (text[num2] >= '\ud800')
							{
								num = 6;
								continue;
							}
							goto IL_02AB;
						case 17:
							if (text[num2 + 1] <= '\udfff')
							{
								num = 5;
								continue;
							}
							goto IL_00C1;
						case 18:
							goto IL_02FB;
						case 19:
							if (text[num2] >= '\ud800')
							{
								num = 0;
								continue;
							}
							goto IL_027D;
						case 20:
							IL_0191:
							goto IL_00C1;
						case 21:
							goto IL_027D;
						case 22:
							num = 18;
							continue;
						case 23:
							if (text[num2 + 1] <= '\udfff')
							{
								num = 20;
								continue;
							}
							goto IL_011A;
						case 24:
							text = this.GetString(3, ushort.MaxValue, ushort.MaxValue, 4);
							num = 26;
							continue;
						case 25:
							if (num2 >= text.Length - 1)
							{
								num = 22;
								continue;
							}
							num = 16;
							continue;
						case 26:
							goto IL_00D3;
						case 27:
							goto IL_0196;
						}
						break;
						IL_00C1:
						text2 = null;
						num = 8;
						continue;
						IL_02AB:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0191;
						default:
							if (false)
							{
							}
							num = 19;
							continue;
						}
						IL_00D3:
						num = 1;
						continue;
						IL_011A:
						num2++;
						num = 14;
						continue;
						IL_0159:
						num2 = 0;
						num = 27;
						continue;
						IL_0196:
						num = 25;
						continue;
						IL_027D:
						num = 3;
					}
				}
				IL_00CE:
				return text2;
				IL_02FB:
				goto IL_0004;
			}
			catch
			{
				goto IL_0004;
			}
			return text2;
			IL_0004:
			if (true)
			{
			}
			return text;
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x000E3C74 File Offset: 0x000E2C74
		public string GetNameString(short NameID)
		{
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = null;
					uint num = 0U;
					int num2 = 8;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							Table_name.NameRecord nameRecord;
							if (nameRecord.NameID == (ushort)NameID)
							{
								goto IL_0094;
							}
							num += 1U;
							num2 = 6;
							continue;
						}
						case 1:
							goto IL_0075;
						case 2:
						{
							Table_name.NameRecord nameRecord;
							byte[] encodedString;
							text = Table_name.DecodeString(nameRecord.PlatformID, nameRecord.EncodingID, encodedString);
							num2 = 1;
							continue;
						}
						case 3:
							return text;
						case 4:
						{
							Table_name.NameRecord nameRecord;
							byte[] encodedString = this.GetEncodedString(nameRecord);
							num2 = 5;
							continue;
						}
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0094;
							default:
							{
								if (false)
								{
								}
								byte[] encodedString;
								if (encodedString != null)
								{
									num2 = 2;
									continue;
								}
								return text;
							}
							}
							break;
						case 6:
							goto IL_00A2;
						case 7:
						{
							if (true)
							{
							}
							if (num >= (uint)this.NumberNameRecords)
							{
								num2 = 3;
								continue;
							}
							Table_name.NameRecord nameRecord = this.GetNameRecord(num);
							num2 = 0;
							continue;
						}
						case 8:
							goto IL_00A2;
						}
						break;
						IL_0094:
						num2 = 4;
						continue;
						IL_00A2:
						num2 = 7;
					}
				}
				IL_0075:
				return text;
			}
			}
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x000E3DA0 File Offset: 0x000E2DA0
		public string GetString(ushort PlatID, ushort EncID, ushort LangID, ushort NameID)
		{
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = null;
					uint num = 0U;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
						{
							Table_name.NameRecord nameRecord;
							if (nameRecord.PlatformID == PlatID)
							{
								num2 = 22;
								continue;
							}
							goto IL_0123;
						}
						case 2:
							goto IL_0185;
						case 3:
						{
							Table_name.NameRecord nameRecord;
							if (nameRecord.NameID == NameID)
							{
								num2 = 20;
								continue;
							}
							goto IL_0123;
						}
						case 4:
						{
							byte[] encodedString;
							if (encodedString != null)
							{
								num2 = 5;
								continue;
							}
							return text;
						}
						case 5:
						{
							Table_name.NameRecord nameRecord;
							byte[] encodedString;
							text = Table_name.DecodeString(nameRecord.PlatformID, nameRecord.EncodingID, encodedString);
							num2 = 14;
							continue;
						}
						case 6:
							goto IL_0185;
						case 7:
						{
							if (num >= (uint)this.NumberNameRecords)
							{
								num2 = 8;
								continue;
							}
							Table_name.NameRecord nameRecord = this.GetNameRecord(num);
							num2 = 10;
							continue;
						}
						case 8:
							return text;
						case 9:
							num2 = 11;
							continue;
						case 10:
						{
							Table_name.NameRecord nameRecord;
							if (nameRecord != null)
							{
								num2 = 18;
								continue;
							}
							goto IL_0123;
						}
						case 11:
						{
							Table_name.NameRecord nameRecord;
							if (nameRecord.EncodingID == EncID)
							{
								num2 = 16;
								continue;
							}
							goto IL_0123;
						}
						case 12:
							if (EncID != 65535)
							{
								num2 = 9;
								continue;
							}
							goto IL_01AE;
						case 13:
							goto IL_01CE;
						case 14:
							goto IL_00A4;
						case 15:
							if (LangID != 65535)
							{
								num2 = 13;
								continue;
							}
							goto IL_01F7;
						case 16:
							goto IL_01AE;
						case 17:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01CE;
							default:
							{
								if (false)
								{
								}
								Table_name.NameRecord nameRecord;
								if (nameRecord.LanguageID == LangID)
								{
									if (true)
									{
									}
									num2 = 21;
									continue;
								}
								goto IL_0123;
							}
							}
							break;
						case 18:
							num2 = 19;
							continue;
						case 19:
							if (PlatID != 65535)
							{
								num2 = 0;
								continue;
							}
							goto IL_01D3;
						case 20:
						{
							Table_name.NameRecord nameRecord;
							byte[] encodedString = this.GetEncodedString(nameRecord);
							num2 = 4;
							continue;
						}
						case 21:
							goto IL_01F7;
						case 22:
							goto IL_01D3;
						}
						break;
						IL_0123:
						num += 1U;
						num2 = 6;
						continue;
						IL_0185:
						num2 = 7;
						continue;
						IL_01AE:
						num2 = 15;
						continue;
						IL_01CE:
						num2 = 17;
						continue;
						IL_01D3:
						num2 = 12;
						continue;
						IL_01F7:
						num2 = 3;
					}
				}
				IL_00A4:
				return text;
			}
			}
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x000E4024 File Offset: 0x000E3024
		public string GetStyleString()
		{
			string text = null;
			try
			{
				for (;;)
				{
					text = this.GetString(3, ushort.MaxValue, 1033, 2);
					int num = 6;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (text == null)
							{
								num = 5;
								continue;
							}
							goto IL_00BF;
						case 1:
							goto IL_00A4;
						case 2:
							goto IL_00A2;
						case 3:
							goto IL_00CA;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A2;
							default:
								if (false)
								{
								}
								text = this.GetString(3, ushort.MaxValue, ushort.MaxValue, 2);
								num = 1;
								continue;
							}
							break;
						case 5:
							text = this.GetString(1, 0, 0, 2);
							num = 2;
							continue;
						case 6:
							if (text == null)
							{
								num = 4;
								continue;
							}
							goto IL_00A4;
						}
						break;
						IL_00A4:
						num = 0;
						continue;
						IL_00BF:
						num = 3;
						continue;
						IL_00A2:
						goto IL_00BF;
					}
				}
				IL_00CA:;
			}
			catch
			{
			}
			if (true)
			{
			}
			return text;
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x000E4124 File Offset: 0x000E3124
		protected static string GetUnicodeStrFromCodePageBuf(byte[] buf, int codepage)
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
			Decoder decoder = Encoding.GetEncoding(codepage).GetDecoder();
			char[] array = new char[decoder.GetCharCount(buf, 0, buf.Length)];
			decoder.GetChars(buf, 0, buf.Length, array, 0);
			return new string(array);
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x000E4190 File Offset: 0x000E3190
		public string GetVersionString()
		{
			string text = null;
			string text2;
			try
			{
				for (;;)
				{
					text = this.GetString(3, ushort.MaxValue, 1033, 5);
					int num = 1;
					for (;;)
					{
						int num2;
						switch (num)
						{
						case 0:
							if (text[num2 + 1] >= '\udc00')
							{
								num = 2;
								continue;
							}
							goto IL_011A;
						case 1:
							if (text == null)
							{
								num = 19;
								continue;
							}
							goto IL_00D3;
						case 2:
							num = 18;
							continue;
						case 3:
							goto IL_0159;
						case 4:
							if (text == null)
							{
								num = 9;
								continue;
							}
							goto IL_0159;
						case 5:
							goto IL_0196;
						case 6:
							if (text[num2] > '\udbff')
							{
								num = 22;
								continue;
							}
							goto IL_011A;
						case 7:
							goto IL_00CE;
						case 8:
							if (text[num2 + 1] >= '\udc00')
							{
								num = 15;
								continue;
							}
							goto IL_00C1;
						case 9:
							text = this.GetString(1, 0, 0, 5);
							num = 3;
							continue;
						case 10:
							if (text[num2] <= '\udbff')
							{
								num = 16;
								continue;
							}
							goto IL_02AB;
						case 11:
							num = 10;
							continue;
						case 12:
							if (num2 >= text.Length - 1)
							{
								num = 27;
								continue;
							}
							num = 23;
							continue;
						case 13:
							goto IL_0196;
						case 14:
							num = 6;
							continue;
						case 15:
							num = 25;
							continue;
						case 16:
							num = 8;
							continue;
						case 17:
							if (text[num2] >= '\ud800')
							{
								num = 14;
								continue;
							}
							goto IL_027D;
						case 18:
							if (text[num2 + 1] <= '\udfff')
							{
								num = 21;
								continue;
							}
							goto IL_011A;
						case 19:
							text = this.GetString(3, ushort.MaxValue, ushort.MaxValue, 5);
							num = 24;
							continue;
						case 20:
							goto IL_02AB;
						case 21:
							IL_0191:
							goto IL_00C1;
						case 22:
							goto IL_027D;
						case 23:
							if (text[num2] >= '\ud800')
							{
								num = 11;
								continue;
							}
							goto IL_02AB;
						case 24:
							goto IL_00D3;
						case 25:
							if (text[num2 + 1] <= '\udfff')
							{
								num = 20;
								continue;
							}
							goto IL_00C1;
						case 26:
							goto IL_02FB;
						case 27:
							num = 26;
							continue;
						}
						break;
						IL_00C1:
						text2 = null;
						num = 7;
						continue;
						IL_02AB:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0191;
						default:
							if (false)
							{
							}
							num = 17;
							continue;
						}
						IL_00D3:
						num = 4;
						continue;
						IL_011A:
						num2++;
						num = 13;
						continue;
						IL_0159:
						num2 = 0;
						num = 5;
						continue;
						IL_0196:
						num = 12;
						continue;
						IL_027D:
						num = 0;
					}
				}
				IL_00CE:
				return text2;
				IL_02FB:
				goto IL_0004;
			}
			catch
			{
				goto IL_0004;
			}
			return text2;
			IL_0004:
			if (true)
			{
			}
			return text;
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x000E44C0 File Offset: 0x000E34C0
		public static int MacEncIdToCodePage(ushort MacEncodingID)
		{
			for (;;)
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						num = 1;
						continue;
					case 1:
						if (MacEncodingID != 25)
						{
							num = 3;
							continue;
						}
						return 10008;
					case 2:
						switch (MacEncodingID)
						{
						case 0:
							return 10000;
						case 1:
							return 10001;
						case 2:
							return 10002;
						case 3:
							return 10003;
						case 4:
							return 10004;
						case 5:
							return 10005;
						case 6:
							return 10006;
						case 7:
							return 10007;
						default:
							num = 0;
							continue;
						}
						break;
					case 3:
						num = 4;
						continue;
					case 4:
						goto IL_0072;
					}
					break;
				}
			}
			return 10005;
			IL_0072:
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
			return -1;
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x000E45B0 File Offset: 0x000E35B0
		public static int MSEncIdToCodePage(ushort MSEncID)
		{
			for (;;)
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return -1;
					case 1:
						num = 0;
						continue;
					case 2:
						switch (MSEncID)
						{
						case 2:
							return 932;
						case 3:
							return 936;
						case 4:
							return 950;
						case 5:
							return 949;
						case 6:
							return 1361;
						default:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return 949;
							default:
								if (false)
								{
								}
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
					break;
				}
			}
			return 949;
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x000E4658 File Offset: 0x000E3658
		public ushort FormatSelector
		{
			get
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
				return this.m_bufTable.GetUshort(0U);
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x000E46A0 File Offset: 0x000E36A0
		public ushort NumberNameRecords
		{
			get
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
				return this.m_bufTable.GetUshort(2U);
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x000E46E8 File Offset: 0x000E36E8
		public ushort OffsetToStrings
		{
			get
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
				return this.m_bufTable.GetUshort(4U);
			}
		}

		/// <summary>
		/// Values for platformID
		/// </summary>
		// Token: 0x04001029 RID: 4137
		public const short PLATFORMID_UNICODE = 0;

		// Token: 0x0400102A RID: 4138
		public const short PLATFORMID_MACINTOSH = 1;

		// Token: 0x0400102B RID: 4139
		public const short PLATFORMID_MICROSOFT = 3;

		/// <summary>
		/// Values for platformSpecificID if platform is Mac
		/// </summary>
		// Token: 0x0400102C RID: 4140
		public const short ENCODINGID_MAC_ROMAN = 0;

		/// <summary>
		/// Values for platformSpecificID if platform is Unicode
		/// </summary>
		// Token: 0x0400102D RID: 4141
		public const short ENCODINGID_UNICODE_DEFAULT = 0;

		// Token: 0x0400102E RID: 4142
		public const short ENCODINGID_UNICODE_V11 = 1;

		// Token: 0x0400102F RID: 4143
		public const short ENCODINGID_UNICODE_V2 = 3;

		/// <summary>
		/// Values for language ID if platform is Mac
		/// </summary>
		// Token: 0x04001030 RID: 4144
		public const short LANGUAGEID_MAC_ENGLISH = 0;

		/// <summary>
		/// Values for nameID
		/// </summary>
		// Token: 0x04001031 RID: 4145
		public const short NAMEID_COPYRIGHT = 0;

		// Token: 0x04001032 RID: 4146
		public const short NAMEID_FAMILY = 1;

		// Token: 0x04001033 RID: 4147
		public const short NAMEID_SUBFAMILY = 2;

		// Token: 0x04001034 RID: 4148
		public const short NAMEID_SUBFAMILY_UNIQUE = 3;

		// Token: 0x04001035 RID: 4149
		public const short NAMEID_FULL_NAME = 4;

		// Token: 0x04001036 RID: 4150
		public const short NAMEID_VERSION = 5;

		// Token: 0x04001037 RID: 4151
		public const short NAMEID_POSTSCRIPT_NAME = 6;

		// Token: 0x04001038 RID: 4152
		public const short NAMEID_TRADEMARK = 7;

		// Token: 0x04001039 RID: 4153
		public const short English_American = 1033;

		// Token: 0x0400103A RID: 4154
		public const short English_British = 2057;

		// Token: 0x0200025A RID: 602
		public enum MSPlatformSpecificID
		{
			// Token: 0x0400103C RID: 4156
			Symbol,
			// Token: 0x0400103D RID: 4157
			Unicode_BMP_UCS2,
			// Token: 0x0400103E RID: 4158
			ShiftJIS,
			// Token: 0x0400103F RID: 4159
			PRC,
			// Token: 0x04001040 RID: 4160
			Big5,
			// Token: 0x04001041 RID: 4161
			Wansung,
			// Token: 0x04001042 RID: 4162
			Johab,
			// Token: 0x04001043 RID: 4163
			Reserved1,
			// Token: 0x04001044 RID: 4164
			Reserved2,
			// Token: 0x04001045 RID: 4165
			Reserved3,
			// Token: 0x04001046 RID: 4166
			Unicode_UCS4
		}

		// Token: 0x0200025B RID: 603
		public enum MacPlatformSpecificID
		{
			// Token: 0x04001048 RID: 4168
			Roman,
			// Token: 0x04001049 RID: 4169
			Japanese,
			// Token: 0x0400104A RID: 4170
			Traditional_Chinese,
			// Token: 0x0400104B RID: 4171
			Korean,
			// Token: 0x0400104C RID: 4172
			Arabic,
			// Token: 0x0400104D RID: 4173
			Hebrew,
			// Token: 0x0400104E RID: 4174
			Greek,
			// Token: 0x0400104F RID: 4175
			Russian,
			// Token: 0x04001050 RID: 4176
			RSymbol,
			// Token: 0x04001051 RID: 4177
			Devanagari,
			// Token: 0x04001052 RID: 4178
			Gurmukhi,
			// Token: 0x04001053 RID: 4179
			Gujarati,
			// Token: 0x04001054 RID: 4180
			Oriya,
			// Token: 0x04001055 RID: 4181
			Bengali,
			// Token: 0x04001056 RID: 4182
			Tamil,
			// Token: 0x04001057 RID: 4183
			Telugu,
			// Token: 0x04001058 RID: 4184
			Kannada,
			// Token: 0x04001059 RID: 4185
			Malayalam,
			// Token: 0x0400105A RID: 4186
			Sinhalese,
			// Token: 0x0400105B RID: 4187
			Burmese,
			// Token: 0x0400105C RID: 4188
			Khmer,
			// Token: 0x0400105D RID: 4189
			Thai,
			// Token: 0x0400105E RID: 4190
			Laotian,
			// Token: 0x0400105F RID: 4191
			Georgian,
			// Token: 0x04001060 RID: 4192
			Armenian,
			// Token: 0x04001061 RID: 4193
			Simplified_Chinese,
			// Token: 0x04001062 RID: 4194
			Tibetan,
			// Token: 0x04001063 RID: 4195
			Mongolian,
			// Token: 0x04001064 RID: 4196
			Geez,
			// Token: 0x04001065 RID: 4197
			Slavic,
			// Token: 0x04001066 RID: 4198
			Vietnamese,
			// Token: 0x04001067 RID: 4199
			Sindhi,
			// Token: 0x04001068 RID: 4200
			Uninterpreted
		}

		// Token: 0x0200025C RID: 604
		public enum FieldOffsets
		{
			// Token: 0x0400106A RID: 4202
			FormatSelector,
			// Token: 0x0400106B RID: 4203
			NameRecords = 6,
			// Token: 0x0400106C RID: 4204
			NumberNameRecords = 2,
			// Token: 0x0400106D RID: 4205
			OffsetToStrings = 4
		}

		// Token: 0x0200025D RID: 605
		public class name_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06000FEA RID: 4074 RVA: 0x000E4730 File Offset: 0x000E3730
			public name_cache(Table_name OwnerTable)
			{
				this.m_format = OwnerTable.FormatSelector;
				this.m_nameRecords = new ArrayList((int)OwnerTable.NumberNameRecords);
				this.fontName = OwnerTable.GetNameString(4);
				if (string.IsNullOrEmpty(this.fontName))
				{
					this.fontName = OwnerTable.GetNameString(1);
				}
				if (string.IsNullOrEmpty(this.fontName))
				{
					this.fontName = OwnerTable.GetNameString(6);
				}
				if (string.IsNullOrEmpty(this.fontName))
				{
					this.fontName = Guid.NewGuid().ToString();
				}
				for (ushort num = 0; num < OwnerTable.NumberNameRecords; num += 1)
				{
					Table_name.NameRecord nameRecord = OwnerTable.GetNameRecord((uint)num);
					string @string = OwnerTable.GetString(nameRecord.PlatformID, nameRecord.EncodingID, nameRecord.LanguageID, nameRecord.NameID);
					this.addNameRecord(nameRecord.PlatformID, nameRecord.EncodingID, nameRecord.LanguageID, nameRecord.NameID, @string);
				}
			}

			// Token: 0x06000FEB RID: 4075 RVA: 0x000E483C File Offset: 0x000E383C
			public void addNameRecord(ushort platformID, ushort encodingID, ushort languageID, ushort nameID, string sNameString)
			{
				int num = 6;
				int insertionPosition = this.GetInsertionPosition(platformID, encodingID, languageID, nameID);
				if (insertionPosition != -1)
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
						this.addNameRecord((ushort)insertionPosition, platformID, encodingID, languageID, nameID, sNameString);
						return;
					}
				}
				if (true)
				{
				}
				throw new ApplicationException(PdfNamedAction.b("\uf783\uf285慎\ue389\ue28b\ue98d낏\uf391\uf893\ue495ﶗﮙ\uf89b\ue79d肟잡\udca3쾥\udba7\udea9\udfab躭\ud9af\udcb1钳습킷\udfb9鲻쪽ꆿꃁ\ua8c3ꏅ", num));
			}

			// Token: 0x06000FEC RID: 4076 RVA: 0x000E48B8 File Offset: 0x000E38B8
			public void addOrReplaceNameRecord(ushort platformID, ushort encodingID, ushort languageID, ushort nameID, string sNameString, bool replace)
			{
				for (;;)
				{
					int insertionPosition = this.GetInsertionPosition(platformID, encodingID, languageID, nameID);
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (replace)
							{
								num = 4;
								continue;
							}
							return;
						case 1:
							num = 0;
							continue;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0089;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								if (insertionPosition == -1)
								{
									num = 1;
									continue;
								}
								this.addNameRecord((ushort)insertionPosition, platformID, encodingID, languageID, nameID, sNameString);
								num = 3;
								continue;
							}
							break;
						case 3:
							goto IL_0087;
						case 4:
							goto IL_00B1;
						}
						break;
					}
				}
				IL_0087:
				return;
				IL_0089:
				this.UpdateNameRecord(platformID, encodingID, languageID, nameID, sNameString);
				return;
				IL_00B1:
				goto IL_0089;
			}

			// Token: 0x06000FED RID: 4077 RVA: 0x000E4978 File Offset: 0x000E3978
			protected bool addNameRecord(ushort nIndex, ushort platformID, ushort encodingID, ushort languageID, ushort nameID, string sNameString)
			{
				int num = 18;
				bool flag = true;
				if ((int)nIndex <= this.m_nameRecords.Count)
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
						this.m_nameRecords.Insert((int)nIndex, new Table_name.name_cache.NameRecordCache(platformID, encodingID, languageID, nameID, sNameString));
						this.m_bDirty = true;
						return flag;
					}
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("ﺏ\udb91望\uf295ﶗ\ue299벛\uf79d펟芡쎣풥춧쮩\ud8ab쮭슯銱삳\udeb5\ud9b7풹鲻쪽\ua8bfꟁ\ue4c3Ʂꗇꗉ맋ꃍ\ua4cf\uf2d1믓냕\uf8d7듙뷛돝藟싡難菥诧藩黫諭華틱\udff3훵짷퓹", num));
			}

			// Token: 0x06000FEE RID: 4078 RVA: 0x000E4A08 File Offset: 0x000E3A08
			private void ᜁ(int A_0, string A_1)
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
				this.addOrReplaceNameRecord(3, 1, 1033, (ushort)A_0, A_1, false);
			}

			// Token: 0x06000FEF RID: 4079 RVA: 0x000E4A54 File Offset: 0x000E3A54
			private void ᜀ(int A_0, string A_1)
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
				this.addOrReplaceNameRecord(1, 0, 0, (ushort)A_0, A_1, false);
			}

			// Token: 0x06000FF0 RID: 4080 RVA: 0x000E4A9C File Offset: 0x000E3A9C
			public override OpenTypeTable GenerateTable()
			{
				int num = 9;
				MBOBuffer mbobuffer;
				for (;;)
				{
					IL_0009:
					switch (0)
					{
					default:
						for (;;)
						{
							ArrayList arrayList = new ArrayList();
							ushort num2 = 0;
							int num3 = 9;
							for (;;)
							{
								ushort num7;
								ushort num8;
								switch (num3)
								{
								case 0:
									goto IL_032C;
								case 1:
									goto IL_02FD;
								case 2:
								{
									ushort num4;
									if ((int)num4 >= this.m_nameRecords.Count)
									{
										num3 = 14;
										continue;
									}
									byte[] array = (byte[])arrayList[(int)num4];
									mbobuffer.SetUshort(((Table_name.name_cache.NameRecordCache)this.m_nameRecords[(int)num4]).platformID, (uint)(6 + num4 * 12));
									mbobuffer.SetUshort(((Table_name.name_cache.NameRecordCache)this.m_nameRecords[(int)num4]).encodingID, (uint)(6 + num4 * 12 + 2));
									mbobuffer.SetUshort(((Table_name.name_cache.NameRecordCache)this.m_nameRecords[(int)num4]).languageID, (uint)(6 + num4 * 12 + 4));
									mbobuffer.SetUshort(((Table_name.name_cache.NameRecordCache)this.m_nameRecords[(int)num4]).nameID, (uint)(6 + num4 * 12 + 6));
									mbobuffer.SetUshort((ushort)array.Length, (uint)(6 + num4 * 12 + 8));
									ushort num5;
									mbobuffer.SetUshort(num5, (uint)(6 + num4 * 12 + 10));
									int num6 = 0;
									num3 = 13;
									continue;
								}
								case 3:
								{
									byte[] array;
									int num6;
									if (num6 >= array.Length)
									{
										num3 = 6;
										continue;
									}
									ushort num5;
									mbobuffer.SetByte(array[num6], (uint)((int)(num7 + num5) + num6));
									num6++;
									num3 = 4;
									continue;
								}
								case 4:
									goto IL_0086;
								case 5:
								{
									if ((int)num8 >= this.m_nameRecords.Count)
									{
										num3 = 10;
										continue;
									}
									Table_name.name_cache.NameRecordCache nameRecordCache = (Table_name.name_cache.NameRecordCache)this.m_nameRecords[(int)num8];
									byte[] array2 = Table_name.EncodeString(nameRecordCache.sNameString, nameRecordCache.platformID, nameRecordCache.encodingID);
									arrayList.Add(array2);
									num2 += (ushort)array2.Length;
									num8 += 1;
									num3 = 11;
									continue;
								}
								case 6:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0009;
									default:
									{
										if (false)
										{
										}
										byte[] array;
										ushort num5;
										num5 += (ushort)array.Length;
										ushort num4;
										num4 += 1;
										num3 = 1;
										continue;
									}
									}
									break;
								case 7:
									goto IL_02FD;
								case 8:
									this.ᜀ(1, this.fontName);
									this.ᜀ(2, PdfNamedAction.b("햆\uec88\uec8a\uf88c\ue38e\uf090\ue192", num));
									this.ᜀ(3, this.fontName);
									this.ᜀ(4, this.fontName);
									this.ᜀ(5, PdfNamedAction.b("톆\uec88力ﺌ\ue68eﺐﶒ떔Ꚗ래ꪚ", num));
									this.ᜀ(6, this.fontName);
									this.ᜁ(1, this.fontName);
									this.ᜁ(2, PdfNamedAction.b("햆\uec88\uec8a\uf88c\ue38e\uf090\ue192", num));
									this.ᜁ(3, this.fontName);
									this.ᜁ(4, this.fontName);
									this.ᜁ(5, PdfNamedAction.b("톆\uec88力ﺌ\ue68eﺐﶒ떔Ꚗ래ꪚ", num));
									this.ᜁ(6, this.fontName);
									num3 = 12;
									continue;
								case 9:
									if (this.ᜀ)
									{
										num3 = 8;
										continue;
									}
									goto IL_01A2;
								case 10:
								{
									mbobuffer = new MBOBuffer((uint)(6 + this.m_nameRecords.Count * 12 + (int)num2));
									mbobuffer.SetUshort(this.m_format, 0U);
									mbobuffer.SetUshort((ushort)this.m_nameRecords.Count, 2U);
									mbobuffer.SetUshort(num7, 4U);
									ushort num5 = 0;
									ushort num4 = 0;
									num3 = 7;
									continue;
								}
								case 11:
									goto IL_032C;
								case 12:
									goto IL_01A2;
								case 13:
									if (true)
									{
									}
									goto IL_0086;
								case 14:
									goto IL_0327;
								}
								break;
								IL_0086:
								num3 = 3;
								continue;
								IL_01A2:
								num7 = (ushort)(6 + this.m_nameRecords.Count * 12);
								num8 = 0;
								num3 = 0;
								continue;
								IL_02FD:
								num3 = 2;
								continue;
								IL_032C:
								num3 = 5;
							}
						}
						break;
					}
				}
				IL_0327:
				return new Table_name(PdfNamedAction.b("\ue986\ue888\ue68a\ue88c", num), mbobuffer);
			}

			// Token: 0x06000FF1 RID: 4081 RVA: 0x000E4EC8 File Offset: 0x000E3EC8
			protected int GetInsertionPosition(ushort platformID, ushort encodingID, ushort languageID, ushort nameID)
			{
				for (;;)
				{
					IL_0000:
					switch (0)
					{
					default:
						for (;;)
						{
							int num = 0;
							int num2 = 16;
							for (;;)
							{
								int num3;
								switch (num2)
								{
								case 0:
									return num;
								case 1:
									return 0;
								case 2:
								{
									if (num3 >= this.m_nameRecords.Count - 1)
									{
										num2 = 17;
										continue;
									}
									Table_name.name_cache.NameRecordCache nameRecordCache = (Table_name.name_cache.NameRecordCache)this.m_nameRecords[num3];
									Table_name.name_cache.NameRecordCache nameRecordCache2 = (Table_name.name_cache.NameRecordCache)this.m_nameRecords[num3 + 1];
									int num4 = nameRecordCache.CompareNameRecordToIDs(platformID, encodingID, languageID, nameID);
									int num5 = nameRecordCache2.CompareNameRecordToIDs(platformID, encodingID, languageID, nameID);
									num2 = 14;
									continue;
								}
								case 3:
								{
									Table_name.name_cache.NameRecordCache nameRecordCache3;
									if (nameRecordCache3.CompareNameRecordToIDs(platformID, encodingID, languageID, nameID) == 1)
									{
										num2 = 1;
										continue;
									}
									num3 = 0;
									num2 = 6;
									continue;
								}
								case 4:
								{
									int num5;
									if (num5 == 1)
									{
										num2 = 5;
										continue;
									}
									goto IL_0093;
								}
								case 5:
									if (true)
									{
									}
									num = num3 + 1;
									num2 = 12;
									continue;
								case 6:
									goto IL_01BC;
								case 7:
									goto IL_01BC;
								case 8:
									num2 = 4;
									continue;
								case 9:
									num = this.m_nameRecords.Count;
									num2 = 0;
									continue;
								case 10:
									return -1;
								case 11:
									if (this.m_nameRecords.Count != 0)
									{
										num2 = 13;
										continue;
									}
									return num;
								case 12:
									goto IL_0112;
								case 13:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0000;
									default:
									{
										if (false)
										{
										}
										Table_name.name_cache.NameRecordCache nameRecordCache3 = (Table_name.name_cache.NameRecordCache)this.m_nameRecords[0];
										num2 = 3;
										continue;
									}
									}
									break;
								case 14:
								{
									int num4;
									if (num4 == -1)
									{
										num2 = 8;
										continue;
									}
									goto IL_0093;
								}
								case 15:
									if (num == 0)
									{
										num2 = 9;
										continue;
									}
									return num;
								case 16:
									if (this.GetNameRecordIndex(platformID, encodingID, languageID, nameID) != -1)
									{
										num2 = 10;
										continue;
									}
									num2 = 11;
									continue;
								case 17:
									goto IL_0112;
								}
								break;
								IL_0093:
								num3++;
								num2 = 7;
								continue;
								IL_0112:
								num2 = 15;
								continue;
								IL_01BC:
								num2 = 2;
							}
						}
						break;
					}
				}
				return -1;
			}

			// Token: 0x06000FF2 RID: 4082 RVA: 0x000E5128 File Offset: 0x000E4128
			public Table_name.name_cache.NameRecordCache getNameRecord(ushort nIndex)
			{
				int num = 0;
				if ((int)nIndex < this.m_nameRecords.Count)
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
						return (Table_name.name_cache.NameRecordCache)((Table_name.name_cache.NameRecordCache)this.m_nameRecords[(int)nIndex]).Clone();
					}
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("ၽ쥿\uec81\ue083\ue385\uf087ꪉ\ue58bﶍ낏\uf591\ue693\uf395聯\uee99鍊\uec9d肟횡첣장욧誩\ud8ab욭햯銱햳\udbb5ힷ쾹튻쪽\ue0bf귁ꋃ\ue6c5ꛇꯉꇋꯍ\uf0cfꃑ뇓뗕럗꣙룛귝컟", num));
			}

			// Token: 0x06000FF3 RID: 4083 RVA: 0x000E51AC File Offset: 0x000E41AC
			public Table_name.name_cache.NameRecordCache getNameRecord(ushort platformID, ushort encodingID, ushort languageID, ushort nameID, string sNameString)
			{
				Table_name.name_cache.NameRecordCache nameRecordCache;
				for (;;)
				{
					int num = 0;
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (nameRecordCache.encodingID == encodingID)
							{
								num2 = 3;
								continue;
							}
							goto IL_0120;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00B0;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						case 2:
							if (nameRecordCache.nameID == nameID)
							{
								if (true)
								{
								}
								num2 = 7;
								continue;
							}
							goto IL_0120;
						case 3:
							num2 = 9;
							continue;
						case 4:
							goto IL_00A5;
						case 5:
							goto IL_00C9;
						case 6:
							goto IL_00B0;
						case 7:
							goto IL_0075;
						case 8:
							num2 = 2;
							continue;
						case 9:
							if (nameRecordCache.languageID == languageID)
							{
								num2 = 8;
								continue;
							}
							goto IL_0120;
						case 10:
							if (nameRecordCache.platformID == platformID)
							{
								num2 = 1;
								continue;
							}
							goto IL_0120;
						case 11:
							goto IL_00A5;
						}
						break;
						IL_00A5:
						num2 = 6;
						continue;
						IL_00B0:
						if (num >= this.m_nameRecords.Count)
						{
							num2 = 5;
							continue;
						}
						nameRecordCache = (Table_name.name_cache.NameRecordCache)this.m_nameRecords[num];
						num2 = 10;
						continue;
						IL_0120:
						num++;
						num2 = 11;
					}
				}
				IL_0075:
				return (Table_name.name_cache.NameRecordCache)nameRecordCache.Clone();
				IL_00C9:
				return null;
			}

			// Token: 0x06000FF4 RID: 4084 RVA: 0x000E5314 File Offset: 0x000E4314
			public int GetNameRecordIndex(ushort platformID, ushort encodingID, ushort languageID, ushort nameID)
			{
				int num;
				for (;;)
				{
					num = 0;
					int num2 = 10;
					for (;;)
					{
						Table_name.name_cache.NameRecordCache nameRecordCache;
						switch (num2)
						{
						case 0:
							if (nameRecordCache.encodingID == encodingID)
							{
								num2 = 1;
								continue;
							}
							goto IL_010B;
						case 1:
							num2 = 2;
							continue;
						case 2:
							if (nameRecordCache.languageID == languageID)
							{
								num2 = 11;
								continue;
							}
							goto IL_010B;
						case 3:
							goto IL_009B;
						case 4:
							if (nameRecordCache.platformID == platformID)
							{
								num2 = 9;
								continue;
							}
							goto IL_010B;
						case 5:
							goto IL_0090;
						case 6:
							return -1;
						case 7:
							return num;
						case 8:
							if (nameRecordCache.nameID == nameID)
							{
								num2 = 7;
								continue;
							}
							goto IL_010B;
						case 9:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_009B;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						case 10:
							goto IL_0090;
						case 11:
							num2 = 8;
							continue;
						}
						break;
						IL_0090:
						num2 = 3;
						continue;
						IL_009B:
						if (num >= this.m_nameRecords.Count)
						{
							num2 = 6;
							continue;
						}
						nameRecordCache = (Table_name.name_cache.NameRecordCache)this.m_nameRecords[num];
						num2 = 4;
						continue;
						IL_010B:
						num++;
						if (true)
						{
						}
						num2 = 5;
					}
				}
				return num;
			}

			// Token: 0x06000FF5 RID: 4085 RVA: 0x000E5470 File Offset: 0x000E4470
			public bool removeNameRecord(ushort nIndex)
			{
				int num = 5;
				if (true)
				{
				}
				bool flag = true;
				if ((int)nIndex < this.m_nameRecords.Count)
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
						this.m_nameRecords.RemoveAt((int)nIndex);
						this.m_bDirty = true;
						return flag;
					}
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ued82첄\ue986\ued88\uee8a\uf58c꾎\uf890\ue092떔\uf096\ueb98ﺚﲜ\ueb9e쒠톢薤펦솨쪪쎬辮얰\udbb2킴鞶\ud8b8횺튼쪾꿀럂\ue5c4\ua8c6꿈\uebcaꏌ껎볐뛒\uf5d4ꗖ볘룚닜귞藠郢쯤", num));
			}

			// Token: 0x06000FF6 RID: 4086 RVA: 0x000E54F0 File Offset: 0x000E44F0
			public void removeNameRecord(ushort platformID, ushort encodingID, ushort languageID, ushort nameID)
			{
				int num = 19;
				int nameRecordIndex = this.GetNameRecordIndex(platformID, encodingID, languageID, nameID);
				if (nameRecordIndex != -1)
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
						this.removeNameRecord((ushort)nameRecordIndex);
						return;
					}
				}
				if (true)
				{
				}
				throw new ApplicationException(PdfNamedAction.b("\udf90\uf292\uf894\uf296쮘ﺚﺜ\uf09e펠잢薤즦욨\udfaa趬즮\udeb0욲\udbb4펶", num));
			}

			// Token: 0x06000FF7 RID: 4087 RVA: 0x000E5564 File Offset: 0x000E4564
			protected bool setNameRecord(ushort nIndex, ushort platformID, ushort encodingID, ushort languageID, ushort nameID, string sNameString)
			{
				int num = 14;
				bool flag = true;
				if ((int)nIndex < this.m_nameRecords.Count)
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
						this.m_nameRecords[(int)nIndex] = new Table_name.name_cache.NameRecordCache(platformID, encodingID, languageID, nameID, sNameString);
						this.m_bDirty = true;
						return flag;
					}
				}
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue28b잍ﺏ\uf691\uf193\uee95뢗\uf399\uef9b뺝잟킡솣장\udca7쾩\udeab躭쒯\udab1햳\ud8b5颷캹풻\udbbd\ue0bfꏁ꧃꧅뷇\ua4c9룋\ueecd뿏듑\uf4d3룕맗럙맛ﻝ鋟蟡蟣觥髧軩鿫샭", num));
			}

			// Token: 0x06000FF8 RID: 4088 RVA: 0x000E55F4 File Offset: 0x000E45F4
			public void UpdateNameRecord(ushort platformID, ushort encodingID, ushort languageID, ushort nameID, string sNameString)
			{
				int num = 18;
				int nameRecordIndex = this.GetNameRecordIndex(platformID, encodingID, languageID, nameID);
				if (nameRecordIndex != -1)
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
						this.setNameRecord((ushort)nameRecordIndex, platformID, encodingID, languageID, nameID, sNameString);
						return;
					}
				}
				if (true)
				{
				}
				throw new ApplicationException(PdfNamedAction.b("\ude8f\uf391煉\uf395뢗좙鍊ﶝ쾟킡삣蚥욧얩\ud8ab躭횯\uddb1솳\ud8b5\udcb7", num));
			}

			// Token: 0x1700051A RID: 1306
			// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x000E5670 File Offset: 0x000E4670
			public ushort count
			{
				get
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
					return (ushort)this.m_nameRecords.Count;
				}
			}

			// Token: 0x1700051B RID: 1307
			// (get) Token: 0x06000FFA RID: 4090 RVA: 0x000E56B8 File Offset: 0x000E46B8
			// (set) Token: 0x06000FFB RID: 4091 RVA: 0x000E56FC File Offset: 0x000E46FC
			public ushort format
			{
				get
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
					return this.m_format;
				}
				set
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
					this.m_format = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x0400106E RID: 4206
			protected ushort m_format;

			// Token: 0x0400106F RID: 4207
			protected ArrayList m_nameRecords;

			// Token: 0x04001070 RID: 4208
			protected string fontName;

			// Token: 0x04001071 RID: 4209
			internal bool ᜀ;

			// Token: 0x0200025E RID: 606
			public class NameRecordCache : ICloneable
			{
				// Token: 0x06000FFC RID: 4092 RVA: 0x000E5748 File Offset: 0x000E4748
				public NameRecordCache(ushort nPlatformID, ushort nEncodingID, ushort nLanguageID, ushort nNameID, string NameString)
				{
					this.platformID = nPlatformID;
					this.encodingID = nEncodingID;
					this.languageID = nLanguageID;
					this.nameID = nNameID;
					this.sNameString = NameString;
				}

				// Token: 0x06000FFD RID: 4093 RVA: 0x000E5780 File Offset: 0x000E4780
				public object Clone()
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
					return new Table_name.name_cache.NameRecordCache(this.platformID, this.encodingID, this.languageID, this.nameID, this.sNameString);
				}

				// Token: 0x06000FFE RID: 4094 RVA: 0x000E57E0 File Offset: 0x000E47E0
				public int CompareNameRecordToIDs(ushort nPlatformID, ushort nEncodingID, ushort nLanguageID, ushort nNameID)
				{
					int num;
					for (;;)
					{
						IL_0068:
						num = 0;
						int num2 = 10;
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
									if (this.m_nameID > nNameID)
									{
										num2 = 13;
										continue;
									}
									return num;
								case 1:
									if (this.m_nameID < nNameID)
									{
										num2 = 9;
										continue;
									}
									num2 = 0;
									continue;
								case 2:
									goto IL_009E;
								case 3:
									return 1;
								case 4:
									if (this.m_languageID < nLanguageID)
									{
										num2 = 8;
										continue;
									}
									num2 = 11;
									continue;
								case 5:
									return 1;
								case 6:
									if (this.m_encodingID < nEncodingID)
									{
										num2 = 16;
										continue;
									}
									num2 = 12;
									continue;
								case 7:
									return -1;
								case 8:
									return -1;
								case 9:
									return -1;
								case 10:
									if (this.m_platformID < nPlatformID)
									{
										num2 = 7;
										continue;
									}
									num2 = 2;
									continue;
								case 11:
									if (this.m_languageID > nLanguageID)
									{
										num2 = 3;
										continue;
									}
									num2 = 1;
									continue;
								case 12:
									if (this.m_encodingID > nEncodingID)
									{
										num2 = 5;
										continue;
									}
									num2 = 4;
									continue;
								case 13:
									num = 1;
									num2 = 14;
									continue;
								case 14:
									goto IL_00EA;
								case 15:
									return 1;
								case 16:
									return -1;
								}
								goto IL_0068;
							}
							IL_009E:
							if (true)
							{
							}
							if (this.m_platformID > nPlatformID)
							{
								num2 = 15;
							}
							else
							{
								num2 = 6;
							}
						}
					}
					return -1;
					IL_00EA:
					return num;
				}

				// Token: 0x1700051C RID: 1308
				// (get) Token: 0x06000FFF RID: 4095 RVA: 0x000E59A4 File Offset: 0x000E49A4
				// (set) Token: 0x06001000 RID: 4096 RVA: 0x000E59E8 File Offset: 0x000E49E8
				public ushort encodingID
				{
					get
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
						return this.m_encodingID;
					}
					set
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
						this.m_encodingID = value;
					}
				}

				// Token: 0x1700051D RID: 1309
				// (get) Token: 0x06001001 RID: 4097 RVA: 0x000E5A2C File Offset: 0x000E4A2C
				// (set) Token: 0x06001002 RID: 4098 RVA: 0x000E5A70 File Offset: 0x000E4A70
				public ushort languageID
				{
					get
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
						return this.m_languageID;
					}
					set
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
						this.m_languageID = value;
					}
				}

				// Token: 0x1700051E RID: 1310
				// (get) Token: 0x06001003 RID: 4099 RVA: 0x000E5AB4 File Offset: 0x000E4AB4
				// (set) Token: 0x06001004 RID: 4100 RVA: 0x000E5AF8 File Offset: 0x000E4AF8
				public ushort nameID
				{
					get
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
						return this.m_nameID;
					}
					set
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
						this.m_nameID = value;
					}
				}

				// Token: 0x1700051F RID: 1311
				// (get) Token: 0x06001005 RID: 4101 RVA: 0x000E5B3C File Offset: 0x000E4B3C
				// (set) Token: 0x06001006 RID: 4102 RVA: 0x000E5B80 File Offset: 0x000E4B80
				public ushort platformID
				{
					get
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
						return this.m_platformID;
					}
					set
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
						this.m_platformID = value;
					}
				}

				// Token: 0x17000520 RID: 1312
				// (get) Token: 0x06001007 RID: 4103 RVA: 0x000E5BC4 File Offset: 0x000E4BC4
				// (set) Token: 0x06001008 RID: 4104 RVA: 0x000E5C08 File Offset: 0x000E4C08
				public string sNameString
				{
					get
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
						return this.m_sNameString;
					}
					set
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
						this.m_sNameString = value;
					}
				}

				// Token: 0x04001072 RID: 4210
				protected ushort m_encodingID;

				// Token: 0x04001073 RID: 4211
				private long[] \u2593\u00AD\u0096\u0098;

				// Token: 0x04001074 RID: 4212
				protected ushort m_languageID;

				// Token: 0x04001075 RID: 4213
				private int[] \u2460\u008B\u0095\u009D;

				// Token: 0x04001076 RID: 4214
				protected ushort m_nameID;

				// Token: 0x04001077 RID: 4215
				protected ushort m_platformID;

				// Token: 0x04001078 RID: 4216
				protected string m_sNameString;
			}
		}

		// Token: 0x0200025F RID: 607
		public class NameRecord
		{
			// Token: 0x06001009 RID: 4105 RVA: 0x000E5C4C File Offset: 0x000E4C4C
			public NameRecord(ushort offset, MBOBuffer bufTable)
			{
				this.ᜁ = offset;
				this.ᜀ = bufTable;
			}

			// Token: 0x17000521 RID: 1313
			// (get) Token: 0x0600100A RID: 4106 RVA: 0x000E5C70 File Offset: 0x000E4C70
			public ushort EncodingID
			{
				get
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
					return this.ᜀ.GetUshort((uint)(this.ᜁ + 2));
				}
			}

			// Token: 0x17000522 RID: 1314
			// (get) Token: 0x0600100B RID: 4107 RVA: 0x000E5CC0 File Offset: 0x000E4CC0
			public ushort LanguageID
			{
				get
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
					return this.ᜀ.GetUshort((uint)(this.ᜁ + 4));
				}
			}

			// Token: 0x17000523 RID: 1315
			// (get) Token: 0x0600100C RID: 4108 RVA: 0x000E5D10 File Offset: 0x000E4D10
			public ushort NameID
			{
				get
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
					return this.ᜀ.GetUshort((uint)(this.ᜁ + 6));
				}
			}

			// Token: 0x17000524 RID: 1316
			// (get) Token: 0x0600100D RID: 4109 RVA: 0x000E5D60 File Offset: 0x000E4D60
			public ushort PlatformID
			{
				get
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
					return this.ᜀ.GetUshort((uint)this.ᜁ);
				}
			}

			// Token: 0x17000525 RID: 1317
			// (get) Token: 0x0600100E RID: 4110 RVA: 0x000E5DAC File Offset: 0x000E4DAC
			public ushort StringLength
			{
				get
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
					return this.ᜀ.GetUshort((uint)(this.ᜁ + 8));
				}
			}

			// Token: 0x17000526 RID: 1318
			// (get) Token: 0x0600100F RID: 4111 RVA: 0x000E5DFC File Offset: 0x000E4DFC
			public ushort StringOffset
			{
				get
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
					return this.ᜀ.GetUshort((uint)(this.ᜁ + 10));
				}
			}

			// Token: 0x04001079 RID: 4217
			private MBOBuffer ᜀ;

			// Token: 0x0400107A RID: 4218
			private ushort ᜁ;

			// Token: 0x02000260 RID: 608
			public enum FieldOffsets
			{
				// Token: 0x0400107C RID: 4220
				EncodingID = 2,
				// Token: 0x0400107D RID: 4221
				LanguageID = 4,
				// Token: 0x0400107E RID: 4222
				NameID = 6,
				// Token: 0x0400107F RID: 4223
				PlatformID = 0,
				// Token: 0x04001080 RID: 4224
				StringLength = 8,
				// Token: 0x04001081 RID: 4225
				StringOffset = 10
			}
		}
	}
}
