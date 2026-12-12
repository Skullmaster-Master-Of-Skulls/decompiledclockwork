using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the background appearance for 3D artwork. 
	/// </summary>
	// Token: 0x020000C5 RID: 197
	public class Pdf3DBackground : sprℓ
	{
		/// <summary>
		/// Gets or sets the background color.
		/// </summary>
		/// <value>The  object specifying the background color for the 3D artwork. </value>
		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x000A0B30 File Offset: 0x0009FB30
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x000A0B74 File Offset: 0x0009FB74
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
				return this.ᜁ;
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
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating how the background is applied. 
		/// </summary>
		/// <value>True if the background is applied to entire annotation, false if the background is applied to annotation's 3D view box only.</value>      
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x000A0BB8 File Offset: 0x0009FBB8
		// (set) Token: 0x06000716 RID: 1814 RVA: 0x000A0BFC File Offset: 0x0009FBFC
		public bool ApplyToEntireAnnotation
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

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x000A0C40 File Offset: 0x0009FC40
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
				return this.ᜃ;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06000718 RID: 1816 RVA: 0x000A0C84 File Offset: 0x0009FC84
		public Pdf3DBackground()
		{
			this.Initialize();
		}

		/// <summary>
		/// Initializes a new instance of the  class.        
		/// </summary>
		/// <param name="color">The  object specifying the background color for the 3D artwork.</param>
		// Token: 0x06000719 RID: 1817 RVA: 0x000A0CA8 File Offset: 0x0009FCA8
		public Pdf3DBackground(PdfRGBColor color)
			: this()
		{
			this.ᜁ = color;
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x000A0CC4 File Offset: 0x0009FCC4
		protected virtual void Initialize()
		{
			int num = 19;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜃ.ᜁ(new sprỨ(this.ᜀ));
			this.ᜃ.ᜁ(PdfNamedAction.b("얐\uea92\ue594\uf296", num), new spr\u2017(PdfNamedAction.b("ꊐ힒힔킖", num)));
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x000A0D4C File Offset: 0x0009FD4C
		private void ᜀ(object A_0, spr\u2353 A_1)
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
			this.Save();
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x000A0D90 File Offset: 0x0009FD90
		protected virtual void Save()
		{
			int num = 19;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.Dictionary.ᜀ(PdfNamedAction.b("슐\ue692\uf794\ue396\ue098\ueb9a\uf89c", num), new spr\u2017(PdfNamedAction.b("슐킒", num)));
			this.Dictionary.ᜁ(PdfNamedAction.b("튐삒", num), new spr\u2017(PdfNamedAction.b("햐\uf692\ue394ﺖ滛ﺚ쾜\ud89e\ue3a0", num)));
			this.Dictionary.ᜁ(PdfNamedAction.b("풐튒", num), new spr\u1DD5(this.ᜂ));
			spr\u2077 spr_u = new spr\u2077();
			spr_u.ᜀ(0, new spr\u22BC((float)this.ᜁ.R / 255f));
			spr_u.ᜀ(1, new spr\u22BC((float)this.ᜁ.G / 255f));
			spr_u.ᜀ(2, new spr\u22BC((float)this.ᜁ.B / 255f));
			this.Dictionary.ᜀ(PdfNamedAction.b("튐", num), new spr\u2077(spr_u));
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x000A0ED0 File Offset: 0x0009FED0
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
				return this.ᜃ;
			}
		}

		// Token: 0x04000684 RID: 1668
		private long \u25D8\u00A6\u008C\u00AB;

		// Token: 0x04000685 RID: 1669
		private const float ᜀ = 255f;

		// Token: 0x04000686 RID: 1670
		private byte[] \u2460\u0085\u0086\u00AD;

		// Token: 0x04000687 RID: 1671
		private PdfRGBColor ᜁ;

		// Token: 0x04000688 RID: 1672
		private bool ᜂ;

		// Token: 0x04000689 RID: 1673
		private spr\u1C3E ᜃ = new spr\u1C3E();
	}
}
