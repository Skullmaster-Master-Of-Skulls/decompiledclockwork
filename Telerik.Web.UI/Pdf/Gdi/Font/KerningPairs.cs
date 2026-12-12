using System;
using System.Collections;

namespace Telerik.Pdf.Gdi.Font
{
	// Token: 0x02001614 RID: 5652
	internal class KerningPairs
	{
		/// <summary>
		///     Creates an instance of KerningPairs allocating space for 
		///     100 kerning pairs.
		/// </summary>
		// Token: 0x0600DC24 RID: 56356 RVA: 0x00301F6B File Offset: 0x0030016B
		public KerningPairs()
			: this(100)
		{
		}

		/// <summary>
		///     Creates an instance of KerningPairs allocating space for 
		///     <i>numPairs</i> kerning pairs.
		/// </summary>
		/// <param name="numPairs"></param>
		// Token: 0x0600DC25 RID: 56357 RVA: 0x00301F75 File Offset: 0x00300175
		public KerningPairs(int numPairs)
		{
			this.pairs = new Hashtable(100);
		}

		/// <summary>
		///     Returns true if a kerning value exists for the supplied 
		///     glyph index pair.
		/// </summary>
		/// <param name="left">Glyph index for left-hand glyph.</param>
		/// <param name="right">Glyph index for right-hand glyph.</param>
		/// <returns></returns>
		// Token: 0x0600DC26 RID: 56358 RVA: 0x00301F8A File Offset: 0x0030018A
		public bool HasKerning(int left, int right)
		{
			return this.pairs.Contains(this.GetIndex(left, right));
		}

		/// <summary>
		///     Gets the kerning amount for the supplied glyph index pair.
		/// </summary>
		// Token: 0x1700435E RID: 17246
		public int this[int left, int right]
		{
			get
			{
				int index = this.GetIndex(left, right);
				if (!this.pairs.Contains(index))
				{
					return 0;
				}
				return (int)this.pairs[index];
			}
		}

		/// <summary>
		///     Gets the number of kernings pairs.
		/// </summary>
		// Token: 0x1700435F RID: 17247
		// (get) Token: 0x0600DC28 RID: 56360 RVA: 0x00301FE5 File Offset: 0x003001E5
		public int Length
		{
			get
			{
				return this.pairs.Count;
			}
		}

		/// <summary>
		///     Creates a new kerning pair.
		/// </summary>
		/// <remarks>
		///     This method will ignore duplicates.
		/// </remarks>
		/// <param name="left">The glyph index for the left-hand glyph in the kerning pair.</param>
		/// <param name="right">The glyph index for the right-hand glyph in the kerning pair. </param>
		/// <param name="value">The kerning value for the supplied pair.</param>
		// Token: 0x0600DC29 RID: 56361 RVA: 0x00301FF4 File Offset: 0x003001F4
		internal void Add(int left, int right, int value)
		{
			if (value != 0)
			{
				int index = this.GetIndex(left, right);
				if (!this.pairs.Contains(index))
				{
					this.pairs[index] = value;
				}
			}
		}

		/// <summary>
		///     Returns a kerning pair identifier.
		/// </summary>
		/// <param name="left"></param>
		/// <param name="right"></param>
		/// <returns></returns>
		// Token: 0x0600DC2A RID: 56362 RVA: 0x00302037 File Offset: 0x00300237
		private int GetIndex(int left, int right)
		{
			return (left << 16) + right;
		}

		/// <summary>
		///     Key - Kerning pair identifier
		///     Value - Kerning amount
		/// </summary>
		// Token: 0x04003D88 RID: 15752
		private IDictionary pairs;
	}
}
