using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Implements enumerator to the loaded page collection.
	/// </summary>
	// Token: 0x0200006D RID: 109
	public class PdfPageWidgetEnumerator : IEnumerator
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="collection">The collection.</param>
		// Token: 0x0600030B RID: 779 RVA: 0x0007A86C File Offset: 0x0007986C
		public PdfPageWidgetEnumerator(PdfPageCollection collection)
		{
			int num = 16;
			this.ᜁ = -1;
			base..ctor();
			if (collection == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ued8dﾏﺑ\uf893\uf395ﮗ\uee99\uf59b\uf19d캟", num));
			}
			this.ᜀ = collection;
		}

		/// <summary>
		/// Gets the current element in the collection.
		/// </summary>
		/// <value></value>
		/// <returns>The current element in the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		/// The enumerator is positioned before the first element of the collection
		/// or after the last element. </exception>
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600030C RID: 780 RVA: 0x0007A8B0 File Offset: 0x000798B0
		public object Current
		{
			get
			{
				int num = 11;
				int num2 = 3;
				for (;;)
				{
					IL_0013:
					switch (num2)
					{
					case 0:
						while (this.ᜁ >= this.ᜀ.Count)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 1;
								goto IL_0013;
							}
						}
						goto IL_00A6;
					case 1:
						goto IL_00A4;
					case 2:
						num2 = 0;
						continue;
					}
					if (true)
					{
					}
					if (this.ᜁ >= 0)
					{
						goto IL_00A6;
					}
					num2 = 2;
				}
				IL_00A4:
				throw new InvalidOperationException(PdfNamedAction.b("\udd88\ue38a\ue88c꾎\uf890ﶒ\uf194\uf296\ue198뮚\uf49c\uec9e膠첢키펦覨쒪쮬辮쎰튲\udbb4킶\udcb8閺", num));
				IL_00A6:
				return this.ᜀ[this.ᜁ];
			}
		}

		/// <summary>
		/// Advances the enumerator to the next element of the collection.
		/// </summary>
		/// <returns>
		/// true if the enumerator was successfully advanced to the next element;
		/// false if the enumerator has passed the end of the collection.
		/// </returns>
		/// <exception cref="T:System.InvalidOperationException">
		/// The collection was modified after the enumerator was created. </exception>
		// Token: 0x0600030D RID: 781 RVA: 0x0007A974 File Offset: 0x00079974
		public bool MoveNext()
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
			this.ᜁ++;
			return this.ᜁ < this.ᜀ.Count;
		}

		/// <summary>
		/// Sets the enumerator to its initial position,
		/// which is before the first element in the collection.
		/// </summary>
		/// <exception cref="T:System.InvalidOperationException">
		/// The collection was modified after the enumerator was created. </exception>
		// Token: 0x0600030E RID: 782 RVA: 0x0007A9D4 File Offset: 0x000799D4
		public void Reset()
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
			this.ᜁ = -1;
		}

		// Token: 0x040004C2 RID: 1218
		private PdfPageCollection ᜀ;

		// Token: 0x040004C3 RID: 1219
		private float[] \u2460\u0083\u00A3\u009D;

		// Token: 0x040004C4 RID: 1220
		private bool[] \u25D9\u0080\u00A6\u0092;

		// Token: 0x040004C5 RID: 1221
		private int ᜁ;
	}
}
