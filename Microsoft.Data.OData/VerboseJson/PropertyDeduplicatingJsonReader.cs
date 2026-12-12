using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// Reader for the JSON format that supports look-ahead and deduplicates properties.
	/// </summary>
	/// <remarks>
	/// This reader will buffer the entire object record whenever it finds the start of the object record.
	/// It then goes through all its properties and removes duplicates.
	/// It then reports the object record as if there were no duplicates in it.
	/// If there was a duplicate property it will be reported at the position the first occurence of the property was found
	/// but with the value of the last occurence.
	/// This is to implement WCF DS Server compatibility behavior.
	/// </remarks>
	// Token: 0x02000179 RID: 377
	internal sealed class PropertyDeduplicatingJsonReader : BufferingJsonReader
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="reader">The text reader to read input characters from.</param>
		/// <param name="maxInnerErrorDepth">The maximum number of recursive internalexception objects to allow when reading in-stream errors.</param>
		// Token: 0x06000AB2 RID: 2738 RVA: 0x00023A9F File Offset: 0x00021C9F
		internal PropertyDeduplicatingJsonReader(TextReader reader, int maxInnerErrorDepth)
			: base(reader, "error", maxInnerErrorDepth, ODataFormat.VerboseJson)
		{
		}

		/// <summary>
		/// Called whenever we find a new object value in the payload.
		/// Removes duplicate properties in the current object record.
		/// </summary>
		/// <remarks>
		/// This method assumes that we are buffering and that the current buffered node is a StartObject.
		/// It then goes, buffers the entire object record (and all its children) and removes duplicate properties (using the WCF DS Server algorithm).
		/// It will remove duplicate properties on any objects in the subtree of the top-level object as well (behaves recursively).
		/// The method also checks for in-stream errors and throws if it finds one.
		/// </remarks>
		// Token: 0x06000AB3 RID: 2739 RVA: 0x00023AB4 File Offset: 0x00021CB4
		protected override void ProcessObjectValue()
		{
			Stack<PropertyDeduplicatingJsonReader.ObjectRecordPropertyDeduplicationRecord> stack = new Stack<PropertyDeduplicatingJsonReader.ObjectRecordPropertyDeduplicationRecord>();
			for (;;)
			{
				if (this.currentBufferedNode.NodeType == JsonNodeType.StartObject)
				{
					stack.Push(new PropertyDeduplicatingJsonReader.ObjectRecordPropertyDeduplicationRecord());
					BufferingJsonReader.BufferedNode currentBufferedNode = this.currentBufferedNode;
					base.ProcessObjectValue();
					this.currentBufferedNode = currentBufferedNode;
				}
				else if (this.currentBufferedNode.NodeType == JsonNodeType.EndObject)
				{
					PropertyDeduplicatingJsonReader.ObjectRecordPropertyDeduplicationRecord objectRecordPropertyDeduplicationRecord = stack.Pop();
					if (objectRecordPropertyDeduplicationRecord.CurrentPropertyRecord != null)
					{
						objectRecordPropertyDeduplicationRecord.CurrentPropertyRecord.LastPropertyValueNode = this.currentBufferedNode.Previous;
					}
					foreach (List<PropertyDeduplicatingJsonReader.PropertyDeduplicationRecord> list in objectRecordPropertyDeduplicationRecord.Values)
					{
						if (list.Count > 1)
						{
							PropertyDeduplicatingJsonReader.PropertyDeduplicationRecord propertyDeduplicationRecord = list[0];
							for (int i = 1; i < list.Count; i++)
							{
								PropertyDeduplicatingJsonReader.PropertyDeduplicationRecord propertyDeduplicationRecord2 = list[i];
								propertyDeduplicationRecord2.PropertyNode.Previous.Next = propertyDeduplicationRecord2.LastPropertyValueNode.Next;
								propertyDeduplicationRecord2.LastPropertyValueNode.Next.Previous = propertyDeduplicationRecord2.PropertyNode.Previous;
								propertyDeduplicationRecord.PropertyNode.Previous.Next = propertyDeduplicationRecord2.PropertyNode;
								propertyDeduplicationRecord2.PropertyNode.Previous = propertyDeduplicationRecord.PropertyNode.Previous;
								propertyDeduplicationRecord.LastPropertyValueNode.Next.Previous = propertyDeduplicationRecord2.LastPropertyValueNode;
								propertyDeduplicationRecord2.LastPropertyValueNode.Next = propertyDeduplicationRecord.LastPropertyValueNode.Next;
								propertyDeduplicationRecord = propertyDeduplicationRecord2;
							}
						}
					}
					if (stack.Count == 0)
					{
						break;
					}
				}
				else if (this.currentBufferedNode.NodeType == JsonNodeType.Property)
				{
					PropertyDeduplicatingJsonReader.ObjectRecordPropertyDeduplicationRecord objectRecordPropertyDeduplicationRecord2 = stack.Peek();
					if (objectRecordPropertyDeduplicationRecord2.CurrentPropertyRecord != null)
					{
						objectRecordPropertyDeduplicationRecord2.CurrentPropertyRecord.LastPropertyValueNode = this.currentBufferedNode.Previous;
					}
					objectRecordPropertyDeduplicationRecord2.CurrentPropertyRecord = new PropertyDeduplicatingJsonReader.PropertyDeduplicationRecord(this.currentBufferedNode);
					string text = (string)this.currentBufferedNode.Value;
					List<PropertyDeduplicatingJsonReader.PropertyDeduplicationRecord> list2;
					if (!objectRecordPropertyDeduplicationRecord2.TryGetValue(text, out list2))
					{
						list2 = new List<PropertyDeduplicatingJsonReader.PropertyDeduplicationRecord>();
						objectRecordPropertyDeduplicationRecord2.Add(text, list2);
					}
					list2.Add(objectRecordPropertyDeduplicationRecord2.CurrentPropertyRecord);
				}
				if (!base.ReadInternal())
				{
					return;
				}
			}
		}

		/// <summary>
		/// Private class used to store information necessary to deduplicate properties of a single JSON object record.
		/// </summary>
		/// <remarks>
		/// This class is a dictionary
		/// Key is the name of a property in the object record.
		/// Value is a list of property deduplication records in the order we find the properties in the payload.
		/// </remarks>
		// Token: 0x0200017A RID: 378
		private sealed class ObjectRecordPropertyDeduplicationRecord : Dictionary<string, List<PropertyDeduplicatingJsonReader.PropertyDeduplicationRecord>>
		{
			/// <summary>
			/// Points to the property record which is currently being constructed.
			/// </summary>
			// Token: 0x17000283 RID: 643
			// (get) Token: 0x06000AB4 RID: 2740 RVA: 0x00023CEC File Offset: 0x00021EEC
			// (set) Token: 0x06000AB5 RID: 2741 RVA: 0x00023CF4 File Offset: 0x00021EF4
			internal PropertyDeduplicatingJsonReader.PropertyDeduplicationRecord CurrentPropertyRecord { get; set; }
		}

		/// <summary>
		/// Private class used to store information necessary to deduplicate a single JSON property.
		/// </summary>
		// Token: 0x0200017B RID: 379
		private sealed class PropertyDeduplicationRecord
		{
			/// <summary>
			/// Constructor.
			/// </summary>
			/// <param name="propertyNode">The property node to create the record for.</param>
			// Token: 0x06000AB7 RID: 2743 RVA: 0x00023D05 File Offset: 0x00021F05
			internal PropertyDeduplicationRecord(BufferingJsonReader.BufferedNode propertyNode)
			{
				this.propertyNode = propertyNode;
			}

			/// <summary>
			/// The node in the buffered nodes list which points to the property node
			/// which this deduplication record describes.
			/// </summary>
			// Token: 0x17000284 RID: 644
			// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x00023D14 File Offset: 0x00021F14
			internal BufferingJsonReader.BufferedNode PropertyNode
			{
				get
				{
					return this.propertyNode;
				}
			}

			/// <summary>
			/// The node in the buffered nodes list which points to the last node of the value of the property node
			/// this deduplication record describes.
			/// </summary>
			/// <remarks>
			/// Observation: Even if the value itself is an object for which we will do the property deduplication and thus we will shuffle its nodes around,
			/// in that case the last value node will point to the end object node which will not change during the deduplication process.
			/// </remarks>
			// Token: 0x17000285 RID: 645
			// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x00023D1C File Offset: 0x00021F1C
			// (set) Token: 0x06000ABA RID: 2746 RVA: 0x00023D24 File Offset: 0x00021F24
			internal BufferingJsonReader.BufferedNode LastPropertyValueNode
			{
				get
				{
					return this.lastPropertyValueNode;
				}
				set
				{
					this.lastPropertyValueNode = value;
				}
			}

			/// <summary>
			/// The node in the buffered nodes list which points to the property node
			/// which this deduplication record describes.
			/// </summary>
			// Token: 0x040003F9 RID: 1017
			private readonly BufferingJsonReader.BufferedNode propertyNode;

			/// <summary>
			/// The node in the buffered nodes list which points to the last node of the value of the property node
			/// this deduplication record describes.
			/// </summary>
			// Token: 0x040003FA RID: 1018
			private BufferingJsonReader.BufferedNode lastPropertyValueNode;
		}
	}
}
