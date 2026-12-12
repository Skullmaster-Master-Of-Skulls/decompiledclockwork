using System;
using System.IO;
using Microsoft.Data.OData.VerboseJson;

namespace Microsoft.Data.OData.Json
{
	/// <summary>
	/// Reader for the JSON format (http://www.json.org) that supports look-ahead.
	/// </summary>
	// Token: 0x02000171 RID: 369
	internal class BufferingJsonReader : JsonReader
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="reader">The text reader to read input characters from.</param>
		/// <param name="inStreamErrorPropertyName">The name of the property that denotes an in-stream error.</param>
		/// <param name="maxInnerErrorDepth">The maximum number of recursive internalexception objects to allow when reading in-stream errors.</param>
		/// <param name="jsonFormat">The specific JSON-based format expected by the reader.</param>
		// Token: 0x06000A67 RID: 2663 RVA: 0x000222E8 File Offset: 0x000204E8
		internal BufferingJsonReader(TextReader reader, string inStreamErrorPropertyName, int maxInnerErrorDepth, ODataFormat jsonFormat)
			: base(reader, jsonFormat)
		{
			this.inStreamErrorPropertyName = inStreamErrorPropertyName;
			this.maxInnerErrorDepth = maxInnerErrorDepth;
			this.bufferedNodesHead = null;
			this.currentBufferedNode = null;
		}

		/// <summary>
		/// The type of the last node read.
		/// </summary>
		/// <remarks>
		/// Depending on whether buffering is on or off this will return the node type of the last
		/// buffered read or the node type of the last unbuffered read.
		/// </remarks>
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x0002230F File Offset: 0x0002050F
		public override JsonNodeType NodeType
		{
			get
			{
				if (this.bufferedNodesHead == null)
				{
					return base.NodeType;
				}
				if (this.isBuffering)
				{
					return this.currentBufferedNode.NodeType;
				}
				return this.bufferedNodesHead.NodeType;
			}
		}

		/// <summary>
		/// The value of the last reported node.
		/// </summary>
		/// <remarks>
		/// Depending on whether buffering is on or off this will return the node type of the last
		/// buffered read or the node type of the last unbuffered read.
		/// </remarks>
		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x0002233F File Offset: 0x0002053F
		public override object Value
		{
			get
			{
				if (this.bufferedNodesHead == null)
				{
					return base.Value;
				}
				if (this.isBuffering)
				{
					return this.currentBufferedNode.Value;
				}
				return this.bufferedNodesHead.Value;
			}
		}

		/// <summary>
		/// The raw value (string or char) of the last reported node.
		/// </summary>
		/// <remarks>
		/// Depending on whether buffering is on or off this will return the node raw value of the last
		/// buffered read or the node raw value of the last unbuffered read.
		/// </remarks>
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x0002236F File Offset: 0x0002056F
		public override string RawValue
		{
			get
			{
				if (this.bufferedNodesHead == null)
				{
					return base.RawValue;
				}
				if (this.isBuffering)
				{
					return this.currentBufferedNode.RawValue;
				}
				return this.bufferedNodesHead.RawValue;
			}
		}

		/// <summary>
		/// true if the parser should check for in-stream errors whenever a start-object node is encountered; otherwise false.
		/// This is set to false for parsing of top-level errors where we don't want the in-stream error detection code to kick in.
		/// </summary>
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x0002239F File Offset: 0x0002059F
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x000223A7 File Offset: 0x000205A7
		internal bool DisableInStreamErrorDetection
		{
			get
			{
				return this.disableInStreamErrorDetection;
			}
			set
			{
				this.disableInStreamErrorDetection = value;
			}
		}

		/// <summary>
		/// Flag indicating whether buffering is on or off; debug-only for use in asserts.
		/// </summary>
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x000223B0 File Offset: 0x000205B0
		internal bool IsBuffering
		{
			get
			{
				return this.isBuffering;
			}
		}

		/// <summary>
		/// Reads the next node from the input.
		/// </summary>
		/// <returns>true if a new node was found, or false if end of input was reached.</returns>
		// Token: 0x06000A6E RID: 2670 RVA: 0x000223B8 File Offset: 0x000205B8
		public override bool Read()
		{
			return this.ReadInternal();
		}

		/// <summary>
		/// Puts the reader into the state where it buffers read nodes.
		/// </summary>
		// Token: 0x06000A6F RID: 2671 RVA: 0x000223C0 File Offset: 0x000205C0
		internal void StartBuffering()
		{
			if (this.bufferedNodesHead == null)
			{
				this.bufferedNodesHead = new BufferingJsonReader.BufferedNode(base.NodeType, base.Value, base.RawValue);
			}
			else
			{
				this.removeOnNextRead = false;
			}
			if (this.currentBufferedNode == null)
			{
				this.currentBufferedNode = this.bufferedNodesHead;
			}
			this.isBuffering = true;
		}

		/// <summary>
		/// Creates a bookmark at the current position of the reader.
		/// </summary>
		/// <returns>The bookmark object, it should be treated as a black box by the caller.</returns>
		// Token: 0x06000A70 RID: 2672 RVA: 0x00022416 File Offset: 0x00020616
		internal object BookmarkCurrentPosition()
		{
			return this.currentBufferedNode;
		}

		/// <summary>
		/// Moves the reader to the bookmarked position.
		/// </summary>
		/// <param name="bookmark">The bookmark object to move to.</param>
		// Token: 0x06000A71 RID: 2673 RVA: 0x00022420 File Offset: 0x00020620
		internal void MoveToBookmark(object bookmark)
		{
			BufferingJsonReader.BufferedNode bufferedNode = bookmark as BufferingJsonReader.BufferedNode;
			this.currentBufferedNode = bufferedNode;
		}

		/// <summary>
		/// Puts the reader into the state where no buffering happen on read.
		/// Either buffered nodes are consumed or new nodes are read (and not buffered).
		/// </summary>
		// Token: 0x06000A72 RID: 2674 RVA: 0x0002243B File Offset: 0x0002063B
		internal void StopBuffering()
		{
			this.isBuffering = false;
			this.removeOnNextRead = true;
			this.currentBufferedNode = null;
		}

		/// <summary>
		/// A method to detect whether the current property value represents an in-stream error.
		/// </summary>
		/// <param name="error">The <see cref="T:Microsoft.Data.OData.ODataError" /> read from the payload.</param>
		/// <returns>true if the current value is an in-stream error value; otherwise false.</returns>
		// Token: 0x06000A73 RID: 2675 RVA: 0x00022454 File Offset: 0x00020654
		internal bool StartBufferingAndTryToReadInStreamErrorPropertyValue(out ODataError error)
		{
			error = null;
			this.StartBuffering();
			this.parsingInStreamError = true;
			bool flag;
			try
			{
				flag = this.TryReadInStreamErrorPropertyValue(out error);
			}
			finally
			{
				this.StopBuffering();
				this.parsingInStreamError = false;
			}
			return flag;
		}

		/// <summary>
		/// Reads the next node from the input. If we have still nodes in the buffer, takes the node
		/// from there. Otherwise reads a new node from the underlying reader and buffers it (depending on the current mode).
		/// </summary>
		/// <returns>true if a new node was found, or false if end of input was reached.</returns>
		/// <remarks>
		/// If the parsingInStreamError field is false, the method will read ahead for every StartObject node read from the input to check whether the JSON object 
		/// represents an in-stream error. If so, it throws an <see cref="T:Microsoft.Data.OData.ODataErrorException" />. If false, this check will not happen.
		/// This parsingInStremError field is set to true when trying to parse an in-stream error; in normal operation it is false.
		/// </remarks>
		// Token: 0x06000A74 RID: 2676 RVA: 0x0002249C File Offset: 0x0002069C
		protected bool ReadInternal()
		{
			if (this.removeOnNextRead)
			{
				this.RemoveFirstNodeInBuffer();
				this.removeOnNextRead = false;
			}
			bool flag;
			if (this.isBuffering)
			{
				if (this.currentBufferedNode.Next != this.bufferedNodesHead)
				{
					this.currentBufferedNode = this.currentBufferedNode.Next;
					flag = true;
				}
				else if (this.parsingInStreamError)
				{
					flag = base.Read();
					BufferingJsonReader.BufferedNode bufferedNode = new BufferingJsonReader.BufferedNode(base.NodeType, base.Value, base.RawValue);
					bufferedNode.Previous = this.bufferedNodesHead.Previous;
					bufferedNode.Next = this.bufferedNodesHead;
					this.bufferedNodesHead.Previous.Next = bufferedNode;
					this.bufferedNodesHead.Previous = bufferedNode;
					this.currentBufferedNode = bufferedNode;
				}
				else
				{
					flag = this.ReadNextAndCheckForInStreamError();
				}
			}
			else if (this.bufferedNodesHead == null)
			{
				flag = (this.parsingInStreamError ? base.Read() : this.ReadNextAndCheckForInStreamError());
			}
			else
			{
				flag = this.bufferedNodesHead.NodeType != JsonNodeType.EndOfInput;
				this.removeOnNextRead = true;
			}
			return flag;
		}

		/// <summary>
		/// Called whenever we find a new object value in the payload.
		/// The base class implementation reads ahead and tries to parse it as an in-stream error payload. If it finds one it will throw it.
		/// </summary>
		/// <remarks>
		/// This method is called when the reader is in the buffering mode and can read ahead (buffering) as much as it needs to
		/// once it returns the reader will be returned to the position before the method was called.
		/// The reader is always positioned on a start object when this method is called.
		/// </remarks>
		// Token: 0x06000A75 RID: 2677 RVA: 0x000225A4 File Offset: 0x000207A4
		protected virtual void ProcessObjectValue()
		{
			ODataError odataError = null;
			if (!this.DisableInStreamErrorDetection)
			{
				this.ReadInternal();
				bool flag = false;
				while (this.currentBufferedNode.NodeType == JsonNodeType.Property)
				{
					string text = (string)this.currentBufferedNode.Value;
					if (string.CompareOrdinal(this.inStreamErrorPropertyName, text) != 0 || flag)
					{
						return;
					}
					flag = true;
					this.ReadInternal();
					if (!this.TryReadInStreamErrorPropertyValue(out odataError))
					{
						return;
					}
				}
				if (flag)
				{
					throw new ODataErrorException(odataError);
				}
			}
		}

		/// <summary>
		/// Reads the next node from the JSON reader and if a start-object node is detected starts reading ahead and
		/// tries to parse an in-stream error.
		/// </summary>
		/// <returns>true if a new node was found, or false if end of input was reached.</returns>
		// Token: 0x06000A76 RID: 2678 RVA: 0x00022618 File Offset: 0x00020818
		private bool ReadNextAndCheckForInStreamError()
		{
			this.parsingInStreamError = true;
			bool flag3;
			try
			{
				bool flag = this.ReadInternal();
				if (base.NodeType == JsonNodeType.StartObject)
				{
					bool flag2 = this.isBuffering;
					BufferingJsonReader.BufferedNode bufferedNode = null;
					if (this.isBuffering)
					{
						bufferedNode = this.currentBufferedNode;
					}
					else
					{
						this.StartBuffering();
					}
					this.ProcessObjectValue();
					if (flag2)
					{
						this.currentBufferedNode = bufferedNode;
					}
					else
					{
						this.StopBuffering();
					}
				}
				flag3 = flag;
			}
			finally
			{
				this.parsingInStreamError = false;
			}
			return flag3;
		}

		/// <summary>
		/// Try to read an error structure from the stream. Return null if no error structure can be read.
		/// </summary>
		/// <param name="error">An <see cref="T:Microsoft.Data.OData.ODataError" /> instance that was read from the reader or null if none could be read.</param>
		/// <returns>true if an <see cref="T:Microsoft.Data.OData.ODataError" /> instance that was read; otherwise false.</returns>
		// Token: 0x06000A77 RID: 2679 RVA: 0x00022694 File Offset: 0x00020894
		private bool TryReadInStreamErrorPropertyValue(out ODataError error)
		{
			error = null;
			if (this.currentBufferedNode.NodeType != JsonNodeType.StartObject)
			{
				return false;
			}
			this.ReadInternal();
			error = new ODataError();
			ODataVerboseJsonReaderUtils.ErrorPropertyBitMask errorPropertyBitMask = ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.None;
			while (this.currentBufferedNode.NodeType == JsonNodeType.Property)
			{
				string text = (string)this.currentBufferedNode.Value;
				string text2;
				if ((text2 = text) != null)
				{
					if (!(text2 == "code"))
					{
						if (!(text2 == "message"))
						{
							if (!(text2 == "innererror"))
							{
								return false;
							}
							if (!ODataVerboseJsonReaderUtils.ErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.InnerError))
							{
								return false;
							}
							ODataInnerError odataInnerError;
							if (!this.TryReadInnerErrorPropertyValue(out odataInnerError, 0))
							{
								return false;
							}
							error.InnerError = odataInnerError;
						}
						else
						{
							if (!ODataVerboseJsonReaderUtils.ErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.Message))
							{
								return false;
							}
							if (!this.TryReadMessagePropertyValue(error))
							{
								return false;
							}
						}
					}
					else
					{
						if (!ODataVerboseJsonReaderUtils.ErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.Code))
						{
							return false;
						}
						string text3;
						if (!this.TryReadErrorStringPropertyValue(out text3))
						{
							return false;
						}
						error.ErrorCode = text3;
					}
					this.ReadInternal();
					continue;
				}
				return false;
			}
			this.ReadInternal();
			return errorPropertyBitMask != ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.None;
		}

		/// <summary>
		/// Try to read the message property value of an error value.
		/// </summary>
		/// <param name="error">An <see cref="T:Microsoft.Data.OData.ODataError" /> instance to set the read message property values on.</param>
		/// <returns>true if the message property values could be read; otherwise false.</returns>
		// Token: 0x06000A78 RID: 2680 RVA: 0x00022798 File Offset: 0x00020998
		private bool TryReadMessagePropertyValue(ODataError error)
		{
			this.ReadInternal();
			if (this.currentBufferedNode.NodeType != JsonNodeType.StartObject)
			{
				return false;
			}
			this.ReadInternal();
			ODataVerboseJsonReaderUtils.ErrorPropertyBitMask errorPropertyBitMask = ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.None;
			while (this.currentBufferedNode.NodeType == JsonNodeType.Property)
			{
				string text = (string)this.currentBufferedNode.Value;
				string text2;
				if ((text2 = text) != null)
				{
					if (!(text2 == "lang"))
					{
						if (!(text2 == "value"))
						{
							return false;
						}
						if (!ODataVerboseJsonReaderUtils.ErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.MessageValue))
						{
							return false;
						}
						string text3;
						if (!this.TryReadErrorStringPropertyValue(out text3))
						{
							return false;
						}
						error.Message = text3;
					}
					else
					{
						if (!ODataVerboseJsonReaderUtils.ErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.MessageLanguage))
						{
							return false;
						}
						string text4;
						if (!this.TryReadErrorStringPropertyValue(out text4))
						{
							return false;
						}
						error.MessageLanguage = text4;
					}
					this.ReadInternal();
					continue;
				}
				return false;
			}
			return true;
		}

		/// <summary>
		/// Try to read an inner error property value.
		/// </summary>
		/// <param name="innerError">An <see cref="T:Microsoft.Data.OData.ODataInnerError" /> instance that was read from the reader or null if none could be read.</param>
		/// <param name="recursionDepth">The number of times this method has been called recursively.</param>
		/// <returns>true if an <see cref="T:Microsoft.Data.OData.ODataInnerError" /> instance that was read; otherwise false.</returns>
		// Token: 0x06000A79 RID: 2681 RVA: 0x00022860 File Offset: 0x00020A60
		private bool TryReadInnerErrorPropertyValue(out ODataInnerError innerError, int recursionDepth)
		{
			ValidationUtils.IncreaseAndValidateRecursionDepth(ref recursionDepth, this.maxInnerErrorDepth);
			this.ReadInternal();
			if (this.currentBufferedNode.NodeType != JsonNodeType.StartObject)
			{
				innerError = null;
				return false;
			}
			this.ReadInternal();
			innerError = new ODataInnerError();
			ODataVerboseJsonReaderUtils.ErrorPropertyBitMask errorPropertyBitMask = ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.None;
			while (this.currentBufferedNode.NodeType == JsonNodeType.Property)
			{
				string text = (string)this.currentBufferedNode.Value;
				string text2;
				if ((text2 = text) == null)
				{
					goto IL_0125;
				}
				if (!(text2 == "message"))
				{
					if (!(text2 == "type"))
					{
						if (!(text2 == "stacktrace"))
						{
							if (!(text2 == "internalexception"))
							{
								goto IL_0125;
							}
							if (!ODataVerboseJsonReaderUtils.ErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.InnerError))
							{
								return false;
							}
							ODataInnerError odataInnerError;
							if (!this.TryReadInnerErrorPropertyValue(out odataInnerError, recursionDepth))
							{
								return false;
							}
							innerError.InnerError = odataInnerError;
						}
						else
						{
							if (!ODataVerboseJsonReaderUtils.ErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.StackTrace))
							{
								return false;
							}
							string text3;
							if (!this.TryReadErrorStringPropertyValue(out text3))
							{
								return false;
							}
							innerError.StackTrace = text3;
						}
					}
					else
					{
						if (!ODataVerboseJsonReaderUtils.ErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.TypeName))
						{
							return false;
						}
						string text4;
						if (!this.TryReadErrorStringPropertyValue(out text4))
						{
							return false;
						}
						innerError.TypeName = text4;
					}
				}
				else
				{
					if (!ODataVerboseJsonReaderUtils.ErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.MessageValue))
					{
						return false;
					}
					string text5;
					if (!this.TryReadErrorStringPropertyValue(out text5))
					{
						return false;
					}
					innerError.Message = text5;
				}
				IL_012B:
				this.ReadInternal();
				continue;
				IL_0125:
				this.SkipValueInternal();
				goto IL_012B;
			}
			return true;
		}

		/// <summary>
		/// Reads the string value of a property.
		/// </summary>
		/// <param name="stringValue">The string value read if the method returns true; otherwise null.</param>
		/// <returns>true if a string value (or null) was read as property value of the current property; otherwise false.</returns>
		// Token: 0x06000A7A RID: 2682 RVA: 0x000229B4 File Offset: 0x00020BB4
		private bool TryReadErrorStringPropertyValue(out string stringValue)
		{
			this.ReadInternal();
			stringValue = this.currentBufferedNode.Value as string;
			return this.currentBufferedNode.NodeType == JsonNodeType.PrimitiveValue && (this.currentBufferedNode.Value == null || stringValue != null);
		}

		/// <summary>
		/// Skips over a JSON value (primitive, object or array) while parsing in-stream errors.
		/// Note that the SkipValue extension method can not be used in this case as this method has to 
		/// access the base instance's NodeType and call ReadInternal.
		/// </summary>
		/// <remarks>
		/// Pre-Condition: JsonNodeType.PrimitiveValue, JsonNodeType.StartArray or JsonNodeType.StartObject
		/// Post-Condition: JsonNodeType.PrimitiveValue, JsonNodeType.EndArray or JsonNodeType.EndObject
		/// </remarks>
		// Token: 0x06000A7B RID: 2683 RVA: 0x00022A04 File Offset: 0x00020C04
		private void SkipValueInternal()
		{
			int num = 0;
			do
			{
				switch (this.currentBufferedNode.NodeType)
				{
				case JsonNodeType.StartObject:
				case JsonNodeType.StartArray:
					num++;
					break;
				case JsonNodeType.EndObject:
				case JsonNodeType.EndArray:
					num--;
					break;
				}
				this.ReadInternal();
			}
			while (num > 0);
		}

		/// <summary>
		/// Removes the head node from the buffer.
		/// </summary>
		// Token: 0x06000A7C RID: 2684 RVA: 0x00022A58 File Offset: 0x00020C58
		private void RemoveFirstNodeInBuffer()
		{
			if (this.bufferedNodesHead.Next == this.bufferedNodesHead)
			{
				this.bufferedNodesHead = null;
				return;
			}
			this.bufferedNodesHead.Previous.Next = this.bufferedNodesHead.Next;
			this.bufferedNodesHead.Next.Previous = this.bufferedNodesHead.Previous;
			this.bufferedNodesHead = this.bufferedNodesHead.Next;
		}

		/// <summary>The (possibly empty) list of buffered nodes.</summary>
		/// <remarks>This is a circular linked list where this field points to the first item of the list.</remarks>
		// Token: 0x040003DE RID: 990
		protected BufferingJsonReader.BufferedNode bufferedNodesHead;

		/// <summary>
		/// A pointer into the bufferedNodes list to track the most recent position of the current buffered node.
		/// </summary>
		// Token: 0x040003DF RID: 991
		protected BufferingJsonReader.BufferedNode currentBufferedNode;

		/// <summary>
		/// The maximumum number of recursive internalexception objects to allow when reading in-stream errors.
		/// </summary>
		// Token: 0x040003E0 RID: 992
		private readonly int maxInnerErrorDepth;

		/// <summary>The name of the property that denotes an in-stream error.</summary>
		// Token: 0x040003E1 RID: 993
		private readonly string inStreamErrorPropertyName;

		/// <summary>A flag indicating whether the reader is in buffering mode or not.</summary>
		// Token: 0x040003E2 RID: 994
		private bool isBuffering;

		/// <summary>
		/// A flag indicating that the last node for non-buffering read was taken from the buffer; we leave the 
		/// node in the buffer until the next Read call.
		/// </summary>
		// Token: 0x040003E3 RID: 995
		private bool removeOnNextRead;

		/// <summary>
		/// Debug flag to ensure we do not re-enter the instance while reading ahead and trying to parse an in-stream error.
		/// </summary>
		// Token: 0x040003E4 RID: 996
		private bool parsingInStreamError;

		/// <summary>
		/// true if the parser should check for in-stream errors whenever a start-object node is encountered; otherwise false.
		/// This is set to false for parsing of top-level errors where we don't want the in-stream error detection code to kick in.
		/// </summary>
		// Token: 0x040003E5 RID: 997
		private bool disableInStreamErrorDetection;

		/// <summary>
		/// Private class used to buffer nodes when reading in buffering mode.
		/// </summary>
		// Token: 0x02000172 RID: 370
		protected internal sealed class BufferedNode
		{
			/// <summary>
			/// Constructor.
			/// </summary>
			/// <param name="nodeType">The type of the node read.</param>
			/// <param name="value">The value of the node.</param>
			/// <param name="rawValue">The Json raw string or char of the node.</param>
			// Token: 0x06000A7D RID: 2685 RVA: 0x00022AC7 File Offset: 0x00020CC7
			internal BufferedNode(JsonNodeType nodeType, object value, string rawValue)
			{
				this.nodeType = nodeType;
				this.nodeValue = value;
				this.nodeRawValue = rawValue;
				this.Previous = this;
				this.Next = this;
			}

			/// <summary>
			/// The type of the node read.
			/// </summary>
			// Token: 0x17000277 RID: 631
			// (get) Token: 0x06000A7E RID: 2686 RVA: 0x00022AF2 File Offset: 0x00020CF2
			internal JsonNodeType NodeType
			{
				get
				{
					return this.nodeType;
				}
			}

			/// <summary>
			/// The value of the node.
			/// </summary>
			// Token: 0x17000278 RID: 632
			// (get) Token: 0x06000A7F RID: 2687 RVA: 0x00022AFA File Offset: 0x00020CFA
			internal object Value
			{
				get
				{
					return this.nodeValue;
				}
			}

			/// <summary>
			/// The raw value (string or char) of the node.
			/// </summary>
			// Token: 0x17000279 RID: 633
			// (get) Token: 0x06000A80 RID: 2688 RVA: 0x00022B02 File Offset: 0x00020D02
			internal string RawValue
			{
				get
				{
					return this.nodeRawValue;
				}
			}

			/// <summary>
			/// The previous node in the list of nodes.
			/// </summary>
			// Token: 0x1700027A RID: 634
			// (get) Token: 0x06000A81 RID: 2689 RVA: 0x00022B0A File Offset: 0x00020D0A
			// (set) Token: 0x06000A82 RID: 2690 RVA: 0x00022B12 File Offset: 0x00020D12
			internal BufferingJsonReader.BufferedNode Previous { get; set; }

			/// <summary>
			/// The next node in the list of nodes.
			/// </summary>
			// Token: 0x1700027B RID: 635
			// (get) Token: 0x06000A83 RID: 2691 RVA: 0x00022B1B File Offset: 0x00020D1B
			// (set) Token: 0x06000A84 RID: 2692 RVA: 0x00022B23 File Offset: 0x00020D23
			internal BufferingJsonReader.BufferedNode Next { get; set; }

			/// <summary>The type of the node read.</summary>
			// Token: 0x040003E6 RID: 998
			private readonly JsonNodeType nodeType;

			/// <summary>The value of the node.</summary>
			// Token: 0x040003E7 RID: 999
			private readonly object nodeValue;

			/// <summary>The Json raw value of the node.</summary>
			// Token: 0x040003E8 RID: 1000
			private readonly string nodeRawValue;
		}
	}
}
