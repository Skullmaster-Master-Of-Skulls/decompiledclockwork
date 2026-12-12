using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.Repeater.ItemCommand" /> event of a <see cref="T:System.Web.UI.WebControls.Repeater" />. This class cannot be inherited.</summary>
	// Token: 0x020004B2 RID: 1202
	public class RepeaterCommandEventArgs : CommandEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.RepeaterCommandEventArgs" /> class.</summary>
		/// <param name="item">A <see cref="T:System.Web.UI.WebControls.RepeaterItem" /> that represents an item in the <see cref="T:System.Web.UI.WebControls.Repeater" />. The <see cref="P:System.Web.UI.WebControls.RepeaterCommandEventArgs.Item" /> property is set to this value. </param>
		/// <param name="commandSource">The command source. The <see cref="P:System.Web.UI.WebControls.RepeaterCommandEventArgs.CommandSource" /> property is set to this value. </param>
		/// <param name="originalArgs">The original event arguments. </param>
		// Token: 0x06003C3C RID: 15420 RVA: 0x000C350A File Offset: 0x000C170A
		public RepeaterCommandEventArgs(RepeaterItem item, object commandSource, CommandEventArgs originalArgs)
			: base(originalArgs)
		{
			this.item = item;
			this.commandSource = commandSource;
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.RepeaterItem" /> associated with the event.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.RepeaterItem" /> associated with the event.</returns>
		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x06003C3D RID: 15421 RVA: 0x000C3521 File Offset: 0x000C1721
		public RepeaterItem Item
		{
			get
			{
				return this.item;
			}
		}

		/// <summary>Gets the source of the command.</summary>
		/// <returns>The command source.</returns>
		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x06003C3E RID: 15422 RVA: 0x000C3529 File Offset: 0x000C1729
		public object CommandSource
		{
			get
			{
				return this.commandSource;
			}
		}

		// Token: 0x0400236E RID: 9070
		private RepeaterItem item;

		// Token: 0x0400236F RID: 9071
		private object commandSource;
	}
}
