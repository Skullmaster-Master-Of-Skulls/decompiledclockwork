using System;
using System.ComponentModel.Design;

namespace Telerik.Charting
{
	/// <summary>
	/// Charting component
	/// </summary>
	/// <exclude />
	/// <excludetoc />
	// Token: 0x020016E4 RID: 5860
	internal interface IChartDesigner : IDesigner, IDisposable
	{
		/// <summary>
		/// Updating designer
		/// </summary>
		// Token: 0x0600E3A9 RID: 58281
		void Update();
	}
}
