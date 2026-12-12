using System;

namespace System.Web.UI
{
	/// <summary>Defines an attribute that is used by ASP.NET server controls to indicate at design time whether nested content that is contained within a server control corresponds to controls or to properties of the server control. This class cannot be inherited.</summary>
	// Token: 0x020002ED RID: 749
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class PersistChildrenAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PersistChildrenAttribute" /> class using a Boolean value indicating whether to persist nested content as nested controls. </summary>
		/// <param name="persist">
		///       <see langword="true" /> to persist the nested content as nested controls; otherwise, <see langword="false" />. </param>
		// Token: 0x060022CC RID: 8908 RVA: 0x000718B7 File Offset: 0x0006FAB7
		public PersistChildrenAttribute(bool persist)
		{
			this._persist = persist;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PersistChildrenAttribute" /> class using two Boolean values. One indicating whether to persist nested content as nested controls and the other indicating whether to use a custom persistence method.</summary>
		/// <param name="persist">
		///       <see langword="true" /> to persist nested content as nested controls; otherwise, <see langword="false" />.</param>
		/// <param name="usesCustomPersistence">
		///       <see langword="true" /> to use customized persistence; otherwise, <see langword="false" />.</param>
		// Token: 0x060022CD RID: 8909 RVA: 0x000718C6 File Offset: 0x0006FAC6
		public PersistChildrenAttribute(bool persist, bool usesCustomPersistence)
			: this(persist)
		{
			this._usesCustomPersistence = usesCustomPersistence;
		}

		/// <summary>Gets a value that indicates whether the nested content is persisted as nested controls at design time.</summary>
		/// <returns>
		///     <see langword="true" /> to persist nested content as nested controls; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x060022CE RID: 8910 RVA: 0x000718D6 File Offset: 0x0006FAD6
		public bool Persist
		{
			get
			{
				return this._persist;
			}
		}

		/// <summary>Gets a value indicating whether the server control provides custom persistence of nested controls at design time. </summary>
		/// <returns>
		///     <see langword="true" /> to provide custom persistence of nested content; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x060022CF RID: 8911 RVA: 0x000718DE File Offset: 0x0006FADE
		public bool UsesCustomPersistence
		{
			get
			{
				return !this._persist && this._usesCustomPersistence;
			}
		}

		/// <summary>Serves as a hash function for the <see cref="T:System.Web.UI.PersistChildrenAttribute" /> class.</summary>
		/// <returns>A hash code for the <see cref="T:System.Web.UI.PersistChildrenAttribute" />.</returns>
		// Token: 0x060022D0 RID: 8912 RVA: 0x000718F0 File Offset: 0x0006FAF0
		public override int GetHashCode()
		{
			return this.Persist.GetHashCode();
		}

		/// <summary>Determines whether the specified object is equal to the current object.</summary>
		/// <param name="obj">The object to compare with the current object.</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="obj" /> is equal to the current object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060022D1 RID: 8913 RVA: 0x0007190B File Offset: 0x0006FB0B
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is PersistChildrenAttribute && ((PersistChildrenAttribute)obj).Persist == this._persist);
		}

		/// <summary>Returns a value indicating whether the value of the current instance of the <see cref="T:System.Web.UI.PersistChildrenAttribute" /> class is the default value of the derived clss.</summary>
		/// <returns>
		///     <see langword="true" /> if the value of the current instance of the <see cref="T:System.Web.UI.PersistChildrenAttribute" /> is the default instance; otherwise, <see langword="false" />. </returns>
		// Token: 0x060022D2 RID: 8914 RVA: 0x00071933 File Offset: 0x0006FB33
		public override bool IsDefaultAttribute()
		{
			return this.Equals(PersistChildrenAttribute.Default);
		}

		/// <summary>Indicates that nested content should persist as controls at design time. The <see cref="F:System.Web.UI.PersistChildrenAttribute.Yes" /> field is read-only.</summary>
		// Token: 0x04001C73 RID: 7283
		public static readonly PersistChildrenAttribute Yes = new PersistChildrenAttribute(true);

		/// <summary>Indicates that nested content should not persist as nested controls at design time. This field is read-only.</summary>
		// Token: 0x04001C74 RID: 7284
		public static readonly PersistChildrenAttribute No = new PersistChildrenAttribute(false);

		/// <summary>Indicates the default attribute state. The <see cref="F:System.Web.UI.PersistChildrenAttribute.Default" /> field is read-only.</summary>
		// Token: 0x04001C75 RID: 7285
		public static readonly PersistChildrenAttribute Default = PersistChildrenAttribute.Yes;

		// Token: 0x04001C76 RID: 7286
		private bool _persist;

		// Token: 0x04001C77 RID: 7287
		private bool _usesCustomPersistence;
	}
}
