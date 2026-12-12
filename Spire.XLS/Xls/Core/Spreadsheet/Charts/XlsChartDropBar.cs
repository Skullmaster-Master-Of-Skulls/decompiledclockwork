using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Xls.Charts;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Core.Spreadsheet.Charts
{
	// Token: 0x02000191 RID: 401
	public class XlsChartDropBar : XlsObject, IChartDropBar, spr\u218E
	{
		// Token: 0x060013F0 RID: 5104 RVA: 0x000C0728 File Offset: 0x000BF728
		internal XlsChartDropBar(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜀ();
			this.ᜀ = (sprᡘ)spr\u175E.ᜀ(TBIFFRecord.ChartDropBar);
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x000C0758 File Offset: 0x000BF758
		private void ᜀ()
		{
			int num = 10;
			this.ᜃ = (XlsWorkbook)base.FindParent(typeof(XlsWorkbook));
			if (this.ᜃ != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002E;
				}
				if (false)
				{
				}
				return;
			}
			IL_002E:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("ဿ⍁㙃⍅♇㹉汋⅍㉏㡑ㅓ㕕ⱗ穙㽛㽝\u0e5fౡ\u0b63ብ䡧ࡩ५乭ᙯᵱųᡵᱷ呹", num));
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x000C07D8 File Offset: 0x000BF7D8
		internal void ᜀ(IList<BiffRecordRaw> A_0, ref int A_1)
		{
			int num = 8;
			int num2 = 3;
			for (;;)
			{
				BiffRecordRaw biffRecordRaw;
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_0167;
				case 1:
					num2 = 12;
					continue;
				case 2:
					goto IL_0167;
				case 4:
				{
					if (true)
					{
					}
					TBIFFRecord typeCode;
					if (typeCode != TBIFFRecord.ChartLineFormat)
					{
						num2 = 14;
						continue;
					}
					this.ᜁ = new ChartBorder((spr\u2158)base.AppImplementation, this, (spr\u22F3)biffRecordRaw);
					num2 = 6;
					continue;
				}
				case 5:
				{
					TBIFFRecord typeCode;
					if (typeCode != TBIFFRecord.ChartAreaFormat)
					{
						num2 = 1;
						continue;
					}
					this.ᜂ = new ChartInterior((spr\u2158)base.AppImplementation, this, (sprᨓ)biffRecordRaw);
					num2 = 8;
					continue;
				}
				case 6:
					goto IL_00F0;
				case 7:
					goto IL_00F0;
				case 8:
					goto IL_00F0;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0212;
					default:
						goto IL_019A;
					}
					break;
				case 10:
					goto IL_00F0;
				case 11:
					goto IL_006B;
				case 12:
				{
					TBIFFRecord typeCode;
					switch (typeCode)
					{
					case TBIFFRecord.Begin:
						num3++;
						A_1 = BiffRecordRaw.SkipBeginEndBlock(A_0, A_1);
						num2 = 15;
						continue;
					case TBIFFRecord.End:
						num3--;
						num2 = 7;
						continue;
					default:
						num2 = 16;
						continue;
					}
					break;
				}
				case 13:
				{
					if (num3 <= 0)
					{
						num2 = 9;
						continue;
					}
					biffRecordRaw = A_0[A_1];
					TBIFFRecord typeCode = biffRecordRaw.TypeCode;
					num2 = 4;
					continue;
				}
				case 14:
					num2 = 5;
					continue;
				case 15:
					goto IL_00F0;
				case 16:
					goto IL_0212;
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				biffRecordRaw = A_0[A_1];
				biffRecordRaw.CheckTypeCode(TBIFFRecord.ChartDropBar);
				this.ᜀ = (sprᡘ)A_0[A_1];
				A_0[A_1 + 1].CheckTypeCode(TBIFFRecord.Begin);
				A_1 += 2;
				num3 = 1;
				num2 = 2;
				continue;
				IL_00F0:
				A_1++;
				num2 = 0;
				continue;
				IL_0167:
				num2 = 13;
				continue;
				IL_0212:
				num2 = 10;
			}
			IL_006B:
			throw new ArgumentNullException(RecordTableEnumerator.b("娽ℿ㙁╃", num));
			IL_019A:
			if (false)
			{
			}
			A_1--;
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x000C0A3C File Offset: 0x000BFA3C
		public void SerializeDataToList(RecordArrayList records)
		{
			int num = 19;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0054;
				case 1:
					if (this.ᜁ != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_0059;
				case 3:
					if (!this.ᜂ.UseDefaultFormat)
					{
						num2 = 9;
						continue;
					}
					goto IL_019A;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0160;
					}
					if (false)
					{
					}
					if (this.ᜂ != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_019A;
				case 5:
					goto IL_00D6;
				case 6:
					num2 = 3;
					continue;
				case 7:
					goto IL_00F2;
				case 8:
					if (this.ᜀ == null)
					{
						num2 = 5;
						continue;
					}
					if (true)
					{
					}
					records.ᜀ((BiffRecordRaw)this.ᜀ.Clone());
					records.ᜀ(spr\u175E.ᜀ(TBIFFRecord.Begin));
					goto IL_0160;
				case 9:
					this.ᜂ.ᜀ(records);
					num2 = 7;
					continue;
				case 10:
					goto IL_0059;
				case 11:
					this.ᜁ.ᜀ(records);
					num2 = 10;
					continue;
				}
				if (records == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 8;
				continue;
				IL_0059:
				num2 = 4;
				continue;
				IL_0160:
				num2 = 1;
			}
			IL_0054:
			throw new ArgumentException(RecordTableEnumerator.b("㭈⹊⹌⁎⍐㝒♔", num));
			IL_00D6:
			throw new ApplicationException(RecordTableEnumerator.b("ⵈ㥊≌㽎㍐㉒❔", num));
			IL_00F2:
			IL_019A:
			records.ᜀ(spr\u175E.ᜀ(TBIFFRecord.End));
		}

		/// <summary>
		/// Indicates whether interior object was created. Read-only.
		/// </summary>
		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x060013F4 RID: 5108 RVA: 0x000C0BF4 File Offset: 0x000BFBF4
		public bool HasInterior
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
				return this.ᜂ != null;
			}
		}

		/// <summary>
		/// Represents the Shadow.
		/// </summary>
		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x060013F5 RID: 5109 RVA: 0x000C0C3C File Offset: 0x000BFC3C
		public ChartShadow Shadow
		{
			get
			{
				int num = 0;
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
						switch (num)
						{
						case 1:
							if (true)
							{
							}
							goto IL_005C;
						case 2:
							goto IL_0076;
						}
						if (this.ᜆ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0078;
					}
					IL_005C:
					this.ᜆ = new ChartShadow(base.AppImplementation, this);
					num = 2;
				}
				IL_0076:
				IL_0078:
				return this.ᜆ;
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x060013F6 RID: 5110 RVA: 0x000C0CC8 File Offset: 0x000BFCC8
		// (set) Token: 0x060013F7 RID: 5111 RVA: 0x000C0D10 File Offset: 0x000BFD10
		public bool HasShadow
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
				return this.ᜆ != null;
			}
			internal set
			{
				if (!value)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0005;
					}
					if (false)
					{
					}
					this.ᜆ = null;
					return;
				}
				IL_0005:
				if (true)
				{
				}
				ChartShadow shadow = this.Shadow;
			}
		}

		/// <summary>
		/// Gets the 3D chart options.
		/// </summary>
		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x060013F8 RID: 5112 RVA: 0x000C0D60 File Offset: 0x000BFD60
		public Format3D Format3D
		{
			get
			{
				int num = 0;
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
						switch (num)
						{
						case 1:
							goto IL_005C;
						case 2:
							goto IL_0076;
						}
						if (this.ᜅ == null)
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						goto IL_0078;
					}
					IL_005C:
					this.ᜅ = new Format3D(base.AppImplementation, this);
					num = 2;
				}
				IL_0076:
				IL_0078:
				return this.ᜅ;
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x060013F9 RID: 5113 RVA: 0x000C0DEC File Offset: 0x000BFDEC
		// (set) Token: 0x060013FA RID: 5114 RVA: 0x000C0E34 File Offset: 0x000BFE34
		public bool HasFormat3D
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
				return this.ᜅ != null;
			}
			internal set
			{
				if (!value)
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
						this.ᜅ = null;
						return;
					}
				}
				Format3D format3D = this.Format3D;
			}
		}

		/// <summary>
		/// Indicates whether border formatting object was created. Read-only.
		/// </summary>
		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x060013FB RID: 5115 RVA: 0x000C0E84 File Offset: 0x000BFE84
		public bool HasLineProperties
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
				return this.ᜁ != null;
			}
		}

		/// <summary>
		/// Gets or sets drop bar gap width.
		/// </summary>
		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x060013FC RID: 5116 RVA: 0x000C0ECC File Offset: 0x000BFECC
		// (set) Token: 0x060013FD RID: 5117 RVA: 0x000C0F14 File Offset: 0x000BFF14
		public int GapWidth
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
				return (int)this.ᜀ.ᜀ();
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
				this.ᜀ.ᜀ((ushort)value);
			}
		}

		/// <summary>
		/// Returns interior object. Read-only.
		/// </summary>
		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x060013FE RID: 5118 RVA: 0x000C0F5C File Offset: 0x000BFF5C
		public IChartInterior Interior
		{
			get
			{
				int num = 0;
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
						case 1:
							goto IL_005C;
						case 2:
							goto IL_007B;
						}
						if (this.ᜂ == null)
						{
							num = 1;
							continue;
						}
						goto IL_007D;
					}
					IL_005C:
					this.ᜂ = new ChartInterior((spr\u2158)base.AppImplementation, this);
					num = 2;
				}
				IL_007B:
				IL_007D:
				return this.ᜂ;
			}
		}

		/// <summary>
		/// Returns object, that represents line properties. Read-only.
		/// </summary>
		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x060013FF RID: 5119 RVA: 0x000C0FEC File Offset: 0x000BFFEC
		public ChartBorder LineProperties
		{
			get
			{
				int num = 0;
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
						switch (num)
						{
						case 1:
							goto IL_007B;
						case 2:
							goto IL_005C;
						}
						if (true)
						{
						}
						if (this.ᜁ == null)
						{
							num = 2;
							continue;
						}
						goto IL_007D;
					}
					IL_005C:
					this.ᜁ = new ChartBorder((spr\u2158)base.AppImplementation, this);
					num = 1;
				}
				IL_007B:
				IL_007D:
				return this.ᜁ as ChartBorder;
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06001400 RID: 5120 RVA: 0x000C1084 File Offset: 0x000C0084
		public IShapeFill Fill
		{
			get
			{
				if (true)
				{
				}
				int num = 1;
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
						switch (num)
						{
						case 0:
							goto IL_0076;
						case 2:
							goto IL_005C;
						}
						if (this.ᜄ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0078;
					}
					IL_005C:
					this.ᜄ = new spr\u2436(base.AppImplementation, this);
					num = 0;
				}
				IL_0076:
				IL_0078:
				return this.ᜄ;
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06001401 RID: 5121 RVA: 0x000C1110 File Offset: 0x000C0110
		public OColor ForeGroundColorObject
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
				return (this.Interior as XlsChartInterior).ForegroundColorObject;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06001402 RID: 5122 RVA: 0x000C115C File Offset: 0x000C015C
		// (set) Token: 0x06001403 RID: 5123 RVA: 0x000C11A8 File Offset: 0x000C01A8
		public Color ForeGroundColor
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
				return (this.Interior as XlsChartInterior).ForegroundColor;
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
				(this.Interior as XlsChartInterior).ForegroundColor = value;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06001404 RID: 5124 RVA: 0x000C11F4 File Offset: 0x000C01F4
		// (set) Token: 0x06001405 RID: 5125 RVA: 0x000C1240 File Offset: 0x000C0240
		public ExcelColors ForeGroundKnownColor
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
				return (this.Interior as XlsChartInterior).ForegroundKnownColor;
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
				(this.Interior as XlsChartInterior).ForegroundKnownColor = value;
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06001406 RID: 5126 RVA: 0x000C128C File Offset: 0x000C028C
		// (set) Token: 0x06001407 RID: 5127 RVA: 0x000C12D4 File Offset: 0x000C02D4
		public Color BackGroundColor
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
				return this.Interior.BackgroundColor;
			}
			set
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
				this.Interior.BackgroundColor = value;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06001408 RID: 5128 RVA: 0x000C131C File Offset: 0x000C031C
		// (set) Token: 0x06001409 RID: 5129 RVA: 0x000C1364 File Offset: 0x000C0364
		public ExcelColors BackGroundKnownColor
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
				return this.Interior.BackgroundKnownColor;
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
				this.Interior.BackgroundKnownColor = value;
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x000C13AC File Offset: 0x000C03AC
		public OColor BackGroundColorObject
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
				return (this.Interior as XlsChartInterior).BackgroundColorObject;
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x0600140B RID: 5131 RVA: 0x000C13F8 File Offset: 0x000C03F8
		// (set) Token: 0x0600140C RID: 5132 RVA: 0x000C1440 File Offset: 0x000C0440
		public ExcelPatternType Pattern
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
				return this.Interior.Pattern;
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
				this.Interior.Pattern = value;
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x0600140D RID: 5133 RVA: 0x000C1488 File Offset: 0x000C0488
		// (set) Token: 0x0600140E RID: 5134 RVA: 0x000C14D0 File Offset: 0x000C04D0
		public bool IsAutomaticFormat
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
				return this.Interior.UseDefaultFormat;
			}
			set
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
				this.Interior.UseDefaultFormat = value;
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x0600140F RID: 5135 RVA: 0x000C1518 File Offset: 0x000C0518
		// (set) Token: 0x06001410 RID: 5136 RVA: 0x000C1564 File Offset: 0x000C0564
		public bool Visible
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
				return this.Interior.Pattern != ExcelPatternType.None;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00A2;
					case 2:
						if (this.Interior.Pattern == ExcelPatternType.None)
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						goto IL_0082;
					case 4:
						goto IL_006B;
					}
					if (!value)
					{
						this.Interior.Pattern = ExcelPatternType.None;
						num = 4;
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
						num = 3;
						continue;
					}
					IL_0082:
					num = 2;
				}
				IL_006B:
				if (true)
				{
				}
				return;
				IL_00A2:
				this.Interior.Pattern = ExcelPatternType.Solid;
			}
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x000C1618 File Offset: 0x000C0618
		public XlsChartDropBar Clone(object parent)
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
			XlsChartDropBar xlsChartDropBar = (XlsChartDropBar)base.MemberwiseClone();
			xlsChartDropBar.SetParent(parent);
			xlsChartDropBar.ᜀ();
			xlsChartDropBar.ᜀ = (sprᡘ)spr\u1CD3.ᜀ(this.ᜀ);
			xlsChartDropBar.ᜁ = (XlsChartBorder)spr\u1CD3.ᜀ(this.ᜁ, this);
			xlsChartDropBar.ᜂ = (XlsChartInterior)spr\u1CD3.ᜀ(this.ᜂ, this);
			return xlsChartDropBar;
		}

		// Token: 0x04000EBF RID: 3775
		private sprᡘ ᜀ;

		// Token: 0x04000EC0 RID: 3776
		private XlsChartBorder ᜁ;

		// Token: 0x04000EC1 RID: 3777
		private XlsChartInterior ᜂ;

		// Token: 0x04000EC2 RID: 3778
		private bool[] \u25D8\u00A0\u0099\u0085;

		// Token: 0x04000EC3 RID: 3779
		private XlsWorkbook ᜃ;

		// Token: 0x04000EC4 RID: 3780
		private spr\u2436 ᜄ;

		// Token: 0x04000EC5 RID: 3781
		private Format3D ᜅ;

		// Token: 0x04000EC6 RID: 3782
		private long[] \u2460\u00A9\u008D\u009F;

		// Token: 0x04000EC7 RID: 3783
		private ChartShadow ᜆ;
	}
}
