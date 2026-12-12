using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using Common.Web;
using TechnoPro.Common.Core.AlternativeFormat.BookSearch;
using TechnoPro.Common.Core.Mappers.AlternativeFormat.BookSearch;
using TechnoPro.Common.Core.UserSettingsPermissions;
using TechnoPro.Common.DAO.AlternativeFormat;
using TechnoPro.Common.DAO.Impl.Adapters;
using TechnoPro.Common.DAO.Impl.AlternativeFormat;
using TechnoPro.Common.Graphics;
using TechnoPro.Common.ICore.AlternativeFormat;
using TechnoPro.Common.ICore.AlternativeFormat.BookSearch;
using TechnoPro.Common.ICore.UserSettingsPermissions;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.AlternativeFormat;
using TechnoPro.Common.Public.Entities.AlternativeFormat.BookSearch;
using TechnoPro.Common.Public.Entities.LookupCourses;
using TechnoPro.Common.Public.Entities.UserSettingsPermissions.OldUserSettings;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.Core.AlternativeFormat
{
	// Token: 0x02000158 RID: 344
	public class MediaContentManager : IMediaContentManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000F4B RID: 3915 RVA: 0x0000672B File Offset: 0x0000492B
		public MediaContentManager()
		{
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x00071E4D File Offset: 0x0007004D
		public MediaContentManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x00071E5F File Offset: 0x0007005F
		// (set) Token: 0x06000F4E RID: 3918 RVA: 0x00071E67 File Offset: 0x00070067
		public OperationContext OpContext { get; set; }

		// Token: 0x06000F4F RID: 3919 RVA: 0x00071E70 File Offset: 0x00070070
		public IList<MediaContent> GetMediaContentMatching(string searchText, int lucourseid = 0)
		{
			IOldUserSettingManager oldUserSettingManager = new OldUserSettingManager(this.OpContext);
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			return oldUserSettingManager.GetSettingValue_Bool(this.OpContext.WhoAmI, eSettingCode.SETTING_AlternateFormat_UserDefinedEquivalentCoursesFunction) ? mediaContentDAO.GetMediaContentMatchingUsingUserDefinedEquivalentCoursesAlt(searchText, lucourseid) : mediaContentDAO.GetMediaContentMatchingUsingEquivalentCoursesAlt(searchText, lucourseid);
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x00071ECC File Offset: 0x000700CC
		public async Task<IList<MediaContent>> GetMediaContentMatchingAsync(string searchText, int lucourseid = 0)
		{
			IOldUserSettingManager settingManager = new OldUserSettingManager(this.OpContext);
			IMediaContentDAO dao = ObjectFactory.Resolve<IMediaContentDAO>();
			dao.OpContext = this.OpContext;
			IList<MediaContent> list2;
			if (settingManager.GetSettingValue_Bool(this.OpContext.WhoAmI, eSettingCode.SETTING_AlternateFormat_UserDefinedEquivalentCoursesFunction))
			{
				IList<MediaContent> list = await dao.GetMediaContentMatchingUsingUserDefinedEquivalentCoursesAltAsync(searchText, lucourseid);
				list2 = list;
				list = null;
			}
			else
			{
				IList<MediaContent> list3 = await dao.GetMediaContentMatchingUsingEquivalentCoursesAltAsync(searchText, lucourseid);
				list2 = list3;
				list3 = null;
			}
			return list2;
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x00071F20 File Offset: 0x00070120
		public MediaContent LoadMediaContentById(Guid mediaContentId)
		{
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			return mediaContentDAO.LoadMediaContentById(mediaContentId);
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x00071F4C File Offset: 0x0007014C
		public MediaContent LoadMediaContentByIdentifier(MediaContentIdentifier identifier)
		{
			MediaContent mediaContent = null;
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			bool flag = identifier.MediaContentUniqueId != null;
			if (flag)
			{
				mediaContent = mediaContentDAO.LoadMediaContentById(identifier.MediaContentUniqueId.Value);
			}
			bool flag2 = mediaContent == null && !string.IsNullOrEmpty(identifier.ISBN);
			if (flag2)
			{
				mediaContent = mediaContentDAO.LoadMediaContentByISBN(identifier.ISBN);
			}
			bool flag3 = !string.IsNullOrEmpty(identifier.ExternalSourceProvider);
			if (flag3)
			{
				IBookSearchManager bookSearchManager = new BookSearchManager(this.OpContext);
				bool flag4 = mediaContent == null && !string.IsNullOrEmpty(identifier.ExternalId);
				if (flag4)
				{
					mediaContent = bookSearchManager.GetVolumeById(identifier.ExternalId, eBookSearchProviderType.All).ConvertToMediaContent();
				}
				bool flag5 = mediaContent == null && !string.IsNullOrEmpty(identifier.ISBN);
				if (flag5)
				{
					mediaContent = bookSearchManager.GetVolumeByISBN(identifier.ISBN, eBookSearchProviderType.All).ConvertToMediaContent();
				}
			}
			return mediaContent;
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x00072044 File Offset: 0x00070244
		public MediaContent LoadMediaContentByISBN(string isbn)
		{
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			return mediaContentDAO.LoadMediaContentByISBN(isbn);
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x00072070 File Offset: 0x00070270
		public IList<MediaContent> LoadMediaContentByTitle(string title)
		{
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			return mediaContentDAO.LoadMediaContentByTitle(title);
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x0007209C File Offset: 0x0007029C
		public IList<MediaContent> LoadMediaContentByCourse(int courseId)
		{
			IOldUserSettingManager oldUserSettingManager = new OldUserSettingManager(this.OpContext);
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			return oldUserSettingManager.GetSettingValue_Bool(this.OpContext.WhoAmI, eSettingCode.SETTING_AlternateFormat_UserDefinedEquivalentCoursesFunction) ? mediaContentDAO.LoadMediaContentByCourseUsingUserDefinedEquivalentCoursesAlt(courseId) : mediaContentDAO.LoadMediaContentByCourseUsingEquivalentCoursesAlt(courseId);
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x000720F8 File Offset: 0x000702F8
		public IList<MediaContent> LoadMediaContentByPublisher(int publisherId)
		{
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			return mediaContentDAO.LoadMediaContentByPublisher(publisherId);
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00072124 File Offset: 0x00070324
		public IList<MediaContent> LoadMediaContentByCategory(eMediaContentCategory mediaContentCategory)
		{
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			return mediaContentDAO.LoadMediaContentByCategory(mediaContentCategory);
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x00072150 File Offset: 0x00070350
		public MediaContentIdentifier CreateMediaContent(MediaContent mediaContent)
		{
			bool flag = mediaContent.Publisher != null && mediaContent.Publisher.PublisherId == 0 && !string.IsNullOrEmpty(mediaContent.Publisher.Name);
			if (flag)
			{
				IMediaPublisherManager mediaPublisherManager = new MediaPublisherManager(this.OpContext);
				MediaPublisher mediaPublisher = mediaPublisherManager.LoadPublisherByName(mediaContent.Publisher.Name);
				bool flag2 = mediaPublisher == null;
				if (flag2)
				{
					mediaContent.Publisher.PublisherId = mediaPublisherManager.CreatePublisher(mediaContent.Publisher);
				}
				else
				{
					mediaContent.Publisher = mediaPublisher;
				}
			}
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			MediaContentIdentifier id = mediaContentDAO.CreateMediaContent(mediaContent);
			bool flag3 = id != null && id.MediaContentUniqueId != null && !string.IsNullOrEmpty(mediaContent.ThumbnailImageUrl);
			if (flag3)
			{
				Task.Run(async delegate
				{
					Image image = await mediaContent.ThumbnailImageUrl.GetImageFromUrlAsync();
					Image img = image;
					image = null;
					if (img != null)
					{
						await this.SetMediaContentThumbnailAsync(id.MediaContentUniqueId.Value, img);
					}
				});
			}
			return id;
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x00072294 File Offset: 0x00070494
		public void UpdateMediaContent(MediaContent mediaContent)
		{
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			mediaContentDAO.UpdateMediaContent(mediaContent);
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x000722C0 File Offset: 0x000704C0
		public bool DeleteMediaContent(Guid mediaContentId)
		{
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			return mediaContentDAO.DeleteMediaContent(mediaContentId);
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x000722EC File Offset: 0x000704EC
		public IList<MediaContent> GetAllMediaContent()
		{
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			return mediaContentDAO.GetAllMediaContent();
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x00072318 File Offset: 0x00070518
		public MediaContentPerFormatInfo GetMediaContentPerFormatInfoById(int mediaContentPerFormat)
		{
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			return mediaContentDAO.GetMediaContentPerFormatInfoById(mediaContentPerFormat);
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x00072344 File Offset: 0x00070544
		public IList<MediaContentPerFormatInfo> LoadMediaContentPerFormatInfoByMediaContent(Guid mediaContentId)
		{
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			return mediaContentDAO.LoadMediaContentPerFormatInfoByMediaContent(mediaContentId);
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00072370 File Offset: 0x00070570
		public MediaContentPerFormatStatusInfo GetMediaContentPerFormatStatus(int mediaContentPerFormatId, int studentId, bool checkIfAlreadyExits = true)
		{
			IMediaJobManager mediaJobManager = new MediaJobManager(this.OpContext);
			IMediaContentFileManager mediaContentFileManager = new MediaContentFileManager(this.OpContext);
			if (checkIfAlreadyExits)
			{
				IStudentMediaRequestDAO studentMediaRequestDAO = new StudentMediaRequestDAO(this.OpContext);
				MediaContentRequestedInfo mediaContentRequestedInfo = studentMediaRequestDAO.LoadMediaContentRequestInfoByMediaContentPerFormatAndStudent(studentId, mediaContentPerFormatId);
				bool flag = mediaContentRequestedInfo != null;
				if (flag)
				{
					return new MediaContentPerFormatStatusInfo
					{
						MediaContentPerFormatId = mediaContentPerFormatId,
						Status = eMediaContentPerFormatStatus.Request_already_done_by_student,
						MediaContentFormat = mediaContentRequestedInfo.ContentDetailRequested.MediaContentFormat
					};
				}
			}
			int countActiveMediaJobByMediaContentPerFormatId = mediaJobManager.GetCountActiveMediaJobByMediaContentPerFormatId(mediaContentPerFormatId, studentId);
			int countAvailableAlternateFormatFiles = mediaContentFileManager.GetCountAvailableAlternateFormatFiles(mediaContentPerFormatId, studentId);
			MediaContentPerFormatInfo mediaContentPerFormatInfoById = this.GetMediaContentPerFormatInfoById(mediaContentPerFormatId);
			bool flag2 = countActiveMediaJobByMediaContentPerFormatId > 0;
			MediaContentPerFormatStatusInfo mediaContentPerFormatStatusInfo2;
			if (flag2)
			{
				bool flag3 = countAvailableAlternateFormatFiles > 0;
				if (flag3)
				{
					IList<MediaJob> activeMediaJobByMediaContentPerFormatId = mediaJobManager.GetActiveMediaJobByMediaContentPerFormatId(mediaContentPerFormatId, studentId);
					IList<CompletedMediaJob> completedMediaJobByMediaContentPerFormatId = mediaJobManager.GetCompletedMediaJobByMediaContentPerFormatId(mediaContentPerFormatId, studentId);
					MediaContentPerFormatStatusInfo mediaContentPerFormatStatusInfo = new MediaContentPerFormatStatusInfo();
					mediaContentPerFormatStatusInfo.Status = eMediaContentPerFormatStatus.Partially_completed;
					IList<int> list;
					if (activeMediaJobByMediaContentPerFormatId == null || activeMediaJobByMediaContentPerFormatId.Count <= 0)
					{
						list = null;
					}
					else
					{
						list = activeMediaJobByMediaContentPerFormatId.Select<MediaJob, int>((MediaJob j) => j.MediaJobId).ToList<int>();
					}
					mediaContentPerFormatStatusInfo.InProgressJobIds = list;
					IList<int> list2;
					if (completedMediaJobByMediaContentPerFormatId == null || completedMediaJobByMediaContentPerFormatId.Count <= 0)
					{
						list2 = null;
					}
					else
					{
						list2 = completedMediaJobByMediaContentPerFormatId.Select<CompletedMediaJob, int>((CompletedMediaJob j) => j.MediaJobId).ToList<int>();
					}
					mediaContentPerFormatStatusInfo.CompletedJobIds = list2;
					mediaContentPerFormatStatusInfo.MediaContentPerFormatId = mediaContentPerFormatId;
					mediaContentPerFormatStatusInfo.MediaContentFormat = mediaContentPerFormatInfoById.MediaContentFormat;
					mediaContentPerFormatStatusInfo2 = mediaContentPerFormatStatusInfo;
				}
				else
				{
					IList<MediaJob> activeMediaJobByMediaContentPerFormatId2 = mediaJobManager.GetActiveMediaJobByMediaContentPerFormatId(mediaContentPerFormatId, studentId);
					MediaContentPerFormatStatusInfo mediaContentPerFormatStatusInfo3 = new MediaContentPerFormatStatusInfo();
					mediaContentPerFormatStatusInfo3.Status = eMediaContentPerFormatStatus.Files_in_progress;
					IList<int> list3;
					if (activeMediaJobByMediaContentPerFormatId2 == null || activeMediaJobByMediaContentPerFormatId2.Count <= 0)
					{
						list3 = null;
					}
					else
					{
						list3 = activeMediaJobByMediaContentPerFormatId2.Select<MediaJob, int>((MediaJob j) => j.MediaJobId).ToList<int>();
					}
					mediaContentPerFormatStatusInfo3.InProgressJobIds = list3;
					mediaContentPerFormatStatusInfo3.MediaContentPerFormatId = mediaContentPerFormatId;
					mediaContentPerFormatStatusInfo3.MediaContentFormat = mediaContentPerFormatInfoById.MediaContentFormat;
					mediaContentPerFormatStatusInfo2 = mediaContentPerFormatStatusInfo3;
				}
			}
			else
			{
				bool flag4 = countAvailableAlternateFormatFiles > 0;
				if (flag4)
				{
					mediaContentPerFormatStatusInfo2 = new MediaContentPerFormatStatusInfo
					{
						Status = eMediaContentPerFormatStatus.Completed,
						MediaContentPerFormatId = mediaContentPerFormatId,
						MediaContentFormat = mediaContentPerFormatInfoById.MediaContentFormat
					};
				}
				else
				{
					mediaContentPerFormatStatusInfo2 = new MediaContentPerFormatStatusInfo
					{
						Status = eMediaContentPerFormatStatus.No_files_available,
						MediaContentPerFormatId = mediaContentPerFormatId,
						MediaContentFormat = mediaContentPerFormatInfoById.MediaContentFormat
					};
				}
			}
			return mediaContentPerFormatStatusInfo2;
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x000725C0 File Offset: 0x000707C0
		public MediaContentPerFormatStatusInfo GetMediaContentPerFormatStatus(Guid mediaContentId, MediaContentFormat mediaContentFormat, int studentId, bool checkIfAlreadyExits = true)
		{
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			return this.GetMediaContentPerFormatStatus(mediaContentDAO.GetMediaContentPerFormatId(mediaContentId, mediaContentFormat), studentId, checkIfAlreadyExits);
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x000725F8 File Offset: 0x000707F8
		public IList<MediaContentPerFormatStatusInfo> GetMediaContentPerFormatStatusList(Guid mediaContentId, int studentId)
		{
			List<MediaContentPerFormatStatusInfo> list = new List<MediaContentPerFormatStatusInfo>();
			IList<MediaContentPerFormatInfo> list2 = this.LoadMediaContentPerFormatInfoByMediaContent(mediaContentId);
			List<string> processedFormats = new List<string>();
			foreach (MediaContentPerFormatInfo mediaContentPerFormatInfo in list2)
			{
				processedFormats.Add(mediaContentPerFormatInfo.MediaContentFormat.ToString());
				MediaContentPerFormatStatusInfo mediaContentPerFormatStatus = this.GetMediaContentPerFormatStatus(mediaContentPerFormatInfo.MediaContentPerFormatId, studentId, true);
				bool flag = mediaContentPerFormatStatus != null && mediaContentPerFormatStatus.Status != eMediaContentPerFormatStatus.Request_already_done_by_student;
				if (flag)
				{
					list.Add(mediaContentPerFormatStatus);
				}
			}
			list.AddRange(from mediaContentFormat in Enum.GetNames(typeof(MediaContentFormat))
				where !processedFormats.Contains(mediaContentFormat)
				select new MediaContentPerFormatStatusInfo
				{
					MediaContentPerFormatId = 0,
					MediaContentFormat = (MediaContentFormat)Enum.Parse(typeof(MediaContentFormat), mediaContentFormat),
					Status = eMediaContentPerFormatStatus.No_files_available
				});
			return list;
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00072708 File Offset: 0x00070908
		public Image GetMediaContentThumbnail(MediaContentIdentifier identifier)
		{
			Image image = null;
			bool flag = identifier.MediaContentUniqueId != null && identifier.MediaContentUniqueId.Value != Guid.Empty;
			if (flag)
			{
				IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
				mediaContentDAO.OpContext = this.OpContext;
				image = mediaContentDAO.GetMediaContentThumbnail(identifier.MediaContentUniqueId.Value);
			}
			bool flag2 = image != null;
			Image image2;
			if (flag2)
			{
				image2 = image;
			}
			else
			{
				bool flag3 = string.IsNullOrEmpty(identifier.ExternalSourceProvider) || string.IsNullOrEmpty(identifier.ExternalId) || !Enum.IsDefined(typeof(eBookSearchProviderName), identifier.ExternalSourceProvider);
				if (flag3)
				{
					image2 = null;
				}
				else
				{
					IBookSearchManager bookSearchManager = new BookSearchManager(this.OpContext);
					EBookSearchResult volumeById = bookSearchManager.GetVolumeById(identifier.ExternalId, eBookSearchProviderType.All);
					image2 = ((volumeById != null && !string.IsNullOrEmpty(volumeById.ThumbnailUrl)) ? volumeById.ThumbnailUrl.GetImageFromUrl().ResizeImageKeepAspectRatio(MediaContentManager.THUMBNAIL_IMAGE_SIZE) : null);
				}
			}
			return image2;
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00072814 File Offset: 0x00070A14
		public byte[] GetMediaContentThumbnailBytes(MediaContentIdentifier identifier)
		{
			byte[] array = null;
			bool flag = identifier.MediaContentUniqueId != null && identifier.MediaContentUniqueId.Value != Guid.Empty;
			if (flag)
			{
				IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
				mediaContentDAO.OpContext = this.OpContext;
				array = mediaContentDAO.GetMediaContentThumbnailBytes(identifier.MediaContentUniqueId.Value);
			}
			bool flag2 = array != null;
			byte[] array2;
			if (flag2)
			{
				array2 = array;
			}
			else
			{
				bool flag3 = string.IsNullOrEmpty(identifier.ExternalSourceProvider) || string.IsNullOrEmpty(identifier.ExternalId) || !Enum.IsDefined(typeof(eBookSearchProviderName), identifier.ExternalSourceProvider);
				if (flag3)
				{
					array2 = null;
				}
				else
				{
					IBookSearchManager bookSearchManager = new BookSearchManager(this.OpContext);
					EBookSearchResult volumeById = bookSearchManager.GetVolumeById(identifier.ExternalId, eBookSearchProviderType.All);
					array2 = ((volumeById != null && !string.IsNullOrEmpty(volumeById.ThumbnailUrl)) ? volumeById.ThumbnailUrl.GetImageFromUrl().ResizeImageKeepAspectRatio(MediaContentManager.THUMBNAIL_IMAGE_SIZE).Serialize() : null);
				}
			}
			return array2;
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00072924 File Offset: 0x00070B24
		public async Task<byte[]> GetMediaContentThumbnailBytesAsync(MediaContentIdentifier identifier)
		{
			byte[] image = null;
			bool flag = identifier.MediaContentUniqueId != null && identifier.MediaContentUniqueId.Value != Guid.Empty;
			if (flag)
			{
				IMediaContentDAO dao = ObjectFactory.Resolve<IMediaContentDAO>();
				dao.OpContext = this.OpContext;
				byte[] array = await dao.GetMediaContentThumbnailBytesAsync(identifier.MediaContentUniqueId.Value);
				image = array;
				array = null;
				dao = null;
			}
			byte[] array2;
			if (image != null)
			{
				array2 = image;
			}
			else if (string.IsNullOrEmpty(identifier.ExternalSourceProvider) || string.IsNullOrEmpty(identifier.ExternalId) || !Enum.IsDefined(typeof(eBookSearchProviderName), identifier.ExternalSourceProvider))
			{
				array2 = null;
			}
			else
			{
				IBookSearchManager bookSearchManager = new BookSearchManager(this.OpContext);
				EBookSearchResult ebookSearchResult = await bookSearchManager.GetVolumeByIdAsync(identifier.ExternalId, eBookSearchProviderType.All);
				EBookSearchResult book = ebookSearchResult;
				ebookSearchResult = null;
				byte[] array3;
				if (book != null && !string.IsNullOrEmpty(book.ThumbnailUrl))
				{
					Image image2 = await book.ThumbnailUrl.GetImageFromUrlAsync();
					array3 = image2.ResizeImageKeepAspectRatio(MediaContentManager.THUMBNAIL_IMAGE_SIZE).Serialize();
					image2 = null;
				}
				else
				{
					array3 = null;
				}
				array2 = array3;
			}
			return array2;
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x00072970 File Offset: 0x00070B70
		public void SetMediaContentThumbnail(Guid mediaContentId, Image thumbnail)
		{
			Image image = null;
			bool flag = thumbnail != null;
			if (flag)
			{
				image = thumbnail.ResizeImageKeepAspectRatio(MediaContentManager.THUMBNAIL_IMAGE_SIZE);
			}
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			mediaContentDAO.SetMediaContentThumbnail(mediaContentId, image);
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x000729B0 File Offset: 0x00070BB0
		public async Task SetMediaContentThumbnailAsync(Guid mediaContentId, Image thumbnail)
		{
			Image img = null;
			bool flag = thumbnail != null;
			if (flag)
			{
				img = thumbnail.ResizeImageKeepAspectRatio(MediaContentManager.THUMBNAIL_IMAGE_SIZE);
			}
			IMediaContentDAO dao = ObjectFactory.Resolve<IMediaContentDAO>();
			dao.OpContext = this.OpContext;
			await dao.SetMediaContentThumbnailAsync(mediaContentId, img);
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x00072A04 File Offset: 0x00070C04
		public Image GetMediaContentCoverImage(MediaContentIdentifier identifier)
		{
			Image image = null;
			bool flag = identifier.MediaContentUniqueId != null && identifier.MediaContentUniqueId.Value != Guid.Empty;
			if (flag)
			{
				IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
				mediaContentDAO.OpContext = this.OpContext;
				image = mediaContentDAO.GetMediaContentCoverImage(identifier.MediaContentUniqueId.Value);
			}
			bool flag2 = image != null;
			Image image2;
			if (flag2)
			{
				image2 = image;
			}
			else
			{
				bool flag3 = string.IsNullOrEmpty(identifier.ExternalSourceProvider) || string.IsNullOrEmpty(identifier.ExternalId) || !Enum.IsDefined(typeof(eBookSearchProviderName), identifier.ExternalSourceProvider);
				if (flag3)
				{
					image2 = null;
				}
				else
				{
					IBookSearchManager bookSearchManager = new BookSearchManager(this.OpContext);
					EBookSearchResult volumeById = bookSearchManager.GetVolumeById(identifier.ExternalId, eBookSearchProviderType.All);
					image2 = ((volumeById != null && !string.IsNullOrEmpty(volumeById.CoverImageUrl)) ? volumeById.CoverImageUrl.GetImageFromUrl() : null);
				}
			}
			return image2;
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x00072B00 File Offset: 0x00070D00
		public byte[] GetMediaContentCoverImageBytes(MediaContentIdentifier identifier)
		{
			byte[] array = null;
			bool flag = identifier.MediaContentUniqueId != null && identifier.MediaContentUniqueId.Value != Guid.Empty;
			if (flag)
			{
				IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
				mediaContentDAO.OpContext = this.OpContext;
				array = mediaContentDAO.GetMediaContentCoverImageBytes(identifier.MediaContentUniqueId.Value);
			}
			bool flag2 = array != null;
			byte[] array2;
			if (flag2)
			{
				array2 = array;
			}
			else
			{
				bool flag3 = string.IsNullOrEmpty(identifier.ExternalSourceProvider) || string.IsNullOrEmpty(identifier.ExternalId) || !Enum.IsDefined(typeof(eBookSearchProviderName), identifier.ExternalSourceProvider);
				if (flag3)
				{
					array2 = null;
				}
				else
				{
					IBookSearchManager bookSearchManager = new BookSearchManager(this.OpContext);
					EBookSearchResult volumeById = bookSearchManager.GetVolumeById(identifier.ExternalId, eBookSearchProviderType.All);
					array2 = ((volumeById != null && !string.IsNullOrEmpty(volumeById.CoverImageUrl)) ? volumeById.CoverImageUrl.GetImageFromUrl().Serialize() : null);
				}
			}
			return array2;
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00072C04 File Offset: 0x00070E04
		public void SetMediaContentCover(Guid mediaContentId, Image cover)
		{
			Image image = ((cover != null) ? cover.ResizeImageKeepAspectRatio(MediaContentManager.THUMBNAIL_IMAGE_SIZE) : null);
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			mediaContentDAO.SetMediaContentCoverImage(mediaContentId, cover, image);
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x00072C44 File Offset: 0x00070E44
		public IList<LookupCourseBase> GetMediaContentCourses(Guid mediaContentId)
		{
			IMediaContentDAO mediaContentDAO = ObjectFactory.Resolve<IMediaContentDAO>();
			mediaContentDAO.OpContext = this.OpContext;
			return mediaContentDAO.GetMediaContentCourses(mediaContentId);
		}

		// Token: 0x040002C5 RID: 709
		public const int THUMBNAIL_IMAGE_WITDH = 100;

		// Token: 0x040002C6 RID: 710
		public const int THUMBNAIL_IMAGE_HEIGHT = 100;

		// Token: 0x040002C7 RID: 711
		public static readonly Size THUMBNAIL_IMAGE_SIZE = new Size(100, 100);
	}
}
