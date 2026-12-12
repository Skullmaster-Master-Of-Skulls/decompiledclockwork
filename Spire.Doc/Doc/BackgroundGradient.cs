using System;
using System.Drawing;
using Spire.CompoundFile.Doc;
using Spire.Doc.Core.DataStreamParser.Escher;
using Spire.Doc.Documents;
using Spire.Doc.Documents.XML;
using Spire.Doc.Interface;

namespace Spire.Doc
{
	// Token: 0x020000D5 RID: 213
	public class BackgroundGradient : DocumentSerializable
	{
		/// <summary>
		/// Gets or sets first color for gradient.
		/// </summary>
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000244 RID: 580 RVA: 0x00018F98 File Offset: 0x00017F98
		// (set) Token: 0x06000245 RID: 581 RVA: 0x00018FDC File Offset: 0x00017FDC
		public Color Color1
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜇ = value;
			}
		}

		/// <summary>
		/// Gets or sets second color for gradient
		/// (used when TwoColors set to true).
		/// </summary>
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00019020 File Offset: 0x00018020
		// (set) Token: 0x06000247 RID: 583 RVA: 0x00019064 File Offset: 0x00018064
		public Color Color2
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
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜈ = value;
			}
		}

		/// <summary>
		/// Gets or sets shading style for gradient.
		/// </summary>
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000248 RID: 584 RVA: 0x000190A8 File Offset: 0x000180A8
		// (set) Token: 0x06000249 RID: 585 RVA: 0x000190EC File Offset: 0x000180EC
		public GradientShadingStyle ShadingStyle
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
		/// Gets or sets shading variants.
		/// </summary>
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600024A RID: 586 RVA: 0x00019130 File Offset: 0x00018130
		// (set) Token: 0x0600024B RID: 587 RVA: 0x00019174 File Offset: 0x00018174
		public GradientShadingVariant ShadingVariant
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
				return this.ᜊ;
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
				this.ᜊ = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Spire.Doc.BackgroundGradient" /> class.
		/// </summary>
		// Token: 0x0600024C RID: 588 RVA: 0x000191B8 File Offset: 0x000181B8
		public BackgroundGradient()
			: base(null, null)
		{
			this.ᜇ = Color.White;
			this.ᜈ = Color.Black;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x000191FC File Offset: 0x000181FC
		internal BackgroundGradient(Document A_0, spr\u2459 A_1)
			: base(A_0, null)
		{
			this.ᜋ = A_0.Escher;
			this.ᜀ(A_1);
		}

		/// <summary>
		/// Clone current Gradient object.
		/// </summary>
		/// <returns>Cloned cope of current Gradient</returns>
		// Token: 0x0600024E RID: 590 RVA: 0x0001923C File Offset: 0x0001823C
		public BackgroundGradient Clone()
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
			return (BackgroundGradient)base.CloneImpl();
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00019284 File Offset: 0x00018284
		private void ᜀ(spr\u2459 A_0)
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
			this.ᜆ = A_0.ᜉ();
			this.ᜇ = A_0.ᜁ(false);
			this.ᜈ = A_0.ᜁ(true);
			this.ᜉ = A_0.ᜀ(this.ᜆ);
			this.ᜊ = A_0.ᜂ(this.ᜉ);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0001930C File Offset: 0x0001830C
		protected override void WriteXmlAttributes(IXDLSAttributeWriter writer)
		{
			int num = 14;
			for (;;)
			{
				if (true)
				{
				}
				base.WriteXmlAttributes(writer);
				int num2 = 10;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						if (this.ᜊ == GradientShadingVariant.ShadingUp)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A6;
						default:
							if (false)
							{
							}
							num2 = 9;
							continue;
						}
						break;
					case 2:
						writer.WriteValue(ClipboardData.b("㉳ήᑷᙹ㽻ᅽ\uec7f\ued81\uf683", num), this.ᜇ);
						num2 = 8;
						continue;
					case 3:
						goto IL_014F;
					case 4:
						writer.WriteValue(ClipboardData.b("㍳ѵ\u1977ṹᕻ᭽\uee7f\uf681힃\uee85\ue987\uee89\ue58b\ue08d\uf78f솑\ue093\uef95\uf497ﾙ", num), this.ᜉ);
						num2 = 3;
						continue;
					case 5:
						if (this.ᜉ != GradientShadingStyle.Horizontal)
						{
							num2 = 4;
							continue;
						}
						goto IL_014F;
					case 6:
						if (this.ᜈ != Color.White)
						{
							num2 = 7;
							continue;
						}
						goto IL_00A6;
					case 7:
						writer.WriteValue(ClipboardData.b("㉳ήᑷᙹ㹻ώ\ue37f\ue981\ue383\uf485\ue787ﾉ\ue28b\uea8d펏\ufd91\uf893秊\uea97", num), this.ᜈ);
						num2 = 11;
						continue;
					case 8:
						goto IL_00C9;
					case 9:
						writer.WriteValue(ClipboardData.b("㍳ѵ\u1977ṹᕻ᭽\uee7f\uf681힃\uee85\ue987\uee89\ue58b\ue08d\uf78f쒑\uf593\ue495\uf197ﮙ\uf29b\uea9d", num), this.ᜊ);
						num2 = 0;
						continue;
					case 10:
						if (this.ᜇ != Color.White)
						{
							num2 = 2;
							continue;
						}
						goto IL_00C9;
					case 11:
						goto IL_00A6;
					}
					break;
					IL_00A6:
					num2 = 5;
					continue;
					IL_00C9:
					num2 = 6;
					continue;
					IL_014F:
					num2 = 1;
				}
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x000194DC File Offset: 0x000184DC
		protected override void ReadXmlAttributes(IXDLSAttributeReader reader)
		{
			int num = 10;
			for (;;)
			{
				base.ReadXmlAttributes(reader);
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜉ = (GradientShadingStyle)reader.ReadEnum(ClipboardData.b("㝯qᕳትᅷόቻ\u0a7d퍿\uea81\ue583\ue285\ue187\ue489\ueb8b\udd8d\ue48f\ueb91\uf893\uf395", num), typeof(GradientShadingStyle));
						num2 = 7;
						continue;
					case 1:
						this.ᜈ = reader.ReadColor(ClipboardData.b("㙯\u1b71ᡳ\u1a75㩷᭹ύᕽ\ue77f\uf081\ueb83\uf385\ue687\uee89쾋\ue18dﲏ\ufd91\ue693", num));
						num2 = 3;
						continue;
					case 2:
						this.ᜇ = reader.ReadColor(ClipboardData.b("㙯\u1b71ᡳ\u1a75㭷ᕹၻᅽ\uf27f", num));
						num2 = 8;
						continue;
					case 3:
						goto IL_00AF;
					case 4:
						return;
					case 5:
						if (reader.HasAttribute(ClipboardData.b("㙯\u1b71ᡳ\u1a75㭷ᕹၻᅽ\uf27f", num)))
						{
							num2 = 2;
							continue;
						}
						goto IL_00E8;
					case 6:
						if (true)
						{
						}
						if (reader.HasAttribute(ClipboardData.b("㝯qᕳትᅷόቻ\u0a7d퍿\uea81\ue583\ue285\ue187\ue489\ueb8b\udd8d\ue48f\ueb91\uf893\uf395", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_0186;
					case 7:
						goto IL_0186;
					case 8:
						goto IL_00E8;
					case 9:
						if (reader.HasAttribute(ClipboardData.b("㙯\u1b71ᡳ\u1a75㩷᭹ύᕽ\ue77f\uf081\ueb83\uf385\ue687\uee89쾋\ue18dﲏ\ufd91\ue693", num)))
						{
							num2 = 1;
							continue;
						}
						goto IL_00AF;
					case 10:
						if (!reader.HasAttribute(ClipboardData.b("㝯qᕳትᅷόቻ\u0a7d퍿\uea81\ue583\ue285\ue187\ue489\ueb8b\ud88d\uf18f\ue091ﶓ\uf795\uf697\uee99", num)))
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AF;
						default:
							if (false)
							{
							}
							num2 = 11;
							continue;
						}
						break;
					case 11:
						this.ᜊ = (GradientShadingVariant)reader.ReadEnum(ClipboardData.b("㝯qᕳትᅷόቻ\u0a7d퍿\uea81\ue583\ue285\ue187\ue489\ueb8b\ud88d\uf18f\ue091ﶓ\uf795\uf697\uee99", num), typeof(GradientShadingVariant));
						num2 = 4;
						continue;
					}
					break;
					IL_00AF:
					num2 = 6;
					continue;
					IL_00E8:
					num2 = 9;
					continue;
					IL_0186:
					num2 = 10;
				}
			}
		}

		// Token: 0x04000C51 RID: 3153
		private bool \u25D8\u00AE\u00A1\u00A5;

		// Token: 0x04000C52 RID: 3154
		private bool \u25D8\u00B0\u00AD\u00AE;

		// Token: 0x04000C53 RID: 3155
		internal new const uint ᜀ = 4289069056U;

		// Token: 0x04000C54 RID: 3156
		internal const uint ᜁ = 4286119936U;

		// Token: 0x04000C55 RID: 3157
		internal const uint ᜂ = 4292018176U;

		// Token: 0x04000C56 RID: 3158
		internal const uint ᜃ = 100U;

		// Token: 0x04000C57 RID: 3159
		internal const uint ᜄ = 4294967246U;

		// Token: 0x04000C58 RID: 3160
		private float[] \u25D8\u00A6ª\u00AE;

		// Token: 0x04000C59 RID: 3161
		private bool \u2609\u00A6\u008B\u0085;

		// Token: 0x04000C5A RID: 3162
		internal const uint ᜅ = 50U;

		// Token: 0x04000C5B RID: 3163
		private BackgroundFillType ᜆ;

		// Token: 0x04000C5C RID: 3164
		private Color ᜇ = Color.White;

		// Token: 0x04000C5D RID: 3165
		private float \u2609\u009A\u008A\u00A9;

		// Token: 0x04000C5E RID: 3166
		private Color ᜈ = Color.White;

		// Token: 0x04000C5F RID: 3167
		private GradientShadingStyle ᜉ;

		// Token: 0x04000C60 RID: 3168
		private GradientShadingVariant ᜊ;

		// Token: 0x04000C61 RID: 3169
		private spr\u24E3 ᜋ;
	}
}
