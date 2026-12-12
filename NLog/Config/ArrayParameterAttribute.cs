using System;

namespace NLog.Config
{
	/// <summary>
	/// Used to mark configurable parameters which are arrays. 
	/// Specifies the mapping between XML elements and .NET types.
	/// </summary>
	// Token: 0x02000041 RID: 65
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class ArrayParameterAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.ArrayParameterAttribute" /> class.
		/// </summary>
		/// <param name="itemType">The type of the array item.</param>
		/// <param name="elementName">The XML element name that represents the item.</param>
		// Token: 0x06000129 RID: 297 RVA: 0x00004BD5 File Offset: 0x00002DD5
		public ArrayParameterAttribute(Type itemType, string elementName)
		{
			this.ItemType = itemType;
			this.ElementName = elementName;
		}

		/// <summary>
		/// Gets the .NET type of the array item.
		/// </summary>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00004BEB File Offset: 0x00002DEB
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00004BF3 File Offset: 0x00002DF3
		public Type ItemType { get; private set; }

		/// <summary>
		/// Gets the XML element name.
		/// </summary>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00004BFC File Offset: 0x00002DFC
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00004C04 File Offset: 0x00002E04
		public string ElementName { get; private set; }
	}
}
