using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the lighting scheme for the 3D artwork.
	/// </summary>
	// Token: 0x020000B4 RID: 180
	public class Pdf3DLighting : sprℓ
	{
		/// <summary>
		/// Gets or sets the Lighting style of the 3D artwork.
		/// </summary>
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x0009C878 File Offset: 0x0009B878
		// (set) Token: 0x0600067F RID: 1663 RVA: 0x0009C8BC File Offset: 0x0009B8BC
		public Pdf3DLightingStyle Style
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

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x0009C900 File Offset: 0x0009B900
		internal spr\u1C3E Dictionary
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
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06000681 RID: 1665 RVA: 0x0009C944 File Offset: 0x0009B944
		public Pdf3DLighting()
		{
			this.Initialize();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="style">The  object specifies the style of the 3D artwork.</param>
		// Token: 0x06000682 RID: 1666 RVA: 0x0009C968 File Offset: 0x0009B968
		public Pdf3DLighting(Pdf3DLightingStyle style)
			: this()
		{
			this.ᜀ = style;
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0009C984 File Offset: 0x0009B984
		protected virtual void Initialize()
		{
			int num = 15;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.ᜁ.ᜁ(new sprỨ(this.ᜀ));
			this.ᜁ.ᜁ(PdfNamedAction.b("\ud98c\uf68e\ue190\uf692", num), new spr\u2017(PdfNamedAction.b("뺌쮎\udd90朗\uf294ﾖ\ued98\uf29a\uf39c\uf89e\uf2a0삢춤슦쒨캪", num)));
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0009CA0C File Offset: 0x0009BA0C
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

		// Token: 0x06000685 RID: 1669 RVA: 0x0009CA50 File Offset: 0x0009BA50
		protected virtual void Save()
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
			this.Dictionary.ᜁ(PdfNamedAction.b("\u2d7d\uf57f\ue081\uf083ﾅ\uf887\uef89", num), new spr\u2017(this.ᜀ));
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0009CAC0 File Offset: 0x0009BAC0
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
				return this.ᜁ;
			}
		}

		// Token: 0x04000620 RID: 1568
		private long \u25D8\u007F\u009A\u0096;

		// Token: 0x04000621 RID: 1569
		private float \u2460\u0095\u0097\u0090;

		// Token: 0x04000622 RID: 1570
		private Pdf3DLightingStyle ᜀ;

		// Token: 0x04000623 RID: 1571
		private spr\u1C3E ᜁ = new spr\u1C3E();
	}
}
