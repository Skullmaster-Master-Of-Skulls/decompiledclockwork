using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents a base class for all page graphics elements.
	/// </summary>
	// Token: 0x02000EB0 RID: 3760
	public abstract class PdfGraphicsWidget
	{
		/// <summary>
		/// Draws an element on the Graphics.
		/// </summary>
		/// <param name="graphics">Graphics context where the element should be printed.</param>
		// Token: 0x06006E16 RID: 28182 RVA: 0x00594328 File Offset: 0x00593328
		public void Draw(PdfCanvas graphics)
		{
			int num = 9;
			if (graphics == null)
			{
				for (;;)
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
						goto IL_002C;
					}
				}
				IL_002C:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue086ﮈ\uea8aﶌ\ue78e\uf890\uf092\ue694", num));
			}
			this.Draw(graphics, PointF.Empty);
		}

		/// <summary>
		/// Draws an element on the Graphics.
		/// </summary>
		/// <param name="graphics">Graphics context where the element should be printed.</param>
		/// <param name="location">Location of the element in the Graphics' co-ordinate system.</param>
		// Token: 0x06006E17 RID: 28183 RVA: 0x00594394 File Offset: 0x00593394
		public void Draw(PdfCanvas graphics, PointF location)
		{
			int num = 16;
			if (graphics == null)
			{
				for (;;)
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
						goto IL_002C;
					}
				}
				IL_002C:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue98d\ue28f\uf391\ue493ﺕ\uf197蓮\uef9b", num));
			}
			this.Draw(graphics, location.X, location.Y);
		}

		/// <summary>
		/// Draws an element on the Graphics.
		/// </summary>
		/// <param name="graphics">Graphics context where the element should be printed.</param>
		/// <param name="x">X co-ordinate of the element.</param>
		/// <param name="y">Y co-ordinate of the element.</param>
		// Token: 0x06006E18 RID: 28184 RVA: 0x00594408 File Offset: 0x00593408
		public virtual void Draw(PdfCanvas graphics, float x, float y)
		{
			int num = 4;
			for (;;)
			{
				PdfGraphicsState pdfGraphicsState;
				bool flag;
				bool flag2;
				switch (num)
				{
				case 0:
					pdfGraphicsState = graphics.Save();
					graphics.TranslateTransform(x, y);
					num = 8;
					continue;
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					goto IL_00B2;
				case 2:
					num = 5;
					continue;
				case 3:
					graphics.Restore(pdfGraphicsState);
					num = 6;
					continue;
				case 5:
					flag2 = y != 0f;
					goto IL_006A;
				case 6:
					return;
				case 7:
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
						if (flag)
						{
							num = 3;
							continue;
						}
						return;
					}
					break;
				case 8:
					goto IL_00B2;
				case 9:
					flag2 = true;
					goto IL_006A;
				}
				IL_0038:
				if (x == 0f)
				{
					num = 2;
					continue;
				}
				num = 9;
				continue;
				goto IL_0038;
				IL_006A:
				flag = flag2;
				pdfGraphicsState = null;
				num = 1;
				continue;
				IL_00B2:
				this.DrawInternal(graphics);
				num = 7;
			}
		}

		// Token: 0x06006E19 RID: 28185
		protected abstract void DrawInternal(PdfCanvas graphics);
	}
}
