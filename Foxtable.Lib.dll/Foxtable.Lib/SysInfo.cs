using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Foxtable.My;
using Foxtable.My.Resources;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000043 RID: 67
	[StandardModule]
	[ComVisible(true)]
	public sealed class SysInfo
	{
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00005E80 File Offset: 0x00004080
		public static string ComputerName
		{
			get
			{
				return MyProject.Computer.Name;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00005E8C File Offset: 0x0000408C
		public static string OSVersion
		{
			get
			{
				return MyProject.Computer.Info.OSVersion;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00005E9D File Offset: 0x0000409D
		public static string OSFullName
		{
			get
			{
				return MyProject.Computer.Info.OSFullName;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00005EAE File Offset: 0x000040AE
		public static string UserName
		{
			get
			{
				return SystemInformation.UserName;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00005EB5 File Offset: 0x000040B5
		public static ulong AvailablePhysicalMemory
		{
			get
			{
				return MyProject.Computer.Info.AvailablePhysicalMemory;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00005EC6 File Offset: 0x000040C6
		public static ulong TotalPhysicalMemory
		{
			get
			{
				return MyProject.Computer.Info.TotalPhysicalMemory;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00005ED8 File Offset: 0x000040D8
		public static long ScreenWidth
		{
			get
			{
				return (long)MyProject.Computer.Screen.Bounds.Width;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00005F00 File Offset: 0x00004100
		public static long ScreenHeight
		{
			get
			{
				return (long)MyProject.Computer.Screen.Bounds.Height;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00005F28 File Offset: 0x00004128
		public static long WorkingAreaWidth
		{
			get
			{
				return (long)MyProject.Computer.Screen.WorkingArea.Width;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00005F50 File Offset: 0x00004150
		public static long WorkingAreaHeight
		{
			get
			{
				return (long)MyProject.Computer.Screen.WorkingArea.Height;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00005F75 File Offset: 0x00004175
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string PublishFiles
		{
			get
			{
				return Resources.String1;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00005F7C File Offset: 0x0000417C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string ChineseScript
		{
			get
			{
				return Resources.String2;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00005F83 File Offset: 0x00004183
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string FormatCode
		{
			get
			{
				return Resources.String11;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00005F8A File Offset: 0x0000418A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string ConvertScript
		{
			get
			{
				return Resources.String3;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00005F91 File Offset: 0x00004191
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string ConnectName
		{
			get
			{
				return Resources.String8;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00005F98 File Offset: 0x00004198
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string ConnectType
		{
			get
			{
				return Resources.String9;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00005FA0 File Offset: 0x000041A0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string referFiles
		{
			get
			{
				string result;
				if (SysInfo.HasOuterDll)
				{
					result = "";
				}
				else
				{
					result = Resources.String5;
				}
				return result;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00005FC3 File Offset: 0x000041C3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string spaceNames
		{
			get
			{
				return Resources.String6;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00005FCA File Offset: 0x000041CA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string ImportsStrings
		{
			get
			{
				return Resources.String7;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00005FD4 File Offset: 0x000041D4
		public static float ScreenDpiX
		{
			get
			{
				float dpiX;
				if (dpiX == 0f)
				{
					dpiX = Graphics.FromHwnd(IntPtr.Zero).DpiX;
				}
				return dpiX;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00005FFC File Offset: 0x000041FC
		public static float ScreenDpiY
		{
			get
			{
				float dpiY;
				if (dpiY == 0f)
				{
					dpiY = Graphics.FromHwnd(IntPtr.Zero).DpiY;
				}
				return dpiY;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00006022 File Offset: 0x00004222
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string SourceString4
		{
			get
			{
				return Resources.String4;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00006029 File Offset: 0x00004229
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string SourceString10
		{
			get
			{
				return Resources.String10;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00006030 File Offset: 0x00004230
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string DataIdentify
		{
			get
			{
				return Resources.String12;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00006037 File Offset: 0x00004237
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static object FoxtableString
		{
			get
			{
				return Resources.String13;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000603E File Offset: 0x0000423E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string StringMembers
		{
			get
			{
				return Resources.StringMembers;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00006045 File Offset: 0x00004245
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string DateMembers
		{
			get
			{
				return Resources.DateMembers;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000604C File Offset: 0x0000424C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string dmstring
		{
			get
			{
				return Resources.dmstring;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00006054 File Offset: 0x00004254
		private static bool HasOuterDll
		{
			get
			{
				if (SysInfo._HasOuterDll == null)
				{
					bool? hasOuterDll = new bool?(SysInfo.isOutSource());
					if (SysInfo.skipCache)
					{
						return false;
					}
					SysInfo._HasOuterDll = hasOuterDll;
				}
				return SysInfo._HasOuterDll.Value;
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00006098 File Offset: 0x00004298
		public static bool isOutSource()
		{
			SysInfo.skipCache = false;
			StackTrace stackTrace = new StackTrace(true);
			Assembly entryAssembly = Assembly.GetEntryAssembly();
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			int num = stackTrace.FrameCount - 1;
			for (int i = 1; i <= num; i++)
			{
				MethodBase method = stackTrace.GetFrame(i).GetMethod();
				if (method != null)
				{
					object declaringType = method.DeclaringType;
					bool result;
					if (declaringType != null && Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(declaringType, null, "FullName", new object[0], null, null, null), "Foxtable.XLS.Book", true))
					{
						SysInfo.skipCache = true;
						result = false;
					}
					else
					{
						string name = method.Module.Name;
						if (method.Module.Assembly == executingAssembly || method.Module.Assembly == entryAssembly || (name.StartsWith("<") && name.EndsWith(">") && method.ReflectedType != null && Operators.CompareString(method.ReflectedType.FullName, "UserCode", true) == 0))
						{
							goto IL_171;
						}
						string left = name;
						if (Operators.CompareString(left, "mscorlib.dll", true) == 0 || Operators.CompareString(left, "System.Windows.Forms.dll", true) == 0 || Operators.CompareString(left, "C1.Win.C1Ribbon.4.dll", true) == 0 || Operators.CompareString(left, "C1.Win.4.dll", true) == 0 || Operators.CompareString(left, "C1.Win.C1Input.4.dll", true) == 0 || Operators.CompareString(left, "C1.Win.C1Command.4.dll", true) == 0 || Operators.CompareString(left, "System.dll", true) == 0 || Operators.CompareString(left, "Microsoft.VisualBasic.dll", true) == 0)
						{
							goto IL_171;
						}
						result = true;
					}
					return result;
				}
				IL_171:;
			}
			return false;
		}

		// Token: 0x040001A9 RID: 425
		private static bool? _HasOuterDll;

		// Token: 0x040001AA RID: 426
		private static bool skipCache = false;
	}
}
