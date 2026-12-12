using System;
using System.Drawing;
using Spire.Xls.Core;
using Spire.Xls.Core.Interfaces;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Parser.Biff_Records.Charts;

namespace Spire.Xls
{
	/// <summary>
	/// Represents chart shadow object
	/// </summary>
	// Token: 0x0200005F RID: 95
	public class ChartShadow : XlsObject, IShadow, ICloneParent
	{
		// Token: 0x0600094C RID: 2380 RVA: 0x0005CBF0 File Offset: 0x0005BBF0
		internal ChartShadow(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜂ();
			this.ᜀ();
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0005CC1C File Offset: 0x0005BC1C
		private void ᜂ()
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
			this.ᜉ = new OColor(spr\u1D39.ᜂ);
			this.ᜉ.AfterChange += this.ᜁ;
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0005CC80 File Offset: 0x0005BC80
		private void ᜁ()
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
			ExcelColors excelColors = this.ᜉ.ᜂ(this.ᜁ);
			this.ShadowFormat.ᜁ((ushort)excelColors);
			this.ShadowFormat.ᜀ(excelColors == ExcelColors.Black);
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x0005CCF0 File Offset: 0x0005BCF0
		[CLSCompliant(false)]
		internal sprᣐ ShadowFormat
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0057;
					case 1:
						this.ᜆ = (sprᣐ)spr\u175E.ᜀ(TBIFFRecord.ChartMarkerFormat);
						this.ᜆ.ᜁ(true);
						num = 0;
						continue;
					}
					if (this.ᜆ != null)
					{
						goto IL_0087;
					}
					num = 1;
				}
				IL_0057:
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
					break;
				}
				IL_0087:
				return this.ᜆ;
			}
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0005CD8C File Offset: 0x0005BD8C
		private void ᜀ()
		{
			int num = 1;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				this.ᜁ = (XlsWorkbook)base.FindParent(typeof(XlsWorkbook));
				if (this.ᜁ != null)
				{
					return;
				}
				break;
			}
			if (true)
			{
			}
			throw new ApplicationException(RecordTableEnumerator.b("吶堸唺匼倾㕀捂⍄⹆❈⽊浌㽎ぐ⅒ご㥖ⵘ筚㉜㵞ୠ٢٤፦\u1a68䕪", num));
		}

		/// <summary>
		/// Gets or sets the shadow outer type.
		/// </summary>
		/// <value>The shadow outer presets.</value>
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x0005CE0C File Offset: 0x0005BE0C
		// (set) Token: 0x06000952 RID: 2386 RVA: 0x0005CE54 File Offset: 0x0005BE54
		public XLSXChartShadowOuterType ShadowOuterType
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
				return this.ᜀ.ShadowOuterType;
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_004B;
					case 2:
						this.ᜀ.ShadowOuterType = value;
						num = 1;
						continue;
					}
					if (true)
					{
					}
					if (value == this.ShadowOuterType)
					{
						return;
					}
					num = 2;
				}
				IL_004B:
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
			}
		}

		/// <summary>
		/// Gets or sets the shadow inner type.
		/// </summary>
		/// <value>The shadow inner presets.</value>
		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x0005CED4 File Offset: 0x0005BED4
		// (set) Token: 0x06000954 RID: 2388 RVA: 0x0005CF1C File Offset: 0x0005BF1C
		public XLSXChartShadowInnerType ShadowInnerType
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
				return this.ᜀ.ShadowInnerType;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜀ.ShadowInnerType = value;
						if (true)
						{
						}
						num = 1;
						continue;
					case 1:
						goto IL_004B;
					}
					if (value == this.ShadowInnerType)
					{
						return;
					}
					num = 0;
				}
				IL_004B:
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
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this instance has custom shadow style.
		/// </summary>
		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x0005CF9C File Offset: 0x0005BF9C
		// (set) Token: 0x06000956 RID: 2390 RVA: 0x0005CFE0 File Offset: 0x0005BFE0
		public bool HasCustomStyle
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
				return this.ᜂ;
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
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Gets or sets the shadow prespective type.
		/// </summary>
		/// <value>The shadow prespective presets.</value>
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x0005D024 File Offset: 0x0005C024
		// (set) Token: 0x06000958 RID: 2392 RVA: 0x0005D06C File Offset: 0x0005C06C
		public XLSXChartPrespectiveType ShadowPrespectiveType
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
				return this.ᜀ.ShadowPrespectiveType;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜀ.ShadowPrespectiveType = value;
						num = 2;
						continue;
					case 2:
						goto IL_004B;
					}
					if (true)
					{
					}
					if (value == this.ShadowPrespectiveType)
					{
						return;
					}
					num = 0;
				}
				IL_004B:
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
			}
		}

		/// <summary>
		/// Gets or sets the transparency.
		/// </summary>
		/// <value>The transparency.</value>
		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x0005D0EC File Offset: 0x0005C0EC
		// (set) Token: 0x0600095A RID: 2394 RVA: 0x0005D130 File Offset: 0x0005C130
		public int Transparency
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
				return this.ᜃ;
			}
			set
			{
				int num = 15;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (value > 100)
						{
							num2 = 2;
							continue;
						}
						goto IL_0090;
					case 2:
						goto IL_003F;
					case 3:
						num2 = 1;
						continue;
					}
					if (value >= 0)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					IL_003F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0055;
					}
				}
				IL_0055:
				if (false)
				{
				}
				throw new NotSupportedException(RecordTableEnumerator.b("ᅄ⽆ⱈ歊㭌⹎㵐♒ご睖⩘㍚㉜⩞ൠݢ䕤զ౨䭪ཬ੮հѲ\u1074ቶ\u1778孺䵼彾검ꎂ뒄랆릈ꖊ", num));
				IL_0090:
				this.ᜃ = (100 - value) * 1000;
			}
		}

		/// <summary>
		/// Gets or sets the size of Shadow.
		/// </summary>
		/// <value>The size.</value>
		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x0005D1E0 File Offset: 0x0005C1E0
		// (set) Token: 0x0600095C RID: 2396 RVA: 0x0005D224 File Offset: 0x0005C224
		public int Size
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
				return this.ᜄ;
			}
			set
			{
				int num = 0;
				if (true)
				{
				}
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_003F;
					case 1:
						if (value > 200)
						{
							num2 = 0;
							continue;
						}
						goto IL_0093;
					case 3:
						num2 = 1;
						continue;
					}
					if (value > 0)
					{
						num2 = 3;
						continue;
					}
					IL_003F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0055;
					}
				}
				IL_0055:
				if (false)
				{
				}
				throw new NotSupportedException(RecordTableEnumerator.b("戵倷弹᰻䠽ℿ⹁ㅃ⍅桇㥉\u244b⅍╏㹑こ癕㩗㽙籛㱝՟ᙡ፣\u0365൧ѩ䱫幭偯影味䑵䡷䩹剻", num));
				IL_0093:
				this.ᜄ = value * 1000;
			}
		}

		/// <summary>
		/// Gets or sets the blur.
		/// </summary>
		/// <value>The blur.</value>
		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x0005D2D4 File Offset: 0x0005C2D4
		// (set) Token: 0x0600095E RID: 2398 RVA: 0x0005D318 File Offset: 0x0005C318
		public int Blur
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
				return this.ᜅ;
			}
			set
			{
				int num = 16;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_003F;
					case 2:
						if (value > 100)
						{
							num2 = 1;
							continue;
						}
						goto IL_0090;
					case 3:
						num2 = 2;
						continue;
					}
					if (value >= 0)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					IL_003F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0055;
					}
				}
				IL_0055:
				if (false)
				{
				}
				throw new NotSupportedException(RecordTableEnumerator.b("ቅ⁇⽉汋ᡍㅏ㹑⅓㍕硗㕙㩛繝ᑟ\u0a61ţ䙥੧٩ᥫᱭ偯űᱳ\u1975൷ᙹ\u187b幽\ue27f\ue781ꒃ\ue485\ued87ﺉﮋ\ueb8d\uf58fﲑ뒓ꚕ떗ꮙ겛꺝躟", num));
				IL_0090:
				this.ᜅ = value * 12700;
			}
		}

		/// <summary>
		/// Gets or sets the angle..
		/// </summary>
		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x0005D3C4 File Offset: 0x0005C3C4
		// (set) Token: 0x06000960 RID: 2400 RVA: 0x0005D408 File Offset: 0x0005C408
		public int Angle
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
				return this.ᜇ;
			}
			set
			{
				int num = 10;
				int num2 = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						if (value > 359)
						{
							num2 = 2;
							continue;
						}
						goto IL_0093;
					case 2:
						goto IL_003F;
					case 3:
						num2 = 0;
						continue;
					}
					if (value >= 0)
					{
						num2 = 3;
						continue;
					}
					IL_003F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0055;
					}
				}
				IL_0055:
				if (false)
				{
				}
				throw new NotSupportedException(RecordTableEnumerator.b("ᐿ⩁⅃晅㹇⭉⁋㭍㕏牑❓㹕㝗⽙せ㩝䁟aţ䙥੧ཀྵᡫᥭᕯ\u1771\u1a73噵䡷坹佻䭽륿겁", num));
				IL_0093:
				this.ᜇ = value * 60000;
			}
		}

		/// <summary>
		/// Gets or sets the color of shaow.
		/// </summary>
		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x0005D4B8 File Offset: 0x0005C4B8
		// (set) Token: 0x06000962 RID: 2402 RVA: 0x0005D504 File Offset: 0x0005C504
		public Color Color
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
				return this.ᜉ.ᜁ(this.ᜁ);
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
				this.ᜉ.ᜀ(value);
			}
		}

		/// <summary>
		/// Gets or sets the distance of Shadow.
		/// </summary>
		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x0005D54C File Offset: 0x0005C54C
		// (set) Token: 0x06000964 RID: 2404 RVA: 0x0005D590 File Offset: 0x0005C590
		public int Distance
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
				return this.ᜈ;
			}
			set
			{
				int num = 12;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0037;
					case 2:
						num2 = 3;
						continue;
					case 3:
						if (true)
						{
						}
						if (value > 200)
						{
							num2 = 0;
							continue;
						}
						goto IL_0093;
					}
					if (value >= 0)
					{
						num2 = 2;
						continue;
					}
					IL_0037:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_004D;
					}
				}
				IL_004D:
				if (false)
				{
				}
				throw new NotSupportedException(RecordTableEnumerator.b("ᙁⱃ⍅桇㱉ⵋ≍╏㝑瑓╕し㕙⥛㉝џ䉡٣\u0365䡧ࡩ५\u1a6dݯ\u1771ᅳᡵ塷䩹养䱽끿늁ꪃ", num));
				IL_0093:
				this.ᜈ = value * 12700;
			}
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0005D640 File Offset: 0x0005C640
		object ICloneParent.Clone(object parent)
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
			return this.Clone(parent);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0005D684 File Offset: 0x0005C684
		public ChartShadow Clone(object parent)
		{
			int num = 7;
			if (parent == null)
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
					throw new ArgumentNullException(RecordTableEnumerator.b("䴼帾㍀♂⭄㍆", num));
				}
			}
			if (true)
			{
			}
			ChartShadow chartShadow = (ChartShadow)base.MemberwiseClone();
			chartShadow.ᜀ = (ShadowOptions)spr\u1CD3.ᜀ(this.ᜀ);
			chartShadow.SetParent(parent);
			chartShadow.ᜀ();
			return chartShadow;
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0005D714 File Offset: 0x0005C714
		public void CustomShadowStyles(XLSXChartShadowOuterType iOuter, int iTransparency, int iSize, int iBlur, int iAngle, int iDistance, bool CustomShadowStyle)
		{
			int num = 4;
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_02B6;
				case 1:
					if (iBlur >= 0)
					{
						num2 = 12;
						continue;
					}
					goto IL_0138;
				case 2:
					if (iOuter == XLSXChartShadowOuterType.None)
					{
						num2 = 7;
						continue;
					}
					num2 = 10;
					continue;
				case 3:
					if (iDistance >= 0)
					{
						num2 = 11;
						continue;
					}
					goto IL_01C5;
				case 4:
					goto IL_016E;
				case 5:
					num2 = 9;
					continue;
				case 7:
					goto IL_0133;
				case 8:
					goto IL_0088;
				case 9:
					if (iTransparency > 100)
					{
						num2 = 18;
						continue;
					}
					num2 = 1;
					continue;
				case 10:
					if (iSize > 0)
					{
						if (true)
						{
						}
						num2 = 19;
						continue;
					}
					goto IL_0239;
				case 11:
					num2 = 16;
					continue;
				case 12:
					num2 = 23;
					continue;
				case 13:
					goto IL_01AC;
				case 14:
					if (iAngle > 359)
					{
						num2 = 17;
						continue;
					}
					num2 = 3;
					continue;
				case 15:
					if (iTransparency >= 0)
					{
						num2 = 5;
						continue;
					}
					goto IL_0170;
				case 16:
					if (iDistance > 200)
					{
						num2 = 4;
						continue;
					}
					goto IL_02BB;
				case 17:
					goto IL_0292;
				case 18:
					goto IL_026B;
				case 19:
					num2 = 22;
					continue;
				case 20:
					if (iAngle >= 0)
					{
						num2 = 21;
						continue;
					}
					goto IL_01B1;
				case 21:
					num2 = 14;
					continue;
				case 22:
					if (iSize > 200)
					{
						num2 = 13;
						continue;
					}
					num2 = 15;
					continue;
				case 23:
					if (iBlur > 100)
					{
						num2 = 0;
						continue;
					}
					num2 = 20;
					continue;
				}
				if (!CustomShadowStyle)
				{
					num2 = 8;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_0088:
			throw new NotSupportedException(RecordTableEnumerator.b("猹䠻ḽ㌿⩁⭃㍅⑇⹉汋ⱍ㕏牑❓㍕ⱗ穙⡛ⱝᕟݡ䑣ብݧ䩩ի\u036doṱᅳ᭵ᵷᑹࡻ幽\uf47f\uea81\ue183ꚅ\ueb87ﾉﾋ揄ﾏﾑ뒓\ue595\uf097ﮙ\uf89b\uf19d힟芡힣튥톧용즫", num));
			IL_0133:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0088;
			default:
				if (false)
				{
				}
				throw new NotSupportedException(RecordTableEnumerator.b("渹吻嬽怿⽁⅃㉅⁇╉⡋湍㑏㵑ㅓ╕硗㑙㍛⩝䁟\u0361ݣե൧\u1a69ᡫ乭㹯ᵱݳṵ\u1977ṹ፻ॽ", num));
			}
			IL_0138:
			throw new NotSupportedException(RecordTableEnumerator.b("渹吻嬽怿ᑁ╃⩅㵇⽉汋⅍㙏牑⁓㹕㵗穙㹛㉝ᕟၡ䑣ᕥgթᥫɭᑯ剱ᙳ፵塷\u1879\u197b\u0a7d\uf77f\ue781\ue183\ue885ꂇ몉ꆋ뾍ꂏꊑ붓", num));
			IL_016E:
			goto IL_01C5;
			IL_0170:
			throw new NotSupportedException(RecordTableEnumerator.b("渹吻嬽怿ᑁ╃⩅㵇⽉汋⅍㙏牑⁓㹕㵗穙⡛ⱝşౡᝣᙥ१ᡩ५m፯ୱ味յၷᕹॻች\ue47fꊁ\ue683\ue385ꢇ\ue889\ue98b揄\ue78f\uf791\uf193\uf895낗ꪙ놛꾝邟銡趣", num));
			IL_01AC:
			goto IL_0239;
			IL_01B1:
			throw new NotSupportedException(RecordTableEnumerator.b("渹吻嬽怿ᑁ╃⩅㵇⽉汋⅍㙏牑⁓㹕㵗穙㵛そݟ\u0e61ţ䙥᭧ɩ\u036b\u1b6dᱯᙱ味ᑵᵷ婹ṻ᭽\uf47f\uf581\ue183\ue385\ue687ꊉ벋ꎍꎏꞑ궓뾕", num));
			IL_01C5:
			throw new NotSupportedException(RecordTableEnumerator.b("渹吻嬽怿ᑁ╃⩅㵇⽉汋⅍㙏牑⁓㹕㵗穙㡛㝝\u135fᙡգࡥ୧ཀྵ䱫ᵭᡯᵱų\u1a75ᱷ婹ṻ᭽ꁿ\ue081\ue183\uf285ﾇ\uef89\ue98b\ue08d뢏ꊑ릓꒕ꢗꪙ떛", num));
			IL_0239:
			throw new NotSupportedException(RecordTableEnumerator.b("渹吻嬽怿㑁╃⩅㵇⽉汋⅍㙏牑⁓㹕㵗穙⽛㝝\u1a5fݡ䑣ᕥgթᥫɭᑯ剱ᙳ፵塷\u1879\u197b\u0a7d\uf77f\ue781\ue183\ue885ꂇ몉ꆋ벍ꂏꊑ붓", num));
			IL_026B:
			goto IL_0170;
			IL_0292:
			goto IL_01B1;
			IL_02B6:
			goto IL_0138;
			IL_02BB:
			this.ᜂ = CustomShadowStyle;
			this.ᜀ.ShadowOuterType = iOuter;
			this.ᜃ = (100 - iTransparency) * 1000;
			this.ᜄ = iSize * 1000;
			this.ᜅ = iBlur * 12700;
			this.ᜇ = iAngle * 60000;
			this.ᜈ = iDistance * 12700;
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0005DA38 File Offset: 0x0005CA38
		public void CustomShadowStyles(XLSXChartShadowInnerType iInner, int iTransparency, int iBlur, int iAngle, int iDistance, bool CustomShadowStyle)
		{
			int num = 12;
			int num2 = 19;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (iAngle > 359)
					{
						num2 = 6;
						continue;
					}
					num2 = 5;
					continue;
				case 1:
					num2 = 4;
					continue;
				case 2:
					if (iTransparency > 100)
					{
						num2 = 7;
						continue;
					}
					num2 = 12;
					continue;
				case 3:
					if (iBlur <= 100)
					{
						num2 = 15;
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
						num2 = 11;
						continue;
					}
					break;
				case 4:
					if (iDistance > 200)
					{
						num2 = 18;
						continue;
					}
					goto IL_024A;
				case 5:
					if (iDistance >= 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_012E;
				case 6:
					goto IL_00A3;
				case 7:
					goto IL_01E1;
				case 8:
					num2 = 3;
					continue;
				case 9:
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 10:
					if (iTransparency >= 0)
					{
						num2 = 9;
						continue;
					}
					goto IL_01F7;
				case 11:
					goto IL_0245;
				case 12:
					if (iBlur >= 0)
					{
						num2 = 8;
						continue;
					}
					goto IL_00A8;
				case 13:
					if (iInner == XLSXChartShadowInnerType.None)
					{
						num2 = 14;
						continue;
					}
					num2 = 10;
					continue;
				case 14:
					goto IL_0109;
				case 15:
					if (iAngle >= 0)
					{
						num2 = 16;
						continue;
					}
					goto IL_01A7;
				case 16:
					num2 = 0;
					continue;
				case 17:
					goto IL_0082;
				case 18:
					goto IL_01A5;
				}
				if (!CustomShadowStyle)
				{
					num2 = 17;
					continue;
				}
				IL_00F0:
				num2 = 13;
			}
			IL_0082:
			throw new NotSupportedException(RecordTableEnumerator.b("\u0b41ぃ晅㭇≉⍋㭍㱏㙑瑓㑕㵗穙⽛㭝ᑟ䉡\u1063ᑥᵧཀྵ䱫\u1a6dὯ剱ᵳ᭵ࡷᙹ\u197b\u137d\ue57f\uec81\uf083ꚅﲇ\ue289\ue98b꺍\uf38f\ue791\ue793\ue295\uf797\uf799벛\ued9d좟쎡삣즥\udfa7誩\udfab\udaad즯\udeb1톳", num));
			IL_00A3:
			goto IL_01A7;
			IL_00A8:
			throw new NotSupportedException(RecordTableEnumerator.b("ᙁⱃ⍅桇᱉ⵋ≍╏㝑瑓㥕㹗穙⡛㙝՟䉡٣\u0a65ᵧᡩ䱫ᵭᡯᵱų\u1a75ᱷ婹ṻ᭽ꁿ\ue081\ue183\uf285ﾇ\uef89\ue98b\ue08d뢏ꊑ릓ꞕꢗꪙ떛", num));
			IL_0109:
			throw new NotSupportedException(RecordTableEnumerator.b("ᙁⱃ⍅桇❉⥋㩍㡏㵑こ癕㱗㕙㥛ⵝ䁟ౡ\u0b63ብ䡧୩ཫ൭ᕯɱs噵㙷ᕹ\u0f7bᙽ\ue17f\ue681\ueb83\uf185", num));
			IL_012E:
			throw new NotSupportedException(RecordTableEnumerator.b("ᙁⱃ⍅桇᱉ⵋ≍╏㝑瑓㥕㹗穙⡛㙝՟䉡cཥ᭧ṩ൫m፯\u1771味յၷᕹॻች\ue47fꊁ\ue683\ue385ꢇ\ue889\ue98b揄\ue78f\uf791\uf193\uf895낗ꪙ놛겝邟銡趣", num));
			IL_01A5:
			goto IL_012E;
			IL_01A7:
			throw new NotSupportedException(RecordTableEnumerator.b("ᙁⱃ⍅桇᱉ⵋ≍╏㝑瑓㥕㹗穙⡛㙝՟䉡գࡥཧ٩५乭\u036f\u1a71\u1b73\u0375ᑷṹ屻ᱽ\ue57fꊁ\ue683\ue385ﲇﶉ\ue98b\ueb8dﺏ몑꒓뮕ꮗ꾙ꖛ랝", num));
			IL_01E1:
			IL_01F7:
			throw new NotSupportedException(RecordTableEnumerator.b("ᙁⱃ⍅桇᱉ⵋ≍╏㝑瑓㥕㹗穙⡛㙝՟䉡\u1063ᑥ१ѩὫṭᅯqᅳᡵ᭷\u0379屻ൽ\ue87f\ued81\uf183\uea85\uec87ꪉ\uee8b\ueb8d낏\uf091\uf193\ue295\uef97ﾙ鍊\uf09d袟銡覣鞥颧骩薫", num));
			IL_0245:
			goto IL_00A8;
			IL_024A:
			this.ᜂ = CustomShadowStyle;
			this.ᜀ.ShadowInnerType = iInner;
			this.ᜃ = (100 - iTransparency) * 1000;
			this.ᜅ = iBlur * 12700;
			this.ᜇ = iAngle * 60000;
			this.ᜈ = iDistance * 12700;
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0005DCDC File Offset: 0x0005CCDC
		public void CustomShadowStyles(XLSXChartPrespectiveType iPerspective, int iTransparency, int iSize, int iBlur, int iAngle, int iDistance, bool CustomShadowStyle)
		{
			int num = 12;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (iAngle >= 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_01A9;
				case 1:
					if (iBlur > 100)
					{
						num2 = 20;
						continue;
					}
					num2 = 0;
					continue;
				case 2:
					if (iSize > 0)
					{
						num2 = 23;
						continue;
					}
					goto IL_0231;
				case 4:
					if (iTransparency >= 0)
					{
						num2 = 13;
						continue;
					}
					goto IL_0168;
				case 5:
					goto IL_012B;
				case 6:
					if (iSize > 200)
					{
						num2 = 10;
						continue;
					}
					num2 = 4;
					continue;
				case 7:
					num2 = 8;
					continue;
				case 8:
					if (iAngle > 359)
					{
						num2 = 21;
						continue;
					}
					num2 = 19;
					continue;
				case 9:
					num2 = 1;
					continue;
				case 10:
					goto IL_01A4;
				case 11:
					if (iDistance > 200)
					{
						num2 = 22;
						continue;
					}
					goto IL_02BB;
				case 12:
					goto IL_0088;
				case 13:
					num2 = 14;
					continue;
				case 14:
					if (iTransparency > 100)
					{
						if (true)
						{
						}
						num2 = 15;
						continue;
					}
					num2 = 18;
					continue;
				case 15:
					goto IL_026B;
				case 16:
					if (iPerspective == XLSXChartPrespectiveType.None)
					{
						num2 = 5;
						continue;
					}
					num2 = 2;
					continue;
				case 17:
					num2 = 11;
					continue;
				case 18:
					if (iBlur >= 0)
					{
						num2 = 9;
						continue;
					}
					goto IL_0130;
				case 19:
					if (iDistance >= 0)
					{
						num2 = 17;
						continue;
					}
					goto IL_01BD;
				case 20:
					goto IL_02B6;
				case 21:
					goto IL_0292;
				case 22:
					goto IL_0166;
				case 23:
					num2 = 6;
					continue;
				}
				if (!CustomShadowStyle)
				{
					num2 = 12;
				}
				else
				{
					num2 = 16;
				}
			}
			IL_0088:
			throw new NotSupportedException(RecordTableEnumerator.b("\u0b41ぃ晅㭇≉⍋㭍㱏㙑瑓㑕㵗穙⽛㭝ᑟ䉡\u1063ᑥᵧཀྵ䱫\u1a6dὯ剱ᵳ᭵ࡷᙹ\u197b\u137d\ue57f\uec81\uf083ꚅﲇ\ue289\ue98b꺍\uf38f\ue791\ue793\ue295\uf797\uf799벛\ued9d좟쎡삣즥\udfa7誩\udfab\udaad즯\udeb1톳", num));
			IL_012B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0088;
			default:
				if (false)
				{
				}
				throw new NotSupportedException(RecordTableEnumerator.b("ᙁⱃ⍅桇❉⥋㩍㡏㵑こ癕㱗㕙㥛ⵝ䁟ౡ\u0b63ብ䡧୩ཫ൭ᕯɱs噵㙷ᕹ\u0f7bᙽ\ue17f\ue681\ueb83\uf185", num));
			}
			IL_0130:
			throw new NotSupportedException(RecordTableEnumerator.b("ᙁⱃ⍅桇᱉ⵋ≍╏㝑瑓㥕㹗穙⡛㙝՟䉡٣\u0a65ᵧᡩ䱫ᵭᡯᵱų\u1a75ᱷ婹ṻ᭽ꁿ\ue081\ue183\uf285ﾇ\uef89\ue98b\ue08d뢏ꊑ릓ꞕꢗꪙ떛", num));
			IL_0166:
			goto IL_01BD;
			IL_0168:
			throw new NotSupportedException(RecordTableEnumerator.b("ᙁⱃ⍅桇᱉ⵋ≍╏㝑瑓㥕㹗穙⡛㙝՟䉡\u1063ᑥ१ѩὫṭᅯqᅳᡵ᭷\u0379屻ൽ\ue87f\ued81\uf183\uea85\uec87ꪉ\uee8b\ueb8d낏\uf091\uf193\ue295\uef97ﾙ鍊\uf09d袟銡覣鞥颧骩薫", num));
			IL_01A4:
			goto IL_0231;
			IL_01A9:
			throw new NotSupportedException(RecordTableEnumerator.b("ᙁⱃ⍅桇᱉ⵋ≍╏㝑瑓㥕㹗穙⡛㙝՟䉡գࡥཧ٩५乭\u036f\u1a71\u1b73\u0375ᑷṹ屻ᱽ\ue57fꊁ\ue683\ue385ﲇﶉ\ue98b\ueb8dﺏ몑꒓뮕ꮗ꾙ꖛ랝", num));
			IL_01BD:
			throw new NotSupportedException(RecordTableEnumerator.b("ᙁⱃ⍅桇᱉ⵋ≍╏㝑瑓㥕㹗穙⡛㙝՟䉡cཥ᭧ṩ൫m፯\u1771味յၷᕹॻች\ue47fꊁ\ue683\ue385ꢇ\ue889\ue98b揄\ue78f\uf791\uf193\uf895낗ꪙ놛겝邟銡趣", num));
			IL_0231:
			throw new NotSupportedException(RecordTableEnumerator.b("ᙁⱃ⍅桇㱉ⵋ≍╏㝑瑓㥕㹗穙⡛㙝՟䉡ᝣཥቧཀྵ䱫ᵭᡯᵱų\u1a75ᱷ婹ṻ᭽ꁿ\ue081\ue183\uf285ﾇ\uef89\ue98b\ue08d뢏ꊑ릓꒕ꢗꪙ떛", num));
			IL_026B:
			goto IL_0168;
			IL_0292:
			goto IL_01A9;
			IL_02B6:
			goto IL_0130;
			IL_02BB:
			this.ᜂ = CustomShadowStyle;
			this.ᜀ.ShadowPrespectiveType = iPerspective;
			this.ᜃ = (100 - iTransparency) * 1000;
			this.ᜄ = iSize * 1000;
			this.ᜅ = iBlur * 12700;
			this.ᜇ = iAngle * 60000;
			this.ᜈ = iDistance * 12700;
		}

		// Token: 0x040001B9 RID: 441
		private ShadowOptions ᜀ = new ShadowOptions();

		// Token: 0x040001BA RID: 442
		private XlsWorkbook ᜁ;

		// Token: 0x040001BB RID: 443
		private bool ᜂ;

		// Token: 0x040001BC RID: 444
		private int ᜃ;

		// Token: 0x040001BD RID: 445
		private float \u2593\u0093\u00A7\u0091;

		// Token: 0x040001BE RID: 446
		private int ᜄ;

		// Token: 0x040001BF RID: 447
		private int ᜅ;

		// Token: 0x040001C0 RID: 448
		private sprᣐ ᜆ;

		// Token: 0x040001C1 RID: 449
		private int ᜇ;

		// Token: 0x040001C2 RID: 450
		private int ᜈ;

		// Token: 0x040001C3 RID: 451
		private string[] \u25D9\u0091\u00A4\u00A6;

		// Token: 0x040001C4 RID: 452
		private OColor ᜉ;
	}
}
