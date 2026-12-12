using System;

namespace Spire.Pdf.Actions
{
	/// <summary>
	/// Represents collection of actions.
	/// </summary>
	// Token: 0x02000F8C RID: 3980
	public class PdfActionCollection : PdfCollection
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		/// <value></value>
		// Token: 0x17000C73 RID: 3187
		private PdfAction this[int A_0]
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
				return (PdfAction)base.List[A_0];
			}
		}

		/// <summary>
		/// Adds the specified action.
		/// </summary>
		/// <param name="action">The action.</param>
		/// <returns>action</returns>
		// Token: 0x060075AD RID: 30125 RVA: 0x005F0EB0 File Offset: 0x005EFEB0
		public int Add(PdfAction action)
		{
			int num = 19;
			while (action == null)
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
					throw new ArgumentNullException(PdfNamedAction.b("\uf090\uf092\ue194ﺖ\uf698\uf59a", num));
				}
			}
			return this.ᜁ(action);
		}

		/// <summary>
		/// Inserts the action at the specified position.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <param name="action">The action.</param>
		// Token: 0x060075AE RID: 30126 RVA: 0x005F0F14 File Offset: 0x005EFF14
		public void Insert(int index, PdfAction action)
		{
			int num = 0;
			while (action == null)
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
					if (true)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("ώ\ue37f\uf681\ued83\ue985\ue687", num));
				}
			}
			this.ᜀ(index, action);
		}

		/// <summary>
		/// Gets the index of the action.
		/// </summary>
		/// <param name="action">The action.</param>
		/// <returns>action</returns>
		// Token: 0x060075AF RID: 30127 RVA: 0x005F0F7C File Offset: 0x005EFF7C
		public int IndexOf(PdfAction action)
		{
			int num = 8;
			while (action == null)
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
					if (true)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("\ue785\ueb87ﺉ\ue58b\ue18dﺏ", num));
				}
			}
			return base.List.IndexOf(action);
		}

		/// <summary>
		/// Determines whether the action is contained within collection.
		/// </summary>
		/// <param name="action">The action.</param>
		/// <returns>
		/// Value, indicating the presents of the action in collection.
		/// </returns>
		// Token: 0x060075B0 RID: 30128 RVA: 0x005F0FE8 File Offset: 0x005EFFE8
		public bool Contains(PdfAction action)
		{
			int num = 15;
			while (action == null)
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
					if (true)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("\uec8c\uec8e\ue590朗杖練", num));
				}
			}
			return base.List.Contains(action);
		}

		/// <summary>
		/// Clears this collection.
		/// </summary>
		// Token: 0x060075B1 RID: 30129 RVA: 0x005F1054 File Offset: 0x005F0054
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
		/// Removes the specified action.
		/// </summary>
		/// <param name="action">The action.</param>
		// Token: 0x060075B2 RID: 30130 RVA: 0x005F1098 File Offset: 0x005F0098
		public void Remove(PdfAction action)
		{
			int num = 9;
			while (action == null)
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
					throw new ArgumentNullException(PdfNamedAction.b("\ue686\uea88ﾊ\ue48c\ue08eﾐ", num));
				}
			}
			this.ᜀ(action);
		}

		/// <summary>
		/// Removes the action at the specified position.
		/// </summary>
		/// <param name="index">The index.</param>
		// Token: 0x060075B3 RID: 30131 RVA: 0x005F10FC File Offset: 0x005F00FC
		public void RemoveAt(int index)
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
			this.ᜀ(index);
		}

		// Token: 0x060075B5 RID: 30133 RVA: 0x005F1160 File Offset: 0x005F0160
		private int ᜁ(PdfAction A_0)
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
			return base.List.Add(A_0);
		}

		// Token: 0x060075B6 RID: 30134 RVA: 0x005F11B8 File Offset: 0x005F01B8
		private void ᜀ(int A_0, PdfAction A_1)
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
			base.List.Insert(A_0, A_1);
		}

		// Token: 0x060075B7 RID: 30135 RVA: 0x005F1214 File Offset: 0x005F0214
		private void ᜀ()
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
			this.ᜀ.ᜆ();
			base.List.Clear();
		}

		// Token: 0x060075B8 RID: 30136 RVA: 0x005F1268 File Offset: 0x005F0268
		private void ᜀ(PdfAction A_0)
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
			base.List.Remove(A_0);
		}

		// Token: 0x060075B9 RID: 30137 RVA: 0x005F12C8 File Offset: 0x005F02C8
		private void ᜀ(int A_0)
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
			this.ᜀ.ᜁ(A_0);
			base.List.RemoveAt(A_0);
		}

		// Token: 0x04006175 RID: 24949
		private float \u25D8\u009A\u008E\u0097;

		// Token: 0x04006176 RID: 24950
		private float[] \u25D8\u0081ª\u0094;

		// Token: 0x04006177 RID: 24951
		private new spr\u2077 ᜀ = new spr\u2077();
	}
}
