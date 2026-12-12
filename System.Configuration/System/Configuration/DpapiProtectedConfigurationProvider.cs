using System;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Win32;

namespace System.Configuration
{
	/// <summary>Provides a <see cref="T:System.Configuration.ProtectedConfigurationProvider" /> object that uses the Windows data protection API (DPAPI) to encrypt and decrypt configuration data.</summary>
	// Token: 0x02000055 RID: 85
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public sealed class DpapiProtectedConfigurationProvider : ProtectedConfigurationProvider
	{
		/// <summary>Decrypts the passed <see cref="T:System.Xml.XmlNode" /> object.</summary>
		/// <param name="encryptedNode">The <see cref="T:System.Xml.XmlNode" /> object to decrypt.</param>
		/// <returns>A decrypted <see cref="T:System.Xml.XmlNode" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
		///   <paramref name="encryptedNode" /> does not have <see cref="P:System.Xml.XmlNode.Name" /> set to "EncryptedData" and <see cref="T:System.Xml.XmlNodeType" /> set to <see cref="F:System.Xml.XmlNodeType.Element" />.  
		/// -or-
		///  <paramref name="encryptedNode" /> does not have a child node named "CipherData" with a child node named "CipherValue".  
		/// -or-
		///  The child node named "CipherData" is an empty node.</exception>
		// Token: 0x06000358 RID: 856 RVA: 0x00012ACC File Offset: 0x00010CCC
		public override XmlNode Decrypt(XmlNode encryptedNode)
		{
			if (encryptedNode.NodeType != XmlNodeType.Element || encryptedNode.Name != "EncryptedData")
			{
				throw new ConfigurationErrorsException(SR.GetString("DPAPI_bad_data"));
			}
			XmlNode xmlNode = DpapiProtectedConfigurationProvider.TraverseToChild(encryptedNode, "CipherData", false);
			if (xmlNode == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("DPAPI_bad_data"));
			}
			XmlNode xmlNode2 = DpapiProtectedConfigurationProvider.TraverseToChild(xmlNode, "CipherValue", true);
			if (xmlNode2 == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("DPAPI_bad_data"));
			}
			string innerText = xmlNode2.InnerText;
			if (innerText == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("DPAPI_bad_data"));
			}
			string text = this.DecryptText(innerText);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.PreserveWhitespace = true;
			ProtectedConfigurationProvider.LoadXml(xmlDocument, text);
			return xmlDocument.DocumentElement;
		}

		/// <summary>Encrypts the passed <see cref="T:System.Xml.XmlNode" /> object.</summary>
		/// <param name="node">The <see cref="T:System.Xml.XmlNode" /> object to encrypt.</param>
		/// <returns>An encrypted <see cref="T:System.Xml.XmlNode" /> object.</returns>
		// Token: 0x06000359 RID: 857 RVA: 0x00012B84 File Offset: 0x00010D84
		public override XmlNode Encrypt(XmlNode node)
		{
			string outerXml = node.OuterXml;
			string text = this.EncryptText(outerXml);
			string text2 = "<EncryptedData><CipherData><CipherValue>";
			string text3 = "</CipherValue></CipherData></EncryptedData>";
			string text4 = text2 + text + text3;
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.PreserveWhitespace = true;
			ProtectedConfigurationProvider.LoadXml(xmlDocument, text4);
			return xmlDocument.DocumentElement;
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00012BD8 File Offset: 0x00010DD8
		private string EncryptText(string clearText)
		{
			if (clearText == null || clearText.Length < 1)
			{
				return clearText;
			}
			SafeNativeMemoryHandle safeNativeMemoryHandle = new SafeNativeMemoryHandle();
			SafeNativeMemoryHandle safeNativeMemoryHandle2 = new SafeNativeMemoryHandle(true);
			SafeNativeMemoryHandle safeNativeMemoryHandle3 = new SafeNativeMemoryHandle();
			DATA_BLOB data_BLOB;
			DATA_BLOB data_BLOB2;
			DATA_BLOB data_BLOB3;
			data_BLOB.pbData = (data_BLOB2.pbData = (data_BLOB3.pbData = IntPtr.Zero));
			data_BLOB.cbData = (data_BLOB2.cbData = (data_BLOB3.cbData = 0));
			string text;
			try
			{
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
				}
				finally
				{
					data_BLOB = DpapiProtectedConfigurationProvider.PrepareDataBlob(clearText);
					safeNativeMemoryHandle.SetDataHandle(data_BLOB.pbData);
					data_BLOB2 = DpapiProtectedConfigurationProvider.PrepareDataBlob(this._KeyEntropy);
					safeNativeMemoryHandle3.SetDataHandle(data_BLOB2.pbData);
				}
				CRYPTPROTECT_PROMPTSTRUCT cryptprotect_PROMPTSTRUCT = DpapiProtectedConfigurationProvider.PreparePromptStructure();
				uint num = 1U;
				if (this.UseMachineProtection)
				{
					num |= 4U;
				}
				bool flag = false;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
				}
				finally
				{
					flag = UnsafeNativeMethods.CryptProtectData(ref data_BLOB, "", ref data_BLOB2, IntPtr.Zero, ref cryptprotect_PROMPTSTRUCT, num, ref data_BLOB3);
					safeNativeMemoryHandle2.SetDataHandle(data_BLOB3.pbData);
				}
				if (!flag || data_BLOB3.pbData == IntPtr.Zero)
				{
					data_BLOB3.pbData = IntPtr.Zero;
					Marshal.ThrowExceptionForHR(Marshal.GetHRForLastWin32Error());
				}
				byte[] array = new byte[data_BLOB3.cbData];
				Marshal.Copy(data_BLOB3.pbData, array, 0, array.Length);
				text = Convert.ToBase64String(array);
			}
			finally
			{
				if (safeNativeMemoryHandle2 != null && !safeNativeMemoryHandle2.IsInvalid)
				{
					safeNativeMemoryHandle2.Dispose();
					data_BLOB3.pbData = IntPtr.Zero;
				}
				if (safeNativeMemoryHandle3 != null && !safeNativeMemoryHandle3.IsInvalid)
				{
					safeNativeMemoryHandle3.Dispose();
					data_BLOB2.pbData = IntPtr.Zero;
				}
				if (safeNativeMemoryHandle != null && !safeNativeMemoryHandle.IsInvalid)
				{
					safeNativeMemoryHandle.Dispose();
					data_BLOB.pbData = IntPtr.Zero;
				}
			}
			return text;
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00012DAC File Offset: 0x00010FAC
		private string DecryptText(string encText)
		{
			if (encText == null || encText.Length < 1)
			{
				return encText;
			}
			SafeNativeMemoryHandle safeNativeMemoryHandle = new SafeNativeMemoryHandle();
			SafeNativeMemoryHandle safeNativeMemoryHandle2 = new SafeNativeMemoryHandle(true);
			SafeNativeMemoryHandle safeNativeMemoryHandle3 = new SafeNativeMemoryHandle();
			DATA_BLOB data_BLOB;
			DATA_BLOB data_BLOB2;
			DATA_BLOB data_BLOB3;
			data_BLOB.pbData = (data_BLOB2.pbData = (data_BLOB3.pbData = IntPtr.Zero));
			data_BLOB.cbData = (data_BLOB2.cbData = (data_BLOB3.cbData = 0));
			string @string;
			try
			{
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
				}
				finally
				{
					data_BLOB = DpapiProtectedConfigurationProvider.PrepareDataBlob(Convert.FromBase64String(encText));
					safeNativeMemoryHandle.SetDataHandle(data_BLOB.pbData);
					data_BLOB2 = DpapiProtectedConfigurationProvider.PrepareDataBlob(this._KeyEntropy);
					safeNativeMemoryHandle3.SetDataHandle(data_BLOB2.pbData);
				}
				CRYPTPROTECT_PROMPTSTRUCT cryptprotect_PROMPTSTRUCT = DpapiProtectedConfigurationProvider.PreparePromptStructure();
				uint num = 1U;
				if (this.UseMachineProtection)
				{
					num |= 4U;
				}
				bool flag = false;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
				}
				finally
				{
					flag = UnsafeNativeMethods.CryptUnprotectData(ref data_BLOB, IntPtr.Zero, ref data_BLOB2, IntPtr.Zero, ref cryptprotect_PROMPTSTRUCT, num, ref data_BLOB3);
					safeNativeMemoryHandle2.SetDataHandle(data_BLOB3.pbData);
				}
				if (!flag || data_BLOB3.pbData == IntPtr.Zero)
				{
					data_BLOB3.pbData = IntPtr.Zero;
					Marshal.ThrowExceptionForHR(Marshal.GetHRForLastWin32Error());
				}
				byte[] array = new byte[data_BLOB3.cbData];
				Marshal.Copy(data_BLOB3.pbData, array, 0, array.Length);
				@string = Encoding.Unicode.GetString(array);
			}
			finally
			{
				if (safeNativeMemoryHandle2 != null && !safeNativeMemoryHandle2.IsInvalid)
				{
					safeNativeMemoryHandle2.Dispose();
					data_BLOB3.pbData = IntPtr.Zero;
				}
				if (safeNativeMemoryHandle3 != null && !safeNativeMemoryHandle3.IsInvalid)
				{
					safeNativeMemoryHandle3.Dispose();
					data_BLOB2.pbData = IntPtr.Zero;
				}
				if (safeNativeMemoryHandle != null && !safeNativeMemoryHandle.IsInvalid)
				{
					safeNativeMemoryHandle.Dispose();
					data_BLOB.pbData = IntPtr.Zero;
				}
			}
			return @string;
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Configuration.DpapiProtectedConfigurationProvider" /> object is using machine-specific or user-account-specific protection.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Configuration.DpapiProtectedConfigurationProvider" /> is using machine-specific protection; <see langword="false" /> if it is using user-account-specific protection.</returns>
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00012F88 File Offset: 0x00011188
		public bool UseMachineProtection
		{
			get
			{
				return this._UseMachineProtection;
			}
		}

		/// <summary>Initializes the provider with default settings.</summary>
		/// <param name="name">The provider name to use for the object.</param>
		/// <param name="configurationValues">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> collection of values to use when initializing the object.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
		///   <paramref name="configurationValues" /> contains an unrecognized configuration setting.</exception>
		// Token: 0x0600035D RID: 861 RVA: 0x00012F90 File Offset: 0x00011190
		public override void Initialize(string name, NameValueCollection configurationValues)
		{
			base.Initialize(name, configurationValues);
			this._UseMachineProtection = DpapiProtectedConfigurationProvider.GetBooleanValue(configurationValues, "useMachineProtection", true);
			this._KeyEntropy = configurationValues["keyEntropy"];
			configurationValues.Remove("keyEntropy");
			if (configurationValues.Count > 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Unrecognized_initialization_value", new object[] { configurationValues.GetKey(0) }));
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00012FFC File Offset: 0x000111FC
		private static XmlNode TraverseToChild(XmlNode node, string name, bool onlyChild)
		{
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					if (xmlNode.Name == name)
					{
						return xmlNode;
					}
					if (onlyChild)
					{
						return null;
					}
				}
			}
			return null;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00013074 File Offset: 0x00011274
		private static DATA_BLOB PrepareDataBlob(byte[] buf)
		{
			if (buf == null)
			{
				buf = new byte[0];
			}
			DATA_BLOB data_BLOB = default(DATA_BLOB);
			data_BLOB.cbData = buf.Length;
			data_BLOB.pbData = Marshal.AllocHGlobal(data_BLOB.cbData);
			Marshal.Copy(buf, 0, data_BLOB.pbData, data_BLOB.cbData);
			return data_BLOB;
		}

		// Token: 0x06000360 RID: 864 RVA: 0x000130C4 File Offset: 0x000112C4
		private static DATA_BLOB PrepareDataBlob(string s)
		{
			return DpapiProtectedConfigurationProvider.PrepareDataBlob((s != null) ? Encoding.Unicode.GetBytes(s) : new byte[0]);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x000130E4 File Offset: 0x000112E4
		private static CRYPTPROTECT_PROMPTSTRUCT PreparePromptStructure()
		{
			return new CRYPTPROTECT_PROMPTSTRUCT
			{
				cbSize = Marshal.SizeOf(typeof(CRYPTPROTECT_PROMPTSTRUCT)),
				dwPromptFlags = 0,
				hwndApp = IntPtr.Zero,
				szPrompt = null
			};
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0001312C File Offset: 0x0001132C
		private static bool GetBooleanValue(NameValueCollection configurationValues, string valueName, bool defaultValue)
		{
			string text = configurationValues[valueName];
			if (text == null)
			{
				return defaultValue;
			}
			configurationValues.Remove(valueName);
			if (text == "true")
			{
				return true;
			}
			if (text == "false")
			{
				return false;
			}
			throw new ConfigurationErrorsException(SR.GetString("Config_invalid_boolean_attribute", new object[] { valueName }));
		}

		// Token: 0x04000252 RID: 594
		private const int CRYPTPROTECT_UI_FORBIDDEN = 1;

		// Token: 0x04000253 RID: 595
		private const int CRYPTPROTECT_LOCAL_MACHINE = 4;

		// Token: 0x04000254 RID: 596
		private bool _UseMachineProtection = true;

		// Token: 0x04000255 RID: 597
		private string _KeyEntropy;
	}
}
