using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Contract details for a <see cref="T:System.Type" /> used by the <see cref="T:Newtonsoft.Json.JsonSerializer" />.
	/// </summary>
	// Token: 0x02000080 RID: 128
	public abstract class JsonContract
	{
		/// <summary>
		/// Gets the underlying type for the contract.
		/// </summary>
		/// <value>The underlying type for the contract.</value>
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x0001BE6B File Offset: 0x0001A06B
		public Type UnderlyingType { get; }

		/// <summary>
		/// Gets or sets the type created during deserialization.
		/// </summary>
		/// <value>The type created during deserialization.</value>
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x0001BE73 File Offset: 0x0001A073
		// (set) Token: 0x06000680 RID: 1664 RVA: 0x0001BE7B File Offset: 0x0001A07B
		public Type CreatedType
		{
			get
			{
				return this._createdType;
			}
			set
			{
				this._createdType = value;
				this.IsSealed = this._createdType.IsSealed();
				this.IsInstantiable = !this._createdType.IsInterface() && !this._createdType.IsAbstract();
			}
		}

		/// <summary>
		/// Gets or sets whether this type contract is serialized as a reference.
		/// </summary>
		/// <value>Whether this type contract is serialized as a reference.</value>
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x0001BEB9 File Offset: 0x0001A0B9
		// (set) Token: 0x06000682 RID: 1666 RVA: 0x0001BEC1 File Offset: 0x0001A0C1
		public bool? IsReference { get; set; }

		/// <summary>
		/// Gets or sets the default <see cref="T:Newtonsoft.Json.JsonConverter" /> for this contract.
		/// </summary>
		/// <value>The converter.</value>
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0001BECA File Offset: 0x0001A0CA
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x0001BED2 File Offset: 0x0001A0D2
		public JsonConverter Converter { get; set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x0001BEDB File Offset: 0x0001A0DB
		// (set) Token: 0x06000686 RID: 1670 RVA: 0x0001BEE3 File Offset: 0x0001A0E3
		internal JsonConverter InternalConverter { get; set; }

		/// <summary>
		/// Gets or sets all methods called immediately after deserialization of the object.
		/// </summary>
		/// <value>The methods called immediately after deserialization of the object.</value>
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x0001BEEC File Offset: 0x0001A0EC
		public IList<SerializationCallback> OnDeserializedCallbacks
		{
			get
			{
				if (this._onDeserializedCallbacks == null)
				{
					this._onDeserializedCallbacks = new List<SerializationCallback>();
				}
				return this._onDeserializedCallbacks;
			}
		}

		/// <summary>
		/// Gets or sets all methods called during deserialization of the object.
		/// </summary>
		/// <value>The methods called during deserialization of the object.</value>
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x0001BF07 File Offset: 0x0001A107
		public IList<SerializationCallback> OnDeserializingCallbacks
		{
			get
			{
				if (this._onDeserializingCallbacks == null)
				{
					this._onDeserializingCallbacks = new List<SerializationCallback>();
				}
				return this._onDeserializingCallbacks;
			}
		}

		/// <summary>
		/// Gets or sets all methods called after serialization of the object graph.
		/// </summary>
		/// <value>The methods called after serialization of the object graph.</value>
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x0001BF22 File Offset: 0x0001A122
		public IList<SerializationCallback> OnSerializedCallbacks
		{
			get
			{
				if (this._onSerializedCallbacks == null)
				{
					this._onSerializedCallbacks = new List<SerializationCallback>();
				}
				return this._onSerializedCallbacks;
			}
		}

		/// <summary>
		/// Gets or sets all methods called before serialization of the object.
		/// </summary>
		/// <value>The methods called before serialization of the object.</value>
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x0001BF3D File Offset: 0x0001A13D
		public IList<SerializationCallback> OnSerializingCallbacks
		{
			get
			{
				if (this._onSerializingCallbacks == null)
				{
					this._onSerializingCallbacks = new List<SerializationCallback>();
				}
				return this._onSerializingCallbacks;
			}
		}

		/// <summary>
		/// Gets or sets all method called when an error is thrown during the serialization of the object.
		/// </summary>
		/// <value>The methods called when an error is thrown during the serialization of the object.</value>
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x0001BF58 File Offset: 0x0001A158
		public IList<SerializationErrorCallback> OnErrorCallbacks
		{
			get
			{
				if (this._onErrorCallbacks == null)
				{
					this._onErrorCallbacks = new List<SerializationErrorCallback>();
				}
				return this._onErrorCallbacks;
			}
		}

		/// <summary>
		/// Gets or sets the default creator method used to create the object.
		/// </summary>
		/// <value>The default creator method used to create the object.</value>
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x0001BF73 File Offset: 0x0001A173
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x0001BF7B File Offset: 0x0001A17B
		public Func<object> DefaultCreator { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether the default creator is non-public.
		/// </summary>
		/// <value><c>true</c> if the default object creator is non-public; otherwise, <c>false</c>.</value>
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x0001BF84 File Offset: 0x0001A184
		// (set) Token: 0x0600068F RID: 1679 RVA: 0x0001BF8C File Offset: 0x0001A18C
		public bool DefaultCreatorNonPublic { get; set; }

		// Token: 0x06000690 RID: 1680 RVA: 0x0001BF98 File Offset: 0x0001A198
		internal JsonContract(Type underlyingType)
		{
			ValidationUtils.ArgumentNotNull(underlyingType, "underlyingType");
			this.UnderlyingType = underlyingType;
			this.IsNullable = ReflectionUtils.IsNullable(underlyingType);
			this.NonNullableUnderlyingType = ((this.IsNullable && ReflectionUtils.IsNullableType(underlyingType)) ? Nullable.GetUnderlyingType(underlyingType) : underlyingType);
			this.CreatedType = this.NonNullableUnderlyingType;
			this.IsConvertable = ConvertUtils.IsConvertible(this.NonNullableUnderlyingType);
			this.IsEnum = this.NonNullableUnderlyingType.IsEnum();
			this.InternalReadType = ReadType.Read;
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0001C020 File Offset: 0x0001A220
		internal void InvokeOnSerializing(object o, StreamingContext context)
		{
			if (this._onSerializingCallbacks != null)
			{
				foreach (SerializationCallback serializationCallback in this._onSerializingCallbacks)
				{
					serializationCallback(o, context);
				}
			}
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0001C074 File Offset: 0x0001A274
		internal void InvokeOnSerialized(object o, StreamingContext context)
		{
			if (this._onSerializedCallbacks != null)
			{
				foreach (SerializationCallback serializationCallback in this._onSerializedCallbacks)
				{
					serializationCallback(o, context);
				}
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0001C0C8 File Offset: 0x0001A2C8
		internal void InvokeOnDeserializing(object o, StreamingContext context)
		{
			if (this._onDeserializingCallbacks != null)
			{
				foreach (SerializationCallback serializationCallback in this._onDeserializingCallbacks)
				{
					serializationCallback(o, context);
				}
			}
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0001C11C File Offset: 0x0001A31C
		internal void InvokeOnDeserialized(object o, StreamingContext context)
		{
			if (this._onDeserializedCallbacks != null)
			{
				foreach (SerializationCallback serializationCallback in this._onDeserializedCallbacks)
				{
					serializationCallback(o, context);
				}
			}
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0001C178 File Offset: 0x0001A378
		internal void InvokeOnError(object o, StreamingContext context, ErrorContext errorContext)
		{
			if (this._onErrorCallbacks != null)
			{
				foreach (SerializationErrorCallback serializationErrorCallback in this._onErrorCallbacks)
				{
					serializationErrorCallback(o, context, errorContext);
				}
			}
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0001C1D0 File Offset: 0x0001A3D0
		internal static SerializationCallback CreateSerializationCallback(MethodInfo callbackMethodInfo)
		{
			return delegate(object o, StreamingContext context)
			{
				callbackMethodInfo.Invoke(o, new object[] { context });
			};
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0001C1E9 File Offset: 0x0001A3E9
		internal static SerializationErrorCallback CreateSerializationErrorCallback(MethodInfo callbackMethodInfo)
		{
			return delegate(object o, StreamingContext context, ErrorContext econtext)
			{
				callbackMethodInfo.Invoke(o, new object[] { context, econtext });
			};
		}

		// Token: 0x0400023F RID: 575
		internal bool IsNullable;

		// Token: 0x04000240 RID: 576
		internal bool IsConvertable;

		// Token: 0x04000241 RID: 577
		internal bool IsEnum;

		// Token: 0x04000242 RID: 578
		internal Type NonNullableUnderlyingType;

		// Token: 0x04000243 RID: 579
		internal ReadType InternalReadType;

		// Token: 0x04000244 RID: 580
		internal JsonContractType ContractType;

		// Token: 0x04000245 RID: 581
		internal bool IsReadOnlyOrFixedSize;

		// Token: 0x04000246 RID: 582
		internal bool IsSealed;

		// Token: 0x04000247 RID: 583
		internal bool IsInstantiable;

		// Token: 0x04000248 RID: 584
		private List<SerializationCallback> _onDeserializedCallbacks;

		// Token: 0x04000249 RID: 585
		private IList<SerializationCallback> _onDeserializingCallbacks;

		// Token: 0x0400024A RID: 586
		private IList<SerializationCallback> _onSerializedCallbacks;

		// Token: 0x0400024B RID: 587
		private IList<SerializationCallback> _onSerializingCallbacks;

		// Token: 0x0400024C RID: 588
		private IList<SerializationErrorCallback> _onErrorCallbacks;

		// Token: 0x0400024D RID: 589
		private Type _createdType;
	}
}
