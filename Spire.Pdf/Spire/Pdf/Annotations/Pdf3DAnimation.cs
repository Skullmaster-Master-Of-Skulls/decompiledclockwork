using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the lighting to apply for the 3D artwork.
	/// </summary>
	// Token: 0x020000DE RID: 222
	public class Pdf3DAnimation : sprℓ
	{
		/// <summary>
		/// Gets or sets the type of the animation.
		/// </summary>
		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x000A6994 File Offset: 0x000A5994
		// (set) Token: 0x060007CA RID: 1994 RVA: 0x000A69D8 File Offset: 0x000A59D8
		public PDF3DAnimationType Type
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
		/// Gets or sets the play count. 
		/// </summary>
		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x000A6A1C File Offset: 0x000A5A1C
		// (set) Token: 0x060007CC RID: 1996 RVA: 0x000A6A60 File Offset: 0x000A5A60
		public int PlayCount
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
		/// Gets or sets the rendering opacity.
		/// <remarks>A positive number specifying the time multiplier to be used when running the animation. A value greater than one shortens the time it takes to play the animation, or effectively speeds up the animation.</remarks>
		/// </summary>
		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x000A6AA4 File Offset: 0x000A5AA4
		// (set) Token: 0x060007CE RID: 1998 RVA: 0x000A6AE8 File Offset: 0x000A5AE8
		public float TimeMultiplier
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

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x000A6B2C File Offset: 0x000A5B2C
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
		// Token: 0x060007D0 RID: 2000 RVA: 0x000A6B70 File Offset: 0x000A5B70
		public Pdf3DAnimation()
		{
			this.Initialize();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="type">PDF 3D Animation Type.</param>
		// Token: 0x060007D1 RID: 2001 RVA: 0x000A6B94 File Offset: 0x000A5B94
		public Pdf3DAnimation(PDF3DAnimationType type)
			: this()
		{
			this.ᜀ = type;
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x000A6BB0 File Offset: 0x000A5BB0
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
			this.ᜃ.ᜁ(PdfNamedAction.b("얐\uea92\ue594\uf296", num), new spr\u2017(PdfNamedAction.b("ꊐ힒풔練\uf098\uf69aﲜ\ueb9e좠첢쮤\uf4a6\udda8튪솬쪮", num)));
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x000A6C38 File Offset: 0x000A5C38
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

		// Token: 0x060007D4 RID: 2004 RVA: 0x000A6C7C File Offset: 0x000A5C7C
		protected virtual void Save()
		{
			int num = 4;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.Dictionary.ᜀ(PdfNamedAction.b("톁\uf183\ue485ﲇ\uf389ﲋ\ueb8d", num), new spr\u2017(this.ᜀ));
			this.Dictionary.ᜁ(PdfNamedAction.b("튁잃", num), new spr\u22BC(this.ᜁ));
			this.Dictionary.ᜁ(PdfNamedAction.b("횁즃", num), new spr\u22BC(this.ᜂ));
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x000A6D34 File Offset: 0x000A5D34
		spr\u23E2 sprℓ.Element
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
				return this.ᜃ;
			}
		}

		// Token: 0x0400072D RID: 1837
		private PDF3DAnimationType ᜀ;

		// Token: 0x0400072E RID: 1838
		private long[] \u2609\u009B\u00AE\u00A1;

		// Token: 0x0400072F RID: 1839
		private string \u2460\u00AB\u009A\u00A0;

		// Token: 0x04000730 RID: 1840
		private int ᜁ;

		// Token: 0x04000731 RID: 1841
		private long \u25D9\u00AB\u0092\u00AF;

		// Token: 0x04000732 RID: 1842
		private byte \u2593\u009E\u009B\u0090;

		// Token: 0x04000733 RID: 1843
		private float ᜂ;

		// Token: 0x04000734 RID: 1844
		private float \u25D8\u0094\u0095\u009B;

		// Token: 0x04000735 RID: 1845
		private float[] \u25D9\u0082\u00A0\u0083;

		// Token: 0x04000736 RID: 1846
		private spr\u1C3E ᜃ = new spr\u1C3E();
	}
}
