using System;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;

namespace Telerik.Charting
{
	/// <summary>
	/// Supporting class for Visual Studio design mode.
	/// Used for edit complex gradient 
	/// </summary>
	// Token: 0x02001750 RID: 5968
	internal class ColorBlendEditor : CollectionEditor
	{
		/// <summary>
		/// Create a instance of ColorBlendEditor class
		/// </summary>
		/// <param name="type"></param>
		// Token: 0x0600E8DA RID: 59610 RVA: 0x003449B5 File Offset: 0x00342BB5
		[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods")]
		public ColorBlendEditor(Type type)
			: base(type)
		{
		}

		/// <summary>
		/// Creates a new instance of a column for custom collection
		/// </summary>
		/// <param name="itemType">Type descriptor</param>
		/// <returns>New instance</returns>
		// Token: 0x0600E8DB RID: 59611 RVA: 0x003449BE File Offset: 0x00342BBE
		protected override object CreateInstance(Type itemType)
		{
			return new GradientElement();
		}
	}
}
