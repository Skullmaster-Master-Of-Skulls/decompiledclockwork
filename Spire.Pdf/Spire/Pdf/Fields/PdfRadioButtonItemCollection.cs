using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents collection of radio buttons items.
	/// </summary>
	// Token: 0x02000094 RID: 148
	public class PdfRadioButtonItemCollection : PdfCollection, sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="field">The field.</param>
		// Token: 0x06000516 RID: 1302 RVA: 0x00091DFC File Offset: 0x00090DFC
		public PdfRadioButtonItemCollection(PdfRadioButtonListField field)
		{
			this.ᜁ = field;
		}

		/// <summary>
		/// Adds the specified item.
		/// </summary>
		/// <param name="item">The  object to be added to collection.</param>
		/// <returns>The index of the added field.</returns>
		// Token: 0x06000517 RID: 1303 RVA: 0x00091E24 File Offset: 0x00090E24
		public int Add(PdfRadioButtonListItem item)
		{
			int num = 11;
			while (item != null)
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
					return this.ᜁ(item);
				}
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue088ﾊ\ue88c\ue28e", num));
		}

		/// <summary>
		/// Inserts an item at the specified index.
		/// </summary>
		/// <param name="index">The index where to insert the new item..</param>
		/// <param name="item">A  object to be added to collection.</param>
		// Token: 0x06000518 RID: 1304 RVA: 0x00091E88 File Offset: 0x00090E88
		public void Insert(int index, PdfRadioButtonListItem item)
		{
			int num = 7;
			while (item != null)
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
					this.ᜀ(index, item);
					return;
				}
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uec84\uf386\uec88\ue68a", num));
		}

		/// <summary>
		/// Removes the specified item from the collection.
		/// </summary>
		/// <param name="item">The  object which is to be removed from the collection.</param>
		// Token: 0x06000519 RID: 1305 RVA: 0x00091EF0 File Offset: 0x00090EF0
		public void Remove(PdfRadioButtonListItem item)
		{
			int num = 0;
			while (item != null)
			{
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
					this.ᜀ(item);
					return;
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("\u177d\uf47f\ue781\ue983", num));
		}

		/// <summary>
		/// Removes the item at the specified position.
		/// </summary>
		/// <param name="index">The index where to remove the item.</param>
		// Token: 0x0600051A RID: 1306 RVA: 0x00091F54 File Offset: 0x00090F54
		public void RemoveAt(int index)
		{
			int num = 19;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0069;
				case 1:
					if (index >= base.List.Count)
					{
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0081;
					}
					break;
				case 3:
					num2 = 1;
					continue;
				}
				IL_0029:
				if (index >= 0)
				{
					num2 = 3;
					continue;
				}
				break;
				goto IL_0029;
			}
			IL_0037:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf890ﶒ\uf194\uf296\ue198", num));
			IL_0069:
			goto IL_0037;
			IL_0081:
			if (true)
			{
			}
			if (false)
			{
			}
			PdfRadioButtonListItem pdfRadioButtonListItem = (PdfRadioButtonListItem)base.List[index];
			this.ᜀ.ᜁ(index);
			base.List.RemoveAt(index);
		}

		/// <summary>
		/// Gets the index of the item within the collection.
		/// </summary>
		/// <param name="item">A  object whose index is requested.</param>
		/// <returns>Index of the item with the collection.</returns>
		// Token: 0x0600051B RID: 1307 RVA: 0x00092024 File Offset: 0x00091024
		public int IndexOf(PdfRadioButtonListItem item)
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
		/// Determines whether the collection contains the specified item.
		/// </summary>
		/// <param name="item">Check whether  object is exists in the collection or not.</param>
		/// <returns>
		/// <c>true</c> if collection contains specified item; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600051C RID: 1308 RVA: 0x0009206C File Offset: 0x0009106C
		public bool Contains(PdfRadioButtonListItem item)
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
		/// Clears the item collection.
		/// </summary>
		// Token: 0x0600051D RID: 1309 RVA: 0x000920B4 File Offset: 0x000910B4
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
			this.ᜀ();
		}

		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		/// <value>Returns item at the specified position.</value>
		// Token: 0x1700016E RID: 366
		public PdfRadioButtonListItem this[int index]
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
				return (PdfRadioButtonListItem)base.List[index];
			}
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00092144 File Offset: 0x00091144
		private int ᜁ(PdfRadioButtonListItem A_0)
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
			this.ᜀ.ᜃ(new spr\u1736(A_0));
			A_0.ᜀ(this.ᜁ);
			return base.List.Add(A_0);
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x000921A8 File Offset: 0x000911A8
		private void ᜀ(int A_0, PdfRadioButtonListItem A_1)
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
			this.ᜀ.ᜀ(A_0, new spr\u1736(A_1));
			A_1.ᜀ(this.ᜁ);
			base.List.Insert(A_0, A_1);
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00092210 File Offset: 0x00091210
		private void ᜀ(PdfRadioButtonListItem A_0)
		{
			for (;;)
			{
				IL_0000:
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
						{
							if (false)
							{
							}
							int num2 = base.List.IndexOf(A_0);
							this.ᜀ.ᜁ(num2);
							A_0.ᜀ(null);
							base.List.RemoveAt(num2);
							num = 2;
							continue;
						}
						}
						break;
					case 2:
						return;
					}
					if (!base.List.Contains(A_0))
					{
						return;
					}
					num = 1;
				}
			}
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x000922B8 File Offset: 0x000912B8
		private void ᜀ()
		{
			IEnumerator enumerator = base.List.GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_007B;
					case 1:
						goto IL_0059;
					case 2:
						num = 0;
						continue;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						PdfRadioButtonListItem pdfRadioButtonListItem = (PdfRadioButtonListItem)enumerator.Current;
						pdfRadioButtonListItem.ᜀ(null);
						num = 1;
						continue;
					}
					}
					goto IL_0032;
					IL_0059:
					num = 4;
					continue;
					IL_0032:
					if (true)
					{
					}
					goto IL_0059;
				}
				IL_007B:;
			}
			finally
			{
				int num;
				IDisposable disposable;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00C7:
					disposable.Dispose();
					num = 0;
					break;
				default:
					if (false)
					{
					}
					goto IL_00AD;
				}
				for (;;)
				{
					IL_009B:
					switch (num)
					{
					case 0:
						goto IL_00D7;
					case 1:
						goto IL_00C7;
					case 2:
						if (disposable != null)
						{
							num = 1;
							continue;
						}
						goto IL_00D9;
					}
					goto IL_00AD;
				}
				IL_00D7:
				IL_00D9:
				goto EndFinally_5;
				IL_00AD:
				disposable = enumerator as IDisposable;
				num = 2;
				goto IL_009B;
				EndFinally_5:;
			}
			this.ᜀ.ᜆ();
			base.List.Clear();
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x000923D0 File Offset: 0x000913D0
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

		// Token: 0x0400055F RID: 1375
		private new spr\u2077 ᜀ = new spr\u2077();

		// Token: 0x04000560 RID: 1376
		private float[] \u2593\u008A\u00A9\u00AD;

		// Token: 0x04000561 RID: 1377
		private string[] \u2460\u0097\u0082\u0084;

		// Token: 0x04000562 RID: 1378
		private int[] \u25D9\u009A\u0087\u00A4;

		// Token: 0x04000563 RID: 1379
		private string[] \u2609\u0093\u0094\u0098;

		// Token: 0x04000564 RID: 1380
		private PdfRadioButtonListField ᜁ;
	}
}
