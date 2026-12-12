using System;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Contract details for a <see cref="T:System.Type" /> used by the <see cref="T:Newtonsoft.Json.JsonSerializer" />.
	/// </summary>
	// Token: 0x02000084 RID: 132
	public class JsonISerializableContract : JsonContainerContract
	{
		/// <summary>
		/// Gets or sets the <see cref="T:System.Runtime.Serialization.ISerializable" /> object constructor.
		/// </summary>
		/// <value>The <see cref="T:System.Runtime.Serialization.ISerializable" /> object constructor.</value>
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x0001C884 File Offset: 0x0001AA84
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x0001C88C File Offset: 0x0001AA8C
		public ObjectConstructor<object> ISerializableCreator { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Serialization.JsonISerializableContract" /> class.
		/// </summary>
		/// <param name="underlyingType">The underlying type for the contract.</param>
		// Token: 0x060006C5 RID: 1733 RVA: 0x0001C895 File Offset: 0x0001AA95
		public JsonISerializableContract(Type underlyingType)
			: base(underlyingType)
		{
			this.ContractType = JsonContractType.Serializable;
		}
	}
}
