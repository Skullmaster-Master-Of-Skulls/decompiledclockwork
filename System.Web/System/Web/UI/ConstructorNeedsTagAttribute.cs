using System;

namespace System.Web.UI
{
	/// <summary>Specifies that a server control needs a tag name in its constructor.</summary>
	// Token: 0x0200025B RID: 603
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ConstructorNeedsTagAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ConstructorNeedsTagAttribute" /> class.</summary>
		// Token: 0x06001BAB RID: 7083 RVA: 0x000497F0 File Offset: 0x000479F0
		public ConstructorNeedsTagAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ConstructorNeedsTagAttribute" /> class.</summary>
		/// <param name="needsTag">
		///       <see langword="true" /> to add a tag to a control; otherwise, <see langword="false" />. </param>
		// Token: 0x06001BAC RID: 7084 RVA: 0x0005723A File Offset: 0x0005543A
		public ConstructorNeedsTagAttribute(bool needsTag)
		{
			this.needsTag = needsTag;
		}

		/// <summary>Indicates whether a control needs a tag name in its constructor. This property is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the control needs a tag in its constructor. The default is <see langword="false" />.</returns>
		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06001BAD RID: 7085 RVA: 0x00057249 File Offset: 0x00055449
		public bool NeedsTag
		{
			get
			{
				return this.needsTag;
			}
		}

		// Token: 0x040018D0 RID: 6352
		private bool needsTag;
	}
}
