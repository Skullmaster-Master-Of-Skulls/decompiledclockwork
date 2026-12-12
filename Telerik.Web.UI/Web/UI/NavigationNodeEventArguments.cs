using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// NavigationNode event arguments used in the NodeDataBound handler
	/// </summary>
	// Token: 0x02000622 RID: 1570
	public class NavigationNodeEventArguments : EventArgs
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.NavigationNodeEventArguments" /> class.
		/// </summary>
		/// <param name="node">The node.</param>
		// Token: 0x06003911 RID: 14609 RVA: 0x000BBAD2 File Offset: 0x000B9CD2
		public NavigationNodeEventArguments(NavigationNode node)
		{
			this._node = node;
		}

		/// <summary>
		/// The current data bound NavigationNode
		/// </summary>
		/// <value>The Node.</value>
		// Token: 0x170012C3 RID: 4803
		// (get) Token: 0x06003912 RID: 14610 RVA: 0x000BBAE1 File Offset: 0x000B9CE1
		public NavigationNode Node
		{
			get
			{
				return this._node;
			}
		}

		// Token: 0x04000F3C RID: 3900
		private NavigationNode _node;
	}
}
