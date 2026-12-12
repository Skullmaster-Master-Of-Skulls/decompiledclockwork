using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection container that enables a <see cref="T:System.Web.UI.WebControls.MultiView" /> control to maintain a list of its child controls.</summary>
	// Token: 0x02000482 RID: 1154
	public class ViewCollection : ControlCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ViewCollection" /> class.</summary>
		/// <param name="owner">The <see cref="T:System.Web.UI.WebControls.MultiView" /> control that owns this collection of child controls. </param>
		// Token: 0x06003931 RID: 14641 RVA: 0x00061A10 File Offset: 0x0005FC10
		public ViewCollection(Control owner)
			: base(owner)
		{
		}

		/// <summary>Adds the specified <see cref="T:System.Web.UI.WebControls.View" /> control to the collection.</summary>
		/// <param name="v">The <see cref="T:System.Web.UI.WebControls.View" /> control to add to the collection. </param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="v" /> parameter does not specify a <see cref="T:System.Web.UI.WebControls.View" /> control. </exception>
		// Token: 0x06003932 RID: 14642 RVA: 0x000BA0D2 File Offset: 0x000B82D2
		public override void Add(Control v)
		{
			if (!(v is View))
			{
				throw new ArgumentException(SR.GetString("ViewCollection_must_contain_view"));
			}
			base.Add(v);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.UI.WebControls.View" /> control to the collection at the specified index location.</summary>
		/// <param name="index">The array index at which to add the <see cref="T:System.Web.UI.WebControls.View" /> control. </param>
		/// <param name="v">The <see cref="T:System.Web.UI.WebControls.View" /> control to add to the collection. </param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="v" /> parameter does not specify a <see cref="T:System.Web.UI.WebControls.View" /> control. </exception>
		// Token: 0x06003933 RID: 14643 RVA: 0x000BA0F3 File Offset: 0x000B82F3
		public override void AddAt(int index, Control v)
		{
			if (!(v is View))
			{
				throw new ArgumentException(SR.GetString("ViewCollection_must_contain_view"));
			}
			base.AddAt(index, v);
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.View" /> control at the specified index location in the <see cref="T:System.Web.UI.WebControls.ViewCollection" /> collection.</summary>
		/// <param name="i">The ordinal index value that specifies the location of the <see cref="T:System.Web.UI.WebControls.View" /> control in the <see cref="T:System.Web.UI.WebControls.ViewCollection" />. </param>
		/// <returns>A reference to a <see cref="T:System.Web.UI.WebControls.View" /> control in the <see cref="T:System.Web.UI.WebControls.ViewCollection" />.</returns>
		// Token: 0x170010AB RID: 4267
		public View this[int i]
		{
			get
			{
				return (View)base[i];
			}
		}
	}
}
