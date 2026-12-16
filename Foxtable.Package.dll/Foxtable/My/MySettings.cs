using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.My
{
	// Token: 0x02000545 RID: 1349
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "15.9.0.0")]
	[CompilerGenerated]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal sealed partial class MySettings : ApplicationSettingsBase
	{
		// Token: 0x17001544 RID: 5444
		// (get) Token: 0x0600594A RID: 22858 RVA: 0x00231B27 File Offset: 0x0022FD27
		// (set) Token: 0x0600594B RID: 22859 RVA: 0x00231B39 File Offset: 0x0022FD39
		[DebuggerNonUserCode]
		[UserScopedSetting]
		public DateTime LastDate
		{
			get
			{
				return Conversions.ToDate(this["LastDate"]);
			}
			set
			{
				this["LastDate"] = value;
			}
		}

		// Token: 0x17001545 RID: 5445
		// (get) Token: 0x0600594C RID: 22860 RVA: 0x00231B4C File Offset: 0x0022FD4C
		// (set) Token: 0x0600594D RID: 22861 RVA: 0x00231B5E File Offset: 0x0022FD5E
		[UserScopedSetting]
		[DebuggerNonUserCode]
		public int Count
		{
			get
			{
				return Conversions.ToInteger(this["Count"]);
			}
			set
			{
				this["Count"] = value;
			}
		}

		// Token: 0x17001546 RID: 5446
		// (get) Token: 0x0600594E RID: 22862 RVA: 0x00231B71 File Offset: 0x0022FD71
		// (set) Token: 0x0600594F RID: 22863 RVA: 0x00231B83 File Offset: 0x0022FD83
		[DebuggerNonUserCode]
		[UserScopedSetting]
		public DateTime LoadDate
		{
			get
			{
				return Conversions.ToDate(this["LoadDate"]);
			}
			set
			{
				this["LoadDate"] = value;
			}
		}

		// Token: 0x17001547 RID: 5447
		// (get) Token: 0x06005950 RID: 22864 RVA: 0x00231B96 File Offset: 0x0022FD96
		// (set) Token: 0x06005951 RID: 22865 RVA: 0x00231BA8 File Offset: 0x0022FDA8
		[UserScopedSetting]
		[DebuggerNonUserCode]
		public int LoadCount
		{
			get
			{
				return Conversions.ToInteger(this["LoadCount"]);
			}
			set
			{
				this["LoadCount"] = value;
			}
		}
	}
}
