using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents list field item collection.
	/// </summary>
	// Token: 0x02000098 RID: 152
	public class PdfListFieldItemCollection : PdfCollection, sprℓ
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		/// <value>The  object.</value>
		// Token: 0x1700017C RID: 380
		public PdfListFieldItem this[int index]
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
				return (PdfListFieldItem)base.List[index];
			}
		}

		/// <summary>
		/// Adds the specified item in the collection.
		/// </summary>
		/// <param name="item">The  object which to be added in the collection.</param>
		/// <returns>item</returns>
		// Token: 0x06000549 RID: 1353 RVA: 0x0009361C File Offset: 0x0009261C
		public int Add(PdfListFieldItem item)
		{
			int num = 12;
			if (item == null)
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
						goto IL_0036;
					}
				}
				IL_0036:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue389\uf88b\ueb8dﶏ", num));
			}
			return this.ᜁ(item);
		}

		/// <summary>
		/// Inserts the list item field at the specified index.
		/// </summary>
		/// <param name="index">The index where to insert the new item.</param>
		/// <param name="item">The  object to be added to collection.</param>
		// Token: 0x0600054A RID: 1354 RVA: 0x00093680 File Offset: 0x00092680
		public void Insert(int index, PdfListFieldItem item)
		{
			int num = 10;
			if (item == null)
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_002E;
					}
				}
				IL_002E:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue187ﺉ\ue98b\ue38d", num));
			}
			this.ᜀ(index, item);
		}

		/// <summary>
		/// Removes the specified item.
		/// </summary>
		/// <param name="item">The  object which to be removed in the collection.</param>
		// Token: 0x0600054B RID: 1355 RVA: 0x000936E8 File Offset: 0x000926E8
		public void Remove(PdfListFieldItem item)
		{
			int num = 16;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (base.List.Contains(item))
					{
						num2 = 1;
						continue;
					}
					return;
				case 1:
					goto IL_0073;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0073;
					default:
						goto IL_008B;
					}
					break;
				case 3:
					goto IL_0049;
				}
				if (item == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 0;
				continue;
				IL_0073:
				this.ᜀ(item);
				num2 = 3;
			}
			IL_0049:
			return;
			IL_008B:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue78d\ue48f\uf791煉", num));
		}

		/// <summary>
		/// Removes the item at the specified position.
		/// </summary>
		/// <param name="index">The index where to remove the item.</param>
		// Token: 0x0600054C RID: 1356 RVA: 0x000937A4 File Offset: 0x000927A4
		public void RemoveAt(int index)
		{
			int num = 7;
			int num2 = 1;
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
						goto IL_006B;
					default:
						goto IL_0091;
					}
					break;
				case 2:
					if (index >= base.List.Count)
					{
						goto IL_006B;
					}
					goto IL_0099;
				case 3:
					num2 = 2;
					continue;
				}
				if (index >= 0)
				{
					num2 = 3;
					continue;
				}
				break;
				IL_006B:
				num2 = 0;
			}
			IL_0041:
			throw new ArgumentNullException(PdfNamedAction.b("\uec84\ue986\ued88\uee8a\uf58c", num));
			IL_0091:
			if (false)
			{
			}
			goto IL_0041;
			IL_0099:
			this.ᜀ(index);
		}

		/// <summary>
		/// Determines whether the item is contained by the collection.
		/// </summary>
		/// <param name="item">Check whether  object is exists in the collection or not.</param>
		/// <returns>
		/// <c>true</c> if the item is contained within the collection; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600054D RID: 1357 RVA: 0x00093854 File Offset: 0x00092854
		public bool Contains(PdfListFieldItem item)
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
			return base.List.Contains(item);
		}

		/// <summary>
		/// Gets the index of the specified item.
		/// </summary>
		/// <param name="item">A  object whose index is requested.</param>
		/// <returns>The index of the given item, -1 if the item does not exist.</returns>
		// Token: 0x0600054E RID: 1358 RVA: 0x0009389C File Offset: 0x0009289C
		public int IndexOf(PdfListFieldItem item)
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
			return base.List.IndexOf(item);
		}

		/// <summary>
		/// Clears the collection.
		/// </summary>
		// Token: 0x0600054F RID: 1359 RVA: 0x000938E4 File Offset: 0x000928E4
		public void Clear()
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
			this.ᜀ.ᜆ();
			base.List.Clear();
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00093938 File Offset: 0x00092938
		private int ᜁ(PdfListFieldItem A_0)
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
			this.ᜀ.ᜃ(((sprℓ)A_0).ᜀ());
			return base.List.Add(A_0);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00093990 File Offset: 0x00092990
		private void ᜀ(int A_0, PdfListFieldItem A_1)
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
			this.ᜀ.ᜀ(A_0, ((sprℓ)A_1).ᜀ());
			base.List.Insert(A_0, A_1);
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x000939EC File Offset: 0x000929EC
		private void ᜀ(int A_0)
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
			this.ᜀ.ᜁ(A_0);
			base.List.RemoveAt(A_0);
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00093A40 File Offset: 0x00092A40
		private void ᜀ(PdfListFieldItem A_0)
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
			int num = base.List.IndexOf(A_0);
			this.ᜀ.ᜁ(num);
			base.List.RemoveAt(num);
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x00093AA0 File Offset: 0x00092AA0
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
				return this.ᜀ;
			}
		}

		// Token: 0x0400057C RID: 1404
		private byte \u2593\u00A9\u00AC\u008C;

		// Token: 0x0400057D RID: 1405
		private long \u25D9\u008F\u008A\u0099;

		// Token: 0x0400057E RID: 1406
		private new spr\u2077 ᜀ = new spr\u2077();
	}
}
