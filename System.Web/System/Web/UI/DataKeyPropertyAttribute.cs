using System;

namespace System.Web.UI
{
	/// <summary>Specifies the default property of a control that the <see cref="T:System.Web.UI.WebControls.ControlParameter" /> property binds to at run time.</summary>
	// Token: 0x02000274 RID: 628
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DataKeyPropertyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.DataKeyPropertyAttribute" /> class by using the name of the data-key property attribute.</summary>
		/// <param name="name">The name of the data-key property attribute.</param>
		// Token: 0x06001DD5 RID: 7637 RVA: 0x000608F1 File Offset: 0x0005EAF1
		public DataKeyPropertyAttribute(string name)
		{
			this._name = name;
		}

		/// <summary>Gets the name of the data-key property attribute.</summary>
		/// <returns>The name of the data-key property attribute.</returns>
		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06001DD6 RID: 7638 RVA: 0x00060900 File Offset: 0x0005EB00
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>Compares the name of the <see cref="T:System.Web.UI.DataKeyPropertyAttribute" /> object to a specified object.</summary>
		/// <param name="obj">The object to compare.</param>
		/// <returns>
		///     <see langword="true" /> if the name is the same as the object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001DD7 RID: 7639 RVA: 0x00060908 File Offset: 0x0005EB08
		public override bool Equals(object obj)
		{
			DataKeyPropertyAttribute dataKeyPropertyAttribute = obj as DataKeyPropertyAttribute;
			return dataKeyPropertyAttribute != null && string.Equals(this._name, dataKeyPropertyAttribute.Name, StringComparison.Ordinal);
		}

		/// <summary>Gets the hash code for an instance of the <see cref="T:System.Web.UI.DataKeyPropertyAttribute" /> class.</summary>
		/// <returns>The hash code for an instance of the <see cref="T:System.Web.UI.DataKeyPropertyAttribute" /> class.</returns>
		// Token: 0x06001DD8 RID: 7640 RVA: 0x00060933 File Offset: 0x0005EB33
		public override int GetHashCode()
		{
			if (this.Name == null)
			{
				return 0;
			}
			return this.Name.GetHashCode();
		}

		// Token: 0x0400196A RID: 6506
		private readonly string _name;
	}
}
