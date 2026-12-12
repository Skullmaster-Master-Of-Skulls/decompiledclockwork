using System;
using System.Collections.Generic;
using Spire.Doc.Fields;

namespace Spire.Doc.Collections
{
	// Token: 0x02000544 RID: 1348
	[CLSCompliant(false)]
	public class ShapeObjectTextCollection
	{
		/// <summary>
		/// Add ShapeObject's text to text collection.
		/// </summary>
		/// <param name="shapeId">The shape id.</param>
		/// <param name="textBox">The text box.</param>
		// Token: 0x06004657 RID: 18007 RVA: 0x0040E918 File Offset: 0x0040D918
		public void AddTextBox(int shapeId, TextBox textBox)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜀ = new Dictionary<int, TextBox>();
					num = 1;
					continue;
				case 1:
					goto IL_006F;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006F;
				default:
					if (false)
					{
					}
					if (this.ᜀ != null)
					{
						goto IL_0071;
					}
					num = 0;
					break;
				}
			}
			IL_006F:
			IL_0071:
			this.ᜀ.Add(shapeId, textBox);
		}

		/// <summary>
		/// Get ShapeObject's text body by text identifier.
		/// </summary>
		/// <param name="shapeId">The shape id.</param>
		/// <returns></returns>
		// Token: 0x06004658 RID: 18008 RVA: 0x0040E9A4 File Offset: 0x0040D9A4
		public TextBox GetTextBox(int shapeId)
		{
			TextBox textBox;
			for (;;)
			{
				textBox = null;
				if (true)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0026;
						default:
							if (false)
							{
							}
							textBox = this.ᜀ[shapeId];
							this.ᜀ.Remove(shapeId);
							num = 2;
							continue;
						}
						break;
					case 1:
						goto IL_0026;
					case 2:
						return textBox;
					}
					break;
					IL_0026:
					if (!this.ᜀ.ContainsKey(shapeId))
					{
						return textBox;
					}
					num = 0;
				}
			}
			return textBox;
		}

		// Token: 0x040036A1 RID: 13985
		private int \u25D9\u0092\u00A9\u0080;

		// Token: 0x040036A2 RID: 13986
		private float \u2609\u0096\u0095\u0095;

		// Token: 0x040036A3 RID: 13987
		private bool \u25D9\u0084\u00A4\u009C;

		// Token: 0x040036A4 RID: 13988
		private Dictionary<int, TextBox> ᜀ = new Dictionary<int, TextBox>();
	}
}
