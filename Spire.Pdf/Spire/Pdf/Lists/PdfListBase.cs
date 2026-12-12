using System;
using System.Drawing;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Lists
{
	/// <summary>
	/// Represents base class for lists.
	/// </summary>
	// Token: 0x02000114 RID: 276
	public abstract class PdfListBase : PdfLayoutWidget
	{
		// Token: 0x06000916 RID: 2326 RVA: 0x000ADC80 File Offset: 0x000ACC80
		protected static PdfListItemCollection CreateItems(string text)
		{
			int num = 2;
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
				if (text != null)
				{
					return new PdfListItemCollection(text.Split(PdfListBase.c_splitChars));
				}
				break;
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf47f\ue781ﲃ\uf285", num));
		}

		/// <summary>
		/// Gets items of the list.
		/// </summary>
		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x000ADCF0 File Offset: 0x000ACCF0
		public PdfListItemCollection Items
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜀ = new PdfListItemCollection();
						num = 2;
						continue;
					case 1:
						IL_0008:
						break;
					case 2:
						goto IL_0055;
					}
					if (true)
					{
					}
					if (this.ᜀ == null)
					{
						num = 0;
						continue;
					}
					IL_0055:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0008;
					default:
						goto IL_006B;
					}
				}
				IL_006B:
				if (false)
				{
				}
				return this.ᜀ;
			}
		}

		/// <summary>
		/// Gets or sets tabulation for the list.
		/// </summary>
		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x000ADD74 File Offset: 0x000ACD74
		// (set) Token: 0x06000919 RID: 2329 RVA: 0x000ADDB8 File Offset: 0x000ACDB8
		public float Indent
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
		/// Gets or sets the indent from the marker to the list item text.
		/// </summary>
		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x000ADDFC File Offset: 0x000ACDFC
		// (set) Token: 0x0600091B RID: 2331 RVA: 0x000ADE40 File Offset: 0x000ACE40
		public float TextIndent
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
		/// Gets or sets the list font.
		/// </summary>		
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x000ADE84 File Offset: 0x000ACE84
		// (set) Token: 0x0600091D RID: 2333 RVA: 0x000ADEC8 File Offset: 0x000ACEC8
		public PdfFontBase Font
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
				int num = 18;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (value != null)
					{
						this.ᜃ = value;
						return;
					}
					if (true)
					{
					}
					break;
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uf68f\ufd91望\ue295", num));
			}
		}

		/// <summary>
		/// Gets or sets list brush.
		/// </summary>
		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x000ADF2C File Offset: 0x000ACF2C
		// (set) Token: 0x0600091F RID: 2335 RVA: 0x000ADF70 File Offset: 0x000ACF70
		public PdfBrush Brush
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
				return this.ᜅ;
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
				this.ᜅ = value;
			}
		}

		/// <summary>
		/// Gets or sets list pen.
		/// </summary>
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x000ADFB4 File Offset: 0x000ACFB4
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x000ADFF8 File Offset: 0x000ACFF8
		public PdfPen Pen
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
		/// Gets or sets the format of the list.
		/// </summary>
		/// <value>The format.</value>
		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x000AE03C File Offset: 0x000AD03C
		// (set) Token: 0x06000923 RID: 2339 RVA: 0x000AE080 File Offset: 0x000AD080
		public PdfStringFormat StringFormat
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
				return this.ᜆ;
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
				this.ᜆ = value;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x000AE0C4 File Offset: 0x000AD0C4
		internal bool RiseBeginItemLayout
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
				return this.ᜇ != null;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x000AE10C File Offset: 0x000AD10C
		internal bool RiseEndItemLayout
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
				return this.ᜈ != null;
			}
		}

		/// <summary>
		/// Event that rises when item begin layout.
		/// </summary>
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000926 RID: 2342 RVA: 0x000AE154 File Offset: 0x000AD154
		// (remove) Token: 0x06000927 RID: 2343 RVA: 0x000AE1EC File Offset: 0x000AD1EC
		public event BeginItemLayoutEventHandler BeginItemLayout
		{
			add
			{
				for (;;)
				{
					BeginItemLayoutEventHandler beginItemLayoutEventHandler = this.ᜇ;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							BeginItemLayoutEventHandler beginItemLayoutEventHandler2;
							if (beginItemLayoutEventHandler == beginItemLayoutEventHandler2)
							{
								if (true)
								{
								}
								num = 2;
								continue;
							}
							goto IL_0025;
						}
						case 1:
							goto IL_0025;
						case 2:
							return;
						}
						break;
						IL_0025:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
						{
							if (false)
							{
							}
							BeginItemLayoutEventHandler beginItemLayoutEventHandler2 = beginItemLayoutEventHandler;
							BeginItemLayoutEventHandler beginItemLayoutEventHandler3 = (BeginItemLayoutEventHandler)Delegate.Combine(beginItemLayoutEventHandler2, value);
							beginItemLayoutEventHandler = Interlocked.CompareExchange<BeginItemLayoutEventHandler>(ref this.ᜇ, beginItemLayoutEventHandler3, beginItemLayoutEventHandler2);
							num = 0;
							break;
						}
						}
					}
				}
			}
			remove
			{
				for (;;)
				{
					BeginItemLayoutEventHandler beginItemLayoutEventHandler = this.ᜇ;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return;
						case 1:
						{
							BeginItemLayoutEventHandler beginItemLayoutEventHandler2;
							if (beginItemLayoutEventHandler == beginItemLayoutEventHandler2)
							{
								num = 0;
								continue;
							}
							goto IL_002D;
						}
						case 2:
							if (true)
							{
							}
							goto IL_002D;
						}
						break;
						IL_002D:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
						{
							if (false)
							{
							}
							BeginItemLayoutEventHandler beginItemLayoutEventHandler2 = beginItemLayoutEventHandler;
							BeginItemLayoutEventHandler beginItemLayoutEventHandler3 = (BeginItemLayoutEventHandler)Delegate.Remove(beginItemLayoutEventHandler2, value);
							beginItemLayoutEventHandler = Interlocked.CompareExchange<BeginItemLayoutEventHandler>(ref this.ᜇ, beginItemLayoutEventHandler3, beginItemLayoutEventHandler2);
							num = 1;
							break;
						}
						}
					}
				}
			}
		}

		/// <summary>
		/// Event that rises when item end layout.
		/// </summary>
		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000928 RID: 2344 RVA: 0x000AE284 File Offset: 0x000AD284
		// (remove) Token: 0x06000929 RID: 2345 RVA: 0x000AE318 File Offset: 0x000AD318
		public event EndItemLayoutEventHandler EndItemLayout
		{
			add
			{
				for (;;)
				{
					EndItemLayoutEventHandler endItemLayoutEventHandler = this.ᜈ;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0025;
						case 1:
							goto IL_007C;
						case 2:
						{
							EndItemLayoutEventHandler endItemLayoutEventHandler2;
							if (endItemLayoutEventHandler == endItemLayoutEventHandler2)
							{
								num = 1;
								continue;
							}
							goto IL_0025;
						}
						}
						break;
						IL_0025:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007E;
						default:
						{
							if (false)
							{
							}
							EndItemLayoutEventHandler endItemLayoutEventHandler2 = endItemLayoutEventHandler;
							EndItemLayoutEventHandler endItemLayoutEventHandler3 = (EndItemLayoutEventHandler)Delegate.Combine(endItemLayoutEventHandler2, value);
							endItemLayoutEventHandler = Interlocked.CompareExchange<EndItemLayoutEventHandler>(ref this.ᜈ, endItemLayoutEventHandler3, endItemLayoutEventHandler2);
							num = 2;
							break;
						}
						}
					}
				}
				IL_007C:
				IL_007E:
				if (true)
				{
				}
			}
			remove
			{
				for (;;)
				{
					if (true)
					{
					}
					EndItemLayoutEventHandler endItemLayoutEventHandler = this.ᜈ;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_002D;
						case 1:
							return;
						case 2:
						{
							EndItemLayoutEventHandler endItemLayoutEventHandler2;
							if (endItemLayoutEventHandler == endItemLayoutEventHandler2)
							{
								num = 1;
								continue;
							}
							goto IL_002D;
						}
						}
						break;
						IL_002D:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
						{
							if (false)
							{
							}
							EndItemLayoutEventHandler endItemLayoutEventHandler2 = endItemLayoutEventHandler;
							EndItemLayoutEventHandler endItemLayoutEventHandler3 = (EndItemLayoutEventHandler)Delegate.Remove(endItemLayoutEventHandler2, value);
							endItemLayoutEventHandler = Interlocked.CompareExchange<EndItemLayoutEventHandler>(ref this.ᜈ, endItemLayoutEventHandler3, endItemLayoutEventHandler2);
							num = 2;
							break;
						}
						}
					}
				}
			}
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x000AE3B0 File Offset: 0x000AD3B0
		internal PdfListBase()
		{
			this.ᜁ = 10f;
			this.ᜂ = 5f;
			base..ctor();
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x000AE3DC File Offset: 0x000AD3DC
		internal PdfListBase(PdfListItemCollection A_0)
		{
			int num = 19;
			this.ᜁ = 10f;
			this.ᜂ = 5f;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentException(PdfNamedAction.b("\ud890\ue792\uf094殺\uea98뮚ﺜ\uf09e춠쾢삤쒦\udda8슪슬솮醰킲풴\ud9b6馸햺튼쮾\ue1c0ꇂꃄ\ue7c6ꟈ뻊ꇌꏎ", num), PdfNamedAction.b("\uf890\ue792\uf094殺\uea98", num));
			}
			this.ᜀ = A_0;
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x000AE43C File Offset: 0x000AD43C
		internal PdfListBase(PdfFontBase A_0)
		{
			this.ᜁ = 10f;
			this.ᜂ = 5f;
			base..ctor();
			this.Font = A_0;
		}

		/// <summary>
		/// Draws an list on the Graphics.
		/// </summary>
		/// <param name="graphics">Graphics context where the list should be printed.</param>
		/// <param name="x">X co-ordinate of the list.</param>
		/// <param name="y">Y co-ordinate of the list.</param>
		// Token: 0x0600092D RID: 2349 RVA: 0x000AE46C File Offset: 0x000AD46C
		public override void Draw(PdfCanvas graphics, float x, float y)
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
			sprῺ sprῺ = new sprῺ(this);
			sprῺ.ᜀ(graphics, x, y);
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x000AE4B8 File Offset: 0x000AD4B8
		protected override void DrawInternal(PdfCanvas graphics)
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
			sprῺ sprῺ = new sprῺ(this);
			sprῺ.ᜀ(graphics, PointF.Empty);
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x000AE508 File Offset: 0x000AD508
		protected override PdfLayoutResult Layout(PdfLayoutParams param)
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
			sprῺ sprῺ = new sprῺ(this);
			return sprῺ.ᜃ(param);
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x000AE554 File Offset: 0x000AD554
		internal void ᜀ(BeginItemLayoutEventArgs A_0)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜇ(this, A_0);
					num = 2;
					continue;
				case 1:
					IL_0008:
					break;
				case 2:
					goto IL_004F;
				}
				if (this.RiseBeginItemLayout)
				{
					num = 0;
					continue;
				}
				IL_004F:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0008;
				default:
					goto IL_006D;
				}
			}
			IL_006D:
			if (false)
			{
			}
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x000AE5D4 File Offset: 0x000AD5D4
		internal void ᜀ(EndItemLayoutEventArgs A_0)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					IL_0008:
					break;
				case 1:
					goto IL_004F;
				case 2:
					this.ᜈ(this, A_0);
					num = 1;
					continue;
				}
				if (this.RiseEndItemLayout)
				{
					num = 2;
					continue;
				}
				IL_004F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0008;
				default:
					goto IL_0065;
				}
			}
			IL_0065:
			if (false)
			{
			}
			if (true)
			{
			}
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x000AE654 File Offset: 0x000AD654
		// Note: this type is marked as 'beforefieldinit'.
		static PdfListBase()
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
			PdfListBase.c_splitChars = new char[] { '\n' };
		}

		// Token: 0x0400087D RID: 2173
		protected static readonly char[] c_splitChars;

		// Token: 0x0400087E RID: 2174
		private new PdfListItemCollection ᜀ;

		// Token: 0x0400087F RID: 2175
		private float ᜁ;

		// Token: 0x04000880 RID: 2176
		private float ᜂ;

		// Token: 0x04000881 RID: 2177
		private PdfFontBase ᜃ;

		// Token: 0x04000882 RID: 2178
		private PdfPen ᜄ;

		// Token: 0x04000883 RID: 2179
		private PdfBrush ᜅ;

		// Token: 0x04000884 RID: 2180
		private PdfStringFormat ᜆ;

		// Token: 0x04000885 RID: 2181
		private BeginItemLayoutEventHandler ᜇ;

		// Token: 0x04000886 RID: 2182
		private long[] \u25D9\u00A6\u00AB\u00A9;

		// Token: 0x04000887 RID: 2183
		private EndItemLayoutEventHandler ᜈ;
	}
}
