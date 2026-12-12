using System;

namespace Telerik.Web.UI.Diagram
{
	/// <summary>
	/// Encapsulates data for <see cref="T:Telerik.Web.UI.RadDiagram">RadDiagram's</see> ItemDataBound event.
	/// </summary>
	// Token: 0x0200022A RID: 554
	public class DiagramItemDataBoundEventArgs : EventArgs
	{
		// Token: 0x0600144B RID: 5195 RVA: 0x000469D8 File Offset: 0x00044BD8
		internal DiagramItemDataBoundEventArgs(object item, object dataItem)
		{
			this.Item = item;
			this.DataItem = dataItem;
			if (item.GetType() == typeof(DiagramShape))
			{
				this.ItemType = "Shape";
				return;
			}
			if (item.GetType() == typeof(DiagramConnection))
			{
				this.ItemType = "Connection";
				return;
			}
			throw new ArgumentException("Invalid parameter. The provided parameter must be of type DiagramShape or DiagramConnection.");
		}

		/// <summary>
		/// Gets the DataItem holding the information for the current item.
		/// </summary>
		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x0600144C RID: 5196 RVA: 0x00046A49 File Offset: 0x00044C49
		// (set) Token: 0x0600144D RID: 5197 RVA: 0x00046A51 File Offset: 0x00044C51
		public object DataItem { get; private set; }

		/// <summary>
		/// Gets the Item being data bound.
		/// </summary>
		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x0600144E RID: 5198 RVA: 0x00046A5A File Offset: 0x00044C5A
		// (set) Token: 0x0600144F RID: 5199 RVA: 0x00046A62 File Offset: 0x00044C62
		public object Item { get; private set; }

		/// <summary>
		/// Gets the type of the current item.
		/// </summary>
		/// <remarks>Returns Shape when the item is of type <see cref="T:Telerik.Web.UI.DiagramShape" /> or Connection when the item is of type <see cref="T:Telerik.Web.UI.DiagramConnection" /></remarks>
		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001450 RID: 5200 RVA: 0x00046A6B File Offset: 0x00044C6B
		// (set) Token: 0x06001451 RID: 5201 RVA: 0x00046A73 File Offset: 0x00044C73
		public string ItemType { get; set; }
	}
}
