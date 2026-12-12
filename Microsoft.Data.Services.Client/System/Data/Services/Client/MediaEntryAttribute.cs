using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// This class marks a type that represents an Astoria client entity
	/// such that the Astoria client will treat it as a media entry 
	/// according to ATOM's "media link entry" concept.
	/// </summary>
	// Token: 0x02000119 RID: 281
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
	public sealed class MediaEntryAttribute : Attribute
	{
		/// <summary>Creates a new instance of <see cref="T:System.Data.Services.Client.MediaEntryAttribute" />.</summary>
		/// <param name="mediaMemberName">A string value that identifies the property that holds media data.</param>
		/// <remarks>
		/// Creates a new MediaEntryAttribute attribute and sets the name
		/// of the member that contains the actual data of the media entry
		/// (e.g. a byte[] containing a picture, a string containing HTML, etc.)
		/// </remarks>
		// Token: 0x06000941 RID: 2369 RVA: 0x00025945 File Offset: 0x00023B45
		public MediaEntryAttribute(string mediaMemberName)
		{
			Util.CheckArgumentNull<string>(mediaMemberName, "mediaMemberName");
			this.mediaMemberName = mediaMemberName;
		}

		/// <summary>The name of the property on the class that holds the media, usually binary data.</summary>
		/// <returns>A string value that identifies the property that holds media data.</returns>
		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x00025960 File Offset: 0x00023B60
		public string MediaMemberName
		{
			get
			{
				return this.mediaMemberName;
			}
		}

		/// <summary>Name of the member that contains the data for the media entry</summary>
		// Token: 0x04000563 RID: 1379
		private readonly string mediaMemberName;
	}
}
