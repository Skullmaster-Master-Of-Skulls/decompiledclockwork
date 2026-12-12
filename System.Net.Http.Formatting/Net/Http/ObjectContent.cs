using System;
using System.IO;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Net.Http.Properties;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Net.Http
{
	/// <summary> Contains a value as well as an associated <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" /> that will be used to serialize the value when writing this content. </summary>
	// Token: 0x02000020 RID: 32
	public class ObjectContent : HttpContent
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.ObjectContent" /> class.</summary>
		/// <param name="type">The type of object this instance will contain.</param>
		/// <param name="value">The value of the object this instance will contain.</param>
		/// <param name="formatter">The formatter to use when serializing the value.</param>
		// Token: 0x06000105 RID: 261 RVA: 0x00004FB0 File Offset: 0x000031B0
		public ObjectContent(Type type, object value, MediaTypeFormatter formatter)
			: this(type, value, formatter, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.ObjectContent" /> class.</summary>
		/// <param name="type">The type of object this instance will contain.</param>
		/// <param name="value">The value of the object this instance will contain.</param>
		/// <param name="formatter">The formatter to use when serializing the value.</param>
		/// <param name="mediaType">The authoritative value of the Content-Type header.</param>
		// Token: 0x06000106 RID: 262 RVA: 0x00004FBC File Offset: 0x000031BC
		public ObjectContent(Type type, object value, MediaTypeFormatter formatter, string mediaType)
			: this(type, value, formatter, ObjectContent.BuildHeaderValue(mediaType))
		{
		}

		/// <summary> Initializes a new instance of the <see cref="T:System.Net.Http.ObjectContent" /> class. </summary>
		/// <param name="type">The type of object this instance will contain.</param>
		/// <param name="value">The value of the object this instance will contain.</param>
		/// <param name="formatter">The formatter to use when serializing the value.</param>
		/// <param name="mediaType">The authoritative value of the Content-Type header. Can be null, in which case the default content type of the formatter will be used.</param>
		// Token: 0x06000107 RID: 263 RVA: 0x00004FD0 File Offset: 0x000031D0
		public ObjectContent(Type type, object value, MediaTypeFormatter formatter, MediaTypeHeaderValue mediaType)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			if (!formatter.CanWriteType(type))
			{
				throw Error.InvalidOperation(Resources.ObjectContent_FormatterCannotWriteType, new object[]
				{
					formatter.GetType().FullName,
					type.Name
				});
			}
			this._formatter = formatter;
			this.ObjectType = type;
			this.VerifyAndSetObject(value);
			this._formatter.SetDefaultContentHeaders(type, base.Headers, mediaType);
		}

		/// <summary>Gets the type of object managed by this <see cref="T:System.Net.Http.ObjectContent" /> instance.</summary>
		/// <returns>The object type.</returns>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00005061 File Offset: 0x00003261
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00005069 File Offset: 0x00003269
		public Type ObjectType { get; private set; }

		/// <summary>Gets the media-type formatter associated with this content instance.</summary>
		/// <returns>The media type formatter associated with this content instance.</returns>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00005072 File Offset: 0x00003272
		public MediaTypeFormatter Formatter
		{
			get
			{
				return this._formatter;
			}
		}

		/// <summary>Gets or sets the value of the content.</summary>
		/// <returns>The content value.</returns>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600010B RID: 267 RVA: 0x0000507A File Offset: 0x0000327A
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00005082 File Offset: 0x00003282
		public object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000508B File Offset: 0x0000328B
		internal static MediaTypeHeaderValue BuildHeaderValue(string mediaType)
		{
			if (mediaType == null)
			{
				return null;
			}
			return new MediaTypeHeaderValue(mediaType);
		}

		/// <summary>Asynchronously serializes the object's content to the given stream.</summary>
		/// <returns>The task object representing the asynchronous operation.</returns>
		/// <param name="stream">The stream to write to.</param>
		/// <param name="context">The associated <see cref="T:System.Net.TransportContext" />.</param>
		// Token: 0x0600010E RID: 270 RVA: 0x00005098 File Offset: 0x00003298
		protected override Task SerializeToStreamAsync(Stream stream, TransportContext context)
		{
			return this._formatter.WriteToStreamAsync(this.ObjectType, this.Value, stream, this, context);
		}

		/// <summary>Computes the length of the stream if possible.</summary>
		/// <returns>true if the length has been computed; otherwise, false.</returns>
		/// <param name="length">Receives the computed length of the stream.</param>
		// Token: 0x0600010F RID: 271 RVA: 0x000050B4 File Offset: 0x000032B4
		protected override bool TryComputeLength(out long length)
		{
			length = -1L;
			return false;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000050BB File Offset: 0x000032BB
		private static bool IsTypeNullable(Type type)
		{
			return !type.IsValueType() || (type.IsGenericType() && type.GetGenericTypeDefinition() == typeof(Nullable<>));
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000050E8 File Offset: 0x000032E8
		private void VerifyAndSetObject(object value)
		{
			if (value == null)
			{
				if (!ObjectContent.IsTypeNullable(this.ObjectType))
				{
					throw Error.InvalidOperation(Resources.CannotUseNullValueType, new object[]
					{
						typeof(ObjectContent).Name,
						this.ObjectType.Name
					});
				}
			}
			else
			{
				Type type = value.GetType();
				if (!this.ObjectType.IsAssignableFrom(type))
				{
					throw Error.Argument("value", Resources.ObjectAndTypeDisagree, new object[]
					{
						type.Name,
						this.ObjectType.Name
					});
				}
			}
			this._value = value;
		}

		// Token: 0x04000048 RID: 72
		private object _value;

		// Token: 0x04000049 RID: 73
		private readonly MediaTypeFormatter _formatter;
	}
}
