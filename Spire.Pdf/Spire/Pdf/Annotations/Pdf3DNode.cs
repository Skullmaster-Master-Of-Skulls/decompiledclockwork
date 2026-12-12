using System;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the particular areas of 3D artwork and the opacity and visibility with which individual nodes are displayed.  
	/// </summary>
	// Token: 0x020000BF RID: 191
	public class Pdf3DNode : sprℓ
	{
		/// <summary>
		/// Gets or sets a value indicating whether the node is visible or not. 
		/// </summary>
		/// <value>True if the node is visible. </value>
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x0009EE70 File Offset: 0x0009DE70
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x0009EEB4 File Offset: 0x0009DEB4
		public bool Visible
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Gets or sets the node name. 
		/// </summary>
		/// <value>The name of the 3D node.</value>
		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x0009EEF8 File Offset: 0x0009DEF8
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x0009EF3C File Offset: 0x0009DF3C
		public string Name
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
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets or sets the cutting plane opacity. 
		/// </summary>
		/// <value>A number indicating the opacity of the cutting plane using a standard additive blend mode. </value>
		/// <remarks>The opacity is given in percents, 100 is full opacity, 0 is no opacity.</remarks>
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x0009EF80 File Offset: 0x0009DF80
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x0009EFC4 File Offset: 0x0009DFC4
		public float Opacity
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
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Gets or sets the 3D transformation matrix. 
		/// </summary>
		/// <value>A 12-element 3D transformation matrix that specifies the position and orientation of this node, relative to its parent, in world coordinates. </value>
		/// <remarks>If the array has more than 12 elements, only the first 12 will be considered.</remarks>
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x0009F008 File Offset: 0x0009E008
		// (set) Token: 0x060006DA RID: 1754 RVA: 0x0009F04C File Offset: 0x0009E04C
		public float[] Matrix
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
				int num = 3;
				for (;;)
				{
					this.ᜃ = value;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.ᜃ != null)
							{
								num2 = 3;
								continue;
							}
							return;
						case 1:
							goto IL_00B7;
						case 2:
							if (this.ᜃ.Length < 12)
							{
								num2 = 1;
								continue;
							}
							return;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_00B7:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("첀\ue282\uf184\uf586\ue088\uf38aꎌ쎎\uf490ﶒ\uf294\ue396\uf198", num), PdfNamedAction.b("첀\ue282\uf184\uf586\ue088\uf38a권\uee8e\ue390\ue192\uf494\uee96릘\uf59a\uf89c爵얠莢좤좦\udba8캪趬\udbae\ud9b0튲\udbb4鞶袸覺鶼\udabe귀ꛂ\ua8c4ꋆꟈ뿊뻌\ue1ce", num));
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x0009F114 File Offset: 0x0009E114
		internal spr\u1C3E Dictionary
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
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x060006DC RID: 1756 RVA: 0x0009F158 File Offset: 0x0009E158
		public Pdf3DNode()
		{
			this.Initialize();
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0009F17C File Offset: 0x0009E17C
		protected virtual void Initialize()
		{
			int num = 0;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.ᜄ.ᜁ(new sprỨ(this.ᜀ));
			this.ᜄ.ᜁ(PdfNamedAction.b("⩽勵\uf281\ue183", num), new spr\u2017(PdfNamedAction.b("䵽쑿첁\ueb83\ue285\ued87", num)));
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0009F204 File Offset: 0x0009E204
		private void ᜀ(object A_0, spr\u2353 A_1)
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
			this.Save();
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0009F248 File Offset: 0x0009E248
		protected virtual void Save()
		{
			int num = 17;
			for (;;)
			{
				this.Dictionary.ᜁ(PdfNamedAction.b("삎", num), new spr\u22BC(this.ᜂ / 100f));
				this.Dictionary.ᜁ(PdfNamedAction.b("\ud98e", num), new spr\u1DD5(this.ᜀ));
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00CB;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CB;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					case 2:
						goto IL_00F2;
					case 3:
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.AppendFormat(PdfNamedAction.b("풎\uea90ꎒ꾔Ꞗ래뢚뺜벞芠\udea2薤\udca6風醪鶬膮銰邲隴钶쒸鮺욼趾\ufbc0\uf3c2\uebc4\ue4c6\ueac8\ue8ca\ueecc닎\uf1d0꣒\ue6d4\uedd6\ue9d8\uf5daﻜﳞ신샢飤쟦鋨\udfeaퟬ\udfee\udff0탲훴퓶\udaf8蛺\uddfc蓾㐀㤂㔄⤆⨈⠊⸌Ⰾ氐㌒渔№⌘⬚㌜㰞Ƞ\"ؤ娦न倪ᨬᔮİᴲᘴᐶᨸᠺ䀼Ἶ㩀筂罄睆杈桊湌汎牐⹒畔ⱖ恘慚浜煞䉠䁢䙤䑦ᑨ䭪ᙬ幮䅰䥲䕴奶婸塺幼屾ﲀꎂﺄ뚆뢈놊붌ꆎ느낒뚔뒖\ue498욚鞜", num), new object[]
						{
							this.ᜃ[0],
							this.ᜃ[1],
							this.ᜃ[2],
							this.ᜃ[3],
							this.ᜃ[4],
							this.ᜃ[5],
							this.ᜃ[6],
							this.ᜃ[7],
							this.ᜃ[8],
							this.ᜃ[9],
							this.ᜃ[10],
							this.ᜃ[11]
						});
						this.Dictionary.ᜁ(PdfNamedAction.b("슎", num), new spr\u2017(stringBuilder.ToString()));
						num2 = 8;
						continue;
					}
					case 4:
						if (this.ᜃ != null)
						{
							num2 = 0;
							continue;
						}
						return;
					case 5:
						this.Dictionary.ᜁ(PdfNamedAction.b("솎", num), new spr\u2017(this.ᜁ));
						num2 = 2;
						continue;
					case 6:
						if (this.ᜁ.Length > 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_00F2;
					case 7:
						if (this.ᜁ != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00F2;
					case 8:
						return;
					case 9:
						if (this.ᜃ.Length >= 12)
						{
							num2 = 3;
							continue;
						}
						return;
					}
					break;
					IL_00CB:
					num2 = 9;
					continue;
					IL_00F2:
					num2 = 4;
				}
			}
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x0009F4EC File Offset: 0x0009E4EC
		spr\u23E2 sprℓ.Element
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
		}

		// Token: 0x0400065C RID: 1628
		private bool ᜀ;

		// Token: 0x0400065D RID: 1629
		private string ᜁ;

		// Token: 0x0400065E RID: 1630
		private float ᜂ;

		// Token: 0x0400065F RID: 1631
		private bool[] \u25D9\u008D\u009B\u0099;

		// Token: 0x04000660 RID: 1632
		private float[] ᜃ;

		// Token: 0x04000661 RID: 1633
		private long \u25D8\u009F\u0083\u0084;

		// Token: 0x04000662 RID: 1634
		private spr\u1C3E ᜄ = new spr\u1C3E();
	}
}
