using System;
using Telerik.Web.UI.PivotGrid.Core.Fields;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Provides data for the <see cref="E:PrepareDescriptionForField" /> event.
	/// </summary>
	// Token: 0x02000C9A RID: 3226
	public sealed class PrepareDescriptionForFieldEventArgs : EventArgs
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.PrepareDescriptionForFieldEventArgs" /> class.
		/// </summary>
		/// <param name="fieldInfo">The field info for which description should be prepared.</param>
		/// <param name="description">Default description instance.</param>
		/// <param name="descriptionType">Type of description that should be prepared.</param>
		// Token: 0x06007952 RID: 31058 RVA: 0x001BE5DF File Offset: 0x001BC7DF
		internal PrepareDescriptionForFieldEventArgs(IPivotFieldInfo fieldInfo, IDescriptionBase description, DataProviderDescriptionType descriptionType)
		{
			this.FieldInfo = fieldInfo;
			this.Description = description;
			this.DescriptionType = descriptionType;
		}

		/// <summary>
		/// Gets the field info for which description should be prepared.
		/// </summary>
		/// <value>
		/// The field info.
		/// </value>
		// Token: 0x1700271E RID: 10014
		// (get) Token: 0x06007953 RID: 31059 RVA: 0x001BE5FC File Offset: 0x001BC7FC
		// (set) Token: 0x06007954 RID: 31060 RVA: 0x001BE604 File Offset: 0x001BC804
		public IPivotFieldInfo FieldInfo { get; private set; }

		/// <summary>
		/// Gets the type of the description that should be prepared.
		/// </summary>
		/// <value>
		/// The type of the description.
		/// </value>
		// Token: 0x1700271F RID: 10015
		// (get) Token: 0x06007955 RID: 31061 RVA: 0x001BE60D File Offset: 0x001BC80D
		// (set) Token: 0x06007956 RID: 31062 RVA: 0x001BE615 File Offset: 0x001BC815
		public DataProviderDescriptionType DescriptionType { get; private set; }

		/// <summary>
		/// Gets or sets the description that will be passed to <see cref="T:Telerik.Web.UI.PivotGrid.Core.IDataProvider" />. 
		/// This property is initialized with the default description for the specified field info.
		/// </summary>
		/// <value>
		/// The description.
		/// </value>
		// Token: 0x17002720 RID: 10016
		// (get) Token: 0x06007957 RID: 31063 RVA: 0x001BE61E File Offset: 0x001BC81E
		// (set) Token: 0x06007958 RID: 31064 RVA: 0x001BE626 File Offset: 0x001BC826
		public IDescriptionBase Description { get; set; }
	}
}
