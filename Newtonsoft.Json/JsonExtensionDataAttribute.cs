using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Instructs the <see cref="T:Newtonsoft.Json.JsonSerializer" /> to deserialize properties with no matching class member into the specified collection
	/// and write values during serialization.
	/// </summary>
	// Token: 0x02000015 RID: 21
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
	public class JsonExtensionDataAttribute : Attribute
	{
		/// <summary>
		/// Gets or sets a value that indicates whether to write extension data when serializing the object.
		/// </summary>
		/// <value>
		/// 	<c>true</c> to write extension data when serializing the object; otherwise, <c>false</c>. The default is <c>true</c>.
		/// </value>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00002C28 File Offset: 0x00000E28
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00002C30 File Offset: 0x00000E30
		public bool WriteData { get; set; }

		/// <summary>
		/// Gets or sets a value that indicates whether to read extension data when deserializing the object.
		/// </summary>
		/// <value>
		/// 	<c>true</c> to read extension data when deserializing the object; otherwise, <c>false</c>. The default is <c>true</c>.
		/// </value>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00002C39 File Offset: 0x00000E39
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00002C41 File Offset: 0x00000E41
		public bool ReadData { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonExtensionDataAttribute" /> class.
		/// </summary>
		// Token: 0x06000082 RID: 130 RVA: 0x00002C4A File Offset: 0x00000E4A
		public JsonExtensionDataAttribute()
		{
			this.WriteData = true;
			this.ReadData = true;
		}
	}
}
