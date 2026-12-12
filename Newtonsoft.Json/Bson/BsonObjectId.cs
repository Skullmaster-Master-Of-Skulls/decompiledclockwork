using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Bson
{
	/// <summary>
	/// Represents a BSON Oid (object id).
	/// </summary>
	// Token: 0x020000F7 RID: 247
	[Obsolete("BSON reading and writing has been moved to its own package. See https://www.nuget.org/packages/Newtonsoft.Json.Bson for more details.")]
	public class BsonObjectId
	{
		/// <summary>
		/// Gets or sets the value of the Oid.
		/// </summary>
		/// <value>The value of the Oid.</value>
		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x000347B1 File Offset: 0x000329B1
		public byte[] Value { get; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Bson.BsonObjectId" /> class.
		/// </summary>
		/// <param name="value">The Oid value.</param>
		// Token: 0x06000D0F RID: 3343 RVA: 0x000347B9 File Offset: 0x000329B9
		public BsonObjectId(byte[] value)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			if (value.Length != 12)
			{
				throw new ArgumentException("An ObjectId must be 12 bytes", "value");
			}
			this.Value = value;
		}
	}
}
