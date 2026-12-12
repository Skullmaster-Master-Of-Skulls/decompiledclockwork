using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents TrueType font.
	/// </summary>
	///             [System.Security.Permissions.PermissionSet( System.Security.Permissions.SecurityAction.Assert, Name = "FullTrust" )]
	// Token: 0x02000EE1 RID: 3809
	public class PdfTrueTypeFont : PdfFontBase, IDisposable
	{
		// Token: 0x06006FF5 RID: 28661 RVA: 0x005AE8DC File Offset: 0x005AD8DC
		public PdfTrueTypeFont(Font font)
			: this(font, false)
		{
		}

		// Token: 0x06006FF6 RID: 28662 RVA: 0x005AE8F4 File Offset: 0x005AD8F4
		public PdfTrueTypeFont(Font font, bool unicode)
			: this(font, font.SizeInPoints, unicode)
		{
		}

		// Token: 0x06006FF7 RID: 28663 RVA: 0x005AE910 File Offset: 0x005AD910
		internal PdfTrueTypeFont(Font A_0, bool A_1, bool A_2)
			: this(A_0, A_0.SizeInPoints, A_1, A_2)
		{
		}

		// Token: 0x06006FF8 RID: 28664 RVA: 0x005AE92C File Offset: 0x005AD92C
		public PdfTrueTypeFont(Font font, float size)
			: this(font, size, false)
		{
		}

		// Token: 0x06006FF9 RID: 28665 RVA: 0x005AE944 File Offset: 0x005AD944
		public PdfTrueTypeFont(Font font, float size, bool unicode)
		{
			int num = 0;
			this.ᜂ = true;
			base..ctor(size, (PdfFontStyle)font.Style);
			if (font == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\u187d\uef7f\uec81\uf083", num));
			}
			this.ᜂ = unicode;
			this.ᜀ(font);
		}

		// Token: 0x06006FFA RID: 28666 RVA: 0x005AE998 File Offset: 0x005AD998
		internal PdfTrueTypeFont(Font A_0, float A_1, bool A_2, bool A_3)
		{
			int num = 16;
			this.ᜂ = true;
			base..ctor(A_1, (PdfFontStyle)A_0.Style);
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue88dﾏﲑ\ue093", num));
			}
			this.ᜂ = A_2;
			this.ᜄ = A_3;
			this.ᜀ(A_0);
		}

		// Token: 0x06006FFB RID: 28667 RVA: 0x005AE9F4 File Offset: 0x005AD9F4
		public PdfTrueTypeFont(string fontFile, float size)
			: this(fontFile, size, PdfFontStyle.Regular)
		{
		}

		// Token: 0x06006FFC RID: 28668 RVA: 0x005AEA0C File Offset: 0x005ADA0C
		internal PdfTrueTypeFont(string A_0, float A_1, bool A_2)
			: this(A_0, A_1, PdfFontStyle.Regular, A_2)
		{
		}

		// Token: 0x06006FFD RID: 28669 RVA: 0x005AEA24 File Offset: 0x005ADA24
		public PdfTrueTypeFont(string fontFile, float size, PdfFontStyle style)
		{
			int num = 0;
			this.ᜂ = true;
			base..ctor(size);
			if (fontFile == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\u187d\uef7f\uec81\uf083삅\ue187\ue689\ue98b", num));
			}
			if (fontFile.Length == 0)
			{
				throw new ArgumentException(PdfNamedAction.b("\u187d\uef7f\uec81\uf083삅\ue187\ue689\ue98b꺍붏늑\ue793\ue295\uea97\uf399\uf29b劣肟송얣좥袧쒩쎫\udaad邯킱톳隵\uddb7ힹ첻쪽릿", num));
			}
			this.ᜂ = true;
			this.ᜀ(fontFile, style);
		}

		// Token: 0x06006FFE RID: 28670 RVA: 0x005AEA90 File Offset: 0x005ADA90
		internal PdfTrueTypeFont(string A_0, float A_1, PdfFontStyle A_2, bool A_3)
		{
			int num = 5;
			this.ᜂ = true;
			base..ctor(A_1);
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue582\uea84\ue986ﶈ춊\ue48c\ue38e\uf490", num));
			}
			if (A_0.Length == 0)
			{
				throw new ArgumentException(PdfNamedAction.b("\ue582\uea84\ue986ﶈ춊\ue48c\ue38e\uf490뎒뢔랖\uea98\uef9a\uef9c\uf69e쾠쒢薤쒦좨얪趬솮\udeb0잲閴햶\udcb8鮺\ud8bc튾뇀럂별", num));
			}
			this.ᜄ = A_3;
			this.ᜂ = true;
			this.ᜀ(A_0, A_2);
		}

		// Token: 0x06006FFF RID: 28671 RVA: 0x005AEB04 File Offset: 0x005ADB04
		internal PdfTrueTypeFont(Stream A_0, float A_1)
		{
			this.ᜂ = true;
			base..ctor(A_1);
			this.ᜂ = true;
			this.ᜀ(A_0, PdfFontStyle.Regular);
		}

		// Token: 0x06007000 RID: 28672 RVA: 0x005AEB30 File Offset: 0x005ADB30
		public PdfTrueTypeFont(PdfTrueTypeFont prototype, float size)
		{
			int num = 0;
			this.ᜂ = true;
			base..ctor(size, prototype.Style);
			if (prototype == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\u0e7d\uf27f\ued81\uf083\ue985ﲇ\uf389ﲋ\ueb8d", num));
			}
			this.ᜂ = prototype.Unicode;
			this.ᜀ(prototype);
		}

		// Token: 0x06007001 RID: 28673 RVA: 0x005AEB88 File Offset: 0x005ADB88
		~PdfTrueTypeFont()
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
			this.Dispose();
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06007002 RID: 28674 RVA: 0x005AEBE4 File Offset: 0x005ADBE4
		public bool Unicode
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
				return this.ᜂ;
			}
		}

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06007003 RID: 28675 RVA: 0x005AEC28 File Offset: 0x005ADC28
		internal spr\u2004 InternalFont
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
				return this.ᜃ;
			}
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06007004 RID: 28676 RVA: 0x005AEC6C File Offset: 0x005ADC6C
		internal Font Font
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
				return this.InternalFont.ᜀ();
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06007005 RID: 28677 RVA: 0x005AECB4 File Offset: 0x005ADCB4
		internal string FontFile
		{
			get
			{
				string text;
				for (;;)
				{
					for (;;)
					{
						text = null;
						spr\u203D spr_u203D = this.InternalFont as spr\u203D;
						if (true)
						{
						}
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (spr_u203D != null)
								{
									num = 2;
									continue;
								}
								return text;
							case 1:
								return text;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									text = spr_u203D.\u1718();
									num = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				return text;
			}
		}

		// Token: 0x06007006 RID: 28678 RVA: 0x005AED38 File Offset: 0x005ADD38
		public void Dispose()
		{
			int num = 0;
			for (;;)
			{
				object s_syncObject;
				switch (num)
				{
				case 1:
					goto IL_0106;
				case 2:
					try
					{
						for (;;)
						{
							PdfNewDocument.Cache.ᜄ(this);
							int num2 = PdfNewDocument.Cache.ᜂ(this);
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										continue;
									default:
										if (false)
										{
										}
										this.ᜃ.ᜅ();
										num = 5;
										continue;
									}
									break;
								case 1:
									if (num2 == 0)
									{
										num = 0;
										continue;
									}
									goto IL_00EB;
								case 2:
									this.ᜅ.Close();
									this.ᜅ = null;
									num = 4;
									continue;
								case 3:
									goto IL_00FD;
								case 4:
									goto IL_00EB;
								case 5:
									if (this.ᜅ != null)
									{
										num = 2;
										continue;
									}
									goto IL_00EB;
								}
								break;
								IL_00EB:
								this.ᜃ = null;
								num = 3;
							}
						}
						IL_00FD:
						goto IL_012C;
					}
					finally
					{
						Monitor.Exit(s_syncObject);
					}
					goto IL_0106;
				}
				if (true)
				{
				}
				if (this.ᜃ != null)
				{
					num = 1;
					continue;
				}
				break;
				IL_0106:
				Monitor.Enter(s_syncObject = PdfFontBase.s_syncObject);
				num = 2;
			}
			IL_012C:
			GC.SuppressFinalize(this);
		}

		// Token: 0x06007007 RID: 28679 RVA: 0x005AEE88 File Offset: 0x005ADE88
		protected internal override float GetCharWidth(char charCode, PdfStringFormat format)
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
			float num = (float)this.InternalFont.ᜀ(charCode);
			float num2 = base.Metrics.ᜃ(format);
			return num * (0.001f * num2);
		}

		// Token: 0x06007008 RID: 28680 RVA: 0x005AEEEC File Offset: 0x005ADEEC
		protected internal override float GetLineWidth(string line, PdfStringFormat format)
		{
			float num;
			for (;;)
			{
				num = 0f;
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0091;
					case 1:
						num2 = 4;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AC;
						default:
							if (false)
							{
							}
							num = (float)this.InternalFont.ᜀ(line);
							num2 = 5;
							continue;
						}
						break;
					case 3:
						goto IL_00AC;
					case 4:
					{
						if (!this.Unicode)
						{
							num2 = 0;
							continue;
						}
						if (true)
						{
						}
						bool flag = this.ᜀ(line, out num);
						num2 = 8;
						continue;
					}
					case 5:
						goto IL_00EF;
					case 6:
						goto IL_00AA;
					case 7:
						if (format.RightToLeft)
						{
							num2 = 1;
							continue;
						}
						goto IL_0091;
					case 8:
					{
						bool flag;
						if (!flag)
						{
							num2 = 2;
							continue;
						}
						goto IL_0117;
					}
					case 9:
						if (format != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0091;
					}
					break;
					IL_0091:
					num = (float)this.InternalFont.ᜀ(line);
					num2 = 6;
					continue;
					IL_00AC:
					num2 = 7;
				}
			}
			IL_00AA:
			IL_00EF:
			IL_0117:
			float num3 = base.Metrics.ᜃ(format);
			num *= 0.001f * num3;
			num = base.ApplyFormatSettings(line, format, num);
			return num;
		}

		// Token: 0x06007009 RID: 28681 RVA: 0x005AF034 File Offset: 0x005AE034
		protected override bool EqualsToFont(PdfFontBase font)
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
			return this.ᜃ.ᜀ(font);
		}

		// Token: 0x0600700A RID: 28682 RVA: 0x005AF080 File Offset: 0x005AE080
		internal new void ᜀ(string A_0)
		{
			for (;;)
			{
				spr\u203D spr_u203D = this.ᜃ as spr\u203D;
				int num = 2;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						return;
					case 1:
						spr_u203D.ᜁ(A_0);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					case 2:
						if (spr_u203D != null)
						{
							num = 1;
							continue;
						}
						return;
					}
					break;
				}
			}
		}

		// Token: 0x0600700B RID: 28683 RVA: 0x005AF104 File Offset: 0x005AE104
		internal new void ᜀ(ushort[] A_0)
		{
			for (;;)
			{
				spr\u203D spr_u203D = this.ᜃ as spr\u203D;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						spr_u203D.ᜀ(A_0);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 1:
						if (true)
						{
						}
						if (spr_u203D != null)
						{
							num = 0;
							continue;
						}
						return;
					case 2:
						return;
					}
					break;
				}
			}
		}

		// Token: 0x0600700C RID: 28684 RVA: 0x005AF188 File Offset: 0x005AE188
		private new void ᜀ(Font A_0)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜄ)
					{
						num = 8;
						continue;
					}
					goto IL_0095;
				case 1:
					goto IL_00F2;
				case 2:
					if (this.Unicode)
					{
						num = 4;
						continue;
					}
					goto IL_00D5;
				case 4:
					num = 5;
					continue;
				case 5:
					if (!this.ᜄ)
					{
						num = 7;
						continue;
					}
					goto IL_00D5;
				case 6:
					num = 0;
					continue;
				case 7:
					this.ᜃ = new spr\u203D(A_0, base.Size, CompositeFontType.Type0);
					num = 10;
					continue;
				case 8:
					this.ᜃ = new spr\u203D(A_0, base.Size, CompositeFontType.TrueType);
					num = 9;
					continue;
				case 9:
					goto IL_011C;
				case 10:
					goto IL_0090;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0141;
				default:
					if (false)
					{
					}
					if (this.Unicode)
					{
						if (true)
						{
						}
						num = 6;
						continue;
					}
					break;
				}
				IL_0095:
				num = 2;
				continue;
				IL_00D5:
				this.ᜃ = new spr\u23A3(A_0, base.Size);
				num = 1;
			}
			IL_0090:
			IL_00F2:
			IL_011C:
			IL_0141:
			this.ᜀ();
		}

		// Token: 0x0600700D RID: 28685 RVA: 0x005AF2DC File Offset: 0x005AE2DC
		private new void ᜀ(string A_0, PdfFontStyle A_1)
		{
			int num = 12;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0047;
				case 1:
					if (A_0.Length == 0)
					{
						num2 = 6;
						continue;
					}
					num2 = 2;
					continue;
				case 2:
					if (this.ᜄ)
					{
						this.ᜃ = new spr\u203D(A_0, base.Size, CompositeFontType.TrueType);
						num2 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005C;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 3:
					goto IL_006C;
				case 4:
					this.ᜃ = new spr\u203D(A_0, base.Size, CompositeFontType.Type0);
					goto IL_005C;
				case 5:
					goto IL_00C1;
				case 6:
					goto IL_00E1;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 1;
				continue;
				IL_005C:
				if (true)
				{
				}
				num2 = 3;
			}
			IL_0047:
			throw new ArgumentNullException(PdfNamedAction.b("\uec89\ue38b\ue08d\ue48f풑ﶓ歹ﶗ", num));
			IL_006C:
			IL_00C1:
			goto IL_0122;
			IL_00E1:
			throw new ArgumentException(PdfNamedAction.b("\uec89\ue38b\ue08d\ue48f풑ﶓ歹ﶗ몙놛뺝펟횡횣쾥욧충貫춭톯\udcb1钳\ud8b5ힷ캹鲻\udcbdꖿ\ue2c1ꇃꯅ룇뻉뗋", num));
			IL_0122:
			this.ᜀ(A_1);
			this.ᜀ();
		}

		// Token: 0x0600700E RID: 28686 RVA: 0x005AF418 File Offset: 0x005AE418
		private new void ᜀ(PdfTrueTypeFont A_0)
		{
			int num = 10;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0075;
				case 1:
					goto IL_004B;
				case 2:
					this.ᜂ = true;
					num2 = 8;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AA;
					default:
						if (false)
						{
						}
						if (PdfNewDocument.ᜉ == PdfConformanceLevel.Pdf_A1B)
						{
							num2 = 2;
							continue;
						}
						goto IL_010D;
					}
					break;
				case 4:
					if (this.Unicode)
					{
						num2 = 7;
						continue;
					}
					goto IL_00AA;
				case 6:
					goto IL_00CC;
				case 7:
					this.ᜃ = new spr\u203D(A_0.InternalFont as spr\u203D);
					num2 = 0;
					continue;
				case 8:
					goto IL_010D;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 3;
				continue;
				IL_00AA:
				this.ᜃ = new spr\u23A3(A_0.Font, base.Size);
				num2 = 6;
				continue;
				IL_010D:
				num2 = 4;
			}
			IL_004B:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf887\uf889\ue38b揄ﾏ\ue691\ued93\ue695ﶗ", num));
			IL_0075:
			IL_00CC:
			this.ᜀ();
		}

		// Token: 0x0600700F RID: 28687 RVA: 0x005AF55C File Offset: 0x005AE55C
		private new void ᜀ(Stream A_0, PdfFontStyle A_1)
		{
			int num = 2;
			int num2 = 10;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
				{
					MemoryStream memoryStream;
					memoryStream.Position = 0L;
					A_0 = memoryStream;
					num2 = 7;
					continue;
				}
				case 1:
					goto IL_0176;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E9;
					default:
						if (false)
						{
						}
						goto IL_012A;
					}
					break;
				case 3:
					goto IL_01AA;
				case 4:
					goto IL_00E9;
				case 5:
					if (A_0.CanSeek)
					{
						num2 = 6;
						continue;
					}
					goto IL_0178;
				case 6:
					num2 = 11;
					continue;
				case 7:
					if (!this.ᜄ)
					{
						num2 = 4;
						continue;
					}
					this.ᜃ = new spr\u203D(A_0, base.Size, CompositeFontType.TrueType);
					num2 = 1;
					continue;
				case 8:
					goto IL_012A;
				case 9:
				{
					byte[] array;
					int num3;
					if ((num3 = A_0.Read(array, 0, array.Length)) <= 0)
					{
						num2 = 0;
						continue;
					}
					MemoryStream memoryStream;
					memoryStream.Write(array, 0, num3);
					num2 = 2;
					continue;
				}
				case 11:
				{
					if (!A_0.CanRead)
					{
						num2 = 3;
						continue;
					}
					MemoryStream memoryStream = new MemoryStream();
					byte[] array = new byte[8192];
					num2 = 8;
					continue;
				}
				case 12:
					goto IL_0064;
				case 13:
					goto IL_0107;
				}
				if (A_0 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 5;
				continue;
				IL_00E9:
				this.ᜃ = new spr\u203D(A_0, base.Size, CompositeFontType.Type0);
				num2 = 13;
				continue;
				IL_012A:
				num2 = 9;
			}
			IL_0064:
			throw new ArgumentNullException(PdfNamedAction.b("\ue67f\ued81\uea83\uf285캇\ue389\ue08b\ueb8d", num));
			IL_0107:
			IL_0176:
			goto IL_01CF;
			IL_0178:
			throw new PdfException(PdfNamedAction.b("핿\uec81\ue583\ue485\ue487\uef89겋揄ﾏ늑\ue493\uf795\uea97\ue999鍊뺝풟쪡솣蚥쾧쎩\udaab쮭\udeaf銱튳\ud9b5횷캹鲻춽뒿냁ꇃꟅꗇ", num));
			IL_01AA:
			goto IL_0178;
			IL_01CF:
			this.ᜀ(A_1);
			this.ᜀ();
		}

		// Token: 0x06007010 RID: 28688 RVA: 0x005AF748 File Offset: 0x005AE748
		private new void ᜀ()
		{
			switch (0)
			{
			default:
				lock (PdfFontBase.s_syncObject)
				{
					for (;;)
					{
						spr\u24C6 spr_u24C = PdfNewDocument.Cache.ᜃ(this);
						spr\u23E2 spr_u23E = null;
						int num = 7;
						for (;;)
						{
							IL_001E:
							switch (num)
							{
							case 0:
								while (!this.ᜄ)
								{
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
										spr_u23E = spr_u24C.ᜀ();
										sprᦂ sprᦂ = ((PdfFontBase)spr_u24C).Metrics;
										sprᦂ = (sprᦂ)sprᦂ.ᜀ();
										sprᦂ.ᜅ = base.Size;
										base.Metrics = sprᦂ;
										this.ᜃ = ((PdfTrueTypeFont)spr_u24C).InternalFont;
										num = 1;
										goto IL_001E;
									}
									}
								}
								num = 3;
								continue;
							case 1:
								goto IL_017B;
							case 2:
								if (this.ᜄ)
								{
									num = 6;
									continue;
								}
								goto IL_012C;
							case 3:
								goto IL_0075;
							case 4:
								goto IL_018E;
							case 5:
								goto IL_017B;
							case 6:
								PdfNewDocument.Cache.ᜄ(spr_u24C);
								num = 8;
								continue;
							case 7:
								if (spr_u24C != null)
								{
									num = 9;
									continue;
								}
								goto IL_0075;
							case 8:
								goto IL_012C;
							case 9:
								num = 0;
								continue;
							}
							break;
							IL_0075:
							num = 2;
							continue;
							IL_012C:
							this.ᜃ.ᜄ();
							spr_u23E = this.ᜃ.ᜃ();
							base.Metrics = this.ᜃ.ᜂ();
							num = 5;
							continue;
							IL_017B:
							((spr\u24C6)this).ᜀ(spr_u23E);
							num = 4;
						}
					}
					IL_018E:;
				}
				if (true)
				{
				}
				return;
			}
		}

		// Token: 0x06007011 RID: 28689 RVA: 0x005AF91C File Offset: 0x005AE91C
		private new void ᜀ(PdfFontStyle A_0)
		{
			for (;;)
			{
				int num = ((spr\u203D)this.ᜃ).\u1716().ᜑ;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0061;
					case 1:
						if ((A_0 & PdfFontStyle.Underline) != PdfFontStyle.Regular)
						{
							num2 = 2;
							continue;
						}
						goto IL_0063;
					case 2:
						if (true)
						{
						}
						num |= 4;
						num2 = 4;
						continue;
					case 3:
						num |= 8;
						num2 = 0;
						continue;
					case 4:
						goto IL_00B2;
					case 5:
						if ((A_0 & PdfFontStyle.Strikeout) == PdfFontStyle.Regular)
						{
							goto IL_00B4;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B2;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					break;
					IL_0063:
					num2 = 5;
					continue;
					IL_00B2:
					goto IL_0063;
				}
			}
			IL_0061:
			IL_00B4:
			base.SetStyle(A_0);
		}

		// Token: 0x06007012 RID: 28690 RVA: 0x005AF9E4 File Offset: 0x005AE9E4
		private new float ᜀ(char A_0, PdfStringFormat A_1)
		{
			float num;
			for (;;)
			{
				num = 0f;
				int num2 = 1;
				for (;;)
				{
					IL_0002:
					switch (num2)
					{
					case 0:
						while (this.Unicode)
						{
							float num3 = base.Metrics.ᜃ(A_1);
							this.ᜀ(new string(A_0, 1), out num);
							num *= 0.001f * num3;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 6;
								goto IL_0002;
							}
						}
						num2 = 4;
						continue;
					case 1:
						if (A_1 != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_0043;
					case 2:
						num2 = 0;
						continue;
					case 3:
						goto IL_0054;
					case 4:
						goto IL_0043;
					case 5:
						num2 = 7;
						continue;
					case 6:
						goto IL_00DE;
					case 7:
						if (A_1.RightToLeft)
						{
							num2 = 2;
							continue;
						}
						goto IL_0043;
					}
					break;
					IL_0043:
					num = this.GetCharWidth(A_0, A_1);
					num2 = 3;
				}
			}
			IL_0054:
			IL_00DE:
			if (true)
			{
			}
			return num;
		}

		// Token: 0x06007013 RID: 28691 RVA: 0x005AFAE4 File Offset: 0x005AEAE4
		private new bool ᜀ(string A_0, out float A_1)
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				for (;;)
				{
					bool flag;
					ushort[] array;
					int num3;
					int num4;
					spr\u1F9D spr_u1F9D;
					switch (num2)
					{
					case 0:
						goto IL_0071;
					case 1:
						goto IL_0107;
					case 2:
						goto IL_0107;
					case 3:
						return flag;
					case 4:
						if (array != null)
						{
							num2 = 9;
							continue;
						}
						return flag;
					case 5:
					{
						spr\u20D2 spr_u20D;
						A_1 += (float)spr_u20D.ᜁ;
						num2 = 7;
						continue;
					}
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01AF;
						default:
						{
							if (false)
							{
							}
							if (num3 >= num4)
							{
								num2 = 3;
								continue;
							}
							int num5 = (int)array[num3];
							spr\u20D2 spr_u20D = spr_u1F9D.ᜃ(num5);
							num2 = 8;
							continue;
						}
						}
						break;
					case 7:
						goto IL_0159;
					case 8:
					{
						spr\u20D2 spr_u20D;
						if (!spr_u20D.ᜀ())
						{
							num2 = 5;
							continue;
						}
						goto IL_0159;
					}
					case 9:
						goto IL_01AF;
					case 11:
						num2 = 4;
						continue;
					case 12:
						if (flag)
						{
							num2 = 11;
							continue;
						}
						return flag;
					}
					if (true)
					{
					}
					if (A_0 == null)
					{
						num2 = 0;
						continue;
					}
					A_1 = 0f;
					array = null;
					flag = sprᳪ.ᜀ(A_0, this, false, out array);
					num2 = 12;
					continue;
					IL_0107:
					num2 = 6;
					continue;
					IL_0159:
					num3++;
					num2 = 1;
					continue;
					IL_01AF:
					spr_u1F9D = (this.InternalFont as spr\u203D).\u1715();
					num3 = 0;
					num4 = array.Length;
					num2 = 2;
				}
				IL_0071:
				throw new ArgumentNullException(PdfNamedAction.b("\ue28d憐ﲑ\uf193", num));
			}
			}
		}

		// Token: 0x06007014 RID: 28692 RVA: 0x005AFCA4 File Offset: 0x005AECA4
		// Note: this type is marked as 'beforefieldinit'.
		static PdfTrueTypeFont()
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
			PdfTrueTypeFont.ᜁ = Encoding.GetEncoding(1252);
		}

		// Token: 0x04005D21 RID: 23841
		private new const int ᜀ = 1252;

		// Token: 0x04005D22 RID: 23842
		internal static readonly Encoding ᜁ;

		// Token: 0x04005D23 RID: 23843
		private bool ᜂ;

		// Token: 0x04005D24 RID: 23844
		private float[] \u2609\u0095\u009F\u0090;

		// Token: 0x04005D25 RID: 23845
		private bool[] \u25D9\u00AF\u009F\u009D;

		// Token: 0x04005D26 RID: 23846
		private string[] \u25D8\u00A0\u0094\u0086;

		// Token: 0x04005D27 RID: 23847
		private spr\u2004 ᜃ;

		// Token: 0x04005D28 RID: 23848
		private bool ᜄ;

		// Token: 0x04005D29 RID: 23849
		private Stream ᜅ;
	}
}
