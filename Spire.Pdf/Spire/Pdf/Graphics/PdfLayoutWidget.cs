using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.HtmlToPdf;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents the base class for all elements that can be layout on the pages.
	/// </summary>
	/// [System.Security.Permissions.PermissionSet(System.Security.Permissions.SecurityAction.Assert, Name = "FullTrust")]
	// Token: 0x02000109 RID: 265
	public abstract class PdfLayoutWidget : PdfGraphicsWidget
	{
		/// <summary>
		/// Event. Raises after the element was printed on the page.
		/// </summary>
		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060008A5 RID: 2213 RVA: 0x000ABA88 File Offset: 0x000AAA88
		// (remove) Token: 0x060008A6 RID: 2214 RVA: 0x000ABB1C File Offset: 0x000AAB1C
		public event EndPageLayoutEventHandler EndPageLayout
		{
			add
			{
				for (;;)
				{
					EndPageLayoutEventHandler endPageLayoutEventHandler = this.ᜂ;
					if (true)
					{
					}
					int num = 1;
					for (;;)
					{
						EndPageLayoutEventHandler endPageLayoutEventHandler2;
						switch (num)
						{
						case 0:
							if (endPageLayoutEventHandler == endPageLayoutEventHandler2)
							{
								num = 2;
								continue;
							}
							goto IL_0037;
						case 1:
							goto IL_0037;
						case 2:
							goto IL_0068;
						}
						break;
						IL_0037:
						endPageLayoutEventHandler2 = endPageLayoutEventHandler;
						EndPageLayoutEventHandler endPageLayoutEventHandler3 = (EndPageLayoutEventHandler)Delegate.Combine(endPageLayoutEventHandler2, value);
						endPageLayoutEventHandler = Interlocked.CompareExchange<EndPageLayoutEventHandler>(ref this.ᜂ, endPageLayoutEventHandler3, endPageLayoutEventHandler2);
						num = 0;
					}
				}
				IL_0068:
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
			remove
			{
				for (;;)
				{
					EndPageLayoutEventHandler endPageLayoutEventHandler = this.ᜂ;
					if (true)
					{
					}
					int num = 0;
					for (;;)
					{
						EndPageLayoutEventHandler endPageLayoutEventHandler2;
						switch (num)
						{
						case 0:
							goto IL_0037;
						case 1:
							goto IL_0068;
						case 2:
							if (endPageLayoutEventHandler == endPageLayoutEventHandler2)
							{
								num = 1;
								continue;
							}
							goto IL_0037;
						}
						break;
						IL_0037:
						endPageLayoutEventHandler2 = endPageLayoutEventHandler;
						EndPageLayoutEventHandler endPageLayoutEventHandler3 = (EndPageLayoutEventHandler)Delegate.Remove(endPageLayoutEventHandler2, value);
						endPageLayoutEventHandler = Interlocked.CompareExchange<EndPageLayoutEventHandler>(ref this.ᜂ, endPageLayoutEventHandler3, endPageLayoutEventHandler2);
						num = 2;
					}
				}
				IL_0068:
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
		/// Event. Raises before the element should be printed on the page.
		/// </summary>
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060008A7 RID: 2215 RVA: 0x000ABBB0 File Offset: 0x000AABB0
		// (remove) Token: 0x060008A8 RID: 2216 RVA: 0x000ABC44 File Offset: 0x000AAC44
		public event BeginPageLayoutEventHandler BeginPageLayout
		{
			add
			{
				for (;;)
				{
					BeginPageLayoutEventHandler beginPageLayoutEventHandler = this.ᜃ;
					int num = 1;
					for (;;)
					{
						BeginPageLayoutEventHandler beginPageLayoutEventHandler2;
						switch (num)
						{
						case 0:
							if (beginPageLayoutEventHandler == beginPageLayoutEventHandler2)
							{
								num = 2;
								continue;
							}
							goto IL_002F;
						case 1:
							goto IL_002F;
						case 2:
							goto IL_0060;
						}
						break;
						IL_002F:
						beginPageLayoutEventHandler2 = beginPageLayoutEventHandler;
						BeginPageLayoutEventHandler beginPageLayoutEventHandler3 = (BeginPageLayoutEventHandler)Delegate.Combine(beginPageLayoutEventHandler2, value);
						beginPageLayoutEventHandler = Interlocked.CompareExchange<BeginPageLayoutEventHandler>(ref this.ᜃ, beginPageLayoutEventHandler3, beginPageLayoutEventHandler2);
						num = 0;
					}
				}
				IL_0060:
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
			}
			remove
			{
				for (;;)
				{
					BeginPageLayoutEventHandler beginPageLayoutEventHandler = this.ᜃ;
					int num = 0;
					for (;;)
					{
						BeginPageLayoutEventHandler beginPageLayoutEventHandler2;
						switch (num)
						{
						case 0:
							goto IL_002F;
						case 1:
							if (beginPageLayoutEventHandler == beginPageLayoutEventHandler2)
							{
								num = 2;
								continue;
							}
							goto IL_002F;
						case 2:
							goto IL_0060;
						}
						break;
						IL_002F:
						beginPageLayoutEventHandler2 = beginPageLayoutEventHandler;
						BeginPageLayoutEventHandler beginPageLayoutEventHandler3 = (BeginPageLayoutEventHandler)Delegate.Remove(beginPageLayoutEventHandler2, value);
						beginPageLayoutEventHandler = Interlocked.CompareExchange<BeginPageLayoutEventHandler>(ref this.ᜃ, beginPageLayoutEventHandler3, beginPageLayoutEventHandler2);
						num = 1;
					}
				}
				IL_0060:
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
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060008A9 RID: 2217 RVA: 0x000ABCD8 File Offset: 0x000AACD8
		internal bool RaiseEndPageLayout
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
				return this.ᜂ != null;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060008AA RID: 2218 RVA: 0x000ABD20 File Offset: 0x000AAD20
		internal bool RaiseBeginPageLayout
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
				return this.ᜃ != null;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x000ABD68 File Offset: 0x000AAD68
		internal bool EmbedFontResource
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
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x000ABDAC File Offset: 0x000AADAC
		internal List<string> EmbeddedFontNameList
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

		/// <summary>
		/// Draws the element on the page.
		/// </summary>
		/// <param name="page">Current page where the element should be drawn.</param>
		/// <param name="location">Start location on the page.</param>
		/// <returns>Layouting result.</returns>
		// Token: 0x060008AD RID: 2221 RVA: 0x000ABDF0 File Offset: 0x000AADF0
		public PdfLayoutResult Draw(PdfPageBase page, PointF location)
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
			return this.Draw(page, location.X, location.Y);
		}

		/// <summary>
		/// Draws the element on the page.
		/// </summary>
		/// <param name="page">Current page where the element should be drawn.</param>
		/// <param name="x">X co-ordinate of the element on the page.</param>
		/// <param name="y">Y co-ordinate of the element on the page.</param>
		/// <returns>Lay outing result.</returns>
		// Token: 0x060008AE RID: 2222 RVA: 0x000ABE40 File Offset: 0x000AAE40
		public PdfLayoutResult Draw(PdfPageBase page, float x, float y)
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
			return this.Draw(page, x, y, null);
		}

		/// <summary>
		/// Draws the element on the page.
		/// </summary>
		/// <param name="page">Current page where the element should be drawn.</param>
		/// <param name="layoutRectangle">RectangleF structure that specifies the bounds of the element.</param>
		/// <returns>Lay outing result.</returns>
		// Token: 0x060008AF RID: 2223 RVA: 0x000ABE88 File Offset: 0x000AAE88
		public PdfLayoutResult Draw(PdfPageBase page, RectangleF layoutRectangle)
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
			return this.Draw(page, layoutRectangle, null);
		}

		/// <summary>
		/// Draws the element on the page.
		/// </summary>
		/// <param name="page">Current page where the element should be drawn.</param>
		/// <param name="layoutRectangle">RectangleF structure that specifies the bounds of the element.</param>
		/// <returns>Lay outing result.</returns>
		// Token: 0x060008B0 RID: 2224 RVA: 0x000ABECC File Offset: 0x000AAECC
		public PdfLayoutResult Draw(PdfPageBase page, RectangleF layoutRectangle, bool embedFonts)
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
			this.ᜀ = embedFonts;
			return this.Draw(page, layoutRectangle, null);
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x000ABF18 File Offset: 0x000AAF18
		internal PdfLayoutResult ᜀ(PdfPageBase A_0, RectangleF A_1, bool A_2, List<string> A_3)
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
			this.ᜀ = A_2;
			this.ᜁ = A_3;
			return this.Draw(A_0, A_1, null);
		}

		/// <summary>
		/// Draws the element on the page.
		/// </summary>
		/// <param name="page">Current page where the element should be drawn.</param>
		/// <param name="location">Start location on the page.</param>
		/// <param name="format">Lay outing format.</param>
		/// <returns>Lay outing result.</returns>
		// Token: 0x060008B2 RID: 2226 RVA: 0x000ABF6C File Offset: 0x000AAF6C
		public PdfLayoutResult Draw(PdfPageBase page, PointF location, PdfTextLayout format)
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
			return this.Draw(page, location.X, location.Y, format);
		}

		/// <summary>
		/// Draws the element on the page.
		/// </summary>
		/// <param name="page">Current page where the element should be drawn.</param>
		/// <param name="x">X co-ordinate of the element on the page.</param>
		/// <param name="y">Y co-ordinate of the element on the page.</param>
		/// <param name="format">Layout format.</param>
		/// <returns>Layout result.</returns>
		// Token: 0x060008B3 RID: 2227 RVA: 0x000ABFC0 File Offset: 0x000AAFC0
		public PdfLayoutResult Draw(PdfPageBase page, float x, float y, PdfTextLayout format)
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
			RectangleF rectangleF = new RectangleF(x, y, 0f, 0f);
			return this.Draw(page, rectangleF, format);
		}

		/// <summary>
		/// Draws the element on the page.
		/// </summary>
		/// <param name="page">Current page where the element should be drawn.</param>
		/// <param name="layoutRectangle">RectangleF structure that specifies the bounds of the element.</param>
		/// <param name="format">Layout format.</param>
		/// <returns>Layout result.</returns>
		// Token: 0x060008B4 RID: 2228 RVA: 0x000AC018 File Offset: 0x000AB018
		public PdfLayoutResult Draw(PdfPageBase page, RectangleF layoutRectangle, PdfTextLayout format)
		{
			int num = 12;
			int num2 = 0;
			PdfLayoutParams pdfLayoutParams;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0056;
					}
					if (false)
					{
					}
					break;
				case 1:
					goto IL_0090;
				case 2:
					goto IL_005E;
				}
				goto IL_0053;
				IL_0056:
				num2 = 2;
				continue;
				IL_0053:
				if (page == null)
				{
					goto IL_0056;
				}
				pdfLayoutParams = new PdfLayoutParams();
				pdfLayoutParams.Page = page;
				pdfLayoutParams.Bounds = layoutRectangle;
				num2 = 1;
			}
			IL_005E:
			throw new ArgumentNullException(PdfNamedAction.b("憎\ued8b\ue98d\uf58f", num));
			IL_0090:
			pdfLayoutParams.Format = ((format != null) ? format : new PdfTextLayout());
			return this.Layout(pdfLayoutParams);
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x000AC0D4 File Offset: 0x000AB0D4
		internal PdfLayoutResult ᜀ(PdfNewPage A_0, RectangleF A_1, float[] A_2, PdfTextLayout A_3)
		{
			int num = 1;
			if (true)
			{
			}
			int num2 = 0;
			HtmlToPdfLayoutParams htmlToPdfLayoutParams;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0056;
					}
					if (false)
					{
					}
					break;
				case 1:
					goto IL_005E;
				case 2:
					goto IL_0097;
				}
				goto IL_0053;
				IL_0056:
				num2 = 1;
				continue;
				IL_0053:
				if (A_0 == null)
				{
					goto IL_0056;
				}
				htmlToPdfLayoutParams = new HtmlToPdfLayoutParams();
				htmlToPdfLayoutParams.VerticalOffsets = A_2;
				htmlToPdfLayoutParams.Page = A_0;
				htmlToPdfLayoutParams.Bounds = A_1;
				num2 = 2;
			}
			IL_005E:
			throw new ArgumentNullException(PdfNamedAction.b("\u0f7e\ue080\ue482\ue084", num));
			IL_0097:
			htmlToPdfLayoutParams.Format = ((A_3 != null) ? A_3 : new PdfTextLayout());
			return this.Layout(htmlToPdfLayoutParams);
		}

		// Token: 0x060008B6 RID: 2230
		protected abstract PdfLayoutResult Layout(PdfLayoutParams param);

		// Token: 0x060008B7 RID: 2231 RVA: 0x000AC198 File Offset: 0x000AB198
		protected virtual PdfLayoutResult Layout(HtmlToPdfLayoutParams param)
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
			return null;
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x000AC1D4 File Offset: 0x000AB1D4
		internal void ᜀ(EndPageLayoutEventArgs A_0)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0069;
				case 1:
					this.ᜂ(this, A_0);
					num = 0;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004A;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				goto IL_0042;
				IL_004A:
				num = 1;
				continue;
				IL_0042:
				if (this.ᜂ != null)
				{
					goto IL_004A;
				}
				break;
			}
			IL_0069:
			if (true)
			{
			}
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x000AC254 File Offset: 0x000AB254
		internal void ᜀ(BeginPageLayoutEventArgs A_0)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0052;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
					this.ᜃ(this, A_0);
					num = 2;
					continue;
				case 2:
					return;
				}
				goto IL_004A;
				IL_0052:
				num = 1;
				continue;
				IL_004A:
				if (this.ᜃ != null)
				{
					goto IL_0052;
				}
				break;
			}
		}

		// Token: 0x04000840 RID: 2112
		private long \u2609\u0081\u0095\u0093;

		// Token: 0x04000841 RID: 2113
		private byte[] \u25D9\u00A3\u008C\u00AE;

		// Token: 0x04000842 RID: 2114
		private bool ᜀ;

		// Token: 0x04000843 RID: 2115
		private List<string> ᜁ = new List<string>();

		// Token: 0x04000844 RID: 2116
		private long \u25D8\u0084\u0089\u0094;

		// Token: 0x04000845 RID: 2117
		private long[] \u25D8\u0090\u00A6\u0093;

		// Token: 0x04000846 RID: 2118
		private EndPageLayoutEventHandler ᜂ;

		// Token: 0x04000847 RID: 2119
		private byte[] \u25D9\u0090\u00AF\u008B;

		// Token: 0x04000848 RID: 2120
		private BeginPageLayoutEventHandler ᜃ;
	}
}
