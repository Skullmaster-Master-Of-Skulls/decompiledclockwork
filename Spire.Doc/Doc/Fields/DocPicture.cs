using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Formatting;
using Spire.Doc.Interface;
using Spire.Layouting;

namespace Spire.Doc.Fields
{
	// Token: 0x02000510 RID: 1296
	public class DocPicture : ParagraphBase, spr\u2297, IPicture
	{
		/// <summary>
		/// Gets a value indicating whether this instance has borders.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if this instance has borders; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x0600429A RID: 17050 RVA: 0x003E8E44 File Offset: 0x003E7E44
		internal bool HasBorder
		{
			get
			{
				int num = 8;
				bool flag;
				for (;;)
				{
					bool flag2;
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0250;
						default:
							if (false)
							{
							}
							if (this.PictureShape.ᜀ().ᜌ().ᜂ()
								.ᜌ())
							{
								num = 18;
								continue;
							}
							return false;
						}
						break;
					case 1:
						goto IL_02D2;
					case 2:
						flag |= this.PictureShape.ᜊ().ᜇ().ᜄ() == 0 && this.PictureShape.ᜊ().ᜃ().ᜄ() == 0 && this.PictureShape.ᜊ().ᜈ().ᜄ() == 0 && this.PictureShape.ᜊ().ᜂ().ᜄ() == 0;
						num = 9;
						continue;
					case 3:
						num = 2;
						continue;
					case 4:
						if (this.PictureShape.ᜀ().ᜌ() != null)
						{
							num = 6;
							continue;
						}
						return false;
					case 5:
						num = 15;
						continue;
					case 6:
						goto IL_0250;
					case 7:
						num = 21;
						continue;
					case 9:
						goto IL_01F4;
					case 10:
						if (this.PictureShape.ᜊ().ᜈ().ᜀ())
						{
							num = 19;
							continue;
						}
						goto IL_0141;
					case 11:
						if (this.PictureShape.ᜀ() != null)
						{
							num = 12;
							continue;
						}
						return false;
					case 12:
						num = 4;
						continue;
					case 13:
						num = 10;
						continue;
					case 14:
						flag2 = this.PictureShape.ᜊ().ᜂ().ᜀ();
						goto IL_014F;
					case 15:
						if (this.PictureShape.ᜊ().ᜃ().ᜀ())
						{
							num = 13;
							continue;
						}
						goto IL_0141;
					case 16:
						flag2 = false;
						goto IL_014F;
					case 17:
						if (this.IsShape)
						{
							num = 3;
							continue;
						}
						goto IL_01F6;
					case 18:
						num = 20;
						continue;
					case 19:
						if (true)
						{
						}
						num = 14;
						continue;
					case 20:
						if (this.PictureShape.ᜀ().ᜌ().ᜂ()
							.ᜂ())
						{
							num = 1;
							continue;
						}
						return false;
					case 21:
						if (this.PictureShape.ᜊ().ᜇ().ᜀ())
						{
							num = 5;
							continue;
						}
						goto IL_0141;
					}
					if (this.TextWrappingStyle == TextWrappingStyle.Inline)
					{
						num = 7;
						continue;
					}
					num = 11;
					continue;
					IL_0141:
					num = 16;
					continue;
					IL_014F:
					flag = flag2;
					num = 17;
					continue;
					IL_0250:
					num = 0;
				}
				IL_01F4:
				IL_01F6:
				return !flag;
				IL_02D2:
				return this.PictureShape.ᜀ().ᜌ().ᜂ()
					.ᜐ();
			}
		}

		/// <summary>
		/// Gets/Sets object borders.
		/// </summary>
		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x0600429B RID: 17051 RVA: 0x003E9144 File Offset: 0x003E8144
		// (set) Token: 0x0600429C RID: 17052 RVA: 0x003E91CC File Offset: 0x003E81CC
		internal Borders Borders
		{
			get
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
							goto IL_0070;
						case 2:
							this.ᜢ = this.ᜁ();
							goto IL_0068;
						}
						if (this.ᜢ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0072;
					}
					IL_0068:
					num = 0;
				}
				IL_0070:
				IL_0072:
				return this.ᜢ;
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
				this.ᜀ(value);
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x0600429D RID: 17053 RVA: 0x003E9210 File Offset: 0x003E8210
		// (set) Token: 0x0600429E RID: 17054 RVA: 0x003E9254 File Offset: 0x003E8254
		internal float WrapDistanceTop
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
				return this.\u1717;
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
				this.\u1717 = value;
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x0600429F RID: 17055 RVA: 0x003E9298 File Offset: 0x003E8298
		// (set) Token: 0x060042A0 RID: 17056 RVA: 0x003E92DC File Offset: 0x003E82DC
		internal float WrapDistanceBottom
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
				return this.\u1718;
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
				this.\u1718 = value;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x060042A1 RID: 17057 RVA: 0x003E9320 File Offset: 0x003E8320
		// (set) Token: 0x060042A2 RID: 17058 RVA: 0x003E9364 File Offset: 0x003E8364
		internal float WrapDistanceLeft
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
				return this.\u1719;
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
				this.\u1719 = value;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x060042A3 RID: 17059 RVA: 0x003E93A8 File Offset: 0x003E83A8
		// (set) Token: 0x060042A4 RID: 17060 RVA: 0x003E93EC File Offset: 0x003E83EC
		internal float WrapDistanceRight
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
				return this.\u171A;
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
				this.\u171A = value;
			}
		}

		/// <summary>
		/// Gets the type of the document object.
		/// </summary>
		/// <value>The type of the document object.</value>
		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x060042A5 RID: 17061 RVA: 0x003E9430 File Offset: 0x003E8430
		public override DocumentObjectType DocumentObjectType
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
				return DocumentObjectType.Picture;
			}
		}

		/// <summary>
		/// Returns or sets picture height.
		/// </summary>
		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x060042A6 RID: 17062 RVA: 0x003E9470 File Offset: 0x003E8470
		// (set) Token: 0x060042A7 RID: 17063 RVA: 0x003E94BC File Offset: 0x003E84BC
		public float Height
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
				return this.Size.Height;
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
				this.ᜀ.Height = value;
			}
		}

		/// <summary>
		/// Returns or sets picture width.
		/// </summary>
		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x060042A8 RID: 17064 RVA: 0x003E9504 File Offset: 0x003E8504
		// (set) Token: 0x060042A9 RID: 17065 RVA: 0x003E9550 File Offset: 0x003E8550
		public float Width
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
				return this.Size.Width;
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
				this.ᜀ.Width = value;
			}
		}

		/// <summary>
		/// Returns or sets picture height scale factor in percent.
		/// </summary>
		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x060042AA RID: 17066 RVA: 0x003E9598 File Offset: 0x003E8598
		// (set) Token: 0x060042AB RID: 17067 RVA: 0x003E95DC File Offset: 0x003E85DC
		public float HeightScale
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
			set
			{
				int num = 1;
				if (value <= 0f)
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
						throw new ArgumentOutOfRangeException(ClipboardData.b("㑦੨੪Ŭ੮兰ᕲᑴᑶ൸ᑺ\u0f7c彾\uec80\uf682\uf684\uf386ꦈ\ue98a\ue88c꾎\uf690\ue192\uf094\uf696\ued98ﺚ\uef9c뾞햠쮢쒤즦覨鮪", num));
					}
				}
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Returns or sets picture width scale factor in percent.
		/// </summary>
		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x060042AC RID: 17068 RVA: 0x003E9648 File Offset: 0x003E8648
		// (set) Token: 0x060042AD RID: 17069 RVA: 0x003E968C File Offset: 0x003E868C
		public float WidthScale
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
				return this.ᜁ;
			}
			set
			{
				int num = 8;
				if (value <= 0f)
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
						if (false)
						{
						}
						throw new ArgumentOutOfRangeException(ClipboardData.b("㵭፯፱ᡳ፵塷ᱹᵻᵽ\uf47f\ued81\uf683ꚅ\ue587ﾉﾋ揄낏\uf091\uf193뚕ﾗ\ue899鍊ﾝ풟잡횣蚥\udca7슩춫삭邯花", num));
					}
				}
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets internal System.Drawing.Image object.
		/// </summary>
		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x060042AE RID: 17070 RVA: 0x003E96F8 File Offset: 0x003E86F8
		public Image Image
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
				return this.ᜁ(this.ImageBytes);
			}
		}

		/// <summary>
		/// Gets image byte array.
		/// </summary>
		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x060042AF RID: 17071 RVA: 0x003E9740 File Offset: 0x003E8740
		public byte[] ImageBytes
		{
			get
			{
				if (this.\u1716 == null)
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
						return null;
					}
				}
				return this.\u1716.ᜃ();
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x060042B0 RID: 17072 RVA: 0x003E9794 File Offset: 0x003E8794
		internal sprᠾ ImageRecord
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
				return this.\u1716;
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x060042B1 RID: 17073 RVA: 0x003E97D8 File Offset: 0x003E87D8
		// (set) Token: 0x060042B2 RID: 17074 RVA: 0x003E981C File Offset: 0x003E881C
		public float Brightness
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
				return this.ᜠ;
			}
			set
			{
				int num = 4;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_003B;
					case 2:
						if (value > 100f)
						{
							num2 = 1;
							continue;
						}
						goto IL_008F;
					case 3:
						goto IL_006B;
					}
					if (value >= -100f)
					{
						num2 = 3;
						continue;
					}
					goto IL_003B;
					IL_006B:
					num2 = 2;
					continue;
					IL_003B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006B;
					default:
						goto IL_0051;
					}
				}
				IL_0051:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(ClipboardData.b("㩩ի൭ѯݱٳ፵塷\u1879\u0e7b\u177d\ue77f\uea81\uea83\ue385ﮇ黎겋\ue38d\ue58f\ue191\ue093뚕流ﾙ벛劣튟잡얣튥춧\ud8a9貫\udaad\ud8af펱\udab3隵袷骹\uddbb킽꒿\ue2c1\ua8c3꧅뿇꿉뻋\ueecd\ua4cf뫑뗓룕\uf8d7\uebd9\uecdb\ueedd", num));
				IL_008F:
				if (true)
				{
				}
				this.ᜠ = value;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x060042B3 RID: 17075 RVA: 0x003E98C8 File Offset: 0x003E88C8
		// (set) Token: 0x060042B4 RID: 17076 RVA: 0x003E990C File Offset: 0x003E890C
		public float Contrast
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
				return this.ᜟ;
			}
			set
			{
				int num = 12;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (value > 100f)
						{
							num2 = 2;
							continue;
						}
						goto IL_009A;
					case 2:
						goto IL_0043;
					case 3:
						goto IL_0073;
					}
					if (true)
					{
					}
					if (value >= -100f)
					{
						num2 = 3;
						continue;
					}
					goto IL_0043;
					IL_0073:
					num2 = 1;
					continue;
					IL_0043:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0073;
					default:
						goto IL_0059;
					}
				}
				IL_0059:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(ClipboardData.b("≱ᵳᕵ౷\u0f79\u0e7b᭽ꁿ\ue181\ueb83\ue885ﲇ\uf889\ued8bﶍ\ue48f늑煉\ue395\ueb97\uee99벛ﲝ얟芡쎣풥춧쮩\ud8ab쮭슯銱삳\udeb5\ud9b7풹鲻鎽\uf1bf\uf2c1\uf4c3\ue6c5꧇\ua4c9\ua8cb\ueecd볏뷑ꏓ돕\uaad7龎\ua8db뛝臟賡쓣ퟥ\ud8e7\udae9", num));
				IL_009A:
				this.ᜟ = value;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x060042B5 RID: 17077 RVA: 0x003E99BC File Offset: 0x003E89BC
		// (set) Token: 0x060042B6 RID: 17078 RVA: 0x003E9A00 File Offset: 0x003E8A00
		public PictureColor Color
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
				return this.ᜣ;
			}
			set
			{
				for (;;)
				{
					IL_0014:
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0052:
						num = 0;
						break;
					case 1:
						goto IL_0034;
					default:
						goto IL_0034;
					}
					for (;;)
					{
						IL_0002:
						switch (num)
						{
						case 0:
							this.ᜟ = 15f;
							this.ᜠ = 85f;
							if (true)
							{
							}
							num = 1;
							continue;
						case 1:
							return;
						case 2:
							goto IL_0049;
						}
						goto IL_0014;
					}
					IL_0049:
					if (this.ᜣ == PictureColor.Washout)
					{
						goto IL_0052;
					}
					break;
					IL_0034:
					if (false)
					{
					}
					this.ᜣ = value;
					num = 2;
					goto IL_0002;
				}
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x060042B7 RID: 17079 RVA: 0x003E9A94 File Offset: 0x003E8A94
		// (set) Token: 0x060042B8 RID: 17080 RVA: 0x003E9AD8 File Offset: 0x003E8AD8
		internal float CropFromLeft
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
				return this.\u171D;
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
				this.\u171D = value;
				this.IsCrop = true;
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x060042B9 RID: 17081 RVA: 0x003E9B24 File Offset: 0x003E8B24
		// (set) Token: 0x060042BA RID: 17082 RVA: 0x003E9B68 File Offset: 0x003E8B68
		internal float CropFromRight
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
				return this.\u171C;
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
				this.\u171C = value;
				this.IsCrop = true;
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x060042BB RID: 17083 RVA: 0x003E9BB4 File Offset: 0x003E8BB4
		// (set) Token: 0x060042BC RID: 17084 RVA: 0x003E9BF8 File Offset: 0x003E8BF8
		internal float CropFromTop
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
				return this.\u171B;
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
				this.\u171B = value;
				this.IsCrop = true;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x060042BD RID: 17085 RVA: 0x003E9C44 File Offset: 0x003E8C44
		// (set) Token: 0x060042BE RID: 17086 RVA: 0x003E9C88 File Offset: 0x003E8C88
		internal float CropFromBottom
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
				return this.\u171E;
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
				this.\u171E = value;
				this.IsCrop = true;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x060042BF RID: 17087 RVA: 0x003E9CD4 File Offset: 0x003E8CD4
		// (set) Token: 0x060042C0 RID: 17088 RVA: 0x003E9D18 File Offset: 0x003E8D18
		internal Color Chromakey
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
				return this.ᜡ;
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
				this.ᜡ = value;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x060042C1 RID: 17089 RVA: 0x003E9D5C File Offset: 0x003E8D5C
		internal Rectangle CropRectangle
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
				return this.ᜀ(new RectangleF(new PointF(0f, 0f), new SizeF((float)this.Image.Size.Width, (float)this.Image.Size.Height)));
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x060042C2 RID: 17090 RVA: 0x003E9DE0 File Offset: 0x003E8DE0
		internal bool IsPositivelyCrop
		{
			get
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.CropFromRight > 0f)
						{
							return true;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0040;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					case 1:
						if (this.CropFromTop <= 0f)
						{
							num = 5;
							continue;
						}
						return true;
					case 2:
						num = 0;
						continue;
					case 3:
						num = 1;
						continue;
					case 5:
						goto IL_007F;
					}
					goto IL_0028;
					IL_0040:
					num = 2;
					continue;
					IL_0028:
					if (true)
					{
					}
					if (this.CropFromLeft <= 0f)
					{
						goto IL_0040;
					}
					return true;
				}
				IL_007F:
				return this.CropFromBottom > 0f;
			}
		}

		/// <summary>
		/// Gets/Sets whether the object is croping.
		/// </summary>
		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x060042C3 RID: 17091 RVA: 0x003E9EB0 File Offset: 0x003E8EB0
		// (set) Token: 0x060042C4 RID: 17092 RVA: 0x003E9EF4 File Offset: 0x003E8EF4
		internal bool IsCrop
		{
			[CompilerGenerated]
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
				return this.ᜥ;
			}
			[CompilerGenerated]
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
				this.ᜥ = value;
			}
		}

		/// <summary>
		/// Gets \ sets horizontal origin of the picture.
		/// </summary>
		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x060042C5 RID: 17093 RVA: 0x003E9F38 File Offset: 0x003E8F38
		// (set) Token: 0x060042C6 RID: 17094 RVA: 0x003E9F7C File Offset: 0x003E8F7C
		public HorizontalOrigin HorizontalOrigin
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Gets \ sets absolute horizontal position of the picture.
		/// </summary>
		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x060042C7 RID: 17095 RVA: 0x003E9FC0 File Offset: 0x003E8FC0
		// (set) Token: 0x060042C8 RID: 17096 RVA: 0x003EA004 File Offset: 0x003E9004
		public VerticalOrigin VerticalOrigin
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Gets \ sets absolute horizontal position of the picture.
		/// </summary>
		/// <remarks>
		/// The value is measured in points and the position is relative to HorizontalOrigin.
		/// </remarks>
		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x060042C9 RID: 17097 RVA: 0x003EA048 File Offset: 0x003E9048
		// (set) Token: 0x060042CA RID: 17098 RVA: 0x003EA08C File Offset: 0x003E908C
		public float HorizontalPosition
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
				return this.ᜅ;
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
				this.ᜅ = value;
			}
		}

		/// <summary>
		/// Gets \ sets absolute vertical position of the picture.
		/// </summary>
		/// <remarks>
		/// The value is measured in points and the position is relative to VerticalOrigin.
		/// </remarks>
		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x060042CB RID: 17099 RVA: 0x003EA0D0 File Offset: 0x003E90D0
		// (set) Token: 0x060042CC RID: 17100 RVA: 0x003EA114 File Offset: 0x003E9114
		public float VerticalPosition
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
				return this.ᜆ;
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
				this.ᜆ = value;
			}
		}

		/// <summary>
		/// Gets \ sets text wrapping style of the picture.
		/// </summary>
		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x060042CD RID: 17101 RVA: 0x003EA158 File Offset: 0x003E9158
		// (set) Token: 0x060042CE RID: 17102 RVA: 0x003EA19C File Offset: 0x003E919C
		public TextWrappingStyle TextWrappingStyle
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
				return this.ᜇ;
			}
			set
			{
				int num = 10;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_013D;
					case 1:
						if (value != TextWrappingStyle.Inline)
						{
							num = 8;
							continue;
						}
						goto IL_005E;
					case 2:
						num = 1;
						continue;
					case 3:
						num = 9;
						continue;
					case 4:
						num = 6;
						continue;
					case 5:
						this.ᜋ = true;
						num = 7;
						continue;
					case 6:
						if (value == TextWrappingStyle.Inline)
						{
							num = 12;
							continue;
						}
						goto IL_0179;
					case 7:
						IL_00E5:
						goto IL_013D;
					case 8:
						this.PictureShape.ᜅ();
						num = 11;
						continue;
					case 9:
						if (this.ᜇ == TextWrappingStyle.Inline)
						{
							num = 2;
							continue;
						}
						goto IL_005E;
					case 11:
						goto IL_00FD;
					case 12:
						this.PictureShape.ᜇ();
						num = 13;
						continue;
					case 13:
						goto IL_0115;
					case 14:
						if (this.HasBorder)
						{
							num = 3;
							continue;
						}
						goto IL_0179;
					case 15:
						if (this.ᜇ != TextWrappingStyle.Inline)
						{
							num = 4;
							continue;
						}
						goto IL_0179;
					}
					if (value == TextWrappingStyle.Behind)
					{
						num = 5;
						continue;
					}
					this.ᜋ = false;
					num = 0;
					continue;
					IL_005E:
					if (true)
					{
					}
					num = 15;
					continue;
					IL_013D:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E5;
					default:
						if (false)
						{
						}
						num = 14;
						break;
					}
				}
				IL_00FD:
				IL_0115:
				IL_0179:
				this.ᜇ = value;
			}
		}

		/// <summary>
		/// Gets \ sets text wrapping type of the picture.
		/// </summary>
		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x060042CF RID: 17103 RVA: 0x003EA334 File Offset: 0x003E9334
		// (set) Token: 0x060042D0 RID: 17104 RVA: 0x003EA378 File Offset: 0x003E9378
		public TextWrappingType TextWrappingType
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
				return this.ᜈ;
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
				this.ᜈ = value;
			}
		}

		/// <summary>
		/// Returns or setspicture horizontal alignment.
		/// </summary>
		/// <remarks>
		/// If it is set as None, then the picture is explicitly positioned using position properties. Otherwise it is positioned according to the alignment specified. The position of the object is relative to HorizontalOrigin.
		/// </remarks>
		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x060042D1 RID: 17105 RVA: 0x003EA3BC File Offset: 0x003E93BC
		// (set) Token: 0x060042D2 RID: 17106 RVA: 0x003EA400 File Offset: 0x003E9400
		public ShapeHorizontalAlignment HorizontalAlignment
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
				return this.ᜉ;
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
				this.ᜉ = value;
			}
		}

		/// <summary>
		/// Returns or setspicture vertical alignment.
		/// </summary>
		/// <remarks>
		/// If it is set as None, then the picture is explicitly positioned using position properties. Otherwise it is positioned according to the alignment specified. The position of the object is relative to VerticalOrigin.
		/// </remarks>
		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x060042D3 RID: 17107 RVA: 0x003EA444 File Offset: 0x003E9444
		// (set) Token: 0x060042D4 RID: 17108 RVA: 0x003EA488 File Offset: 0x003E9488
		public ShapeVerticalAlignment VerticalAlignment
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
				return this.ᜊ;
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
				this.ᜊ = value;
			}
		}

		/// <summary>
		/// Gets or sets whether picture is below image.
		/// </summary>
		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x060042D5 RID: 17109 RVA: 0x003EA4CC File Offset: 0x003E94CC
		// (set) Token: 0x060042D6 RID: 17110 RVA: 0x003EA510 File Offset: 0x003E9510
		public bool IsUnderText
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
				return this.ᜋ;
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
				this.ᜋ = value;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x060042D7 RID: 17111 RVA: 0x003EA554 File Offset: 0x003E9554
		// (set) Token: 0x060042D8 RID: 17112 RVA: 0x003EA598 File Offset: 0x003E9598
		internal CharacterFormat PictureCharacterFormat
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
				return this.m_charFormat;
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
				this.m_charFormat = value;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x060042D9 RID: 17113 RVA: 0x003EA5DC File Offset: 0x003E95DC
		// (set) Token: 0x060042DA RID: 17114 RVA: 0x003EA620 File Offset: 0x003E9620
		internal int ShapeId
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
				return this.ᜌ;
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
				this.ᜌ = value;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x060042DB RID: 17115 RVA: 0x003EA664 File Offset: 0x003E9664
		// (set) Token: 0x060042DC RID: 17116 RVA: 0x003EA6A8 File Offset: 0x003E96A8
		internal bool IsHeaderPicture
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
				return this.ᜍ;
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
				this.ᜍ = value;
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x060042DD RID: 17117 RVA: 0x003EA6EC File Offset: 0x003E96EC
		// (set) Token: 0x060042DE RID: 17118 RVA: 0x003EA730 File Offset: 0x003E9730
		internal spr\u248F ShapeInfo
		{
			[CompilerGenerated]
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
				return this.ᜦ;
			}
			[CompilerGenerated]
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
				this.ᜦ = value;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x060042DF RID: 17119 RVA: 0x003EA774 File Offset: 0x003E9774
		// (set) Token: 0x060042E0 RID: 17120 RVA: 0x003EA7B8 File Offset: 0x003E97B8
		internal sprẛ PictureShape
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
				return this.ᜎ;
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
				this.ᜎ = value;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x060042E1 RID: 17121 RVA: 0x003EA7FC File Offset: 0x003E97FC
		// (set) Token: 0x060042E2 RID: 17122 RVA: 0x003EA840 File Offset: 0x003E9840
		internal spr\u1B7E ShapeBase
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
				return this.ᜤ;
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
				this.ᜤ = value;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x060042E3 RID: 17123 RVA: 0x003EA884 File Offset: 0x003E9884
		// (set) Token: 0x060042E4 RID: 17124 RVA: 0x003EA944 File Offset: 0x003E9944
		internal SizeF Size
		{
			get
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0048;
					case 1:
						if (this.ᜀ.Height < -3.4028235E+38f)
						{
							num = 0;
							continue;
						}
						goto IL_00AB;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0048;
						default:
							goto IL_0072;
						}
						break;
					case 3:
						if (true)
						{
						}
						break;
					case 4:
						num = 1;
						continue;
					}
					if (this.ᜀ.Width >= -3.4028235E+38f)
					{
						num = 4;
						continue;
					}
					IL_0048:
					this.ᜀ(this.Image);
					num = 2;
				}
				IL_0072:
				if (false)
				{
				}
				IL_00AB:
				return this.ᜀ;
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
				this.ᜀ = value;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x060042E5 RID: 17125 RVA: 0x003EA988 File Offset: 0x003E9988
		internal bool IsMetaFile
		{
			get
			{
				if (true)
				{
				}
				if (this.\u1716 != null)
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
						return this.\u1716.ᜄ();
					}
				}
				return false;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x060042E6 RID: 17126 RVA: 0x003EA9DC File Offset: 0x003E99DC
		internal List<Stream> DocxProps
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006F;
					case 1:
						goto IL_005A;
					}
					if (true)
					{
					}
					if (this.ᜏ != null)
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
						continue;
					}
					IL_005A:
					this.ᜏ = new List<Stream>();
					num = 0;
				}
				IL_006F:
				return this.ᜏ;
			}
		}

		/// <summary>
		/// Gets the alternative text.
		/// </summary>
		/// <value>The alternative text.</value>
		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x060042E7 RID: 17127 RVA: 0x003EAA60 File Offset: 0x003E9A60
		// (set) Token: 0x060042E8 RID: 17128 RVA: 0x003EAAA4 File Offset: 0x003E9AA4
		public string AlternativeText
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
				return this.ᜐ;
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
				this.ᜐ = value;
			}
		}

		/// <summary>
		/// Gets the picture title.
		/// </summary>
		/// <value>The title.</value>
		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x060042E9 RID: 17129 RVA: 0x003EAAE8 File Offset: 0x003E9AE8
		// (set) Token: 0x060042EA RID: 17130 RVA: 0x003EAB2C File Offset: 0x003E9B2C
		public string Title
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
				return this.ᜑ;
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
				this.ᜑ = value;
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x060042EB RID: 17131 RVA: 0x003EAB70 File Offset: 0x003E9B70
		// (set) Token: 0x060042EC RID: 17132 RVA: 0x003EABB4 File Offset: 0x003E9BB4
		internal Body EmbedBody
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
				return this.\u1712;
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
				this.\u1712 = value;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x060042ED RID: 17133 RVA: 0x003EABF8 File Offset: 0x003E9BF8
		// (set) Token: 0x060042EE RID: 17134 RVA: 0x003EAC3C File Offset: 0x003E9C3C
		internal bool IsShape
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
				return this.\u1713;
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
				this.\u1713 = value;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x060042EF RID: 17135 RVA: 0x003EAC80 File Offset: 0x003E9C80
		// (set) Token: 0x060042F0 RID: 17136 RVA: 0x003EACC4 File Offset: 0x003E9CC4
		internal int OrderIndex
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
				return this.\u1714;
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
				this.\u1714 = value;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x060042F1 RID: 17137 RVA: 0x003EAD08 File Offset: 0x003E9D08
		// (set) Token: 0x060042F2 RID: 17138 RVA: 0x003EAD4C File Offset: 0x003E9D4C
		internal bool LayoutInCell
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
				return this.\u1715;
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
				this.\u1715 = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Spire.Doc.Fields.DocPicture" /> class.
		/// </summary>
		/// <param name="doc">The doc.</param>
		// Token: 0x060042F3 RID: 17139 RVA: 0x003EAD90 File Offset: 0x003E9D90
		public DocPicture(IDocument doc)
			: base((Document)doc)
		{
			this.m_charFormat = new CharacterFormat(doc);
			this.m_charFormat.ᜀ(this);
			this.ᜎ = new sprẛ(doc);
			this.ᜀ.Height = float.MinValue;
			this.ᜀ.Width = float.MinValue;
		}

		// Token: 0x060042F4 RID: 17140 RVA: 0x003EAE24 File Offset: 0x003E9E24
		private new Borders ᜁ()
		{
			switch (0)
			{
			default:
			{
				Borders borders;
				for (;;)
				{
					for (;;)
					{
						if (true)
						{
						}
						borders = new Borders();
						int num = 0;
						for (;;)
						{
							uint num2;
							uint num3;
							switch (num)
							{
							case 0:
								if (this.HasBorder)
								{
									num = 11;
									continue;
								}
								return borders;
							case 1:
								if (num2 != 4294967295U)
								{
									num = 13;
									continue;
								}
								goto IL_0128;
							case 2:
								goto IL_0128;
							case 3:
								return borders;
							case 4:
								num = 5;
								continue;
							case 5:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (this.IsShape)
									{
										num = 9;
										continue;
									}
									goto IL_01B5;
								}
								break;
							case 6:
								goto IL_007F;
							case 7:
								if (num3 != 4294967295U)
								{
									num = 12;
									continue;
								}
								goto IL_007F;
							case 8:
								if (this.TextWrappingStyle == TextWrappingStyle.Inline)
								{
									num = 4;
									continue;
								}
								goto IL_01B5;
							case 9:
								borders.Left.BorderType = (BorderStyle)this.PictureShape.ᜊ().ᜃ().ᜄ();
								borders.Left.LineWidth = this.PictureShape.ᜊ().ᜃ().ᜈ();
								borders.Left.Color = this.PictureShape.ᜊ().ᜃ().ᜅ();
								borders.Top.BorderType = (BorderStyle)this.PictureShape.ᜊ().ᜂ().ᜄ();
								borders.Top.LineWidth = this.PictureShape.ᜊ().ᜂ().ᜈ();
								borders.Top.Color = this.PictureShape.ᜊ().ᜂ().ᜅ();
								borders.Right.BorderType = (BorderStyle)this.PictureShape.ᜊ().ᜈ().ᜄ();
								borders.Right.LineWidth = this.PictureShape.ᜊ().ᜈ().ᜈ();
								borders.Right.Color = this.PictureShape.ᜊ().ᜈ().ᜅ();
								borders.Bottom.BorderType = (BorderStyle)this.PictureShape.ᜊ().ᜇ().ᜄ();
								borders.Bottom.LineWidth = this.PictureShape.ᜊ().ᜇ().ᜈ();
								borders.Bottom.Color = this.PictureShape.ᜊ().ᜇ().ᜅ();
								num = 10;
								continue;
							case 10:
								return borders;
							case 11:
								num = 8;
								continue;
							case 12:
								borders.LineWidth = (float)Math.Round((double)(num3 / 12700f * 8f), 2);
								num = 6;
								continue;
							case 13:
								borders.Color = sprṡ.ᜀ(num2);
								num = 2;
								continue;
							}
							break;
							IL_007F:
							spr\u22B7 spr_u22B;
							num2 = spr_u22B.ᜀ(448);
							num = 1;
							continue;
							IL_0128:
							uint num4 = spr_u22B.ᜀ(461);
							uint num5 = spr_u22B.ᜀ(462);
							TextBoxLineStyle textBoxLineStyle = (TextBoxLineStyle)num4;
							LineDashing lineDashing = (LineDashing)num5;
							borders.BorderType = this.PictureShape.ᜀ(lineDashing, textBoxLineStyle);
							num = 3;
							continue;
							IL_01B5:
							borders.Color = global::System.Drawing.Color.Black;
							borders.BorderType = BorderStyle.Single;
							borders.LineWidth = 0.5f;
							spr_u22B = this.PictureShape.ᜀ().ᜌ();
							num3 = spr_u22B.ᜀ(459);
							num = 7;
						}
					}
				}
				return borders;
			}
			}
		}

		// Token: 0x060042F5 RID: 17141 RVA: 0x003EB1D8 File Offset: 0x003EA1D8
		private new void ᜀ(Borders A_0)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (!this.IsShape)
					{
						goto IL_0211;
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
						num = 1;
						continue;
					}
					break;
				case 1:
					goto IL_0204;
				case 2:
					num = 0;
					continue;
				}
				if (this.TextWrappingStyle != TextWrappingStyle.Inline)
				{
					goto IL_0211;
				}
				num = 2;
			}
			IL_0204:
			if (true)
			{
			}
			this.PictureShape.ᜊ().ᜃ().ᜃ((byte)A_0.Left.BorderType);
			this.PictureShape.ᜊ().ᜃ().ᜀ(A_0.Left.LineWidth);
			this.PictureShape.ᜊ().ᜃ().ᜀ(A_0.Left.Color);
			this.PictureShape.ᜊ().ᜂ().ᜃ((byte)A_0.Top.BorderType);
			this.PictureShape.ᜊ().ᜂ().ᜀ(A_0.Top.LineWidth);
			this.PictureShape.ᜊ().ᜂ().ᜀ(A_0.Top.Color);
			this.PictureShape.ᜊ().ᜈ().ᜃ((byte)A_0.Right.BorderType);
			this.PictureShape.ᜊ().ᜈ().ᜀ(A_0.Right.LineWidth);
			this.PictureShape.ᜊ().ᜈ().ᜀ(A_0.Right.Color);
			this.PictureShape.ᜊ().ᜇ().ᜃ((byte)A_0.Bottom.BorderType);
			this.PictureShape.ᜊ().ᜇ().ᜀ(A_0.Bottom.LineWidth);
			this.PictureShape.ᜊ().ᜇ().ᜀ(A_0.Bottom.Color);
			return;
			IL_0211:
			this.PictureShape.ᜀ(A_0);
		}

		/// <summary>
		/// Loads image.
		/// </summary>
		// Token: 0x060042F6 RID: 17142 RVA: 0x003EB404 File Offset: 0x003EA404
		public void LoadImage(Image image)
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
			this.ᜀ(image, true);
		}

		// Token: 0x060042F7 RID: 17143 RVA: 0x003EB448 File Offset: 0x003EA448
		internal new void ᜀ(Image A_0, bool A_1)
		{
			int num = 2;
			int num2 = 10;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0169;
				case 1:
					if (!A_0.RawFormat.Equals(global::System.Drawing.Imaging.ImageFormat.Tiff))
					{
						num2 = 2;
						continue;
					}
					goto IL_012B;
				case 2:
					num2 = 8;
					continue;
				case 3:
					goto IL_012B;
				case 4:
					goto IL_013D;
				case 5:
					this.\u1716 = new sprᠾ(DocPicture.ᜂ(A_0));
					num2 = 14;
					continue;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01C5;
					default:
						if (false)
						{
						}
						this.\u1716 = base.Document.Images.ᜀ(DocPicture.ᜀ(A_0 as Metafile), false);
						num2 = 15;
						continue;
					}
					break;
				case 7:
					if (A_0 is Metafile)
					{
						num2 = 6;
						continue;
					}
					num2 = 1;
					continue;
				case 8:
					if (!A_0.RawFormat.Equals(global::System.Drawing.Imaging.ImageFormat.Bmp))
					{
						num2 = 11;
						continue;
					}
					goto IL_012B;
				case 9:
					goto IL_0064;
				case 11:
					num2 = 13;
					continue;
				case 12:
					if (base.Document == null)
					{
						num2 = 5;
						continue;
					}
					this.\u1716 = base.Document.Images.ᜂ(DocPicture.ᜂ(A_0));
					num2 = 0;
					continue;
				case 13:
					if (A_0 is Metafile)
					{
						num2 = 3;
						continue;
					}
					num2 = 12;
					continue;
				case 14:
					goto IL_0112;
				case 15:
					goto IL_01C5;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				this.ᜀ();
				num2 = 7;
				continue;
				IL_012B:
				this.ᜁ(A_0);
				num2 = 4;
			}
			IL_0064:
			if (true)
			{
			}
			throw new ArgumentNullException(ClipboardData.b("ŧݩ൫७ᕯ", num));
			IL_0112:
			IL_013D:
			IL_0169:
			IL_01C5:
			this.ᜀ(A_0);
		}

		/// <summary>
		/// Loads image as bytes array.
		/// </summary>
		/// <param name="imageBytes"></param>
		// Token: 0x060042F8 RID: 17144 RVA: 0x003EB660 File Offset: 0x003EA660
		public void LoadImage(byte[] imageBytes)
		{
			int num = 2;
			int num2 = 2;
			Image image;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0058;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007C;
					default:
						goto IL_0124;
					}
					break;
				case 3:
					goto IL_0140;
				case 4:
					goto IL_018F;
				case 5:
					if (!this.Image.RawFormat.Equals(global::System.Drawing.Imaging.ImageFormat.Tiff))
					{
						num2 = 8;
						continue;
					}
					goto IL_0140;
				case 6:
					if (this.Image != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_00F3;
				case 7:
					num2 = 5;
					continue;
				case 8:
					num2 = 10;
					continue;
				case 9:
					if (image is Metafile)
					{
						num2 = 12;
						continue;
					}
					num2 = 6;
					continue;
				case 10:
					if (this.Image.RawFormat.Equals(global::System.Drawing.Imaging.ImageFormat.Bmp))
					{
						goto IL_007C;
					}
					goto IL_00F3;
				case 11:
					goto IL_0157;
				case 12:
					this.ᜀ(imageBytes, true);
					num2 = 4;
					continue;
				}
				if (imageBytes == null)
				{
					num2 = 0;
					continue;
				}
				this.ᜀ();
				image = this.ᜁ(imageBytes);
				num2 = 9;
				continue;
				IL_007C:
				num2 = 3;
				continue;
				IL_00F3:
				if (true)
				{
				}
				this.ᜀ(imageBytes, false);
				num2 = 1;
				continue;
				IL_0140:
				this.ᜁ(this.Image);
				num2 = 11;
			}
			IL_0058:
			throw new ArgumentNullException(ClipboardData.b("Ⅷݩ൫७ᕯ剱ᙳ\u0f75౷ό\u0f7b幽\ue37f\ue381\uea83\ue885\ue787ﺉ겋\uec8d\uf58f늑望\ue395\uf497\uf699벛\uf19d튟芡솣쮥\ud8a7\udea9햫", num));
			IL_0124:
			if (false)
			{
			}
			IL_0157:
			IL_018F:
			imageBytes = null;
			this.ᜀ(image);
		}

		// Token: 0x060042F9 RID: 17145 RVA: 0x003EB808 File Offset: 0x003EA808
		internal new void ᜀ(byte[] A_0, bool A_1)
		{
			int num = 7;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00AF:
				if (true)
				{
				}
				this.\u1716 = base.Document.Images.ᜂ(A_0);
				num2 = 5;
				break;
			default:
				if (false)
				{
				}
				num2 = 3;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1)
					{
						num2 = 1;
						continue;
					}
					goto IL_00AF;
				case 1:
					this.\u1716 = base.Document.Images.ᜀ(A_0, false);
					num2 = 2;
					continue;
				case 2:
					goto IL_0084;
				case 4:
					goto IL_0062;
				case 5:
					goto IL_00D9;
				}
				if (A_0 == null)
				{
					num2 = 4;
				}
				else
				{
					num2 = 0;
				}
			}
			IL_0062:
			throw new ArgumentNullException(ClipboardData.b("Ѭɮၰᑲ\u1074", num));
			IL_0084:
			IL_00D9:
			A_0 = null;
			this.ᜀ = new SizeF(float.MinValue, float.MinValue);
		}

		// Token: 0x060042FA RID: 17146 RVA: 0x003EB908 File Offset: 0x003EA908
		internal new void ᜀ(sprᠾ A_0)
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
			this.\u1716 = A_0;
			this.ᜀ = new SizeF((float)this.\u1716.ᜁ().Width, (float)this.\u1716.ᜁ().Height);
		}

		// Token: 0x060042FB RID: 17147 RVA: 0x003EB980 File Offset: 0x003EA980
		private new Image ᜁ(byte[] A_0)
		{
			switch (0)
			{
			default:
			{
				Image image = null;
				if (A_0 != null)
				{
					try
					{
						for (;;)
						{
							ImageTypeCheck.ImageType imageType = ImageTypeCheck.ᜀ(A_0);
							int num = 16;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (A_0[3] == 0)
									{
										num = 7;
										continue;
									}
									goto IL_02EF;
								case 1:
									if (A_0[1] == 0)
									{
										num = 5;
										continue;
									}
									goto IL_02EF;
								case 2:
									goto IL_00A5;
								case 3:
									num = 14;
									continue;
								case 4:
									A_0[A_0.Length - 2] = 0;
									num = 2;
									continue;
								case 5:
									num = 6;
									continue;
								case 6:
									if (A_0[2] == 9)
									{
										num = 21;
										continue;
									}
									goto IL_02EF;
								case 7:
								{
									byte[] array = new byte[22 + A_0.Length];
									byte[] array2 = new byte[22];
									array2[0] = 215;
									array2[1] = 205;
									array2[2] = 198;
									array2[3] = 154;
									byte[] bytes = BitConverter.GetBytes((ushort)this.Width);
									Array.Copy(bytes, 0, array2, 10, bytes.Length);
									byte[] bytes2 = BitConverter.GetBytes((ushort)this.Height);
									Array.Copy(bytes2, 0, array2, 12, bytes2.Length);
									byte[] bytes3 = BitConverter.GetBytes(35);
									Array.Copy(bytes3, 0, array2, 14, bytes3.Length);
									byte[] bytes4 = BitConverter.GetBytes(this.ᜀ(array2));
									Array.Copy(bytes4, 0, array2, 20, bytes3.Length);
									Array.Copy(array2, 0, array, 0, array2.Length);
									Array.Copy(A_0, 0, array, 22, A_0.Length);
									A_0 = array;
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0251;
									default:
										if (false)
										{
										}
										num = 12;
										continue;
									}
									break;
								}
								case 8:
									goto IL_0251;
								case 9:
									if (A_0[A_0.Length - 2] != 0)
									{
										num = 4;
										continue;
									}
									goto IL_00A5;
								case 10:
									if (A_0[A_0.Length - 1] != 59)
									{
										num = 17;
										continue;
									}
									goto IL_02EF;
								case 11:
									if (A_0[0] == 1)
									{
										num = 20;
										continue;
									}
									goto IL_02EF;
								case 12:
									goto IL_02EF;
								case 13:
									num = 9;
									continue;
								case 14:
									if (A_0.Length > 4)
									{
										num = 18;
										continue;
									}
									goto IL_02EF;
								case 15:
									if (imageType == ImageTypeCheck.ImageType.None)
									{
										num = 3;
										continue;
									}
									goto IL_02EF;
								case 16:
									if (imageType == ImageTypeCheck.ImageType.GIF)
									{
										num = 13;
										continue;
									}
									num = 15;
									continue;
								case 17:
									A_0[A_0.Length - 1] = 59;
									num = 8;
									continue;
								case 18:
									num = 11;
									continue;
								case 19:
									goto IL_030C;
								case 20:
									num = 1;
									continue;
								case 21:
									num = 0;
									continue;
								}
								break;
								IL_00A5:
								num = 10;
								continue;
								IL_02EF:
								image = Image.FromStream(new MemoryStream(A_0), true, false);
								A_0 = null;
								num = 19;
								continue;
								IL_0251:
								goto IL_02EF;
							}
						}
						IL_030C:;
					}
					catch
					{
					}
				}
				if (true)
				{
				}
				return image;
			}
			}
		}

		// Token: 0x060042FC RID: 17148 RVA: 0x003EBCD0 File Offset: 0x003EACD0
		private new ushort ᜀ(byte[] A_0)
		{
			int num2;
			ushort num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_0092:
				if (true)
				{
				}
				int num;
				if (num >= 16)
				{
					num2 = 5;
				}
				else
				{
					num3 ^= BitConverter.ToUInt16(A_0, num);
					num += 2;
					num2 = 0;
				}
				break;
			}
			default:
				if (false)
				{
				}
				num2 = 1;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008A;
				case 2:
					return 0;
				case 3:
					goto IL_008A;
				case 4:
					goto IL_0092;
				case 5:
					return num3;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num3 = BitConverter.ToUInt16(A_0, 0);
				int num = 2;
				num2 = 3;
				continue;
				IL_008A:
				num2 = 4;
			}
			return 0;
		}

		/// <summary>
		/// Add Caption for current Picture
		/// </summary>
		/// <param name="captionPosition"></param>
		/// <param name="name"></param>
		/// <param name="format"></param>
		/// <returns></returns>
		// Token: 0x060042FD RID: 17149 RVA: 0x003EBD8C File Offset: 0x003EAD8C
		public IParagraph AddCaption(string name, CaptionNumberingFormat format, CaptionPosition captionPosition)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				Paragraph paragraph;
				for (;;)
				{
					if (true)
					{
					}
					Body body = base.OwnerParagraph.Owner as Body;
					paragraph = null;
					int num2 = 4;
					for (;;)
					{
						int num3;
						int num5;
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
						{
							int num4;
							num3 = num4 + 1;
							goto IL_0257;
						}
						case 2:
							return paragraph;
						case 3:
						{
							int num4;
							num3 = num4;
							goto IL_0257;
						}
						case 4:
							if (body != null)
							{
								num2 = 11;
								continue;
							}
							return paragraph;
						case 5:
							goto IL_0116;
						case 6:
							return paragraph;
						case 7:
							if (num5 > 0)
							{
								num2 = 5;
								continue;
							}
							return paragraph;
						case 8:
						{
							if (captionPosition == CaptionPosition.AboveImage)
							{
								num2 = 9;
								continue;
							}
							base.OwnerParagraph.Format.KeepFollow = true;
							int num4;
							body.Paragraphs.Insert(num4 + 1, paragraph);
							num2 = 6;
							continue;
						}
						case 9:
							paragraph.Format.KeepFollow = true;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0116;
							default:
								if (false)
								{
								}
								num2 = 10;
								continue;
							}
							break;
						case 10:
							if (num5 != 0)
							{
								num2 = 0;
								continue;
							}
							num2 = 3;
							continue;
						case 11:
						{
							int num4 = body.Paragraphs.IndexOf(base.OwnerParagraph);
							paragraph = new Paragraph(base.Document);
							paragraph.AppendText(name + ClipboardData.b("乭", num));
							name = name.Replace(ClipboardData.b("乭", num), ClipboardData.b("ㅭ", num));
							SequenceField sequenceField = (SequenceField)paragraph.AppendField(ClipboardData.b("\u086d\u196fᕱųѵᵷ婹", num) + name, FieldType.FieldSequence);
							sequenceField.CaptionName = ClipboardData.b("\u086d\u196fᕱųѵᵷ婹", num) + name;
							sequenceField.NumberFormat = format;
							num5 = base.OwnerParagraph.Items.IndexOf(this);
							num2 = 8;
							continue;
						}
						}
						break;
						IL_0116:
						base.OwnerParagraph.Items.RemoveAt(num5);
						Paragraph paragraph2 = new Paragraph(base.Document);
						paragraph2.Items.Insert(0, this);
						int num6;
						body.Paragraphs.Insert(num6 + 1, paragraph2);
						num2 = 2;
						continue;
						IL_0257:
						num6 = num3;
						body.Paragraphs.Insert(num6, paragraph);
						num2 = 7;
					}
				}
				return paragraph;
			}
			}
		}

		// Token: 0x060042FE RID: 17150 RVA: 0x003EC024 File Offset: 0x003EB024
		protected override object CloneImpl()
		{
			DocPicture docPicture;
			for (;;)
			{
				for (;;)
				{
					docPicture = (DocPicture)base.CloneImpl();
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0057;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								docPicture.Size = this.ᜀ;
								num = 6;
								continue;
							}
							break;
						case 2:
							num = 5;
							continue;
						case 3:
							goto IL_00D8;
						case 4:
							if (docPicture.ImageRecord == null)
							{
								num = 0;
								continue;
							}
							docPicture.m_charFormat = new CharacterFormat(base.Document);
							docPicture.m_charFormat.ImportContainer(this.m_charFormat);
							docPicture.ᜎ = (sprẛ)this.PictureShape.Clone();
							docPicture.\u1716 = this.\u1716;
							num = 7;
							continue;
						case 5:
							if (this.ᜀ.Height != -3.4028235E+38f)
							{
								num = 1;
								continue;
							}
							goto IL_0059;
						case 6:
							goto IL_0059;
						case 7:
							if (this.ᜀ.Width != -3.4028235E+38f)
							{
								num = 2;
								continue;
							}
							goto IL_0059;
						case 8:
							if (true)
							{
							}
							docPicture.EmbedBody = (Body)this.EmbedBody.Clone();
							num = 3;
							continue;
						case 9:
							if (this.EmbedBody != null)
							{
								num = 8;
								continue;
							}
							goto IL_0189;
						}
						break;
						IL_0059:
						num = 9;
					}
				}
			}
			IL_0057:
			return null;
			IL_00D8:
			IL_0189:
			docPicture.ᜁ = true;
			return docPicture;
		}

		// Token: 0x060042FF RID: 17151 RVA: 0x003EC1C4 File Offset: 0x003EB1C4
		internal override void CloneRelationsTo(Document doc, OwnerHolder nextOwner)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00B0;
				case 2:
					this.\u1716 = doc.Images.ᜀ(this.\u1716.ᜂ, true);
					num = 5;
					continue;
				case 3:
					if (this.EmbedBody != null)
					{
						num = 12;
						continue;
					}
					return;
				case 4:
					if (!(nextOwner.OwnerBase is HeaderFooter))
					{
						num = 0;
						continue;
					}
					goto IL_0203;
				case 5:
					goto IL_011B;
				case 6:
					goto IL_011B;
				case 7:
					if (nextOwner is HeaderFooter)
					{
						num = 11;
						continue;
					}
					goto IL_0198;
				case 8:
					goto IL_0198;
				case 9:
					return;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F3;
					default:
						if (false)
						{
						}
						if (this.\u1716.ᜄ())
						{
							num = 2;
							continue;
						}
						this.\u1716 = doc.Images.ᜂ(this.\u1716.ᜃ());
						num = 6;
						continue;
					}
					break;
				case 11:
					goto IL_0203;
				case 12:
					this.EmbedBody.CloneRelationsTo(doc, nextOwner);
					num = 9;
					continue;
				case 13:
					goto IL_00F3;
				}
				if (nextOwner.OwnerBase != null)
				{
					num = 13;
					continue;
				}
				IL_00B0:
				num = 7;
				continue;
				IL_00F3:
				num = 4;
				continue;
				IL_011B:
				Size size;
				this.\u1716.ᜀ(size);
				global::System.Drawing.Imaging.ImageFormat imageFormat;
				this.\u1716.ᜀ(imageFormat);
				int num2;
				this.\u1716.ᜁ(num2);
				base.Document.ᜀ(doc, this);
				this.PictureShape.CloneRelationsTo(doc, nextOwner);
				this.ᜁ = false;
				if (true)
				{
				}
				num = 3;
				continue;
				IL_0198:
				size = this.\u1716.ᜁ();
				imageFormat = this.\u1716.ᜂ();
				num2 = this.\u1716.ᜆ();
				num = 10;
				continue;
				IL_0203:
				this.IsHeaderPicture = true;
				num = 8;
			}
		}

		// Token: 0x06004300 RID: 17152 RVA: 0x003EC3E8 File Offset: 0x003EB3E8
		protected override void WriteXmlAttributes(IXDLSAttributeWriter writer)
		{
			int num = 16;
			for (;;)
			{
				IL_0025:
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0298:
					writer.WriteValue(ClipboardData.b("㽵୷㉹\u197bώ\ue47f\ue781\uf683", num), this.ᜍ);
					num2 = 1;
					break;
				case 1:
					goto IL_0045;
				default:
					goto IL_0045;
				}
				for (;;)
				{
					IL_000B:
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						if (this.ᜇ != TextWrappingStyle.Inline)
						{
							num2 = 2;
							continue;
						}
						return;
					case 1:
						return;
					case 2:
						writer.WriteValue(ClipboardData.b("㹵\u1777ࡹᕻѽ\uef7f\uec81\uf083\ue785\ue487얉ﺋ\ue78d\uf78fﮑ望", num), this.ᜃ);
						writer.WriteValue(ClipboardData.b("⁵ᵷࡹࡻ\u177d\ue37f\ue381\ue883즅慎\ue389\ueb8b\ue78dﺏ", num), this.ᜄ);
						writer.WriteValue(ClipboardData.b("⁵ᵷࡹࡻ\u177d\ue37f\ue381\ue883횅\ue787黎\ue58b揄憐\ufd91望", num), this.ᜆ);
						writer.WriteValue(ClipboardData.b("㹵\u1777ࡹᕻѽ\uef7f\uec81\uf083\ue785\ue487\uda89\ue38bﶍ憐\ue691ﶓ秊\uf697", num), this.ᜅ);
						writer.WriteValue(ClipboardData.b("ⅵ\u0a77᭹౻\u0e7d\ue97f\uec81\ue383햅ﲇ\uf389\ue08b\ueb8d", num), this.ᜇ);
						writer.WriteValue(ClipboardData.b("ⅵ\u0a77᭹౻\u0e7d\ue97f\uec81\ue383튅\uf187憎\ue98b", num), this.ᜈ);
						writer.WriteValue(ClipboardData.b("㽵୷㡹\u197bች\uef7f\uf581킃\ue385\uf087ﺉ", num), this.ᜋ);
						writer.WriteValue(ClipboardData.b("㹵\u1777ࡹᕻѽ\uef7f\uec81\uf083\ue785\ue487쮉\ue08b\ue78d\uf78fﲑ煉\uf395\uf697\uee99", num), this.ᜉ);
						writer.WriteValue(ClipboardData.b("⁵ᵷࡹࡻ\u177d\ue37f\ue381\ue883입\ue487\ue389\ueb8b\ue08dﶏ\uf791望\ue295", num), this.ᜊ);
						writer.WriteValue(ClipboardData.b("╵ၷ᭹౻᭽쥿욁", num), this.ᜌ);
						num2 = 4;
						continue;
					case 3:
						goto IL_0298;
					case 4:
						if (this.ᜍ)
						{
							num2 = 3;
							continue;
						}
						return;
					}
					goto IL_0025;
				}
				IL_0045:
				if (false)
				{
				}
				base.WriteXmlAttributes(writer);
				writer.WriteValue(ClipboardData.b("ɵŷ\u0a79\u197b", num), ParagraphItemType.Picture);
				writer.WriteValue(ClipboardData.b("ŵᅷṹࡻᙽ", num), this.Size.Width);
				writer.WriteValue(ClipboardData.b("ṵᵷ፹᭻ᙽ\uf47f", num), this.Size.Height);
				writer.WriteValue(ClipboardData.b("ⅵᅷṹࡻᙽ퍿\ue181\ue583\uea85\ued87", num), this.ᜁ);
				writer.WriteValue(ClipboardData.b("㹵ᵷ፹᭻ᙽ\uf47f톁\ue783\ue785\ue487\uef89", num), this.ᜂ);
				writer.WriteValue(ClipboardData.b("㽵୷㝹\u197b\u0a7d\ue17f\ue481\ued83\uea85\ued87", num), this.ImageRecord.ᜄ());
				num2 = 0;
				goto IL_000B;
			}
		}

		// Token: 0x06004301 RID: 17153 RVA: 0x003EC694 File Offset: 0x003EB694
		protected override void ReadXmlAttributes(IXDLSAttributeReader reader)
		{
			int num = 8;
			for (;;)
			{
				base.ReadXmlAttributes(reader);
				this.ᜀ.Width = reader.ReadFloat(ClipboardData.b("ᥭ\u196fᙱsṵ", num));
				this.ᜀ.Height = reader.ReadFloat(ClipboardData.b("٭ᕯ\u1b71፳ṵ౷", num));
				this.ᜁ = reader.ReadFloat(ClipboardData.b("㥭\u196fᙱsṵ⭷\u1979ᵻች\ue57f", num));
				this.ᜂ = reader.ReadFloat(ClipboardData.b("♭ᕯ\u1b71፳ṵ౷⥹ύώ\uec7f\ue781", num));
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (reader.HasAttribute(ClipboardData.b("㵭ᡯ፱ѳ፵ㅷ㹹", num)))
						{
							num2 = 6;
							continue;
						}
						goto IL_02A8;
					case 1:
						if (reader.HasAttribute(ClipboardData.b("♭Ὧqᵳ\u0c75\u1777ᑹࡻώ\uec7f쎁\ue883\uef85\uef87\ue489\ue18b\ueb8dﺏ\ue691", num)))
						{
							num2 = 13;
							continue;
						}
						goto IL_0274;
					case 2:
						goto IL_01A2;
					case 3:
						if (reader.HasAttribute(ClipboardData.b("❭\u036f㩱ᅳ\u1775ᱷό\u0e7b", num)))
						{
							num2 = 25;
							continue;
						}
						return;
					case 4:
						if (reader.HasAttribute(ClipboardData.b("㡭ᕯqsή᭷᭹ၻㅽ\uf27f\ueb81\ue383\uef85\ue687", num)))
						{
							num2 = 28;
							continue;
						}
						goto IL_0407;
					case 5:
						return;
					case 6:
						goto IL_0346;
					case 7:
						this.ᜇ = (TextWrappingStyle)reader.ReadEnum(ClipboardData.b("㥭ɯ፱ѳٵᅷᑹ᭻\u2d7d\uf47fﮁ\ue883\ue385", num), typeof(TextWrappingStyle));
						num2 = 14;
						continue;
					case 8:
						if (reader.HasAttribute(ClipboardData.b("♭Ὧqᵳ\u0c75\u1777ᑹࡻώ\uec7f춁\uf683\uef85\uef87\ue389\ue28b", num)))
						{
							num2 = 18;
							continue;
						}
						goto IL_053C;
					case 9:
						if (reader.HasAttribute(ClipboardData.b("㡭ᕯqsή᭷᭹ၻ\u2e7d\uef7f\uf181\ued83\uf285\ue187\ue589\ue28b", num)))
						{
							num2 = 19;
							continue;
						}
						goto IL_0315;
					case 10:
						if (reader.HasAttribute(ClipboardData.b("㡭ᕯqsή᭷᭹ၻ㽽\uec7f\ueb81\ue383\ue885\ue587\uef89\ue28b揄", num)))
						{
							num2 = 26;
							continue;
						}
						goto IL_0200;
					case 11:
						goto IL_02A8;
					case 12:
						goto IL_039A;
					case 13:
						this.ᜉ = (ShapeHorizontalAlignment)reader.ReadEnum(ClipboardData.b("♭Ὧqᵳ\u0c75\u1777ᑹࡻώ\uec7f쎁\ue883\uef85\uef87\ue489\ue18b\ueb8dﺏ\ue691", num), typeof(ShapeHorizontalAlignment));
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0346;
						default:
							if (false)
							{
							}
							num2 = 32;
							continue;
						}
						break;
					case 14:
						goto IL_0508;
					case 15:
						goto IL_0315;
					case 16:
						goto IL_0200;
					case 17:
						this.ᜈ = (TextWrappingType)reader.ReadEnum(ClipboardData.b("㥭ɯ፱ѳٵᅷᑹ᭻⩽勵\uf281\ue183", num), typeof(TextWrappingType));
						num2 = 2;
						continue;
					case 18:
						this.ᜃ = (HorizontalOrigin)reader.ReadEnum(ClipboardData.b("♭Ὧqᵳ\u0c75\u1777ᑹࡻώ\uec7f춁\uf683\uef85\uef87\ue389\ue28b", num), typeof(HorizontalOrigin));
						num2 = 30;
						continue;
					case 19:
						this.ᜆ = reader.ReadFloat(ClipboardData.b("㡭ᕯqsή᭷᭹ၻ\u2e7d\uef7f\uf181\ued83\uf285\ue187\ue589\ue28b", num));
						num2 = 15;
						continue;
					case 20:
						this.ᜋ = reader.ReadBoolean(ClipboardData.b("❭\u036fぱᅳ\u1a75\u1777൹⡻᭽\uf87f\uf681", num));
						num2 = 27;
						continue;
					case 21:
						if (reader.HasAttribute(ClipboardData.b("♭Ὧqᵳ\u0c75\u1777ᑹࡻώ\uec7f튁\ueb83\uf585\ue187ﺉ\ue58b\ue18dﺏ", num)))
						{
							num2 = 31;
							continue;
						}
						goto IL_039A;
					case 22:
						goto IL_0407;
					case 23:
						if (reader.HasAttribute(ClipboardData.b("㥭ɯ፱ѳٵᅷᑹ᭻⩽勵\uf281\ue183", num)))
						{
							num2 = 17;
							continue;
						}
						goto IL_01A2;
					case 24:
						if (reader.HasAttribute(ClipboardData.b("❭\u036fぱᅳ\u1a75\u1777൹⡻᭽\uf87f\uf681", num)))
						{
							num2 = 20;
							continue;
						}
						goto IL_04D4;
					case 25:
						this.ᜍ = reader.ReadBoolean(ClipboardData.b("❭\u036f㩱ᅳ\u1775ᱷό\u0e7b", num));
						num2 = 5;
						continue;
					case 26:
						this.ᜊ = (ShapeVerticalAlignment)reader.ReadEnum(ClipboardData.b("㡭ᕯqsή᭷᭹ၻ㽽\uec7f\ueb81\ue383\ue885\ue587\uef89\ue28b揄", num), typeof(ShapeVerticalAlignment));
						num2 = 16;
						continue;
					case 27:
						goto IL_04D4;
					case 28:
						this.ᜄ = (VerticalOrigin)reader.ReadEnum(ClipboardData.b("㡭ᕯqsή᭷᭹ၻㅽ\uf27f\ueb81\ue383\uef85\ue687", num), typeof(VerticalOrigin));
						num2 = 22;
						continue;
					case 29:
						if (reader.HasAttribute(ClipboardData.b("㥭ɯ፱ѳٵᅷᑹ᭻\u2d7d\uf47fﮁ\ue883\ue385", num)))
						{
							num2 = 7;
							continue;
						}
						goto IL_0508;
					case 30:
						goto IL_053C;
					case 31:
						this.ᜅ = reader.ReadFloat(ClipboardData.b("♭Ὧqᵳ\u0c75\u1777ᑹࡻώ\uec7f튁\ueb83\uf585\ue187ﺉ\ue58b\ue18dﺏ", num));
						num2 = 12;
						continue;
					case 32:
						goto IL_0274;
					}
					break;
					IL_01A2:
					num2 = 24;
					continue;
					IL_0200:
					num2 = 0;
					continue;
					IL_0274:
					num2 = 10;
					continue;
					IL_02A8:
					num2 = 3;
					continue;
					IL_0315:
					num2 = 21;
					continue;
					IL_0346:
					this.ᜌ = reader.ReadInt(ClipboardData.b("㵭ᡯ፱ѳ፵ㅷ㹹", num));
					num2 = 11;
					continue;
					IL_039A:
					num2 = 29;
					continue;
					IL_0407:
					num2 = 9;
					continue;
					IL_04D4:
					num2 = 1;
					continue;
					IL_0508:
					num2 = 23;
					continue;
					IL_053C:
					num2 = 4;
				}
			}
		}

		// Token: 0x06004302 RID: 17154 RVA: 0x003ECC3C File Offset: 0x003EBC3C
		protected override void WriteXmlContent(IXDLSContentWriter writer)
		{
			int num = 8;
			for (;;)
			{
				if (true)
				{
				}
				base.WriteXmlContent(writer);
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
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return;
						case 1:
							if (this.\u1716 != null)
							{
								num2 = 2;
								continue;
							}
							return;
						case 2:
							writer.WriteChildBinaryElement(ClipboardData.b("ݭᵯ፱፳፵", num), this.\u1716.ᜃ());
							num2 = 0;
							continue;
						}
						break;
					}
					break;
				}
				}
			}
		}

		// Token: 0x06004303 RID: 17155 RVA: 0x003ECCE0 File Offset: 0x003EBCE0
		protected override bool ReadXmlContent(IXDLSContentReader reader)
		{
			int num = 13;
			if (true)
			{
			}
			base.ReadXmlContent(reader);
			if (!(reader.TagName == ClipboardData.b("\u1a72ᡴᙶṸṺ", num)))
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
					return false;
				}
			}
			Image image = this.ᜁ(reader.ReadChildBinaryElement());
			this.LoadImage(image);
			return true;
		}

		// Token: 0x06004304 RID: 17156 RVA: 0x003ECD60 File Offset: 0x003EBD60
		protected override void InitXDLSHolder()
		{
			int num = 0;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.XDLSHolder.AddElement(ClipboardData.b("եg୩ṫ\u0f6d፯ٱᅳѵ啷ᱹ፻౽\ued7f\ue381\uf083", num), this.m_charFormat);
			base.XDLSHolder.AddElement(ClipboardData.b("ᕥg୩ᱫ୭嵯ᑱ\u1b73ѵᕷ᭹ࡻ", num), this.ᜎ);
		}

		// Token: 0x06004305 RID: 17157 RVA: 0x003ECDE4 File Offset: 0x003EBDE4
		internal override void Close()
		{
			for (;;)
			{
				if (true)
				{
				}
				base.Close();
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.\u1716 != null)
						{
							num = 4;
							continue;
						}
						goto IL_0050;
					case 1:
						if (!base.DeepDetached)
						{
							num = 2;
							continue;
						}
						goto IL_0050;
					case 2:
					{
						sprᠾ u = this.\u1716;
						u.ᜂ(u.ᜅ() - 1);
						num = 7;
						continue;
					}
					case 3:
						return;
					case 4:
						goto IL_004E;
					case 5:
						if (this.\u1712 != null)
						{
							num = 6;
							continue;
						}
						return;
					case 6:
						this.\u1712.ᜅ();
						this.\u1712 = null;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004E;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					case 7:
						goto IL_0050;
					}
					break;
					IL_004E:
					num = 1;
					continue;
					IL_0050:
					num = 5;
				}
			}
		}

		// Token: 0x06004306 RID: 17158 RVA: 0x003ECEE4 File Offset: 0x003EBEE4
		internal new void ᜀ(byte[] A_0, byte[] A_1, bool A_2, bool A_3)
		{
			int num = 19;
			int num2 = 2;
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
						if (A_3)
						{
							num2 = 1;
							continue;
						}
						this.\u1716 = base.Document.Images.ᜂ(A_0);
						num2 = 3;
						continue;
					case 1:
						this.\u1716 = base.Document.Images.ᜀ(A_0, false);
						goto IL_0072;
					case 3:
						goto IL_00C8;
					case 4:
						goto IL_007A;
					case 5:
						goto IL_0058;
					}
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 0;
					continue;
				}
				IL_0072:
				num2 = 4;
			}
			IL_0058:
			throw new ArgumentNullException(ClipboardData.b("ၸᙺᱼ\u187e\ue480", num));
			IL_007A:
			IL_00C8:
			if (true)
			{
			}
			A_0 = null;
			this.ᜀ = new SizeF(float.MinValue, float.MinValue);
		}

		// Token: 0x06004307 RID: 17159 RVA: 0x003ECFE8 File Offset: 0x003EBFE8
		internal new static byte[] ᜀ(Metafile A_0)
		{
			int num = 12;
			Rectangle bounds;
			Bitmap bitmap;
			for (;;)
			{
				bounds = A_0.GetMetafileHeader().Bounds;
				bitmap = null;
				try
				{
					bitmap = new Bitmap(bounds.Width, bounds.Height, A_0.PixelFormat);
				}
				catch
				{
					throw new ArgumentException(ClipboardData.b("㭱ɳ\u1775ᑷ፹\u187b幽\ued7f\ue781\uf083\ue785\uee87\ue389\ue08b\ueb8d낏\uf491ﮓ\ue495\uf597ﮙ\ue89b뺝", num));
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
					goto IL_0068;
				}
			}
			IL_0068:
			if (false)
			{
			}
			Graphics graphics = Graphics.FromImage(bitmap);
			IntPtr hdc = graphics.GetHdc();
			MemoryStream memoryStream = new MemoryStream();
			Metafile metafile = new Metafile(memoryStream, hdc, EmfType.EmfPlusOnly);
			graphics.ReleaseHdc(hdc);
			Graphics graphics2 = Graphics.FromImage(metafile);
			graphics2.DrawImageUnscaled(A_0, bounds);
			graphics2.Dispose();
			metafile.Dispose();
			byte[] array = memoryStream.ToArray();
			memoryStream.Close();
			return array;
		}

		// Token: 0x06004308 RID: 17160 RVA: 0x003ED0D8 File Offset: 0x003EC0D8
		internal static byte[] ᜂ(Image A_0)
		{
			if (true)
			{
			}
			MemoryStream memoryStream = new MemoryStream();
			byte[] array;
			try
			{
				try
				{
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_00AC;
						case 2:
							if (A_0.RawFormat.Equals(global::System.Drawing.Imaging.ImageFormat.Bmp))
							{
								num = 4;
								continue;
							}
							A_0.Save(memoryStream, A_0.RawFormat);
							num = 1;
							continue;
						case 3:
							goto IL_00B7;
						case 4:
							goto IL_0093;
						case 5:
							num = 2;
							continue;
						case 6:
							goto IL_00AC;
						}
						if (!A_0.RawFormat.Equals(global::System.Drawing.Imaging.ImageFormat.Tiff))
						{
							num = 5;
							continue;
						}
						IL_0093:
						A_0.Save(memoryStream, global::System.Drawing.Imaging.ImageFormat.Png);
						num = 6;
						continue;
						IL_00AC:
						num = 3;
					}
					IL_00B7:;
				}
				catch
				{
					A_0.Save(memoryStream, global::System.Drawing.Imaging.ImageFormat.Png);
				}
				array = memoryStream.ToArray();
			}
			finally
			{
				int num = 2;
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
							goto IL_0124;
						case 1:
							((IDisposable)memoryStream).Dispose();
							goto IL_011C;
						}
						if (memoryStream != null)
						{
							num = 1;
							continue;
						}
						goto IL_0126;
					}
					IL_011C:
					num = 0;
				}
				IL_0124:
				IL_0126:;
			}
			return array;
		}

		// Token: 0x06004309 RID: 17161 RVA: 0x003ED234 File Offset: 0x003EC234
		private new void ᜁ(Image A_0)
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
					if (false)
					{
					}
					switch (num)
					{
					case 0:
					{
						sprᠾ u = this.\u1716;
						u.ᜂ(u.ᜅ() - 1);
						this.\u1716 = null;
						goto IL_0064;
					}
					case 2:
						goto IL_007E;
					}
					if (this.\u1716 != null)
					{
						num = 0;
						continue;
					}
					goto IL_0080;
				}
				IL_0064:
				if (true)
				{
				}
				num = 2;
			}
			IL_007E:
			IL_0080:
			this.\u1716 = base.Document.Images.ᜂ(DocPicture.ᜂ(A_0));
		}

		// Token: 0x0600430A RID: 17162 RVA: 0x003ED2E0 File Offset: 0x003EC2E0
		private new void ᜀ()
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜎ.ᜀ().ᜅ() != null)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					goto IL_006D;
				case 1:
				{
					sprᠾ u = this.\u1716;
					u.ᜂ(u.ᜅ() - 1);
					this.\u1716 = null;
					num = 4;
					continue;
				}
				case 2:
					this.ᜎ.ᜀ(null);
					num = 7;
					continue;
				case 4:
					goto IL_00F7;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F7;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 6:
					if (this.\u1716 != null)
					{
						num = 1;
						continue;
					}
					goto IL_00F9;
				case 7:
					goto IL_006D;
				}
				if (this.ᜎ.ᜀ() != null)
				{
					num = 5;
					continue;
				}
				IL_006D:
				num = 6;
			}
			IL_00F7:
			IL_00F9:
			this.ᜀ = new SizeF(float.MinValue, float.MinValue);
		}

		// Token: 0x0600430B RID: 17163 RVA: 0x003ED3FC File Offset: 0x003EC3FC
		void spr\u1AB8.Draw(spr\u19E0 dc, sprᦰ ltWidget)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0034;
				case 1:
					if (this.ShapeInfo != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					dc.ᜁ(this.ShapeInfo, ltWidget);
					num = 4;
					continue;
				case 4:
					goto IL_005D;
				}
				if (this.Image != null)
				{
					num = 0;
				}
				else
				{
					num = 1;
				}
			}
			IL_0034:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				dc.ᜁ(this, ltWidget, true);
				return;
			}
			IL_005D:;
		}

		// Token: 0x0600430C RID: 17164 RVA: 0x003ED4A8 File Offset: 0x003EC4A8
		SizeF spr\u2297.Measure(spr\u19E0 dc)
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
			return dc.ᜁ(this);
		}

		// Token: 0x0600430D RID: 17165 RVA: 0x003ED4EC File Offset: 0x003EC4EC
		protected override void CreateLayoutInfo()
		{
			for (;;)
			{
				this.ᜀ = new spr\u22A8(ChildrenLayoutDirection.Horizontal);
				int num = 12;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 19;
						continue;
					case 1:
						goto IL_0174;
					case 2:
						goto IL_0209;
					case 3:
						if (this.\u1715().IsInCell)
						{
							num = 11;
							continue;
						}
						goto IL_0151;
					case 4:
						if ((this.\u1715().OwnerBase as TableCell).IsFixedWidth)
						{
							num = 16;
							continue;
						}
						goto IL_0198;
					case 5:
						if (this.\u1715().IsInCell)
						{
							if (true)
							{
							}
							num = 15;
							continue;
						}
						goto IL_0198;
					case 6:
						num = 4;
						continue;
					case 7:
						goto IL_0198;
					case 8:
						if (this.TextWrappingStyle != TextWrappingStyle.InFrontOfText)
						{
							num = 0;
							continue;
						}
						goto IL_0209;
					case 9:
						this.ᜀ.ᜁ(true);
						num = 1;
						continue;
					case 10:
						if (!((spr\u1AB8)this.\u1715()).ᜀ().ᜀ())
						{
							num = 6;
							continue;
						}
						goto IL_0241;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01DC;
						default:
							if (false)
							{
							}
							num = 21;
							continue;
						}
						break;
					case 12:
						if (base.PreviousSibling is DocOleObject)
						{
							num = 9;
							continue;
						}
						goto IL_0174;
					case 13:
						this.ᜀ.ᜆ(true);
						num = 20;
						continue;
					case 14:
						this.ᜀ.ᜂ(true);
						num = 18;
						continue;
					case 15:
						goto IL_01DC;
					case 16:
						goto IL_0241;
					case 17:
						if (this.TextWrappingStyle != TextWrappingStyle.Inline)
						{
							num = 14;
							continue;
						}
						return;
					case 18:
						return;
					case 19:
						if (this.TextWrappingStyle == TextWrappingStyle.Behind)
						{
							num = 2;
							continue;
						}
						num = 5;
						continue;
					case 20:
						goto IL_0151;
					case 21:
						if ((this.\u1715().OwnerTextBody as TableCell).CellFormat.TextDirection != TextDirection.LeftToRight)
						{
							num = 13;
							continue;
						}
						goto IL_0151;
					case 22:
						goto IL_0198;
					}
					break;
					IL_0151:
					num = 17;
					continue;
					IL_0174:
					num = 8;
					continue;
					IL_0198:
					num = 3;
					continue;
					IL_01DC:
					num = 10;
					continue;
					IL_0209:
					this.ᜀ.ᜀ(false);
					num = 22;
					continue;
					IL_0241:
					this.ᜀ.ᜀ(true);
					num = 7;
				}
			}
		}

		// Token: 0x0600430E RID: 17166 RVA: 0x003ED7A8 File Offset: 0x003EC7A8
		internal Paragraph \u1715()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 4;
					continue;
				case 1:
					goto IL_010E;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_010E;
					default:
						goto IL_0066;
					}
					break;
				case 4:
					if (base.Owner.Owner.Owner is Paragraph)
					{
						num = 7;
						continue;
					}
					goto IL_0110;
				case 5:
					if (base.Owner is spr\u1AD2)
					{
						num = 1;
						continue;
					}
					goto IL_0110;
				case 6:
					if (base.Owner.Owner is sprờ)
					{
						num = 0;
						continue;
					}
					goto IL_0110;
				case 7:
					goto IL_00A2;
				}
				if (base.Owner is Paragraph)
				{
					if (true)
					{
					}
					num = 3;
					continue;
				}
				num = 5;
				continue;
				IL_010E:
				num = 6;
			}
			IL_0066:
			if (false)
			{
			}
			return base.OwnerParagraph;
			IL_00A2:
			return base.Owner.Owner.Owner as Paragraph;
			IL_0110:
			return null;
		}

		// Token: 0x0600430F RID: 17167 RVA: 0x003ED8C8 File Offset: 0x003EC8C8
		internal SizeF ᜃ(Image A_0)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num2 = 14;
				SizeF sizeF;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_007A;
					case 1:
						if (A_0 is Metafile)
						{
							num2 = 11;
							continue;
						}
						goto IL_022D;
					case 2:
						goto IL_01D1;
					case 3:
						num2 = 1;
						continue;
					case 4:
						goto IL_022D;
					case 5:
						goto IL_0075;
					case 6:
						if (A_0.PixelFormat != PixelFormat.Format8bppIndexed)
						{
							num2 = 12;
							continue;
						}
						goto IL_007A;
					case 7:
						if (A_0.PixelFormat != PixelFormat.Format32bppRgb)
						{
							num2 = 4;
							continue;
						}
						goto IL_007A;
					case 8:
						if (A_0.PixelFormat != PixelFormat.Format4bppIndexed)
						{
							if (true)
							{
							}
							num2 = 9;
							continue;
						}
						goto IL_007A;
					case 9:
						num2 = 15;
						continue;
					case 10:
					{
						if (!Enum.IsDefined(typeof(PixelFormat), A_0.PixelFormat))
						{
							num2 = 0;
							continue;
						}
						Graphics graphics = Graphics.FromImage(A_0);
						num2 = 2;
						continue;
					}
					case 11:
						num2 = 7;
						continue;
					case 12:
						num2 = 8;
						continue;
					case 13:
						goto IL_00A2;
					case 15:
						if (A_0.PixelFormat != PixelFormat.Format1bppIndexed)
						{
							num2 = 3;
							continue;
						}
						goto IL_007A;
					}
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					sizeF = A_0.Size;
					this.\u1716.ᜀ(A_0.Size);
					this.\u1716.ᜀ(A_0.RawFormat);
					num2 = 6;
					continue;
					IL_007A:
					spr\u1C39 spr_u1C = new spr\u1C39();
					sizeF = spr_u1C.ᜀ(A_0.Size, PrintUnits.Point, A_0.HorizontalResolution);
					num2 = 13;
					continue;
					IL_022D:
					num2 = 10;
				}
				IL_0075:
				goto IL_01AA;
				IL_00A2:
				return sizeF;
				IL_01AA:
				throw new ArgumentNullException(ClipboardData.b("ŧݩ൫७ᕯ", num));
				IL_01D1:
				try
				{
					Graphics graphics;
					spr\u1C39 spr_u1C2 = new spr\u1C39(graphics);
					return spr_u1C2.ᜀ(A_0.Size, PrintUnits.Point);
				}
				finally
				{
					num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0198;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0198;
							default:
								if (false)
								{
								}
								break;
							}
							break;
						case 2:
							goto IL_01A7;
						}
						Graphics graphics;
						if (graphics != null)
						{
							num2 = 0;
							continue;
						}
						break;
						IL_0198:
						((IDisposable)graphics).Dispose();
						num2 = 2;
					}
					IL_01A7:;
				}
				goto IL_01AA;
			}
			}
		}

		// Token: 0x06004310 RID: 17168 RVA: 0x003EDB7C File Offset: 0x003ECB7C
		private new void ᜀ(Image A_0)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					goto IL_004F;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004F;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				if (A_0 != null)
				{
					num = 1;
					continue;
				}
				break;
				IL_004F:
				this.ᜀ = this.ᜃ(A_0);
				if (true)
				{
				}
				num = 0;
			}
		}

		// Token: 0x06004311 RID: 17169 RVA: 0x003EDBF8 File Offset: 0x003ECBF8
		private new Rectangle ᜀ(RectangleF A_0)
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
			double num = (double)(A_0.Left + A_0.Width * Math.Max(0f, this.CropFromLeft));
			double num2 = (double)(A_0.Left + A_0.Width * (1f - Math.Max(0f, this.CropFromRight)));
			double num3 = (double)(A_0.Top + A_0.Height * Math.Max(0f, this.CropFromTop));
			double num4 = (double)(A_0.Top + A_0.Height * (1f - Math.Max(0f, this.CropFromBottom)));
			return Rectangle.FromLTRB((int)num, (int)num3, (int)num2, (int)num4);
		}

		// Token: 0x04003529 RID: 13609
		private new SizeF ᜀ;

		// Token: 0x0400352A RID: 13610
		private new float ᜁ = 100f;

		// Token: 0x0400352B RID: 13611
		private float ᜂ = 100f;

		// Token: 0x0400352C RID: 13612
		private HorizontalOrigin ᜃ;

		// Token: 0x0400352D RID: 13613
		private new VerticalOrigin ᜄ;

		// Token: 0x0400352E RID: 13614
		private float ᜅ;

		// Token: 0x0400352F RID: 13615
		private float ᜆ;

		// Token: 0x04003530 RID: 13616
		private TextWrappingStyle ᜇ;

		// Token: 0x04003531 RID: 13617
		private TextWrappingType ᜈ;

		// Token: 0x04003532 RID: 13618
		private ShapeHorizontalAlignment ᜉ;

		// Token: 0x04003533 RID: 13619
		private ShapeVerticalAlignment ᜊ;

		// Token: 0x04003534 RID: 13620
		private bool ᜋ;

		// Token: 0x04003535 RID: 13621
		private int ᜌ;

		// Token: 0x04003536 RID: 13622
		private long[] \u25D9\u009A\u008F\u00A0;

		// Token: 0x04003537 RID: 13623
		private bool ᜍ;

		// Token: 0x04003538 RID: 13624
		private sprẛ ᜎ;

		// Token: 0x04003539 RID: 13625
		private List<Stream> ᜏ;

		// Token: 0x0400353A RID: 13626
		private string ᜐ;

		// Token: 0x0400353B RID: 13627
		private string ᜑ;

		// Token: 0x0400353C RID: 13628
		private new Body \u1712;

		// Token: 0x0400353D RID: 13629
		private new bool \u1713;

		// Token: 0x0400353E RID: 13630
		private int \u1714 = int.MaxValue;

		// Token: 0x0400353F RID: 13631
		private bool \u1715;

		// Token: 0x04003540 RID: 13632
		private sprᠾ \u1716;

		// Token: 0x04003541 RID: 13633
		private float \u1717;

		// Token: 0x04003542 RID: 13634
		private bool[] \u2609\u00A0\u00A8\u0099;

		// Token: 0x04003543 RID: 13635
		private byte \u25D8\u008D\u00B0\u007F;

		// Token: 0x04003544 RID: 13636
		private float \u1718;

		// Token: 0x04003545 RID: 13637
		private float \u1719 = 9.5f;

		// Token: 0x04003546 RID: 13638
		private float \u171A = 9.5f;

		// Token: 0x04003547 RID: 13639
		private float \u171B;

		// Token: 0x04003548 RID: 13640
		private float \u171C;

		// Token: 0x04003549 RID: 13641
		private float \u171D;

		// Token: 0x0400354A RID: 13642
		private float \u171E;

		// Token: 0x0400354B RID: 13643
		private float ᜟ;

		// Token: 0x0400354C RID: 13644
		private float ᜠ;

		// Token: 0x0400354D RID: 13645
		private Color ᜡ;

		// Token: 0x0400354E RID: 13646
		private Borders ᜢ;

		// Token: 0x0400354F RID: 13647
		private PictureColor ᜣ;

		// Token: 0x04003550 RID: 13648
		private spr\u1B7E ᜤ;

		// Token: 0x04003551 RID: 13649
		[CompilerGenerated]
		private bool ᜥ;

		// Token: 0x04003552 RID: 13650
		[CompilerGenerated]
		private spr\u248F ᜦ;
	}
}
