using System;
using System.Collections;

namespace System.Xml.Serialization
{
	/// <summary>Defines the reader, writer, and methods for pre-generated, typed serializers.</summary>
	// Token: 0x020001B9 RID: 441
	public abstract class XmlSerializerImplementation
	{
		/// <summary>Gets the XML reader object that is used by the serializer.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlSerializationReader" /> that is used to read an XML document or data stream.</returns>
		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001E7E RID: 7806 RVA: 0x000A7949 File Offset: 0x000A5B49
		public virtual XmlSerializationReader Reader
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Gets the XML writer object for the serializer.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlSerializationWriter" /> that is used to write to an XML data stream or document.</returns>
		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001E7F RID: 7807 RVA: 0x000A7950 File Offset: 0x000A5B50
		public virtual XmlSerializationWriter Writer
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Gets the collection of methods that is used to read a data stream.</summary>
		/// <returns>A <see cref="T:System.Collections.Hashtable" /> that contains the methods.</returns>
		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001E80 RID: 7808 RVA: 0x000A7957 File Offset: 0x000A5B57
		public virtual Hashtable ReadMethods
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Get the collection of methods that is used to write to a data stream.</summary>
		/// <returns>A <see cref="T:System.Collections.Hashtable" /> that contains the methods.</returns>
		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001E81 RID: 7809 RVA: 0x000A795E File Offset: 0x000A5B5E
		public virtual Hashtable WriteMethods
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Gets the collection of typed serializers that is found in the assembly.</summary>
		/// <returns>A <see cref="T:System.Collections.Hashtable" /> that contains the typed serializers.</returns>
		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06001E82 RID: 7810 RVA: 0x000A7965 File Offset: 0x000A5B65
		public virtual Hashtable TypedSerializers
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Gets a value that determines whether a type can be serialized.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> to be serialized.</param>
		/// <returns>
		///     <see langword="true" /> if the type can be serialized; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001E83 RID: 7811 RVA: 0x000A796C File Offset: 0x000A5B6C
		public virtual bool CanSerialize(Type type)
		{
			throw new NotSupportedException();
		}

		/// <summary>Returns a serializer for the specified type.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> to be serialized.</param>
		/// <returns>An instance of a type derived from the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class. </returns>
		// Token: 0x06001E84 RID: 7812 RVA: 0x000A7973 File Offset: 0x000A5B73
		public virtual XmlSerializer GetSerializer(Type type)
		{
			throw new NotSupportedException();
		}
	}
}
