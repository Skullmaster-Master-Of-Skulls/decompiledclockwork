using System;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;

namespace System.Net.Http
{
	/// <summary> Generic form of <see cref="T:System.Net.Http.ObjectContent" />. </summary>
	/// <typeparam name="T">The type of object this  class will contain.</typeparam>
	// Token: 0x02000021 RID: 33
	public class ObjectContent<T> : ObjectContent
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.ObjectContent`1" /> class.</summary>
		/// <param name="value">The value of the object this instance will contain.</param>
		/// <param name="formatter">The formatter to use when serializing the value.</param>
		// Token: 0x06000112 RID: 274 RVA: 0x00005183 File Offset: 0x00003383
		public ObjectContent(T value, MediaTypeFormatter formatter)
			: this(value, formatter, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.ObjectContent`1" /> class.</summary>
		/// <param name="value">The value of the object this instance will contain.</param>
		/// <param name="formatter">The formatter to use when serializing the value.</param>
		/// <param name="mediaType">The authoritative value of the Content-Type header.</param>
		// Token: 0x06000113 RID: 275 RVA: 0x0000518E File Offset: 0x0000338E
		public ObjectContent(T value, MediaTypeFormatter formatter, string mediaType)
			: this(value, formatter, ObjectContent.BuildHeaderValue(mediaType))
		{
		}

		/// <summary> Initializes a new instance of the &lt;see cref="T:System.Net.Http.ObjectContent`1" /&gt; class. </summary>
		/// <param name="value">The value of the object this instance will contain.</param>
		/// <param name="formatter">The formatter to use when serializing the value.</param>
		/// <param name="mediaType">The authoritative value of the Content-Type header. Can be null, in which case the default content type of the formatter will be used.</param>
		// Token: 0x06000114 RID: 276 RVA: 0x0000519E File Offset: 0x0000339E
		public ObjectContent(T value, MediaTypeFormatter formatter, MediaTypeHeaderValue mediaType)
			: base(typeof(T), value, formatter, mediaType)
		{
		}
	}
}
