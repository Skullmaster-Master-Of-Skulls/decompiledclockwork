using System;

namespace System.Web.UI
{
	/// <summary>Provides a basic utility class that is used to store two related objects. </summary>
	// Token: 0x020002E2 RID: 738
	[Serializable]
	public sealed class Pair
	{
		/// <summary>Creates a new, uninitialized instance of the <see cref="T:System.Web.UI.Pair" /> class.</summary>
		// Token: 0x06002255 RID: 8789 RVA: 0x000030B5 File Offset: 0x000012B5
		public Pair()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Pair" /> class, using the specified object pair.</summary>
		/// <param name="x">An object. </param>
		/// <param name="y">An object. </param>
		// Token: 0x06002256 RID: 8790 RVA: 0x0007018B File Offset: 0x0006E38B
		public Pair(object x, object y)
		{
			this.First = x;
			this.Second = y;
		}

		/// <summary>Gets or sets the first object of the object pair.</summary>
		// Token: 0x04001C35 RID: 7221
		public object First;

		/// <summary>Gets or sets the second object of the object pair.</summary>
		// Token: 0x04001C36 RID: 7222
		public object Second;
	}
}
