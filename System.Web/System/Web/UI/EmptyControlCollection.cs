using System;

namespace System.Web.UI
{
	/// <summary>Provides standard support for a <see cref="T:System.Web.UI.ControlCollection" /> collection that is always empty.</summary>
	// Token: 0x02000283 RID: 643
	public class EmptyControlCollection : ControlCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.EmptyControlCollection" /> class.</summary>
		/// <param name="owner">The <see cref="T:System.Web.UI.Control" /> that owns this collection as its collection of child controls. </param>
		// Token: 0x06001E62 RID: 7778 RVA: 0x00061A10 File Offset: 0x0005FC10
		public EmptyControlCollection(Control owner)
			: base(owner)
		{
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x00061A19 File Offset: 0x0005FC19
		private void ThrowNotSupportedException()
		{
			throw new HttpException(SR.GetString("Control_does_not_allow_children", new object[] { base.Owner.GetType().ToString() }));
		}

		/// <summary>Denies the addition of the specified <see cref="T:System.Web.UI.Control" /> object to the collection.</summary>
		/// <param name="child">The <see cref="T:System.Web.UI.Control" /> to be added. This parameter is always ignored. </param>
		/// <exception cref="T:System.Web.HttpException">Always issued, because the control does not allow child controls. </exception>
		// Token: 0x06001E64 RID: 7780 RVA: 0x00061A43 File Offset: 0x0005FC43
		public override void Add(Control child)
		{
			this.ThrowNotSupportedException();
		}

		/// <summary>Denies the addition of the specified <see cref="T:System.Web.UI.Control" /> object to the collection, at the specified index position.</summary>
		/// <param name="index">The index at which to add the <see cref="T:System.Web.UI.Control" />. This parameter is always ignored. </param>
		/// <param name="child">The <see cref="T:System.Web.UI.Control" /> to be added. This parameter is always ignored. </param>
		/// <exception cref="T:System.Web.HttpException">Always issued, because the control does not allow child controls. </exception>
		// Token: 0x06001E65 RID: 7781 RVA: 0x00061A43 File Offset: 0x0005FC43
		public override void AddAt(int index, Control child)
		{
			this.ThrowNotSupportedException();
		}
	}
}
