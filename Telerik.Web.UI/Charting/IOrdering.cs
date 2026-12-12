using System;

namespace Telerik.Charting
{
	/// <summary>
	/// Common interface for an order list element of rendering container
	/// </summary>
	// Token: 0x020016DC RID: 5852
	public interface IOrdering
	{
		/// <summary>
		/// Gets or sets the container element
		/// </summary>
		// Token: 0x17004558 RID: 17752
		// (get) Token: 0x0600E2E8 RID: 58088
		// (set) Token: 0x0600E2E9 RID: 58089
		IContainer Container { get; set; }

		/// <summary>
		/// Gets elements order position
		/// </summary>
		// Token: 0x0600E2EA RID: 58090
		int GetOrder();

		/// <summary>
		/// Sets this object in new render order position
		/// </summary>
		/// <param name="index">new position</param>
		// Token: 0x0600E2EB RID: 58091
		void SetOrder(int index);

		/// <summary>
		/// Remove element from  render order list
		/// </summary>
		// Token: 0x0600E2EC RID: 58092
		void Remove();

		/// <summary>
		/// Send element at one step forward in the render order list
		/// </summary>
		// Token: 0x0600E2ED RID: 58093
		void BringForward();

		/// <summary>
		/// Sets element at the first position in render order list
		/// </summary>
		// Token: 0x0600E2EE RID: 58094
		void BringToFront();

		/// <summary>
		/// Send element at one step back in the render order list
		/// </summary>
		// Token: 0x0600E2EF RID: 58095
		void SendBackward();

		/// <summary>
		/// Send element at the end of render order list
		/// </summary>
		// Token: 0x0600E2F0 RID: 58096
		void SendToBack();
	}
}
