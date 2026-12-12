using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Xml;

namespace System.Web.Configuration
{
	/// <summary>Used internally at run time to support accessing configuration data remotely.</summary>
	// Token: 0x02000741 RID: 1857
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDual)]
	[Guid("DFD0D215-72C0-450d-92B5-10971FC24625")]
	[ProgId("System.Web.Configuration.RemoteWebConfigurationHostServerV4_64")]
	[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
	public class RemoteWebConfigurationHostServer : IRemoteWebConfigurationHostServer
	{
		/// <summary>Used internally to support remote access to configuration data.</summary>
		/// <param name="fileName">The path to the remote configuration file to be accessed.</param>
		/// <param name="getReadTimeOnly">A Boolean value that specifies whether only the <paramref name="readTime" /> is returned.</param>
		/// <param name="readTime">The time when the file was last accessed.</param>
		/// <returns>An <see langword="array" /> of 8-bit unsigned integers (bytes) that contains the configuration data.</returns>
		/// <exception cref="T:System.Exception">
		///         <paramref name="fileName" /> does not point to a file with the .config extension.</exception>
		// Token: 0x06005978 RID: 22904 RVA: 0x00138568 File Offset: 0x00136768
		public byte[] GetData(string fileName, bool getReadTimeOnly, out long readTime)
		{
			if (!fileName.ToLowerInvariant().EndsWith(".config", StringComparison.Ordinal))
			{
				throw new Exception(SR.GetString("Can_not_access_files_other_than_config"));
			}
			byte[] array;
			if (File.Exists(fileName))
			{
				if (getReadTimeOnly)
				{
					array = new byte[0];
				}
				else
				{
					array = File.ReadAllBytes(fileName);
				}
				DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(fileName);
				readTime = ((DateTime.UtcNow > lastWriteTimeUtc) ? DateTime.UtcNow.Ticks : lastWriteTimeUtc.Ticks);
			}
			else
			{
				array = new byte[0];
				readTime = DateTime.UtcNow.Ticks;
			}
			return array;
		}

		/// <summary>Used internally to support remote access to configuration data.</summary>
		/// <param name="fileName">The path to the remote configuration file to be accessed.</param>
		/// <param name="templateFileName">The file to duplicate file attributes from.</param>
		/// <param name="data">The data to be written.</param>
		/// <param name="readTime">The time when the file was last accessed.</param>
		/// <exception cref="T:System.Exception">
		///         <paramref name="fileName" /> does not point to a file with the .config extension.- or -The file has changed since it was read.- or -The file is hidden or read-only.- or -The method fails to generate a temp file.- or -The method fails to create a <see cref="T:System.IO.FileStream" />.- or -The temp file fails to overwrite the target file.</exception>
		// Token: 0x06005979 RID: 22905 RVA: 0x001385F8 File Offset: 0x001367F8
		public void WriteData(string fileName, string templateFileName, byte[] data, ref long readTime)
		{
			if (!fileName.ToLowerInvariant().EndsWith(".config", StringComparison.Ordinal))
			{
				throw new Exception(SR.GetString("Can_not_access_files_other_than_config"));
			}
			bool flag = File.Exists(fileName);
			FileAttributes fileAttributes = FileAttributes.Normal;
			string text = null;
			Exception ex = null;
			FileStream fileStream = null;
			if (flag && File.GetLastWriteTimeUtc(fileName).Ticks > readTime)
			{
				throw new Exception(SR.GetString("File_changed_since_read", new object[] { fileName }));
			}
			if (flag)
			{
				try
				{
					FileInfo fileInfo = new FileInfo(fileName);
					fileAttributes = fileInfo.Attributes;
				}
				catch
				{
				}
				if ((fileAttributes & (FileAttributes.ReadOnly | FileAttributes.Hidden)) != (FileAttributes)0)
				{
					throw new Exception(SR.GetString("File_is_read_only", new object[] { fileName }));
				}
			}
			text = fileName + "." + RemoteWebConfigurationHostServer.GetRandomFileExt() + ".tmp";
			int num = 0;
			while (File.Exists(text))
			{
				if (num > 100)
				{
					throw new Exception(SR.GetString("Unable_to_create_temp_file"));
				}
				text = fileName + "." + RemoteWebConfigurationHostServer.GetRandomFileExt() + ".tmp";
				num++;
			}
			try
			{
				fileStream = new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.ReadWrite, data.Length, FileOptions.WriteThrough);
				fileStream.Write(data, 0, data.Length);
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			finally
			{
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
			if (ex != null)
			{
				try
				{
					File.Delete(text);
				}
				catch
				{
				}
				throw ex;
			}
			if (flag)
			{
				try
				{
					this.DuplicateFileAttributes(fileName, text);
					goto IL_0165;
				}
				catch
				{
					goto IL_0165;
				}
			}
			if (templateFileName != null)
			{
				try
				{
					this.DuplicateTemplateAttributes(fileName, templateFileName);
				}
				catch
				{
				}
			}
			IL_0165:
			if (!UnsafeNativeMethods.MoveFileEx(text, fileName, 11U))
			{
				try
				{
					File.Delete(text);
				}
				catch
				{
				}
				Marshal.ThrowExceptionForHR(Marshal.GetHRForLastWin32Error());
			}
			if (flag)
			{
				FileInfo fileInfo = new FileInfo(fileName);
				fileInfo.Attributes = fileAttributes;
			}
			long ticks = File.GetLastWriteTimeUtc(fileName).Ticks;
			long ticks2 = DateTime.UtcNow.Ticks;
			readTime = ((ticks2 > ticks) ? ticks2 : ticks);
		}

		/// <summary>Used internally to support remote access to configuration data.</summary>
		/// <param name="webLevelAsInt">The level of the configuration file.</param>
		/// <param name="path">The path to the remote configuration file to be accessed.</param>
		/// <param name="site">The path to the remote computer.</param>
		/// <param name="locationSubPath">The subpath of the location of the configuration file.</param>
		/// <returns>A concatenated string that represents the file path of the configuration file.</returns>
		// Token: 0x0600597A RID: 22906 RVA: 0x00138824 File Offset: 0x00136A24
		public string GetFilePaths(int webLevelAsInt, string path, string site, string locationSubPath)
		{
			IConfigMapPath instance = IISMapPath.GetInstance();
			VirtualPath virtualPath;
			string text;
			string text2;
			string text3;
			string text4;
			WebConfigurationHost.GetConfigPaths(instance, (WebLevel)webLevelAsInt, VirtualPath.CreateNonRelativeAllowNull(path), site, locationSubPath, out virtualPath, out text, out text2, out text3, out text4);
			ArrayList arrayList = new ArrayList();
			arrayList.Add(VirtualPath.GetVirtualPathString(virtualPath));
			arrayList.Add(text);
			arrayList.Add(text2);
			arrayList.Add(text3);
			arrayList.Add(text4);
			string text5;
			VirtualPath virtualPath2;
			WebConfigurationHost.GetSiteIDAndVPathFromConfigPath(text3, out text5, out virtualPath2);
			arrayList.Add("machine");
			arrayList.Add(HttpConfigurationSystem.MachineConfigurationFilePath);
			if (webLevelAsInt != 1)
			{
				arrayList.Add("machine/webroot");
				arrayList.Add(HttpConfigurationSystem.RootWebConfigurationFilePath);
				VirtualPath virtualPath3 = virtualPath2;
				while (virtualPath3 != null)
				{
					string configPathFromSiteIDAndVPath = WebConfigurationHost.GetConfigPathFromSiteIDAndVPath(text2, virtualPath3);
					string text6 = instance.MapPath(text2, virtualPath3.VirtualPathString);
					text6 = Path.Combine(text6, "web.config");
					arrayList.Add(configPathFromSiteIDAndVPath);
					arrayList.Add(text6);
					virtualPath3 = virtualPath3.Parent;
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < arrayList.Count; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append('<');
				}
				string text7 = (string)arrayList[i];
				stringBuilder.Append(text7);
			}
			return stringBuilder.ToString();
		}

		/// <summary>Conditionally encrypts or decrypts the value of the string referenced by the <paramref name="xmlString" /> parameter.</summary>
		/// <param name="doEncrypt">
		///       <see langword="true" /> to encrypt; <see langword="false" /> to decrypt.</param>
		/// <param name="xmlString">The XML to be encrypted or decrypted.</param>
		/// <param name="protectionProviderName">The provider used to protect the configuration data.</param>
		/// <param name="protectionProviderType">The <see cref="T:System.Type" /> of the protection provider.</param>
		/// <param name="paramKeys">The keys of optional parameters for the protection provider.</param>
		/// <param name="paramValues">The values of optional parameters for the protection provider.</param>
		/// <returns>A string that contains either the encrypted or decrypted value of <paramref name="xmlString" />.</returns>
		/// <exception cref="T:System.Exception">
		///         <paramref name="protectionProviderType" /> does not derive from <see cref="T:System.Configuration.ProtectedConfigurationProvider" />.</exception>
		// Token: 0x0600597B RID: 22907 RVA: 0x00138974 File Offset: 0x00136B74
		public string DoEncryptOrDecrypt(bool doEncrypt, string xmlString, string protectionProviderName, string protectionProviderType, string[] paramKeys, string[] paramValues)
		{
			Type type = Type.GetType(protectionProviderType, true);
			if (!typeof(ProtectedConfigurationProvider).IsAssignableFrom(type))
			{
				throw new Exception(SR.GetString("WrongType_of_Protected_provider"));
			}
			ProtectedConfigurationProvider protectedConfigurationProvider = (ProtectedConfigurationProvider)Activator.CreateInstance(type);
			NameValueCollection nameValueCollection = new NameValueCollection(paramKeys.Length);
			for (int i = 0; i < paramKeys.Length; i++)
			{
				nameValueCollection.Add(paramKeys[i], paramValues[i]);
			}
			protectedConfigurationProvider.Initialize(protectionProviderName, nameValueCollection);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.PreserveWhitespace = true;
			xmlDocument.LoadXml(xmlString);
			XmlNode xmlNode;
			if (doEncrypt)
			{
				xmlNode = protectedConfigurationProvider.Encrypt(xmlDocument.DocumentElement);
			}
			else
			{
				xmlNode = protectedConfigurationProvider.Decrypt(xmlDocument.DocumentElement);
			}
			return xmlNode.OuterXml;
		}

		/// <summary>Gets the details of the configuration file.</summary>
		/// <param name="name">The name of the file.</param>
		/// <param name="exists">
		///       <see langword="true" /> if the file exists; otherwise, <see langword="false" />.</param>
		/// <param name="size">The size of the file.</param>
		/// <param name="createDate">The date the file was created.</param>
		/// <param name="lastWriteDate">The date the file was last written.</param>
		/// <exception cref="T:System.Exception">
		///         <paramref name="name" /> does not point to a file with the .config extension.</exception>
		// Token: 0x0600597C RID: 22908 RVA: 0x00138A2C File Offset: 0x00136C2C
		public void GetFileDetails(string name, out bool exists, out long size, out long createDate, out long lastWriteDate)
		{
			if (!name.ToLowerInvariant().EndsWith(".config", StringComparison.Ordinal))
			{
				throw new Exception(SR.GetString("Can_not_access_files_other_than_config"));
			}
			UnsafeNativeMethods.WIN32_FILE_ATTRIBUTE_DATA win32_FILE_ATTRIBUTE_DATA;
			if (UnsafeNativeMethods.GetFileAttributesEx(name, 0, out win32_FILE_ATTRIBUTE_DATA) && (win32_FILE_ATTRIBUTE_DATA.fileAttributes & 16) == 0)
			{
				exists = true;
				size = (long)(((ulong)win32_FILE_ATTRIBUTE_DATA.fileSizeHigh << 32) | (ulong)win32_FILE_ATTRIBUTE_DATA.fileSizeLow);
				createDate = (long)(((ulong)win32_FILE_ATTRIBUTE_DATA.ftCreationTimeHigh << 32) | (ulong)win32_FILE_ATTRIBUTE_DATA.ftCreationTimeLow);
				lastWriteDate = (long)(((ulong)win32_FILE_ATTRIBUTE_DATA.ftLastWriteTimeHigh << 32) | (ulong)win32_FILE_ATTRIBUTE_DATA.ftLastWriteTimeLow);
				return;
			}
			exists = false;
			size = 0L;
			createDate = 0L;
			lastWriteDate = 0L;
		}

		// Token: 0x0600597D RID: 22909 RVA: 0x00138AC8 File Offset: 0x00136CC8
		private static string GetRandomFileExt()
		{
			byte[] array = new byte[2];
			new RNGCryptoServiceProvider().GetBytes(array);
			return array[1].ToString("X", CultureInfo.InvariantCulture) + array[0].ToString("X", CultureInfo.InvariantCulture);
		}

		// Token: 0x0600597E RID: 22910 RVA: 0x00138B18 File Offset: 0x00136D18
		private void DuplicateFileAttributes(string oldFileName, string newFileName)
		{
			FileAttributes attributes = File.GetAttributes(oldFileName);
			File.SetAttributes(newFileName, attributes);
			DateTime creationTimeUtc = File.GetCreationTimeUtc(oldFileName);
			File.SetCreationTimeUtc(newFileName, creationTimeUtc);
			this.DuplicateTemplateAttributes(oldFileName, newFileName);
		}

		// Token: 0x0600597F RID: 22911 RVA: 0x00138B4C File Offset: 0x00136D4C
		private void DuplicateTemplateAttributes(string oldFileName, string newFileName)
		{
			FileSecurity fileSecurity;
			try
			{
				fileSecurity = File.GetAccessControl(oldFileName, AccessControlSections.Audit | AccessControlSections.Access);
				fileSecurity.SetAuditRuleProtection(fileSecurity.AreAuditRulesProtected, true);
			}
			catch (UnauthorizedAccessException)
			{
				fileSecurity = File.GetAccessControl(oldFileName, AccessControlSections.Access);
			}
			fileSecurity.SetAccessRuleProtection(fileSecurity.AreAccessRulesProtected, true);
			File.SetAccessControl(newFileName, fileSecurity);
		}

		// Token: 0x04002F69 RID: 12137
		internal const char FilePathsSeparatorChar = '<';

		// Token: 0x04002F6A RID: 12138
		internal static readonly char[] FilePathsSeparatorParams = new char[] { '<' };

		// Token: 0x04002F6B RID: 12139
		private const int MOVEFILE_REPLACE_EXISTING = 1;

		// Token: 0x04002F6C RID: 12140
		private const int MOVEFILE_COPY_ALLOWED = 2;

		// Token: 0x04002F6D RID: 12141
		private const int MOVEFILE_DELAY_UNTIL_REBOOT = 4;

		// Token: 0x04002F6E RID: 12142
		private const int MOVEFILE_WRITE_THROUGH = 8;
	}
}
