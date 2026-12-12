using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Pdf.Actions;

namespace Spire.Pdf
{
	/// <summary>
	/// Base collection of the pdf objects.
	/// </summary>
	// Token: 0x02000008 RID: 8
	public class PdfCollection : IEnumerable
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600002D RID: 45 RVA: 0x00039C10 File Offset: 0x00038C10
		public PdfCollection()
		{
			this.ᜀ = new List<object>();
		}

		/// <summary>
		/// Gets number of the elements in the collection.
		/// </summary>
		/// <value>The total number of elements in the collection.</value>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00039C30 File Offset: 0x00038C30
		public int Count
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
				return this.ᜀ.Count;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00039C78 File Offset: 0x00038C78
		protected IList List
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

		// Token: 0x06000030 RID: 48 RVA: 0x00039CBC File Offset: 0x00038CBC
		internal void ᜀ(sprℓ[] A_0, int A_1)
		{
			int num = 12;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008C;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0052;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					if (A_1 < 0)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					goto IL_00A2;
				case 3:
					goto IL_0050;
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_0050:
			throw new ArgumentNullException(PdfNamedAction.b("\ueb89ﺋﲍ\uf18f\ueb91", num));
			IL_0052:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue389\ue28b\uea8d\uf58f\uea91", num));
			IL_008C:
			goto IL_0052;
			IL_00A2:
			this.ᜀ.CopyTo(A_0, A_1);
		}

		/// <summary>
		/// Returns an enumerator that iterates through a collection.
		/// </summary>
		/// <returns>Returns an enumerator that iterates through a collection.</returns>
		// Token: 0x06000031 RID: 49 RVA: 0x00039D78 File Offset: 0x00038D78
		public IEnumerator GetEnumerator()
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
			return this.ᜀ.GetEnumerator();
		}

		// Token: 0x0400002A RID: 42
		private bool \u25D8\u0090\u008C\u008E;

		// Token: 0x0400002B RID: 43
		private List<object> ᜀ;
	}
}
