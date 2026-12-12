using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for the JsonDecoder class
	/// </summary>
	// Token: 0x0200000D RID: 13
	internal class JsonDecoder
	{
		/// <summary>
		/// Initializes a new instance of the JsonDecoder class.
		/// </summary>
		/// <param name="jsonContent">JSON to decode as a string</param>
		// Token: 0x06000040 RID: 64 RVA: 0x00002EFC File Offset: 0x000010FC
		internal JsonDecoder(string jsonContent)
		{
			this.UnpackJsonPayload(string.Empty, jsonContent);
		}

		/// <summary>
		/// Initializes a new instance of the JsonDecoder class.
		/// </summary>
		/// <param name="jsonDictionary">JSON dictioanary to deep decode.</param>
		// Token: 0x06000041 RID: 65 RVA: 0x00002F26 File Offset: 0x00001126
		private JsonDecoder(Dictionary<string, object> jsonDictionary)
		{
			this.UnpackJsonPayload(string.Empty, jsonDictionary);
		}

		/// <summary>
		/// Gets the value of a named field discovered during decoding.
		/// </summary>
		/// <param name="name">Name of the field to return</param>
		/// <returns>Value of field as a string or an Empty string if the named field was not found.</returns>
		// Token: 0x06000042 RID: 66 RVA: 0x00002F50 File Offset: 0x00001150
		public string GetField(string name)
		{
			if (!this.fields.ContainsKey(name))
			{
				return string.Empty;
			}
			return this.fields[name].ToString();
		}

		/// <summary>
		/// Gets the value of a named field discovered during decoding.
		/// </summary>
		/// <param name="name">Name of the field to return</param>
		/// <param name="mustExist">throw an error if the field does not exist.</param>
		/// <returns>Value of field as a string</returns>
		// Token: 0x06000043 RID: 67 RVA: 0x00002F77 File Offset: 0x00001177
		public string GetField(string name, bool mustExist)
		{
			if (mustExist && !this.fields.ContainsKey(name))
			{
				throw new MissingFieldException(name);
			}
			return this.GetField(name);
		}

		/// <summary>
		/// Gets a list of fieldnames in string form
		/// </summary>
		/// <returns>A List of strings</returns>
		// Token: 0x06000044 RID: 68 RVA: 0x00002F98 File Offset: 0x00001198
		public List<string> GetFields()
		{
			List<string> list = new List<string>();
			foreach (string text in this.fields.Keys)
			{
				list.Add(text);
			}
			return list;
		}

		/// <summary>
		/// Deserialize an array of child objects.
		/// </summary>
		/// <param name="fieldName">the name of the field containing a JSON'd array</param>
		/// <returns>A List of JsonDecoder objects.</returns>
		// Token: 0x06000045 RID: 69 RVA: 0x00002FF8 File Offset: 0x000011F8
		public List<JsonDecoder> GetChildObjects(string fieldName)
		{
			List<JsonDecoder> list = new List<JsonDecoder>();
			new JavaScriptSerializer();
			IList list2;
			if (!this.embeddedLists.TryGetValue(fieldName, out list2))
			{
				throw new MissingFieldException(fieldName);
			}
			foreach (object obj in list2)
			{
				if (obj != null)
				{
					string text = obj as string;
					if (text != null)
					{
						list.Add(new JsonDecoder(text));
					}
					else
					{
						Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
						if (dictionary != null)
						{
							list.Add(new JsonDecoder(dictionary));
						}
					}
				}
			}
			return list;
		}

		/// <summary>
		/// Helper to wrap JavaScriptSerializer action, catching the interesting exception and rethrowing
		/// appropriate exception.
		/// </summary>
		/// <param name="action">The action to run</param>
		// Token: 0x06000046 RID: 70 RVA: 0x000030A0 File Offset: 0x000012A0
		private static void RunWithJavaScriptSerializerExceptionHandler(Action action)
		{
			Exception ex = null;
			try
			{
				action();
			}
			catch (InvalidOperationException ex2)
			{
				ex = ex2;
			}
			catch (ArgumentException ex3)
			{
				ex = ex3;
			}
			if (ex != null)
			{
				throw new MalformedContentException(ex);
			}
		}

		/// <summary>
		/// Deserialize a JSON payload and load into a Dictionary of fieldname strings
		/// </summary>
		/// <param name="keyPrefix">an optional prefix to append to this decoders fields</param>
		/// <param name="jsonContent">JSON encoded string payload </param>
		// Token: 0x06000047 RID: 71 RVA: 0x0000310C File Offset: 0x0000130C
		private void UnpackJsonPayload(string keyPrefix, string jsonContent)
		{
			JavaScriptSerializer serializer = new JavaScriptSerializer();
			Dictionary<string, object> payload = null;
			JsonDecoder.RunWithJavaScriptSerializerExceptionHandler(delegate
			{
				payload = serializer.Deserialize<Dictionary<string, object>>(jsonContent);
			});
			this.UnpackJsonPayload(keyPrefix, payload);
		}

		/// <summary>
		/// Deserialize a JSON payload and load into a Dictionary of fieldname strings
		/// </summary>
		/// <param name="keyPrefix">an optional prefix to append to this decoders fields</param>
		/// <param name="dictionary">Dictionary of objects to unpack.</param>
		// Token: 0x06000048 RID: 72 RVA: 0x00003158 File Offset: 0x00001358
		private void UnpackJsonPayload(string keyPrefix, Dictionary<string, object> dictionary)
		{
			new JavaScriptSerializer();
			foreach (KeyValuePair<string, object> keyValuePair in dictionary)
			{
				string text = keyPrefix + keyValuePair.Key;
				if (keyValuePair.Value != null)
				{
					Dictionary<string, object> dictionary2 = keyValuePair.Value as Dictionary<string, object>;
					if (dictionary2 != null)
					{
						this.UnpackJsonPayload(text + ".", dictionary2);
					}
					else
					{
						string text2 = keyValuePair.Value as string;
						if (text2 != null)
						{
							if (text2.StartsWith("{"))
							{
								this.UnpackJsonPayload(text + ".", text2);
							}
							else
							{
								this.fields.Add(text, text2);
							}
						}
						else
						{
							IList list = keyValuePair.Value as IList;
							if (list != null)
							{
								this.embeddedLists.Add(text, list);
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// Dictionary of discovered name value pairs
		/// </summary>
		// Token: 0x04000020 RID: 32
		private readonly Dictionary<string, string> fields = new Dictionary<string, string>();

		/// <summary>
		/// Dictionary of discovered embedded lists
		/// </summary>
		// Token: 0x04000021 RID: 33
		private readonly Dictionary<string, IList> embeddedLists = new Dictionary<string, IList>();
	}
}
