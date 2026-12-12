using System;

namespace System.Web.UI
{
	/// <summary>Provides a basic utility class that is used to store three related objects.</summary>
	// Token: 0x0200031A RID: 794
	[Serializable]
	public sealed class Triplet
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Triplet" /> class. </summary>
		// Token: 0x06002508 RID: 9480 RVA: 0x000030B5 File Offset: 0x000012B5
		public Triplet()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Triplet" /> class and sets the first two objects. </summary>
		/// <param name="x">Object assigned to <see cref="F:System.Web.UI.Triplet.First" />.</param>
		/// <param name="y">Object assigned to <see cref="F:System.Web.UI.Triplet.Second" />.</param>
		// Token: 0x06002509 RID: 9481 RVA: 0x0007A3FB File Offset: 0x000785FB
		public Triplet(object x, object y)
		{
			this.First = x;
			this.Second = y;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Triplet" /> class with the provided three objects. </summary>
		/// <param name="x">Object assigned to <see cref="F:System.Web.UI.Triplet.First" />.</param>
		/// <param name="y">Object assigned to <see cref="F:System.Web.UI.Triplet.Second" />.</param>
		/// <param name="z">Object assigned to <see cref="F:System.Web.UI.Triplet.Third" />.</param>
		// Token: 0x0600250A RID: 9482 RVA: 0x0007A411 File Offset: 0x00078611
		public Triplet(object x, object y, object z)
		{
			this.First = x;
			this.Second = y;
			this.Third = z;
		}

		/// <summary>Gets or sets the first <see langword="object" /> of the triplet.</summary>
		// Token: 0x04001D63 RID: 7523
		public object First;

		/// <summary>Gets or sets the second <see langword="object" /> of the triplet.</summary>
		// Token: 0x04001D64 RID: 7524
		public object Second;

		/// <summary>Gets or sets the third <see langword="object" /> of the triplet.</summary>
		// Token: 0x04001D65 RID: 7525
		public object Third;
	}
}
