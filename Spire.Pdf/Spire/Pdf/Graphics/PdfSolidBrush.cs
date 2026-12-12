using System;
using Spire.Pdf.Actions;
using Spire.Pdf.ColorSpace;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents a brush that fills any object with a solid colour.
	/// </summary>
	// Token: 0x02000EF1 RID: 3825
	public sealed class PdfSolidBrush : PdfBrush
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="color">The color.</param>
		// Token: 0x06007102 RID: 28930 RVA: 0x005B8F7C File Offset: 0x005B7F7C
		public PdfSolidBrush(PdfRGBColor color)
		{
			this.ᜀ = color;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="color">color</param>
		// Token: 0x06007103 RID: 28931 RVA: 0x005B8F98 File Offset: 0x005B7F98
		public PdfSolidBrush(PdfComplexColor color)
		{
			int num = 12;
			base..ctor();
			PdfColorSpaces colorSpace = color.ColorSpace;
			this.ᜃ = color;
			if (color is PdfCalRGBColor)
			{
				PdfCalRGBColor pdfCalRGBColor = color as PdfCalRGBColor;
				this.ᜀ = new PdfRGBColor((byte)pdfCalRGBColor.Red, (byte)pdfCalRGBColor.Green, (byte)pdfCalRGBColor.Blue);
				return;
			}
			if (color is PdfCalGrayColor)
			{
				PdfCalGrayColor pdfCalGrayColor = color as PdfCalGrayColor;
				this.ᜀ = new PdfRGBColor((float)((byte)pdfCalGrayColor.Gray));
				this.ᜀ.Gray = Convert.ToSingle(pdfCalGrayColor.Gray);
				return;
			}
			if (color is PdfLabColor)
			{
				PdfLabColor pdfLabColor = color as PdfLabColor;
				this.ᜀ = new PdfRGBColor((byte)pdfLabColor.L, (byte)pdfLabColor.A, (byte)pdfLabColor.B);
				return;
			}
			if (color is PdfICCColor)
			{
				PdfICCColor pdfICCColor = color as PdfICCColor;
				if (pdfICCColor.ColorSpaces.AlternateColorSpace is PdfCalGrayColorSpace)
				{
					this.ᜀ = new PdfRGBColor((float)((byte)pdfICCColor.ColorComponents[0]));
					this.ᜀ.Gray = Convert.ToSingle(pdfICCColor.ColorComponents[0]);
					return;
				}
				if (pdfICCColor.ColorSpaces.AlternateColorSpace is PdfCalRGBColorSpace)
				{
					this.ᜀ = new PdfRGBColor((byte)pdfICCColor.ColorComponents[0], (byte)pdfICCColor.ColorComponents[1], (byte)pdfICCColor.ColorComponents[2]);
					return;
				}
				if (pdfICCColor.ColorSpaces.AlternateColorSpace is PdfLabColorSpace)
				{
					this.ᜀ = new PdfRGBColor((byte)pdfICCColor.ColorComponents[0], (byte)pdfICCColor.ColorComponents[1], (byte)pdfICCColor.ColorComponents[2]);
					return;
				}
				if (!(pdfICCColor.ColorSpaces.AlternateColorSpace is PdfDeviceColorSpace))
				{
					this.ᜀ = new PdfRGBColor((byte)pdfICCColor.ColorComponents[0], (byte)pdfICCColor.ColorComponents[1], (byte)pdfICCColor.ColorComponents[2]);
					return;
				}
				PdfDeviceColorSpace pdfDeviceColorSpace = pdfICCColor.ColorSpaces.AlternateColorSpace as PdfDeviceColorSpace;
				string text = pdfDeviceColorSpace.DeviceColorSpaceType.ToString();
				if (text == PdfNamedAction.b("\ud889쮋첍", num))
				{
					this.ᜀ = new PdfRGBColor((byte)pdfICCColor.ColorComponents[0], (byte)pdfICCColor.ColorComponents[1], (byte)pdfICCColor.ColorComponents[2]);
					return;
				}
				if (text == PdfNamedAction.b("춉ﺋ\uef8d\ue98f솑\uf793\uf795\uf497ﾙ", num))
				{
					this.ᜀ = new PdfRGBColor((float)((byte)pdfICCColor.ColorComponents[0]));
					this.ᜀ.Gray = Convert.ToSingle(pdfICCColor.ColorComponents[0]);
					return;
				}
				if (text == PdfNamedAction.b("즉솋힍\udb8f", num))
				{
					this.ᜀ = new PdfRGBColor((float)pdfICCColor.ColorComponents[0], (float)pdfICCColor.ColorComponents[1], (float)pdfICCColor.ColorComponents[2], (float)pdfICCColor.ColorComponents[3]);
					return;
				}
			}
			else
			{
				if (color is PdfSeparationColor)
				{
					PdfSeparationColor pdfSeparationColor = color as PdfSeparationColor;
					this.ᜀ.Gray = (float)pdfSeparationColor.Tint;
					return;
				}
				if (color is PdfKnownColor)
				{
					PdfKnownColor pdfKnownColor = color as PdfKnownColor;
					this.ᜀ.G = (byte)pdfKnownColor.SelectColorIndex;
				}
			}
		}

		// Token: 0x06007104 RID: 28932 RVA: 0x005B92EC File Offset: 0x005B82EC
		internal PdfSolidBrush(PdfRGBColor A_0, bool A_1)
			: this(A_0)
		{
			this.ᜂ = A_1;
		}

		// Token: 0x06007105 RID: 28933 RVA: 0x005B9308 File Offset: 0x005B8308
		private PdfSolidBrush()
			: this(new PdfRGBColor(0, 0, 0))
		{
		}

		/// <summary>
		/// Gets or sets the color of the brush.
		/// </summary>
		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06007106 RID: 28934 RVA: 0x005B9324 File Offset: 0x005B8324
		// (set) Token: 0x06007107 RID: 28935 RVA: 0x005B9368 File Offset: 0x005B8368
		public PdfRGBColor Color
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
				return this.ᜀ;
			}
			set
			{
				int num = 8;
				if (this.ᜂ)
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
						throw new ArgumentException(PdfNamedAction.b("\ue585\ue987\ue489겋\ue08dﾏ\ue691뒓\uf595\uf097ﮙ\uf29b劣얟芡춣쮥얧\udfa9\ud8ab쾭튯\udeb1톳隵ힷ\ud8b9횻\udbbdꎿ뛁\ueac3", num), PdfNamedAction.b("얅\ue787\ue689\ue38bﲍ", num));
					}
				}
				this.ᜀ = value;
			}
		}

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06007108 RID: 28936 RVA: 0x005B93E0 File Offset: 0x005B83E0
		// (set) Token: 0x06007109 RID: 28937 RVA: 0x005B9424 File Offset: 0x005B8424
		internal PdfComplexColor Colorspaces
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
				this.ᜃ = value;
			}
		}

		// Token: 0x0600710A RID: 28938 RVA: 0x005B9468 File Offset: 0x005B8468
		internal override bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace)
		{
			int num = 13;
			int num2 = 12;
			bool flag;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00D3;
				case 1:
					goto IL_0068;
				case 2:
				{
					PdfSolidBrush pdfSolidBrush;
					if (pdfSolidBrush != null)
					{
						num2 = 4;
						continue;
					}
					brush.ResetChanges(streamWriter);
					streamWriter.ᜁ(this.ᜀ, currentColorSpace, false);
					flag = true;
					num2 = 11;
					continue;
				}
				case 3:
					if (brush == null)
					{
						num2 = 13;
						continue;
					}
					num2 = 6;
					continue;
				case 4:
					num2 = 5;
					continue;
				case 5:
				{
					PdfSolidBrush pdfSolidBrush;
					if (!(pdfSolidBrush.Color != this.Color))
					{
						num2 = 15;
						continue;
					}
					goto IL_00D8;
				}
				case 6:
					if (brush != this)
					{
						num2 = 9;
						continue;
					}
					return flag;
				case 7:
					goto IL_00F4;
				case 8:
				{
					PdfSolidBrush pdfSolidBrush;
					if (pdfSolidBrush.ᜁ != currentColorSpace)
					{
						num2 = 16;
						continue;
					}
					return flag;
				}
				case 9:
				{
					PdfSolidBrush pdfSolidBrush = brush as PdfSolidBrush;
					num2 = 2;
					continue;
				}
				case 10:
					if (getResources == null)
					{
						num2 = 0;
						continue;
					}
					flag = false;
					num2 = 3;
					continue;
				case 11:
					return flag;
				case 13:
					if (true)
					{
					}
					flag = true;
					streamWriter.ᜁ(this.ᜀ, currentColorSpace, false);
					num2 = 14;
					continue;
				case 14:
					return flag;
				case 15:
					num2 = 8;
					continue;
				case 16:
					goto IL_00D8;
				}
				if (streamWriter == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 10;
				continue;
				IL_00D8:
				flag = true;
				streamWriter.ᜁ(this.ᜀ, currentColorSpace, false);
				num2 = 7;
			}
			IL_0068:
			throw new ArgumentNullException(PdfNamedAction.b("\uf88a歷ﶎ\uf490\uf292\uf894삖\ueb98\uf29a\ue99c爵펠", num));
			IL_00D3:
			throw new ArgumentNullException(PdfNamedAction.b("\uec8a\ue88cﮎ쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num));
			IL_00F4:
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
			return flag;
		}

		// Token: 0x0600710B RID: 28939 RVA: 0x005B9678 File Offset: 0x005B8678
		internal override bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace, bool check)
		{
			int num = 4;
			int num2 = 10;
			bool flag;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00E0;
				case 1:
					num2 = 14;
					continue;
				case 2:
					goto IL_00DB;
				case 3:
				{
					PdfSolidBrush pdfSolidBrush;
					if (pdfSolidBrush != null)
					{
						num2 = 1;
						continue;
					}
					brush.ResetChanges(streamWriter);
					streamWriter.ᜁ(this.ᜀ, currentColorSpace, false);
					flag = true;
					num2 = 6;
					continue;
				}
				case 4:
					num2 = 15;
					continue;
				case 5:
					if (brush == null)
					{
						num2 = 16;
						continue;
					}
					num2 = 8;
					continue;
				case 6:
					return flag;
				case 7:
					return flag;
				case 8:
					if (brush != this)
					{
						num2 = 13;
						continue;
					}
					return flag;
				case 9:
					goto IL_0068;
				case 11:
					if (getResources == null)
					{
						num2 = 2;
						continue;
					}
					flag = false;
					num2 = 5;
					continue;
				case 12:
					goto IL_00FD;
				case 13:
				{
					PdfSolidBrush pdfSolidBrush = brush as PdfSolidBrush;
					num2 = 3;
					continue;
				}
				case 14:
				{
					PdfSolidBrush pdfSolidBrush;
					if (!(pdfSolidBrush.Color != this.Color))
					{
						num2 = 4;
						continue;
					}
					goto IL_00E0;
				}
				case 15:
				{
					PdfSolidBrush pdfSolidBrush;
					if (pdfSolidBrush.ᜁ != currentColorSpace)
					{
						num2 = 0;
						continue;
					}
					return flag;
				}
				case 16:
					flag = true;
					streamWriter.ᜀ(this.ᜀ, currentColorSpace, false, false);
					num2 = 7;
					continue;
				}
				if (streamWriter == null)
				{
					num2 = 9;
					continue;
				}
				if (true)
				{
				}
				num2 = 11;
				continue;
				IL_00E0:
				flag = true;
				streamWriter.ᜀ(this.ᜀ, currentColorSpace, false, false);
				num2 = 12;
			}
			IL_0068:
			throw new ArgumentNullException(PdfNamedAction.b("\uf181\uf083\uf485\ued87\ueb89\ue18b\ud98d\ue28fﮑ\ue093\uf395\uea97", num));
			IL_00DB:
			throw new ArgumentNullException(PdfNamedAction.b("\ue581\ue183\uf285\uda87\uef89ﾋ\ue18d\ue58f\ue091\uf793\uf395\ueb97", num));
			IL_00FD:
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
			return flag;
		}

		// Token: 0x0600710C RID: 28940 RVA: 0x005B988C File Offset: 0x005B888C
		internal override bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace, bool check, bool iccbased)
		{
			int num = 1;
			int num2 = 4;
			for (;;)
			{
				bool flag;
				switch (num2)
				{
				case 0:
					if (brush != this)
					{
						num2 = 5;
						continue;
					}
					return flag;
				case 1:
				{
					PdfSolidBrush pdfSolidBrush;
					if (pdfSolidBrush.ᜁ != currentColorSpace)
					{
						num2 = 13;
						continue;
					}
					return flag;
				}
				case 2:
					return flag;
				case 3:
					num2 = 14;
					continue;
				case 5:
				{
					if (true)
					{
					}
					PdfSolidBrush pdfSolidBrush = brush as PdfSolidBrush;
					num2 = 7;
					continue;
				}
				case 6:
					return flag;
				case 7:
				{
					PdfSolidBrush pdfSolidBrush;
					if (pdfSolidBrush != null)
					{
						num2 = 3;
						continue;
					}
					brush.ResetChanges(streamWriter);
					streamWriter.ᜁ(this.ᜀ, currentColorSpace, false);
					flag = true;
					num2 = 6;
					continue;
				}
				case 8:
					goto IL_00DB;
				case 9:
					return flag;
				case 10:
					flag = true;
					streamWriter.ᜀ(this.ᜀ, currentColorSpace, false, false, false);
					num2 = 2;
					continue;
				case 11:
					if (brush == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 0;
					continue;
				case 12:
					num2 = 1;
					continue;
				case 13:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E0;
					default:
						if (false)
						{
						}
						goto IL_00E0;
					}
					break;
				case 14:
				{
					PdfSolidBrush pdfSolidBrush;
					if (!(pdfSolidBrush.Color != this.Color))
					{
						num2 = 12;
						continue;
					}
					goto IL_00E0;
				}
				case 15:
					if (getResources == null)
					{
						num2 = 8;
						continue;
					}
					flag = false;
					num2 = 11;
					continue;
				case 16:
					goto IL_0068;
				}
				if (streamWriter == null)
				{
					num2 = 16;
					continue;
				}
				num2 = 15;
				continue;
				IL_00E0:
				flag = true;
				streamWriter.ᜀ(this.ᜀ, currentColorSpace, false, false, false);
				num2 = 9;
			}
			IL_0068:
			throw new ArgumentNullException(PdfNamedAction.b("౾\uf580\uf182\ue084\ue686\ue488\udc8aﾌ\ue68e\ue590\uf692\ue794", num));
			IL_00DB:
			throw new ArgumentNullException(PdfNamedAction.b("\u187e\ue480\uf782힄\ue286愈\ue48a\uf88cﶎ\uf290\uf692\ue694", num));
		}

		// Token: 0x0600710D RID: 28941 RVA: 0x005B9AA0 File Offset: 0x005B8AA0
		internal override bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace, bool check, bool iccbased, bool indexed)
		{
			int num = 13;
			int num2 = 7;
			for (;;)
			{
				bool flag;
				switch (num2)
				{
				case 0:
					flag = true;
					streamWriter.ᜀ(this.ᜀ, currentColorSpace, false, false, false, false);
					num2 = 15;
					continue;
				case 1:
					goto IL_00D0;
				case 2:
					num2 = 3;
					continue;
				case 3:
				{
					PdfSolidBrush pdfSolidBrush;
					if (!(pdfSolidBrush.Color != this.Color))
					{
						num2 = 11;
						continue;
					}
					goto IL_00D5;
				}
				case 4:
				{
					PdfSolidBrush pdfSolidBrush;
					if (pdfSolidBrush.ᜁ != currentColorSpace)
					{
						num2 = 9;
						continue;
					}
					return flag;
				}
				case 5:
				{
					PdfSolidBrush pdfSolidBrush;
					if (pdfSolidBrush != null)
					{
						num2 = 2;
						continue;
					}
					brush.ResetChanges(streamWriter);
					streamWriter.ᜁ(this.ᜀ, currentColorSpace, false);
					flag = true;
					num2 = 12;
					continue;
				}
				case 6:
				{
					PdfSolidBrush pdfSolidBrush = brush as PdfSolidBrush;
					num2 = 5;
					continue;
				}
				case 8:
					if (brush != this)
					{
						num2 = 6;
						continue;
					}
					return flag;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D5;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						goto IL_00D5;
					}
					break;
				case 10:
					return flag;
				case 11:
					num2 = 4;
					continue;
				case 12:
					return flag;
				case 13:
					if (brush == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 8;
					continue;
				case 14:
					goto IL_0068;
				case 15:
					return flag;
				case 16:
					if (getResources == null)
					{
						num2 = 1;
						continue;
					}
					flag = false;
					num2 = 13;
					continue;
				}
				if (streamWriter == null)
				{
					num2 = 14;
					continue;
				}
				num2 = 16;
				continue;
				IL_00D5:
				flag = true;
				streamWriter.ᜀ(this.ᜀ, currentColorSpace, false, false, false, false);
				num2 = 10;
			}
			IL_0068:
			throw new ArgumentNullException(PdfNamedAction.b("\uf88a歷ﶎ\uf490\uf292\uf894삖\ueb98\uf29a\ue99c爵펠", num));
			IL_00D0:
			throw new ArgumentNullException(PdfNamedAction.b("\uec8a\ue88cﮎ쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num));
		}

		// Token: 0x0600710E RID: 28942 RVA: 0x005B9CB8 File Offset: 0x005B8CB8
		internal override void ResetChanges(sprℂ streamWriter)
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
			streamWriter.ᜁ(new PdfRGBColor(0, 0, 0), PdfColorSpace.RGB, false);
		}

		/// <summary>
		/// Creates a new copy of a brush.
		/// </summary>
		/// <returns>A new instance of the Brush class.</returns>
		// Token: 0x0600710F RID: 28943 RVA: 0x005B9D04 File Offset: 0x005B8D04
		public override PdfBrush Clone()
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
			return base.MemberwiseClone() as PdfSolidBrush;
		}

		// Token: 0x04005DA4 RID: 23972
		private PdfRGBColor ᜀ;

		// Token: 0x04005DA5 RID: 23973
		private PdfColorSpace ᜁ;

		// Token: 0x04005DA6 RID: 23974
		private float \u2460\u00AD\u00A6\u0087;

		// Token: 0x04005DA7 RID: 23975
		private bool ᜂ;

		// Token: 0x04005DA8 RID: 23976
		private PdfComplexColor ᜃ;
	}
}
