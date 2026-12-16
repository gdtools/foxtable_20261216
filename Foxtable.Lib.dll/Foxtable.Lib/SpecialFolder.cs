using System;

namespace Foxtable
{
	// Token: 0x02000041 RID: 65
	public class SpecialFolder
	{
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00005E43 File Offset: 0x00004043
		public static string DesktopDirectory
		{
			get
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00005E4C File Offset: 0x0000404C
		public static string MyDocuments
		{
			get
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.Personal);
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00005E54 File Offset: 0x00004054
		public static string MyMusic
		{
			get
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00005E5D File Offset: 0x0000405D
		public static string MyPictures
		{
			get
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00005E66 File Offset: 0x00004066
		public static string ProgramFiles
		{
			get
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00005E6F File Offset: 0x0000406F
		public static string System
		{
			get
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.System);
			}
		}
	}
}
