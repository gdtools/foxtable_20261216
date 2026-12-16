using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.My
{
	// Token: 0x02000558 RID: 1368
	[CompilerGenerated]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "15.9.0.0")]
	internal sealed partial class MySettings : ApplicationSettingsBase
	{
		// Token: 0x17001549 RID: 5449
		// (get) Token: 0x06005C30 RID: 23600 RVA: 0x002717E3 File Offset: 0x0026F9E3
		// (set) Token: 0x06005C31 RID: 23601 RVA: 0x002717F5 File Offset: 0x0026F9F5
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

		// Token: 0x1700154A RID: 5450
		// (get) Token: 0x06005C32 RID: 23602 RVA: 0x00271808 File Offset: 0x0026FA08
		// (set) Token: 0x06005C33 RID: 23603 RVA: 0x0027181A File Offset: 0x0026FA1A
		[DebuggerNonUserCode]
		[UserScopedSetting]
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

		// Token: 0x1700154B RID: 5451
		// (get) Token: 0x06005C34 RID: 23604 RVA: 0x0027182D File Offset: 0x0026FA2D
		// (set) Token: 0x06005C35 RID: 23605 RVA: 0x0027183F File Offset: 0x0026FA3F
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

		// Token: 0x1700154C RID: 5452
		// (get) Token: 0x06005C36 RID: 23606 RVA: 0x00271852 File Offset: 0x0026FA52
		// (set) Token: 0x06005C37 RID: 23607 RVA: 0x00271864 File Offset: 0x0026FA64
		[DebuggerNonUserCode]
		[UserScopedSetting]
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
