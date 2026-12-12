using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the Uri annotation
	/// </summary>
	// Token: 0x020000D2 RID: 210
	public class PdfUriAnnotation : PdfActionLinkAnnotation
	{
		/// <summary>
		/// Gets or sets the Uri address.
		/// </summary>
		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x000A1914 File Offset: 0x000A0914
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x000A195C File Offset: 0x000A095C
		public string Uri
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
				return this.ᜀ.Uri;
			}
			set
			{
				int num = 2;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006E;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 1:
						this.ᜀ.Uri = value;
						num2 = 3;
						continue;
					case 2:
						goto IL_00F7;
					case 3:
						goto IL_00D4;
					case 4:
						goto IL_006E;
					case 5:
						if (value.Length == 0)
						{
							num2 = 2;
							continue;
						}
						num2 = 4;
						continue;
					case 6:
						goto IL_0064;
					}
					if (true)
					{
					}
					if (value == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 5;
					continue;
					IL_006E:
					if (!(this.ᜀ.Uri != value))
					{
						return;
					}
					num2 = 1;
				}
				IL_0064:
				throw new ArgumentNullException(PdfNamedAction.b("\uf57f\uf081\ued83", num));
				IL_00D4:
				return;
				IL_00F7:
				throw new ArgumentException(PdfNamedAction.b("핿\uf081\ued83ꚅꖇꪉﾋ揄\ue28fﮑ望\uf195뢗蓮ﶛ\uf09d肟첡쮣튥袧좩즫躭햯\udfb1쒳습솷", num));
			}
		}

		/// <summary>
		/// Gets or sets the action.
		/// </summary>
		/// <value>The  object specifies the action of the annotation.</value>
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x000A1A64 File Offset: 0x000A0A64
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x000A1AA8 File Offset: 0x000A0AA8
		public override PdfAction Action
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
				return base.Action;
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
				base.Action = value;
				this.ᜀ.NextAction = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>        
		/// <param name="rectangle">RectangleF structure that specifies the bounds of the annotation.</param>
		// Token: 0x06000730 RID: 1840 RVA: 0x000A1AF8 File Offset: 0x000A0AF8
		public PdfUriAnnotation(RectangleF rectangle)
		{
			this.ᜀ = new PdfUriAction();
			base..ctor(rectangle);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rectangle">RectangleF structure that specifies the bounds of the annotation.</param>
		/// <param name="uri">unique resource identifier path.</param>
		// Token: 0x06000731 RID: 1841 RVA: 0x000A1B18 File Offset: 0x000A0B18
		public PdfUriAnnotation(RectangleF rectangle, string uri)
		{
			int num = 13;
			this.ᜀ = new PdfUriAction();
			base..ctor(rectangle);
			if (uri == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("ﺊﾌ\ue68e", num));
			}
			if (uri.Length == 0)
			{
				throw new ArgumentException(PdfNamedAction.b("ﺊﾌ\ue68e놐뺒떔\ue496\ued98\ue99a\uf49c\uf19e욠莢욤욦잨讪쎬삮얰鎲ힴ튶馸\udeba킼쾾뗀뫂", num));
			}
			this.Uri = uri;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x000A1B80 File Offset: 0x000A0B80
		protected override void Initialize()
		{
			int num = 14;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.Initialize();
			base.Dictionary.ᜁ(PdfNamedAction.b("\udf8bﮍ\uf28f\ue691\ued93\ue695ﶗ", num), new spr\u2017(PdfNamedAction.b("삋\ue78dﺏ撚", num)));
			base.Dictionary.ᜀ(PdfNamedAction.b("춋", num), this.ᜀ);
		}

		// Token: 0x040006D1 RID: 1745
		private float \u25D9\u0080\u0081\u00A9;

		// Token: 0x040006D2 RID: 1746
		private float[] \u2460\u00AD\u0084\u008B;

		// Token: 0x040006D3 RID: 1747
		private int \u2609\u009C\u0097\u009D;

		// Token: 0x040006D4 RID: 1748
		private float[] \u25D9\u0085\u00A8\u0085;

		// Token: 0x040006D5 RID: 1749
		private new PdfUriAction ᜀ;
	}
}
