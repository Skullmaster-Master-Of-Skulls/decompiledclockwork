using System;
using System.Collections.Generic;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000313 RID: 787
	public class OpenTypeFile
	{
		// Token: 0x06001329 RID: 4905 RVA: 0x000FA0A8 File Offset: 0x000F90A8
		public OpenTypeFile()
		{
			this.m_TableManager = new TableManager(this);
			this.m_FontFileType = OpenTypeFile.FontFileType.INVALID;
			this.m_nFonts = 0U;
			this.m_ttch = null;
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x000FA0DC File Offset: 0x000F90DC
		public void close()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					this.m_fs.Close();
					this.m_fs = null;
					num = 2;
					continue;
				case 2:
					goto IL_006C;
				}
				if (true)
				{
				}
				if (this.m_fs == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0078;
				default:
					if (false)
					{
					}
					num = 1;
					break;
				}
			}
			IL_006C:
			IL_0078:
			this.m_TableManager = new TableManager(this);
			this.m_FontFileType = OpenTypeFile.FontFileType.INVALID;
			this.m_ttch = null;
			this.m_nFonts = 0U;
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x000FA184 File Offset: 0x000F9184
		public long GetFileLength()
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
			return this.m_fs.Length;
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x000FA1CC File Offset: 0x000F91CC
		public Stream GetFileStream()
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
			return this.m_fs;
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x000FA210 File Offset: 0x000F9210
		public OTFont GetFont(uint i)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00BE:
				num = 5;
				break;
			default:
				if (false)
				{
				}
				goto IL_0048;
			}
			OTFont otfont;
			for (;;)
			{
				IL_001E:
				switch (num)
				{
				case 0:
					if (this.m_FontFileType == OpenTypeFile.FontFileType.COLLECTION)
					{
						num = 6;
						continue;
					}
					return otfont;
				case 1:
					if (this.m_ttch != null)
					{
						num = 4;
						continue;
					}
					return otfont;
				case 2:
					num = 7;
					continue;
				case 3:
					if (i < this.m_nFonts)
					{
						num = 2;
						continue;
					}
					return otfont;
				case 4:
				{
					if (true)
					{
					}
					uint num2 = (uint)this.m_ttch.DirectoryOffsets[(int)i];
					otfont = OTFont.ReadFont(this, i, num2);
					num = 8;
					continue;
				}
				case 5:
					goto IL_00C9;
				case 6:
					num = 1;
					continue;
				case 7:
					if (this.m_FontFileType == OpenTypeFile.FontFileType.SINGLE)
					{
						goto IL_00BE;
					}
					num = 0;
					continue;
				case 8:
					return otfont;
				}
				goto IL_0048;
			}
			IL_00C9:
			return OTFont.ReadFont(this, 0U, 0U);
			IL_0048:
			otfont = null;
			num = 3;
			goto IL_001E;
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x000FA328 File Offset: 0x000F9328
		public OTFont GetFontWithCollection(uint i)
		{
			OTFont otfont;
			for (;;)
			{
				otfont = null;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						if (this.m_ttch != null)
						{
							num = 1;
							continue;
						}
						return otfont;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return otfont;
						default:
						{
							if (false)
							{
							}
							uint num2 = (uint)this.m_ttch.DirectoryOffsets[(int)i];
							otfont = OTFont.ReadFont(this, i, num2);
							num = 3;
							continue;
						}
						}
						break;
					case 2:
						num = 0;
						continue;
					case 3:
						return otfont;
					case 4:
						num = 6;
						continue;
					case 5:
						if (i < this.m_nFonts)
						{
							num = 4;
							continue;
						}
						return otfont;
					case 6:
						if (this.m_FontFileType == OpenTypeFile.FontFileType.COLLECTION)
						{
							num = 2;
							continue;
						}
						return otfont;
					}
					break;
				}
			}
			return otfont;
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x000FA418 File Offset: 0x000F9418
		public uint GetNumFonts()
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
			return this.m_nFonts;
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x000FA45C File Offset: 0x000F945C
		public uint GetNumPadBytesAfterTable(OpenTypeTable t)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				long num5;
				long num6;
				for (;;)
				{
					long filePos = t.GetBuffer().GetFilePos();
					int num2 = 11;
					for (;;)
					{
						uint num4;
						ushort num7;
						OTFont font;
						switch (num2)
						{
						case 0:
							goto IL_01B3;
						case 1:
							goto IL_0142;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00E5;
							default:
							{
								if (false)
								{
								}
								uint num3 = (uint)this.m_ttch.DirectoryOffsets[(int)num4];
								num2 = 16;
								continue;
							}
							}
							break;
						case 3:
							goto IL_019E;
						case 4:
							goto IL_01DD;
						case 5:
							goto IL_01D8;
						case 6:
							if (true)
							{
							}
							if (this.IsCollection())
							{
								num2 = 2;
								continue;
							}
							goto IL_01DD;
						case 7:
							goto IL_0142;
						case 8:
							num2 = 17;
							continue;
						case 9:
							num4 += 1U;
							num2 = 0;
							continue;
						case 10:
						{
							uint num3;
							num5 = (long)((ulong)num3);
							num2 = 4;
							continue;
						}
						case 11:
						{
							if (filePos == -1L)
							{
								num2 = 19;
								continue;
							}
							uint length = t.GetBuffer().GetLength();
							num6 = filePos + (long)((ulong)length);
							num5 = this.m_fs.Length;
							num4 = 0U;
							num2 = 12;
							continue;
						}
						case 12:
							goto IL_01B3;
						case 13:
						{
							if (num7 >= font.GetNumTables())
							{
								num2 = 9;
								continue;
							}
							DirectoryEntry directoryEntry = font.GetDirectoryEntry(num7);
							num2 = 21;
							continue;
						}
						case 14:
							num2 = 20;
							continue;
						case 15:
						{
							DirectoryEntry directoryEntry;
							num5 = (long)((ulong)directoryEntry.offset);
							num2 = 3;
							continue;
						}
						case 16:
						{
							uint num3;
							if ((ulong)num3 >= (ulong)num6)
							{
								num2 = 8;
								continue;
							}
							goto IL_01DD;
						}
						case 17:
						{
							uint num3;
							if ((ulong)num3 < (ulong)num5)
							{
								num2 = 10;
								continue;
							}
							goto IL_01DD;
						}
						case 18:
							if (num4 >= this.m_nFonts)
							{
								num2 = 5;
								continue;
							}
							num2 = 6;
							continue;
						case 19:
							goto IL_00A1;
						case 20:
						{
							DirectoryEntry directoryEntry;
							if ((ulong)directoryEntry.offset < (ulong)num5)
							{
								num2 = 15;
								continue;
							}
							goto IL_019E;
						}
						case 21:
						{
							DirectoryEntry directoryEntry;
							if ((ulong)directoryEntry.offset >= (ulong)num6)
							{
								goto IL_00E5;
							}
							goto IL_019E;
						}
						}
						break;
						IL_00E5:
						num2 = 14;
						continue;
						IL_0142:
						num2 = 13;
						continue;
						IL_019E:
						num7 += 1;
						num2 = 1;
						continue;
						IL_01B3:
						num2 = 18;
						continue;
						IL_01DD:
						font = this.GetFont(num4);
						num7 = 0;
						num2 = 7;
					}
				}
				IL_00A1:
				throw new ApplicationException(PdfNamedAction.b("\ue880\ued82\uf384\ue686\ue588\ue28a\ue98c꾎\uf790朗璉\uf296릘\ueb9a\uf29c\uec9e좠힢첤좦잨", num));
				IL_01D8:
				return (uint)(num5 - num6);
			}
			}
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x000FA73C File Offset: 0x000F973C
		public TableManager GetTableManager()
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
			return this.m_TableManager;
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x000FA780 File Offset: 0x000F9780
		protected OpenTypeFile.FontFileType Identify()
		{
			int num = 11;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return OpenTypeFile.FontFileType.SINGLE;
				default:
				{
					if (false)
					{
					}
					if (true)
					{
					}
					OpenTypeFile.FontFileType fontFileType = OpenTypeFile.FontFileType.INVALID;
					MBOBuffer mbobuffer = this.ReadPaddedBuffer(0U, 4U);
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return OpenTypeFile.FontFileType.SINGLE;
						case 1:
						{
							OTTag ottag;
							if (OpenTypeFile.IsValidSfntVersion(ottag))
							{
								num2 = 0;
								continue;
							}
							num2 = 6;
							continue;
						}
						case 2:
							return fontFileType;
						case 3:
							fontFileType = OpenTypeFile.FontFileType.COLLECTION;
							num2 = 2;
							continue;
						case 4:
							if (mbobuffer != null)
							{
								num2 = 5;
								continue;
							}
							return fontFileType;
						case 5:
						{
							OTTag ottag = new OTTag(mbobuffer.GetBuffer());
							num2 = 1;
							continue;
						}
						case 6:
						{
							OTTag ottag;
							if (ottag == PdfNamedAction.b("ﶈﾊ\uee8c\ue98e", num))
							{
								num2 = 3;
								continue;
							}
							return fontFileType;
						}
						}
						break;
					}
					break;
				}
				}
			}
			return OpenTypeFile.FontFileType.SINGLE;
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x000FA880 File Offset: 0x000F9880
		public bool IsCollection()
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
			return this.Identify() == OpenTypeFile.FontFileType.COLLECTION;
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x000FA8C4 File Offset: 0x000F98C4
		protected bool IsExtension(string sFilename, string sExtension)
		{
			bool flag;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_004B:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return flag;
					case 1:
						flag = true;
						num = 0;
						continue;
					case 2:
						if (num2 != -1)
						{
							num = 3;
							continue;
						}
						return flag;
					case 3:
						num = 4;
						continue;
					case 4:
						if (string.Compare(sFilename.Substring(num2), sExtension, true) == 0)
						{
							num = 1;
							continue;
						}
						return flag;
					}
					goto IL_0040;
				}
				return flag;
			}
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				break;
			}
			IL_0040:
			flag = false;
			num2 = sFilename.LastIndexOf('.');
			goto IL_004B;
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x000FA96C File Offset: 0x000F996C
		public static bool IsValidSfntVersion(uint sfnt)
		{
			int num = 8;
			bool flag;
			for (;;)
			{
				OTTag ottag;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00F9:
					if (!(ottag != PdfNamedAction.b("즅\udc87\ude89쎋", num)))
					{
						return true;
					}
					num2 = 1;
					break;
				default:
					if (false)
					{
					}
					flag = false;
					ottag = sfnt;
					num2 = 3;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (ottag != PdfNamedAction.b("\uf285慎ﾉ\ue98b", num))
						{
							num2 = 4;
							continue;
						}
						return true;
					case 1:
						num2 = 0;
						continue;
					case 2:
						return flag;
					case 3:
						if (true)
						{
						}
						if (ottag != 65536U)
						{
							num2 = 6;
							continue;
						}
						return true;
					case 4:
						num2 = 7;
						continue;
					case 5:
						goto IL_00F9;
					case 6:
						num2 = 5;
						continue;
					case 7:
						if (ottag != PdfNamedAction.b("\uf285\uf187憎붋", num))
						{
							num2 = 2;
							continue;
						}
						return true;
					}
					break;
				}
			}
			return flag;
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x000FAAA8 File Offset: 0x000F9AA8
		public bool Open(Stream stream)
		{
			for (;;)
			{
				this.m_fs = stream;
				this.m_FontFileType = this.Identify();
				OpenTypeFile.FontFileType fontFileType = this.m_FontFileType;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.m_ttch == null)
						{
							num = 1;
							continue;
						}
						this.m_nFonts = this.m_ttch.DirectoryCount;
						num = 3;
						continue;
					case 1:
						this.m_nFonts = 0U;
						num = 5;
						continue;
					case 2:
						switch (fontFileType)
						{
						case OpenTypeFile.FontFileType.INVALID:
							goto IL_00B4;
						case OpenTypeFile.FontFileType.SINGLE:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0105;
							}
							break;
						case OpenTypeFile.FontFileType.COLLECTION:
							break;
						default:
							num = 4;
							continue;
						}
						this.m_ttch = TTCHeader.ReadTTCHeader(this);
						num = 0;
						continue;
					case 3:
						goto IL_00ED;
					case 4:
						if (true)
						{
						}
						num = 6;
						continue;
					case 5:
						goto IL_0079;
					case 6:
						goto IL_00CF;
					}
					break;
				}
			}
			IL_0079:
			return true;
			IL_00B4:
			this.close();
			return false;
			IL_00CF:
			this.close();
			return false;
			IL_00ED:
			return true;
			IL_0105:
			if (false)
			{
			}
			this.m_ttch = null;
			this.m_nFonts = 1U;
			return true;
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x000FABD4 File Offset: 0x000F9BD4
		public bool Open(string sFilename)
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
			Stream stream = new FileStream(sFilename, FileMode.Open, FileAccess.Read, FileShare.Read);
			return this.Open(stream);
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x000FAC20 File Offset: 0x000F9C20
		public byte[] ReadBytes(long filepos, uint length)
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
			byte[] array = new byte[length];
			this.m_fs.Seek(filepos, SeekOrigin.Begin);
			this.m_fs.Read(array, 0, (int)length);
			return array;
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x000FAC84 File Offset: 0x000F9C84
		public MBOBuffer ReadPaddedBuffer(uint filepos, uint length)
		{
			if (true)
			{
			}
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_009D:
				num = 2;
				break;
			default:
				if (false)
				{
				}
				goto IL_0042;
			}
			MBOBuffer mbobuffer;
			for (;;)
			{
				IL_0030:
				switch (num)
				{
				case 0:
					goto IL_0081;
				case 1:
					if ((long)this.m_fs.Read(mbobuffer.GetBuffer(), 0, (int)length) != (long)((ulong)length))
					{
						num = 0;
						continue;
					}
					return mbobuffer;
				case 2:
					return mbobuffer;
				}
				goto IL_0042;
			}
			IL_0081:
			long length2 = this.m_fs.Length;
			long position = this.m_fs.Position;
			mbobuffer = null;
			goto IL_009D;
			IL_0042:
			mbobuffer = new MBOBuffer(filepos, length);
			this.m_fs.Seek((long)((ulong)filepos), SeekOrigin.Begin);
			num = 1;
			goto IL_0030;
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x000FAD3C File Offset: 0x000F9D3C
		public static bool WriteFile(string sFilename, OTFont[] fonts)
		{
			int num = 3;
			bool flag;
			FileStream fileStream;
			for (;;)
			{
				IL_0045:
				flag = true;
				int num2 = 5;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0097;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							goto IL_005C;
						case 1:
							if (fonts.Length == 1)
							{
								num2 = 2;
								continue;
							}
							flag = OpenTypeFile.WriteTTCFile(fileStream, fonts);
							num2 = 4;
							continue;
						case 2:
							flag = OpenTypeFile.WriteSfntFile(fileStream, fonts[0]);
							num2 = 3;
							continue;
						case 3:
							goto IL_0070;
						case 4:
							goto IL_00C6;
						case 5:
							if (fonts.Length == 0)
							{
								num2 = 0;
								continue;
							}
							fileStream = new FileStream(sFilename, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
							num2 = 1;
							continue;
						}
						goto IL_0045;
					}
				}
			}
			IL_005C:
			goto IL_0097;
			IL_0070:
			goto IL_00D2;
			IL_0097:
			if (true)
			{
			}
			throw new ApplicationException(PdfNamedAction.b("ﮀ\ue682\uf784\ue886ꦈ\ue78a\ue88c\ue18e\uf690\ue792ﶔ랖ﾘ\uf49a\uf39c\ueb9e膠슢\ud7a4햦좨튪", num));
			IL_00C6:
			IL_00D2:
			fileStream.Close();
			fileStream = null;
			return flag;
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x000FAE24 File Offset: 0x000F9E24
		public static bool WriteSfntFile(Stream fs, OTFont font)
		{
			int num = 4;
			switch (0)
			{
			default:
				for (;;)
				{
					OTFixed otfixed = new OTFixed(1, 0);
					ushort num2 = font.GetNumTables();
					string[] array = null;
					string[] array2 = new string[]
					{
						PdfNamedAction.b("\uea81\ue183\ue785\uec87", num),
						PdfNamedAction.b("\uea81\uec83\ue385\ue987", num),
						PdfNamedAction.b("\uef81\ue583ﺅ\uf887", num),
						PdfNamedAction.b("\uea81\ue983\uf285\uf087", num),
						PdfNamedAction.b("\ue181\ue983\ue785\uf887", num),
						PdfNamedAction.b("\uee81\ueb83\ue585\ue987", num),
						PdfNamedAction.b("\ue581\ue883ﾅ\uee87", num),
						PdfNamedAction.b("\uec81\ue583\ueb85\ued87", num)
					};
					string[] array3 = new string[]
					{
						PdfNamedAction.b("\uea81\ue183\ue785\uec87", num),
						PdfNamedAction.b("\uea81\uec83\ue385\ue987", num),
						PdfNamedAction.b("\uef81\ue583ﺅ\uf887", num),
						PdfNamedAction.b("춁힃ꦅ몇", num),
						PdfNamedAction.b("\uec81\ue583\ueb85\ued87", num),
						PdfNamedAction.b("\ue181\ue983\ue785\uf887", num),
						PdfNamedAction.b("\uf281\ueb83\uf585ﲇ", num),
						PdfNamedAction.b("솁슃삅ꢇ", num)
					};
					int num3 = 17;
					for (;;)
					{
						OffsetTable offsetTable;
						List<OpenTypeTable> list;
						int num7;
						int num12;
						int num14;
						int num15;
						ushort num16;
						int num17;
						switch (num3)
						{
						case 0:
							goto IL_05FF;
						case 1:
						{
							uint num4 = 0U;
							num4 += offsetTable.CalcOffsetTableChecksum();
							num4 += offsetTable.CalcDirectoryEntriesChecksum();
							int num5 = 0;
							num3 = 16;
							continue;
						}
						case 2:
							goto IL_02A8;
						case 3:
							goto IL_079B;
						case 4:
							goto IL_0539;
						case 5:
						{
							int num5;
							if (num5 >= list.Count)
							{
								num3 = 61;
								continue;
							}
							uint num4;
							num4 += list[num5].CalcChecksum();
							num5++;
							num3 = 42;
							continue;
						}
						case 6:
						{
							ushort num6 = 0;
							num7 = 0;
							num3 = 68;
							continue;
						}
						case 7:
							goto IL_06BC;
						case 8:
							if (array != null)
							{
								num3 = 6;
								continue;
							}
							goto IL_0616;
						case 9:
							goto IL_0522;
						case 10:
							goto IL_0377;
						case 11:
							goto IL_05E8;
						case 12:
						{
							long num8 = (long)(12 + num2 * 16);
							ushort num9 = 0;
							num3 = 38;
							continue;
						}
						case 13:
							goto IL_03F9;
						case 14:
							goto IL_06BC;
						case 15:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_03F9;
							default:
								if (false)
								{
								}
								if (font.ContainsPostScriptOutlines())
								{
									num3 = 53;
									continue;
								}
								goto IL_094C;
							}
							break;
						case 16:
							goto IL_066A;
						case 17:
							if (font.ContainsTrueTypeOutlines())
							{
								num3 = 49;
								continue;
							}
							num3 = 15;
							continue;
						case 18:
						{
							ushort num10;
							if (array[num7] == list[(int)num10].m_tag)
							{
								num3 = 32;
								continue;
							}
							num10 += 1;
							num3 = 14;
							continue;
						}
						case 19:
						{
							int num11 = 0;
							num3 = 66;
							continue;
						}
						case 20:
							if (num12 >= list.Count)
							{
								num3 = 12;
								continue;
							}
							num3 = 58;
							continue;
						case 21:
							goto IL_0616;
						case 22:
							goto IL_094C;
						case 23:
							goto IL_0A98;
						case 24:
							num2 = (ushort)list.Count;
							offsetTable = new OffsetTable(otfixed, num2);
							num3 = 8;
							continue;
						case 25:
							goto IL_0377;
						case 26:
						{
							ushort num13;
							if (num13 >= num2)
							{
								num3 = 40;
								continue;
							}
							OpenTypeTable openTypeTable = list[(int)num13];
							fs.Write(openTypeTable.m_bufTable.GetBuffer(), 0, (int)openTypeTable.GetBuffer().GetPaddedLength());
							num13 += 1;
							num3 = 43;
							continue;
						}
						case 27:
						{
							int num11;
							if (((DirectoryEntry)offsetTable.DirectoryEntries[num11]).tag > ((DirectoryEntry)offsetTable.DirectoryEntries[num14]).tag)
							{
								num3 = 47;
								continue;
							}
							goto IL_05FF;
						}
						case 28:
							num3 = 60;
							continue;
						case 29:
						{
							int num11;
							num11++;
							num3 = 2;
							continue;
						}
						case 30:
							if (num15 >= list.Count)
							{
								num3 = 46;
								continue;
							}
							num3 = 56;
							continue;
						case 31:
						{
							if (num7 >= array.Length)
							{
								num3 = 21;
								continue;
							}
							ushort num6;
							ushort num10 = num6;
							num3 = 7;
							continue;
						}
						case 32:
						{
							ushort num6;
							OpenTypeTable openTypeTable2 = list[(int)num6];
							ushort num10;
							list[(int)num6] = list[(int)num10];
							list[(int)num10] = openTypeTable2;
							num6 += 1;
							num3 = 44;
							continue;
						}
						case 33:
							if (num14 >= (int)num2)
							{
								num3 = 29;
								continue;
							}
							num3 = 27;
							continue;
						case 34:
						{
							Table_head table_head = (Table_head)list[num12];
							Table_head.head_cache head_cache = (Table_head.head_cache)table_head.GetCache();
							DateTime now = DateTime.Now;
							head_cache.modified = table_head.DateTimeToSecondsSince1904(now);
							list[num12] = (Table_head)head_cache.GenerateTable();
							num3 = 48;
							continue;
						}
						case 35:
							goto IL_0830;
						case 36:
							goto IL_07C0;
						case 37:
						{
							Table_name table_name = (Table_name)list[num12];
							Table_name.name_cache name_cache = (Table_name.name_cache)table_name.GetCache();
							name_cache.ᜀ = true;
							list[num12] = (Table_name)name_cache.GenerateTable();
							num3 = 11;
							continue;
						}
						case 38:
							goto IL_079B;
						case 39:
							goto IL_07C0;
						case 40:
							return true;
						case 41:
						{
							if (num16 >= num2)
							{
								num3 = 24;
								continue;
							}
							OpenTypeTable table = font.GetTable(num16);
							list.Add(table);
							num16 += 1;
							num3 = 10;
							continue;
						}
						case 42:
							goto IL_066A;
						case 43:
							goto IL_0A2B;
						case 44:
							goto IL_0522;
						case 45:
							goto IL_0695;
						case 46:
							goto IL_0539;
						case 47:
						{
							int num11;
							DirectoryEntry directoryEntry = (DirectoryEntry)offsetTable.DirectoryEntries[num11];
							offsetTable.DirectoryEntries[num11] = (DirectoryEntry)offsetTable.DirectoryEntries[num14];
							offsetTable.DirectoryEntries[num14] = directoryEntry;
							num3 = 0;
							continue;
						}
						case 48:
							goto IL_05A3;
						case 49:
							array = array2;
							num3 = 22;
							continue;
						case 50:
							goto IL_0A2B;
						case 51:
						{
							ushort num10;
							if (num10 >= num2)
							{
								num3 = 9;
								continue;
							}
							num3 = 18;
							continue;
						}
						case 52:
							goto IL_094C;
						case 53:
							array = array3;
							num3 = 52;
							continue;
						case 54:
						{
							if (num17 >= (int)num2)
							{
								num3 = 57;
								continue;
							}
							DirectoryEntry directoryEntry2 = (DirectoryEntry)offsetTable.DirectoryEntries[num17];
							fs.Write(directoryEntry2.m_buf.GetBuffer(), 0, (int)directoryEntry2.m_buf.GetLength());
							num17++;
							num3 = 13;
							continue;
						}
						case 55:
							goto IL_042A;
						case 56:
							if (list[num15].m_tag == PdfNamedAction.b("\uea81\ue183\ue785\uec87", num))
							{
								num3 = 1;
								continue;
							}
							num15++;
							num3 = 55;
							continue;
						case 57:
						{
							ushort num13 = 0;
							num3 = 50;
							continue;
						}
						case 58:
							if (list[num12].m_tag == PdfNamedAction.b("\uea81\ue183\ue785\uec87", num))
							{
								num3 = 34;
								continue;
							}
							goto IL_05A3;
						case 59:
							if (list[num12].m_tag == PdfNamedAction.b("\uec81\ue583\ueb85\ued87", num))
							{
								num3 = 37;
								continue;
							}
							goto IL_05E8;
						case 60:
							if (num2 > 1)
							{
								num3 = 19;
								continue;
							}
							goto IL_09C0;
						case 61:
						{
							Table_head table_head2 = (Table_head)list[num15];
							Table_head.head_cache head_cache2 = (Table_head.head_cache)table_head2.GetCache();
							uint num4;
							head_cache2.checkSumAdjustment = 2981146554U - num4;
							list[num15] = (Table_head)head_cache2.GenerateTable();
							num3 = 4;
							continue;
						}
						case 62:
						{
							int num11;
							if (num11 >= (int)(num2 - 1))
							{
								num3 = 65;
								continue;
							}
							num14 = num11 + 1;
							num3 = 23;
							continue;
						}
						case 63:
							goto IL_042A;
						case 64:
							goto IL_0A98;
						case 65:
							goto IL_09C0;
						case 66:
							goto IL_02A8;
						case 67:
						{
							ushort num9;
							if (num9 >= num2)
							{
								num3 = 28;
								continue;
							}
							OpenTypeTable openTypeTable3 = list[(int)num9];
							OTTag tag = openTypeTable3.m_tag;
							long num8;
							DirectoryEntry directoryEntry3 = new DirectoryEntry
							{
								tag = new OTTag(tag.GetBytes()),
								checkSum = openTypeTable3.CalcChecksum(),
								offset = (uint)num8,
								length = openTypeTable3.GetLength()
							};
							offsetTable.DirectoryEntries.Add(directoryEntry3);
							num8 += (long)((ulong)openTypeTable3.GetBuffer().GetPaddedLength());
							num9 += 1;
							num3 = 3;
							continue;
						}
						case 68:
							goto IL_0695;
						}
						break;
						IL_02A8:
						num3 = 62;
						continue;
						IL_0377:
						num3 = 41;
						continue;
						IL_042A:
						num3 = 30;
						continue;
						IL_0522:
						num7++;
						num3 = 45;
						continue;
						IL_0539:
						fs.Write(offsetTable.m_buf.GetBuffer(), 0, (int)offsetTable.m_buf.GetLength());
						num17 = 0;
						if (true)
						{
						}
						num3 = 35;
						continue;
						IL_05A3:
						num3 = 59;
						continue;
						IL_05E8:
						num12++;
						num3 = 36;
						continue;
						IL_05FF:
						num14++;
						num3 = 64;
						continue;
						IL_0616:
						num12 = 0;
						num3 = 39;
						continue;
						IL_066A:
						num3 = 5;
						continue;
						IL_0695:
						num3 = 31;
						continue;
						IL_06BC:
						num3 = 51;
						continue;
						IL_079B:
						num3 = 67;
						continue;
						IL_07C0:
						num3 = 20;
						continue;
						IL_0830:
						num3 = 54;
						continue;
						IL_03F9:
						goto IL_0830;
						IL_094C:
						list = new List<OpenTypeTable>();
						num16 = 0;
						num3 = 25;
						continue;
						IL_09C0:
						num15 = 0;
						num3 = 63;
						continue;
						IL_0A2B:
						num3 = 26;
						continue;
						IL_0A98:
						num3 = 33;
					}
				}
				return true;
			}
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x000FB980 File Offset: 0x000FA980
		public static bool WriteTTCFile(FileStream fs, OTFont[] fonts)
		{
			int num = 7;
			switch (0)
			{
			default:
				for (;;)
				{
					OTTag ottag = PdfNamedAction.b("\uf184\uf386\uea88\ued8a", num);
					uint num2 = 131072U;
					uint num3 = (uint)fonts.Length;
					uint[] array = new uint[fonts.Length];
					uint num4 = 0U;
					uint num5 = 0U;
					uint num6 = 12U + num3 * 4U + 8U;
					OffsetTable[] array2 = new OffsetTable[fonts.Length];
					int num7 = 0;
					int num8 = 71;
					for (;;)
					{
						uint num11;
						ushort num12;
						uint num14;
						ushort num15;
						OpenTypeTable openTypeTable;
						OpenTypeTable openTypeTable2;
						int num18;
						int num19;
						OpenTypeTable openTypeTable3;
						int num23;
						DirectoryEntry directoryEntry5;
						ushort num24;
						OTTag tag;
						switch (num8)
						{
						case 0:
							goto IL_0BD5;
						case 1:
						{
							int num9;
							num9++;
							num8 = 39;
							continue;
						}
						case 2:
							goto IL_0949;
						case 3:
						{
							Table_head[] array3;
							int num10;
							Table_head table_head = array3[num10];
							Table_head.head_cache head_cache = (Table_head.head_cache)table_head.GetCache();
							head_cache.checkSumAdjustment = 2981146554U - num11;
							array3[num10] = (Table_head)head_cache.GenerateTable();
							num10++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0816;
							default:
								if (false)
								{
								}
								num8 = 16;
								continue;
							}
							break;
						}
						case 4:
							goto IL_087E;
						case 5:
							goto IL_01E0;
						case 6:
						{
							if (true)
							{
							}
							ushort numTables;
							if (num12 >= numTables)
							{
								num8 = 82;
								continue;
							}
							int num13;
							DirectoryEntry directoryEntry = (DirectoryEntry)array2[num13].DirectoryEntries[(int)num12];
							num8 = 80;
							continue;
						}
						case 7:
						{
							DirectoryEntry directoryEntry2;
							num14 = directoryEntry2.offset;
							num8 = 84;
							continue;
						}
						case 8:
							goto IL_03F6;
						case 9:
						{
							ushort numTables2;
							if (num15 >= numTables2)
							{
								num8 = 3;
								continue;
							}
							int num10;
							DirectoryEntry directoryEntry3 = (DirectoryEntry)array2[num10].DirectoryEntries[(int)num15];
							openTypeTable = fonts[num10].GetTable(directoryEntry3.tag);
							num8 = 44;
							continue;
						}
						case 10:
						{
							Table_head[] array3;
							int num13;
							openTypeTable2 = array3[num13];
							num8 = 14;
							continue;
						}
						case 11:
						{
							int num13;
							if (num13 >= fonts.Length)
							{
								num8 = 31;
								continue;
							}
							ushort numTables = fonts[num13].GetNumTables();
							fs.Write(array2[num13].m_buf.GetBuffer(), 0, (int)array2[num13].m_buf.GetLength());
							int num16 = 0;
							num8 = 88;
							continue;
						}
						case 12:
						{
							int num10;
							if (num10 >= fonts.Length)
							{
								num8 = 42;
								continue;
							}
							ushort numTables2 = fonts[num10].GetNumTables();
							num11 = 0U;
							num11 += array2[num10].CalcOffsetTableChecksum();
							num11 += array2[num10].CalcDirectoryEntriesChecksum();
							num15 = 0;
							num8 = 5;
							continue;
						}
						case 13:
						{
							int num17 = 0;
							num8 = 59;
							continue;
						}
						case 14:
							goto IL_0993;
						case 15:
						{
							int num9;
							if (num9 >= num18)
							{
								num8 = 76;
								continue;
							}
							num19 = 0;
							num8 = 21;
							continue;
						}
						case 16:
							goto IL_096C;
						case 17:
							goto IL_0BF9;
						case 18:
							goto IL_0A25;
						case 19:
						{
							Table_head[] array3 = new Table_head[fonts.Length];
							int num20 = 0;
							num8 = 4;
							continue;
						}
						case 20:
						{
							ushort numTables;
							int num16;
							if (num16 >= (int)numTables)
							{
								num8 = 34;
								continue;
							}
							int num13;
							DirectoryEntry directoryEntry4 = (DirectoryEntry)array2[num13].DirectoryEntries[num16];
							fs.Write(directoryEntry4.m_buf.GetBuffer(), 0, (int)directoryEntry4.m_buf.GetLength());
							num16++;
							num8 = 2;
							continue;
						}
						case 21:
							goto IL_057C;
						case 22:
						{
							int num9;
							int num21;
							if (num21 >= array2[num9].DirectoryEntries.Count)
							{
								num8 = 79;
								continue;
							}
							DirectoryEntry directoryEntry2 = (DirectoryEntry)array2[num9].DirectoryEntries[num21];
							num8 = 38;
							continue;
						}
						case 23:
						{
							ushort numTables3;
							if (numTables3 > 1)
							{
								num8 = 13;
								continue;
							}
							goto IL_0A63;
						}
						case 24:
							goto IL_0C20;
						case 25:
						{
							OpenTypeTable table;
							if (MBOBuffer.BinaryEqual(openTypeTable3.m_bufTable, table.m_bufTable))
							{
								num8 = 53;
								continue;
							}
							goto IL_0600;
						}
						case 26:
							num8 = 25;
							continue;
						case 27:
							goto IL_0A25;
						case 28:
							goto IL_0BF9;
						case 29:
						{
							int num22;
							if (num22 >= fonts.Length)
							{
								num8 = 37;
								continue;
							}
							OpenTypeFile.WriteUint32MBO(fs, array[num22]);
							num22++;
							num8 = 72;
							continue;
						}
						case 30:
							goto IL_062B;
						case 31:
							return true;
						case 32:
						{
							int num9;
							if (num19 >= (int)fonts[num9].GetNumTables())
							{
								num8 = 1;
								continue;
							}
							OpenTypeTable table = fonts[num9].GetTable(openTypeTable3.m_tag);
							num8 = 83;
							continue;
						}
						case 33:
						{
							ushort numTables3;
							if (num23 >= (int)numTables3)
							{
								num8 = 61;
								continue;
							}
							num8 = 64;
							continue;
						}
						case 34:
							num12 = 0;
							num8 = 48;
							continue;
						case 35:
							directoryEntry5.offset = num14;
							num8 = 63;
							continue;
						case 36:
							goto IL_057C;
						case 37:
						{
							OpenTypeFile.WriteUint32MBO(fs, num4);
							OpenTypeFile.WriteUint32MBO(fs, num5);
							int num13 = 0;
							num8 = 28;
							continue;
						}
						case 38:
						{
							DirectoryEntry directoryEntry2;
							if (directoryEntry2.tag == openTypeTable3.m_tag)
							{
								num8 = 7;
								continue;
							}
							int num21;
							num21++;
							num8 = 30;
							continue;
						}
						case 39:
							goto IL_0C20;
						case 40:
							goto IL_087E;
						case 41:
							goto IL_096C;
						case 42:
						{
							OpenTypeFile.WriteUint32MBO(fs, ottag);
							OpenTypeFile.WriteUint32MBO(fs, num2);
							OpenTypeFile.WriteUint32MBO(fs, num3);
							int num22 = 0;
							num8 = 78;
							continue;
						}
						case 43:
						{
							Table_head[] array3;
							openTypeTable3 = array3[num18];
							num8 = 57;
							continue;
						}
						case 44:
						{
							DirectoryEntry directoryEntry3;
							if (directoryEntry3.tag == PdfNamedAction.b("\ued84\ue286\ue888\uef8a", num))
							{
								num8 = 46;
								continue;
							}
							goto IL_0BD5;
						}
						case 45:
							goto IL_065B;
						case 46:
						{
							Table_head[] array3;
							int num10;
							openTypeTable = array3[num10];
							num8 = 0;
							continue;
						}
						case 47:
						{
							ushort numTables3;
							if (num24 >= numTables3)
							{
								num8 = 74;
								continue;
							}
							openTypeTable3 = fonts[num18].GetTable(num24);
							tag = openTypeTable3.m_tag;
							num8 = 70;
							continue;
						}
						case 48:
							goto IL_0CB6;
						case 49:
							goto IL_0CB6;
						case 50:
							if (openTypeTable2.m_tag == PdfNamedAction.b("\ued84\ue286\ue888\uef8a", num))
							{
								num8 = 10;
								continue;
							}
							goto IL_0993;
						case 51:
						{
							if (num14 != 0U)
							{
								num8 = 35;
								continue;
							}
							long num25;
							directoryEntry5.offset = (uint)num25;
							num25 += (long)((ulong)openTypeTable3.GetBuffer().GetPaddedLength());
							num8 = 8;
							continue;
						}
						case 52:
							goto IL_07EF;
						case 53:
						{
							int num21 = 0;
							num8 = 77;
							continue;
						}
						case 54:
							goto IL_077E;
						case 55:
							goto IL_077E;
						case 56:
						{
							int num17;
							DirectoryEntry directoryEntry6 = (DirectoryEntry)array2[num18].DirectoryEntries[num17];
							array2[num18].DirectoryEntries[num17] = (DirectoryEntry)array2[num18].DirectoryEntries[num23];
							array2[num18].DirectoryEntries[num23] = directoryEntry6;
							num8 = 45;
							continue;
						}
						case 57:
							goto IL_0465;
						case 58:
						{
							if (num18 >= fonts.Length)
							{
								num8 = 81;
								continue;
							}
							ushort numTables3 = fonts[num18].GetNumTables();
							long num25;
							array[num18] = (uint)num25;
							num25 += (long)(12 + numTables3 * 16);
							num14 = 0U;
							num24 = 0;
							num8 = 54;
							continue;
						}
						case 59:
							goto IL_0318;
						case 60:
							if (num18 > 0)
							{
								num8 = 62;
								continue;
							}
							goto IL_06F2;
						case 61:
						{
							int num17;
							num17++;
							num8 = 65;
							continue;
						}
						case 62:
						{
							int num9 = 0;
							num8 = 24;
							continue;
						}
						case 63:
							goto IL_03F6;
						case 64:
						{
							int num17;
							if (((DirectoryEntry)array2[num18].DirectoryEntries[num17]).tag > ((DirectoryEntry)array2[num18].DirectoryEntries[num23]).tag)
							{
								num8 = 56;
								continue;
							}
							goto IL_065B;
						}
						case 65:
							goto IL_0318;
						case 66:
							goto IL_0A63;
						case 67:
						{
							int num20;
							if (num20 >= fonts.Length)
							{
								num8 = 69;
								continue;
							}
							Table_head table_head2 = (Table_head)fonts[num20].GetTable(PdfNamedAction.b("\ued84\ue286\ue888\uef8a", num));
							Table_head.head_cache head_cache2 = (Table_head.head_cache)table_head2.GetCache();
							DateTime now = DateTime.Now;
							head_cache2.modified = table_head2.DateTimeToSecondsSince1904(now);
							Table_head[] array3;
							array3[num20] = (Table_head)head_cache2.GenerateTable();
							num20++;
							num8 = 40;
							continue;
						}
						case 68:
							goto IL_0816;
						case 69:
						{
							long num25 = (long)((ulong)num6);
							num18 = 0;
							num8 = 18;
							continue;
						}
						case 70:
							if (tag == PdfNamedAction.b("\ued84\ue286\ue888\uef8a", num))
							{
								num8 = 43;
								continue;
							}
							goto IL_0465;
						case 71:
							goto IL_07EF;
						case 72:
							goto IL_04FA;
						case 73:
							if (num7 >= fonts.Length)
							{
								num8 = 19;
								continue;
							}
							array2[num7] = new OffsetTable(new OTFixed(1, 0), fonts[num7].GetNumTables());
							num7++;
							num8 = 52;
							continue;
						case 74:
							num8 = 23;
							continue;
						case 75:
							goto IL_01E0;
						case 76:
							goto IL_06F2;
						case 77:
							goto IL_062B;
						case 78:
							goto IL_04FA;
						case 79:
							goto IL_0600;
						case 80:
						{
							DirectoryEntry directoryEntry;
							if (fs.Position == (long)((ulong)directoryEntry.offset))
							{
								num8 = 89;
								continue;
							}
							goto IL_0816;
						}
						case 81:
						{
							int num10 = 0;
							num8 = 41;
							continue;
						}
						case 82:
						{
							int num13;
							num13++;
							num8 = 17;
							continue;
						}
						case 83:
						{
							OpenTypeTable table;
							if (table != null)
							{
								num8 = 26;
								continue;
							}
							goto IL_0600;
						}
						case 84:
							goto IL_0600;
						case 85:
						{
							int num17;
							ushort numTables3;
							if (num17 >= (int)(numTables3 - 1))
							{
								num8 = 66;
								continue;
							}
							num23 = num17 + 1;
							num8 = 86;
							continue;
						}
						case 86:
							goto IL_0BAF;
						case 87:
							goto IL_0BAF;
						case 88:
							goto IL_0949;
						case 89:
						{
							int num13;
							DirectoryEntry directoryEntry;
							openTypeTable2 = fonts[num13].GetTable(directoryEntry.tag);
							num8 = 50;
							continue;
						}
						}
						break;
						IL_01E0:
						num8 = 9;
						continue;
						IL_0318:
						num8 = 85;
						continue;
						IL_03F6:
						array2[num18].DirectoryEntries.Add(directoryEntry5);
						num24 += 1;
						num8 = 55;
						continue;
						IL_0465:
						num14 = 0U;
						num8 = 60;
						continue;
						IL_04FA:
						num8 = 29;
						continue;
						IL_057C:
						num8 = 32;
						continue;
						IL_0600:
						num19++;
						num8 = 36;
						continue;
						IL_062B:
						num8 = 22;
						continue;
						IL_065B:
						num23++;
						num8 = 87;
						continue;
						IL_06F2:
						directoryEntry5 = new DirectoryEntry
						{
							tag = new OTTag(tag.GetBytes()),
							checkSum = openTypeTable3.CalcChecksum(),
							length = openTypeTable3.GetLength()
						};
						num8 = 51;
						continue;
						IL_077E:
						num8 = 47;
						continue;
						IL_07EF:
						num8 = 73;
						continue;
						IL_0816:
						num12 += 1;
						num8 = 49;
						continue;
						IL_087E:
						num8 = 67;
						continue;
						IL_0949:
						num8 = 20;
						continue;
						IL_096C:
						num8 = 12;
						continue;
						IL_0993:
						fs.Write(openTypeTable2.m_bufTable.GetBuffer(), 0, (int)openTypeTable2.GetBuffer().GetPaddedLength());
						num8 = 68;
						continue;
						IL_0A25:
						num8 = 58;
						continue;
						IL_0A63:
						num18++;
						num8 = 27;
						continue;
						IL_0BAF:
						num8 = 33;
						continue;
						IL_0BD5:
						num11 += openTypeTable.CalcChecksum();
						num15 += 1;
						num8 = 75;
						continue;
						IL_0BF9:
						num8 = 11;
						continue;
						IL_0C20:
						num8 = 15;
						continue;
						IL_0CB6:
						num8 = 6;
					}
				}
				return true;
			}
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x000FC674 File Offset: 0x000FB674
		protected static void WriteUint16MBO(FileStream fs, ushort n)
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
			byte[] array = new byte[]
			{
				(byte)(n >> 8),
				(byte)n
			};
			fs.Write(array, 0, 2);
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x000FC6D0 File Offset: 0x000FB6D0
		protected static void WriteUint32MBO(FileStream fs, uint n)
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
			byte[] array = new byte[]
			{
				(byte)(n >> 24),
				(byte)(n >> 16),
				(byte)(n >> 8),
				(byte)n
			};
			fs.Write(array, 0, 4);
		}

		// Token: 0x04001333 RID: 4915
		protected OpenTypeFile.FontFileType m_FontFileType;

		// Token: 0x04001334 RID: 4916
		protected Stream m_fs;

		// Token: 0x04001335 RID: 4917
		protected uint m_nFonts;

		// Token: 0x04001336 RID: 4918
		protected TableManager m_TableManager;

		// Token: 0x04001337 RID: 4919
		protected TTCHeader m_ttch;

		// Token: 0x02000314 RID: 788
		protected enum FontFileType
		{
			// Token: 0x04001339 RID: 4921
			INVALID,
			// Token: 0x0400133A RID: 4922
			SINGLE,
			// Token: 0x0400133B RID: 4923
			COLLECTION
		}
	}
}
