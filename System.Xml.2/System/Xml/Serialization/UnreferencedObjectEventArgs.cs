using System;

namespace System.Xml.Serialization
{
	/// <summary>Provides data for the known, but unreferenced, object found in an encoded SOAP XML stream during deserialization.</summary>
	// Token: 0x020001C8 RID: 456
	public class UnreferencedObjectEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.UnreferencedObjectEventArgs" /> class.</summary>
		/// <param name="o">The unreferenced object. </param>
		/// <param name="id">A unique string used to identify the unreferenced object. </param>
		// Token: 0x06001F1A RID: 7962 RVA: 0x000A91A6 File Offset: 0x000A73A6
		public UnreferencedObjectEventArgs(object o, string id)
		{
			this.o = o;
			this.id = id;
		}

		/// <summary>Gets the deserialized, but unreferenced, object.</summary>
		/// <returns>The deserialized, but unreferenced, object.</returns>
		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06001F1B RID: 7963 RVA: 0x000A91BC File Offset: 0x000A73BC
		public object UnreferencedObject
		{
			get
			{
				return this.o;
			}
		}

		/// <summary>Gets the ID of the object.</summary>
		/// <returns>The ID of the object.</returns>
		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06001F1C RID: 7964 RVA: 0x000A91C4 File Offset: 0x000A73C4
		public string UnreferencedId
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x04000D02 RID: 3330
		private object o;

		// Token: 0x04000D03 RID: 3331
		private string id;
	}
}
