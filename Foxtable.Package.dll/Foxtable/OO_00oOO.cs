using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using ADODB;
using ADOX;
using C1.Win.C1Input;
using C1.Win.C1Themes;
using Foxtable.My;
using Foxtable.RibbonMenu;
using JRO;
using Microsoft.International.Converters.PinYinConverter;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;
using Microsoft.VisualBasic.MyServices;
using MSScriptControl;

namespace Foxtable
{
	// Token: 0x020004D1 RID: 1233
	[EditorBrowsable(EditorBrowsableState.Never)]
	[StandardModule]
	public sealed class OO_00oOO
	{
		// Token: 0x06004F34 RID: 20276
		[DllImport("wininet.dll")]
		private static extern bool InternetGetConnectedState(ref int A_0, int A_1);

		// Token: 0x06004F35 RID: 20277
		[DllImport("user32")]
		private static extern int EnumWindows(OO_00oOO.ooo A_0, int A_1);

		// Token: 0x06004F36 RID: 20278
		[DllImport("user32.dll")]
		internal static extern IntPtr SendMessage(IntPtr A_0, int A_1, int A_2, int A_3);

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06004F37 RID: 20279 RVA: 0x0020E744 File Offset: 0x0020C944
		// (remove) Token: 0x06004F38 RID: 20280 RVA: 0x0020E778 File Offset: 0x0020C978
		internal static event OO_00oOO.oo_O_0 CurrentTableChanged
		{
			[CompilerGenerated]
			add
			{
				OO_00oOO.oo_O_0 oo_O_ = OO_00oOO.OOo0oOoO.0.;
				OO_00oOO.oo_O_0 oo_O_2;
				do
				{
					oo_O_2 = oo_O_;
					OO_00oOO.oo_O_0 value2 = (OO_00oOO.oo_O_0)Delegate.Combine(oo_O_2, value);
					oo_O_ = Interlocked.CompareExchange<OO_00oOO.oo_O_0>(ref OO_00oOO.OOo0oOoO.0., value2, oo_O_2);
				}
				while (oo_O_ != oo_O_2);
			}
			[CompilerGenerated]
			remove
			{
				OO_00oOO.oo_O_0 oo_O_ = OO_00oOO.OOo0oOoO.0.;
				OO_00oOO.oo_O_0 oo_O_2;
				do
				{
					oo_O_2 = oo_O_;
					OO_00oOO.oo_O_0 value2 = (OO_00oOO.oo_O_0)Delegate.Remove(oo_O_2, value);
					oo_O_ = Interlocked.CompareExchange<OO_00oOO.oo_O_0>(ref OO_00oOO.OOo0oOoO.0., value2, oo_O_2);
				}
				while (oo_O_ != oo_O_2);
			}
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06004F39 RID: 20281 RVA: 0x0020E7AC File Offset: 0x0020C9AC
		// (remove) Token: 0x06004F3A RID: 20282 RVA: 0x0020E7E0 File Offset: 0x0020C9E0
		internal static event OO_00oOO.o0_oo_OO00_ MainTableChanged
		{
			[CompilerGenerated]
			add
			{
				OO_00oOO.o0_oo_OO00_ o0_oo_OO00_ = OO_00oOO.OOo0oOoO.0.;
				OO_00oOO.o0_oo_OO00_ o0_oo_OO00_2;
				do
				{
					o0_oo_OO00_2 = o0_oo_OO00_;
					OO_00oOO.o0_oo_OO00_ value2 = (OO_00oOO.o0_oo_OO00_)Delegate.Combine(o0_oo_OO00_2, value);
					o0_oo_OO00_ = Interlocked.CompareExchange<OO_00oOO.o0_oo_OO00_>(ref OO_00oOO.OOo0oOoO.0., value2, o0_oo_OO00_2);
				}
				while (o0_oo_OO00_ != o0_oo_OO00_2);
			}
			[CompilerGenerated]
			remove
			{
				OO_00oOO.o0_oo_OO00_ o0_oo_OO00_ = OO_00oOO.OOo0oOoO.0.;
				OO_00oOO.o0_oo_OO00_ o0_oo_OO00_2;
				do
				{
					o0_oo_OO00_2 = o0_oo_OO00_;
					OO_00oOO.o0_oo_OO00_ value2 = (OO_00oOO.o0_oo_OO00_)Delegate.Remove(o0_oo_OO00_2, value);
					o0_oo_OO00_ = Interlocked.CompareExchange<OO_00oOO.o0_oo_OO00_>(ref OO_00oOO.OOo0oOoO.0., value2, o0_oo_OO00_2);
				}
				while (o0_oo_OO00_ != o0_oo_OO00_2);
			}
		}

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x06004F3B RID: 20283 RVA: 0x0020E813 File Offset: 0x0020CA13
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static MRPTableCols MRP
		{
			get
			{
				return OO_00oOO.O0O.__00oO00.;
			}
		}

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x06004F3C RID: 20284 RVA: 0x0020E81A File Offset: 0x0020CA1A
		[o_00__("3388")]
		public static MRPTableCols MRPCols
		{
			get
			{
				return OO_00oOO.O0O.__00oO00.;
			}
		}

		// Token: 0x06004F3D RID: 20285
		[DllImport("Foxtable.IO.dll")]
		private static extern bool GetHardDiskId(StringBuilder A_0, int A_1);

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x06004F3E RID: 20286 RVA: 0x0020E821 File Offset: 0x0020CA21
		// (set) Token: 0x06004F3F RID: 20287 RVA: 0x0020E828 File Offset: 0x0020CA28
		[o_00__("0365")]
		public static DataTableCollection DataTables
		{
			get
			{
				return OO_00oOO.oO0OO__O.__O.;
			}
			internal set
			{
				OO_00oOO.oO0OO__O.__O. = value;
			}
		}

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x06004F40 RID: 20288 RVA: 0x0020E830 File Offset: 0x0020CA30
		[o_00__("2495")]
		public static List<object> OpenFileArgs
		{
			get
			{
				return OO_00oOO.O0O.__00oO00.;
			}
		}

		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x06004F41 RID: 20289 RVA: 0x0020E837 File Offset: 0x0020CA37
		// (set) Token: 0x06004F42 RID: 20290 RVA: 0x0020E83E File Offset: 0x0020CA3E
		[o_00__("0437")]
		public static TableCollection Tables
		{
			get
			{
				return OO_00oOO.OOo0oOoO.0.;
			}
			internal set
			{
				OO_00oOO.OOo0oOoO.0. = value;
			}
		}

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x06004F43 RID: 20291 RVA: 0x0020E846 File Offset: 0x0020CA46
		[o_00__("0703")]
		public static FormCollection Forms
		{
			get
			{
				return OO_00oOO.oO0OO__O.__O.;
			}
		}

		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x06004F44 RID: 20292 RVA: 0x0020E84D File Offset: 0x0020CA4D
		public static ReportCollection Reports
		{
			get
			{
				return OO_00oOO.oOO_.o_o0O.;
			}
		}

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x06004F45 RID: 20293 RVA: 0x0020E854 File Offset: 0x0020CA54
		[o_00__("1486")]
		public static UserFunctions Functions
		{
			get
			{
				return OO_00oOO.O0O.__00oO00.;
			}
		}

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x06004F46 RID: 20294 RVA: 0x0020E85B File Offset: 0x0020CA5B
		public static HardWare HardWareInfo
		{
			get
			{
				return OO_00oOO.O0O.__00oO00.;
			}
		}

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x06004F47 RID: 20295 RVA: 0x0020E862 File Offset: 0x0020CA62
		// (set) Token: 0x06004F48 RID: 20296 RVA: 0x0020E86C File Offset: 0x0020CA6C
		public static string ProjectFile
		{
			get
			{
				return OO_00oOO.O._O_000_oO_o_.;
			}
			internal set
			{
				OO_00oOO.O._O_000_oO_o_. = value;
				OO_00oOO.O.0_0_. = c.oo0o__o00O._.().FileSystem.GetParentPath(OO_00oOO.O._O_000_oO_o_.) + "\\";
				OO_00oOO.O_0._0. = c.oo0o__o00O._.().FileSystem.GetParentPath(OO_00oOO.O._O_000_oO_o_.) + "\\Attachments\\";
				if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) != 0)
				{
					int num = Main.O0.oOO00..OOOO_O00.__0.().TabPages.Count - 1;
					for (int i = 0; i <= num; i++)
					{
						if (Main.O0.oOO00..OOOO_O00.__0.().TabPages[i].Controls.Count == 1 && Main.O0.oOO00..OOOO_O00.__0.().TabPages[i].Controls[0] == Main.O0.oOO00..oO00_.O.())
						{
							Main.O0.oOO00..OOOO_O00.__0.().Close(Main.O0.oOO00..OOOO_O00.__0.().TabPages[i]);
							break;
						}
					}
					if (Main.O0.oOO00..oO00_.O.() != null)
					{
						Main.O0.oOO00..OOOo_O.o_.(null);
					}
				}
			}
		}

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x06004F49 RID: 20297 RVA: 0x0020E988 File Offset: 0x0020CB88
		[o_00__("1439")]
		public static string ApplicationPath
		{
			get
			{
				return c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + "\\";
			}
		}

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x06004F4A RID: 20298 RVA: 0x0020E9A8 File Offset: 0x0020CBA8
		[o_00__("1439")]
		public static string ProjectPath
		{
			get
			{
				return OO_00oOO.O.0_0_.;
			}
		}

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x06004F4B RID: 20299 RVA: 0x0020E9AF File Offset: 0x0020CBAF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string AttachPath
		{
			get
			{
				return OO_00oOO.O_0._0.;
			}
		}

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x06004F4C RID: 20300 RVA: 0x0020E9B8 File Offset: 0x0020CBB8
		// (set) Token: 0x06004F4D RID: 20301 RVA: 0x0020EA09 File Offset: 0x0020CC09
		[o_00__("0436")]
		public static Table CurrentTable
		{
			get
			{
				Table result;
				if (OO_00oOO.o.0oo__. != null && OO_00oOO.o.0oo__..Grid != null && !OO_00oOO.o.0oo__..Grid.IsDisposed && !OO_00oOO.o.0oo__..Grid.Disposing)
				{
					result = OO_00oOO.o.0oo__.;
				}
				else
				{
					result = OO_00oOO.MainTable;
				}
				return result;
			}
			internal set
			{
				if (value == null)
				{
					OO_00oOO.o.0oo__. = null;
					return;
				}
				if (value.foxGrid.CanFocus || !OO_00oOO.CurrentTable.foxGrid.CanFocus)
				{
					OO_00oOO.o.0oo__. = value;
				}
			}
		}

		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x06004F4E RID: 20302 RVA: 0x0020EA39 File Offset: 0x0020CC39
		// (set) Token: 0x06004F4F RID: 20303 RVA: 0x0020EA40 File Offset: 0x0020CC40
		[o_00__("0436")]
		public static Table MainTable
		{
			get
			{
				return OO_00oOO.O0O.__00oO00.;
			}
			set
			{
				if ((value == null || !value.IsRelation) && value != null && (OO_00oOO.O0O.__00oO00. != value || OO_00oOO.O0O.__00oO00. == null))
				{
					if (value == null)
					{
						OO_00oOO.O0O.__00oO00. = null;
						return;
					}
					if (value.TableType == TableTypeEnum.Normal && !value.IsCopy)
					{
						try
						{
							foreach (object obj in Main.O0.oOO00..oO00_.O.().TabPages)
							{
								ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)obj;
								if (ooOOoOoOo_O.O.o0ooo_0_oo_.() == value)
								{
									if (!ooOOoOoOo_O.TabVisible)
									{
										ooOOoOoOo_O.TabVisible = true;
									}
									if (Main.O0.oOO00..oO00_.O.().SelectedTab == ooOOoOoOo_O)
									{
										OO_00oOO.O0O.__00oO00. = value;
										OO_00oOO.o.0oo__. = value;
										break;
									}
									Main.O0.oOO00..oO00_.O.().SelectedTab = ooOOoOoOo_O;
									if (Main.O0.oOO00..oO00_.O.().SelectedTab != ooOOoOoOo_O)
									{
										break;
									}
									OO_00oOO.O0O.__00oO00. = value;
									OO_00oOO.o.0oo__. = value;
									if (value.foxGrid.FindForm() == Main.O0.oOO00.)
									{
										Main.O0.oOO00..ActiveControl = value.foxGrid;
										break;
									}
									break;
								}
							}
						}
						finally
						{
							IEnumerator enumerator;
							if (enumerator is IDisposable)
							{
								(enumerator as IDisposable).Dispose();
							}
						}
					}
				}
			}
		}

		// Token: 0x06004F50 RID: 20304 RVA: 0x0020EB78 File Offset: 0x0020CD78
		public static void RaiseSystemEvent(Table Table, params SystemEventTypeEnum[] EventType)
		{
			if (OO_00oOO.SystemReady)
			{
				int num = EventType.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					SystemEventTypeEnum systemEventTypeEnum = EventType[i];
					if (systemEventTypeEnum <= SystemEventTypeEnum.PositionChanged)
					{
						switch (systemEventTypeEnum)
						{
						case SystemEventTypeEnum.None:
						{
							OO_00oOO.o0_oo_OO00_ ooo0oOoO.0. = OO_00oOO.OOo0oOoO.0.;
							if (ooo0oOoO.0. != null)
							{
								ooo0oOoO.0.();
							}
							break;
						}
						case SystemEventTypeEnum.CurrentTableChanged:
						{
							OO_00oOO.oo_O_0 ooo0oOoO.0.2 = OO_00oOO.OOo0oOoO.0.;
							if (ooo0oOoO.0.2 != null)
							{
								ooo0oOoO.0.2();
							}
							break;
						}
						case (SystemEventTypeEnum)2:
						case (SystemEventTypeEnum)3:
							break;
						case SystemEventTypeEnum.CurrentChanged:
							if (Table != null)
							{
								Table.View.o_._OO0_o__.();
							}
							break;
						default:
							if (systemEventTypeEnum == SystemEventTypeEnum.PositionChanged)
							{
								if (Table != null)
								{
									Table.View.oo0O.oo_O0__O.();
								}
							}
							break;
						}
					}
					else if (systemEventTypeEnum != SystemEventTypeEnum.AfterSelRangeChange)
					{
						if (systemEventTypeEnum == SystemEventTypeEnum.AfterSelChange)
						{
							if (Table != null)
							{
								Table.foxGrid.O_oo_0O0_O0._o.();
							}
						}
					}
					else if (Table != null)
					{
						Table.foxGrid.oO0_.O.();
					}
				}
			}
		}

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x06004F51 RID: 20305 RVA: 0x0020EC3E File Offset: 0x0020CE3E
		[o_00__("1942")]
		public static DataRelationCollection Relations
		{
			get
			{
				return OO_00oOO.oOO_.o_o0O.;
			}
		}

		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x06004F52 RID: 20306 RVA: 0x0020EC45 File Offset: 0x0020CE45
		[o_00__("1944")]
		public static ConnectionCollection Connections
		{
			get
			{
				return OO_00oOO.oO0OO__O.__O.;
			}
		}

		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x06004F53 RID: 20307 RVA: 0x0020EC4C File Offset: 0x0020CE4C
		[o_00__("1963")]
		public static FileSystemWatcher FileWatcher
		{
			get
			{
				return OO_00oOO.oO0OO__O.__O.;
			}
		}

		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x06004F54 RID: 20308 RVA: 0x0020EC53 File Offset: 0x0020CE53
		[o_00__("1968")]
		public static MyPortCollections Ports
		{
			get
			{
				return OO_00oOO.O0O.__00oO00.;
			}
		}

		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x06004F55 RID: 20309 RVA: 0x0020EC5A File Offset: 0x0020CE5A
		[o_00__("1324")]
		public static ContextMenuCollection ContextMenus
		{
			get
			{
				if (OO_00oOO.oO0OO__O.__O. == null)
				{
					OO_00oOO.oO0OO__O.__O. = new ContextMenuCollection(O00O0_oo_.Ooo_Oo.O0ooO.());
				}
				return OO_00oOO.oO0OO__O.__O.;
			}
		}

		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x06004F56 RID: 20310 RVA: 0x0020EC77 File Offset: 0x0020CE77
		[o_00__("2483")]
		public static RibbonTabCollection RibbonTabs
		{
			get
			{
				if (OO_00oOO.oOO_.o_o0O. == null)
				{
					OO_00oOO.oOO_.o_o0O. = new RibbonTabCollection(Main.O0.oOO00..oOo_Oo.0Oooo.().Tabs);
				}
				return OO_00oOO.oOO_.o_o0O.;
			}
		}

		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x06004F57 RID: 20311 RVA: 0x0020EC9E File Offset: 0x0020CE9E
		[o_00__("3088")]
		public static RibbonTabGroupCollection RibbonTabGroups
		{
			get
			{
				if (OO_00oOO.oOO_.o_o0O. == null)
				{
					OO_00oOO.oOO_.o_o0O. = new RibbonTabGroupCollection(Main.O0.oOO00..oOo_Oo.0Oooo.().ContextualTabGroups);
				}
				return OO_00oOO.oOO_.o_o0O.;
			}
		}

		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x06004F58 RID: 20312 RVA: 0x0020ECC5 File Offset: 0x0020CEC5
		[o_00__("1091")]
		public static ApplicationMenu ApplicationMenu
		{
			get
			{
				return new ApplicationMenu(Main.O0.oOO00..oOo_Oo.0Oooo.().ApplicationMenu);
			}
		}

		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x06004F59 RID: 20313 RVA: 0x0020ECDB File Offset: 0x0020CEDB
		[o_00__("1094")]
		public static Qat QAT
		{
			get
			{
				return new Qat(Main.O0.oOO00..oOo_Oo.0Oooo.().Qat);
			}
		}

		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x06004F5A RID: 20314 RVA: 0x0020ECF1 File Offset: 0x0020CEF1
		[o_00__("1097")]
		public static ConfigBar ConfigBar
		{
			get
			{
				return new ConfigBar(Main.O0.oOO00..oOo_Oo.0Oooo.().ConfigToolBar);
			}
		}

		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x06004F5B RID: 20315 RVA: 0x0020ED07 File Offset: 0x0020CF07
		[o_00__("3086")]
		public static TopToolBar TopToolBar
		{
			get
			{
				return new TopToolBar(Main.O0.oOO00..oOo_Oo.0Oooo.().TopToolBar);
			}
		}

		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x06004F5C RID: 20316 RVA: 0x0020ED1D File Offset: 0x0020CF1D
		[o_00__("3087")]
		public static BottomToolBar BottomToolBar
		{
			get
			{
				return new BottomToolBar(Main.O0.oOO00..oOo_Oo.0Oooo.().BottomToolBar);
			}
		}

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x06004F5D RID: 20317 RVA: 0x0020ED33 File Offset: 0x0020CF33
		// (set) Token: 0x06004F5E RID: 20318 RVA: 0x0020ED3A File Offset: 0x0020CF3A
		[o_00__("0609")]
		public static UserInfo User
		{
			get
			{
				return OO_00oOO.OOo0oOoO.0.;
			}
			internal set
			{
				if (!OO_00oOO.isUserColdeRunning())
				{
					OO_00oOO.OOo0oOoO.0. = value;
				}
			}
		}

		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x06004F5F RID: 20319 RVA: 0x0020ED49 File Offset: 0x0020CF49
		[o_00__("0356")]
		public static System.Windows.Forms.Keys ModifierKey
		{
			get
			{
				return Control.ModifierKeys;
			}
		}

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x06004F60 RID: 20320 RVA: 0x0020ED50 File Offset: 0x0020CF50
		[o_00__("0355")]
		public static MouseButtons MouseButton
		{
			get
			{
				return Control.MouseButtons;
			}
		}

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x06004F61 RID: 20321 RVA: 0x0020ED57 File Offset: 0x0020CF57
		[o_00__("0658")]
		public static TimerCollection MyTimers
		{
			get
			{
				return OO_00oOO.OOo0oOoO.0.;
			}
		}

		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x06004F62 RID: 20322 RVA: 0x0020ED5E File Offset: 0x0020CF5E
		[o_00__("0325")]
		public static VarsCollection Vars
		{
			get
			{
				return OO_00oOO.OOo0oOoO.0.;
			}
		}

		// Token: 0x06004F63 RID: 20323 RVA: 0x0020ED68 File Offset: 0x0020CF68
		public static Image GetImage(string ImageFile)
		{
			Image image = null;
			Image result;
			if (Operators.CompareString(ImageFile, "", true) == 0)
			{
				result = null;
			}
			else
			{
				ImageFile = ImageFile.ToLower();
				try
				{
					if (string.IsNullOrEmpty(Path.GetPathRoot(ImageFile)))
					{
						if (OO_00oOO.FileSys.FileExists(O00O0_oo_.Oo.O_. + ImageFile))
						{
							ImageFile = O00O0_oo_.Oo.O_. + ImageFile;
						}
						else
						{
							ImageFile = O0_0_O__.oo_0._0.(ImageFile);
							if (!File.Exists(ImageFile))
							{
								ImageFile = c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + "\\images\\" + c.oo0o__o00O._.().FileSystem.GetName(ImageFile);
							}
						}
					}
					if (!File.Exists(ImageFile))
					{
						return null;
					}
					if (Operators.CompareString(Path.GetExtension(ImageFile).ToUpper(), ".ICO", true) == 0)
					{
						byte[] buffer = OO_00oOO.FileSys.ReadAllBytes(ImageFile);
						image = new Icon(new MemoryStream(buffer)).ToBitmap();
					}
					else
					{
						byte[] buffer2 = OO_00oOO.FileSys.ReadAllBytes(ImageFile);
						image = Image.FromStream(new MemoryStream(buffer2));
					}
				}
				catch (Exception ex)
				{
				}
				result = image;
			}
			return result;
		}

		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x06004F64 RID: 20324 RVA: 0x0020EE88 File Offset: 0x0020D088
		public static DataView BindTables
		{
			get
			{
				return OO_00oOO.Tables[A_0].View.oo_Oo_Oo._oo.();
			}
		}

		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x06004F65 RID: 20325 RVA: 0x0020EE9F File Offset: 0x0020D09F
		[o_00__("0330")]
		public static Audio Audio
		{
			get
			{
				return c.oo0o__o00O._.().Audio;
			}
		}

		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x06004F66 RID: 20326 RVA: 0x0020EEAB File Offset: 0x0020D0AB
		[o_00__("0331")]
		public static FileSystemProxy FileSys
		{
			get
			{
				return c.oo0o__o00O._.().FileSystem;
			}
		}

		// Token: 0x06004F67 RID: 20327 RVA: 0x0020EEB8 File Offset: 0x0020D0B8
		[o_00__("0675")]
		public static double InTax(double x)
		{
			double[] array = new double[]
			{
				80000.0,
				55000.0,
				35000.0,
				25000.0,
				12000.0,
				3000.0,
				0.0
			};
			double[] array2 = new double[]
			{
				0.45,
				0.35,
				0.3,
				0.25,
				0.2,
				0.1,
				0.03
			};
			int num = array.Length - 1;
			double num3;
			for (int i = 0; i <= num; i++)
			{
				double num2 = x - array[i];
				if (num2 > 0.0)
				{
					num3 += num2 * array2[i];
					x -= num2;
				}
				if (x < 0.0)
				{
					break;
				}
			}
			return Math.Round(num3, 2, MidpointRounding.AwayFromZero);
		}

		// Token: 0x170011DB RID: 4571
		// (get) Token: 0x06004F68 RID: 20328 RVA: 0x0020EF38 File Offset: 0x0020D138
		private static string IIFCode
		{
			get
			{
				if (Operators.CompareString(OO_00oOO.O.O0O_o_o_o0., "", true) == 0)
				{
					OO_00oOO.O.O0O_o_o_o0. = "Function IIF(expression, true_value, false_value)\r\n";
					OO_00oOO.O.O0O_o_o_o0. += "IIF = false_value\r\n";
					OO_00oOO.O.O0O_o_o_o0. += "If expression Then IIF = true_value\r\n";
					OO_00oOO.O.O0O_o_o_o0. += "End Function";
				}
				return OO_00oOO.O.O0O_o_o_o0.;
			}
		}

		// Token: 0x06004F69 RID: 20329 RVA: 0x0020EFA4 File Offset: 0x0020D1A4
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			string text = "<>()+-*/,&\\=[]";
			string text2 = "＜＞（）＋－＊／，＆\\＝［］";
			int num = text.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				A_0 = A_0.Replace(text2[i], text[i]);
			}
			return A_0;
		}

		// Token: 0x06004F6A RID: 20330 RVA: 0x0020EFEC File Offset: 0x0020D1EC
		internal static object <<EMPTY_NAME>>(string A_0, DataRow A_1, bool A_2, bool A_3, bool A_4)
		{
			if (OO_00oOO.a == null)
			{
				Interlocked.CompareExchange<StaticLocalInitFlag>(ref OO_00oOO.a, new StaticLocalInitFlag(), null);
			}
			bool flag = false;
			try
			{
				Monitor.Enter(OO_00oOO.a, ref flag);
				if (OO_00oOO.a.State == 0)
				{
					OO_00oOO.a.State = 2;
					OO_00oOO.a = null;
				}
				else if (OO_00oOO.a.State == 2)
				{
					throw new IncompleteInitialization();
				}
			}
			finally
			{
				OO_00oOO.a.State = 1;
				if (flag)
				{
					Monitor.Exit(OO_00oOO.a);
				}
			}
			A_0 = OO_00oOO.O0_o.ooO_oO_O.(A_0);
			if (OO_00oOO.a == null)
			{
				OO_00oOO.a = new ScriptControlClass();
				OO_00oOO.a.Language = "VBScript";
				OO_00oOO.a = new Dictionary<string, string>();
			}
			OO_00oOO.a.Reset();
			OO_00oOO.a.Clear();
			OO_00oOO.a.AddCode(string.Concat(new string[]
			{
				OO_00oOO.IIFCode,
				"\r\n",
				SysInfo.ChineseScript,
				"\r\n",
				SysInfo.FormatCode
			}));
			DataRow dataRow;
			DataTable dataTable;
			if (A_1 != null)
			{
				dataRow = A_1.BaseRow;
				dataTable = dataRow.Table;
			}
			else
			{
				dataRow = null;
				dataTable = null;
			}
			int num;
			for (int i = A_0.IndexOf("["); i >= 0; i = A_0.IndexOf("[", num + 1))
			{
				num = A_0.IndexOf("]", i + 1);
				string text = A_0.Substring(i + 1, num - i - 1);
				if (A_1 != null && dataTable.Columns.Contains(text) && !OO_00oOO.a.ContainsValue(text))
				{
					OO_00oOO.a.Add("a" + Conversions.ToString(OO_00oOO.a.Count), text);
					if (!dataRow.IsNull(text))
					{
						if (dataTable.Columns[text].DataType == typeof(string))
						{
							OO_00oOO.a.ExecuteStatement(string.Concat(new string[]
							{
								"a",
								Conversions.ToString(OO_00oOO.a.Count - 1),
								" = \"",
								dataRow[text].ToString().Replace("\r\n", "").Replace("\"", "\"\""),
								"\""
							}));
						}
						else if (dataTable.Columns[text].DataType == typeof(DateTime))
						{
							OO_00oOO.a.ExecuteStatement(string.Concat(new string[]
							{
								"a",
								Conversions.ToString(OO_00oOO.a.Count - 1),
								" = #",
								dataRow[text].ToString(),
								"#"
							}));
						}
						else
						{
							OO_00oOO.a.ExecuteStatement("a" + Conversions.ToString(OO_00oOO.a.Count - 1) + " = " + dataRow[text].ToString());
						}
					}
				}
				else if (text.StartsWith("@"))
				{
					if (text.IndexOf(",") < 0)
					{
						continue;
					}
					text = text.Substring(1);
					string[] array = text.Split(new char[]
					{
						','
					});
					string text2 = array[0].Trim();
					string text3 = array[1].Trim();
					int num2 = -1;
					DataRow dataRow2 = null;
					if (array.Length == 3 && !int.TryParse(array[2], out num2))
					{
						num2 = -1;
					}
					if (OO_00oOO.Tables.get_Contains(text2) && OO_00oOO.Tables[text2].Cols.Contains(text3))
					{
						OO_00oOO.a.Add("a" + Conversions.ToString(OO_00oOO.a.Count), "@" + text);
						if (num2 == -1)
						{
							if (OO_00oOO.Tables[text2].Current != null)
							{
								dataRow2 = OO_00oOO.Tables[text2].Current.BaseDataRow;
							}
						}
						else
						{
							if (array[2].StartsWith("+"))
							{
								num2 = OO_00oOO.Tables[text2].Position + num2;
							}
							if (num2 >= 0 && num2 < OO_00oOO.Tables[text2].Rows.Count)
							{
								dataRow2 = OO_00oOO.Tables[text2].Rows[num2].BaseDataRow;
							}
						}
						if (dataRow2 != null && !dataRow2.IsNull(text3))
						{
							if (dataRow2.Table.Columns[text3].DataType == typeof(string))
							{
								OO_00oOO.a.ExecuteStatement(string.Concat(new string[]
								{
									"a",
									Conversions.ToString(OO_00oOO.a.Count - 1),
									" = \"",
									dataRow2[text3].ToString(),
									"\""
								}));
							}
							else if (dataRow2.Table.Columns[text3].DataType == typeof(DateTime))
							{
								OO_00oOO.a.ExecuteStatement(string.Concat(new string[]
								{
									"a",
									Conversions.ToString(OO_00oOO.a.Count - 1),
									" = #",
									dataRow2[text3].ToString(),
									"#"
								}));
							}
							else
							{
								OO_00oOO.a.ExecuteStatement("a" + Conversions.ToString(OO_00oOO.a.Count - 1) + " = " + dataRow2[text3].ToString());
							}
						}
					}
				}
				else if (text.StartsWith("!"))
				{
					text = text.Substring(1);
					if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
					{
						OO_00oOO.a.Add("a" + Conversions.ToString(OO_00oOO.a.Count), "!" + text);
						if (OO_00oOO.Vars[text] != null)
						{
							if (OO_00oOO.Vars.VariableTable.Columns[text].DataType == typeof(string))
							{
								OO_00oOO.a.ExecuteStatement(string.Concat(new string[]
								{
									"a",
									Conversions.ToString(OO_00oOO.a.Count - 1),
									" = \"",
									OO_00oOO.Vars[text].ToString(),
									"\""
								}));
							}
							else if (OO_00oOO.Vars.VariableTable.Columns[text].DataType == typeof(DateTime))
							{
								OO_00oOO.a.ExecuteStatement(string.Concat(new string[]
								{
									"a",
									Conversions.ToString(OO_00oOO.a.Count - 1),
									" = #",
									OO_00oOO.Vars[text].ToString(),
									"#"
								}));
							}
							else
							{
								OO_00oOO.a.ExecuteStatement("a" + Conversions.ToString(OO_00oOO.a.Count - 1) + " = " + OO_00oOO.Vars[text].ToString());
							}
						}
					}
				}
				else if (A_1 != null && text.IndexOf(",") > 0)
				{
					string[] array2 = text.Split(new char[]
					{
						','
					});
					string text4 = array2[1].Trim();
					string[] array3 = array2[0].Split(new char[]
					{
						'.'
					});
					DataRow dataRow3 = dataRow;
					int num3 = array3.Length - 1;
					bool flag2;
					for (int j = 0; j <= num3; j++)
					{
						string right = array3[j].Trim();
						flag2 = false;
						try
						{
							foreach (object obj in O00O0_oo_.o0._OO.().Relations)
							{
								DataRelation dataRelation = (DataRelation)obj;
								if (Operators.CompareString(dataRelation.ParentTable.TableName, right, true) == 0 && Operators.CompareString(dataRelation.ChildTable.TableName, dataRow3.Table.TableName, true) == 0)
								{
									flag2 = true;
									dataRow3 = dataRow3.GetParentRow(dataRelation.RelationName);
									if (dataRow3 == null)
									{
										break;
									}
								}
							}
						}
						finally
						{
							IEnumerator enumerator;
							if (enumerator is IDisposable)
							{
								(enumerator as IDisposable).Dispose();
							}
						}
						if (!flag2)
						{
							break;
						}
					}
					if (flag2 && dataRow3 != null && dataRow3 != dataRow && dataRow3.Table.Columns.Contains(text4))
					{
						OO_00oOO.a.Add("a" + Conversions.ToString(OO_00oOO.a.Count), text);
						if (!dataRow3.IsNull(text4))
						{
							if (dataRow3.Table.Columns[text4].DataType == typeof(string))
							{
								OO_00oOO.a.ExecuteStatement(string.Concat(new string[]
								{
									"a",
									Conversions.ToString(OO_00oOO.a.Count - 1),
									" = \"",
									dataRow3[text4].ToString(),
									"\""
								}));
							}
							else if (dataTable.Columns[text4].DataType == typeof(DateTime))
							{
								OO_00oOO.a.ExecuteStatement(string.Concat(new string[]
								{
									"a",
									Conversions.ToString(OO_00oOO.a.Count - 1),
									" = #",
									dataRow3[text4].ToString(),
									"#"
								}));
							}
							else
							{
								OO_00oOO.a.ExecuteStatement("a" + Conversions.ToString(OO_00oOO.a.Count - 1) + " = " + dataRow3[text4].ToString());
							}
						}
					}
				}
			}
			try
			{
				foreach (string text5 in OO_00oOO.a.Keys)
				{
					A_0 = A_0.Replace("[" + OO_00oOO.a[text5] + "]", text5);
				}
			}
			finally
			{
				Dictionary<string, string>.KeyCollection.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			object result;
			try
			{
				object objectValue;
				if (A_2)
				{
					A_0 = "Function Eval() \r\n" + A_0 + "\r\nEnd  Function";
					OO_00oOO.a.AddCode(A_0);
					IScriptControl scriptControl = OO_00oOO.a;
					string procedureName = "Eval";
					object[] array4 = new object[0];
					objectValue = RuntimeHelpers.GetObjectValue(scriptControl.Run(procedureName, ref array4));
				}
				else
				{
					objectValue = RuntimeHelpers.GetObjectValue(OO_00oOO.a.Eval(A_0));
				}
				if (A_3)
				{
					result = true;
				}
				else
				{
					result = objectValue;
				}
			}
			catch (Exception a_)
			{
				if (A_3)
				{
					result = false;
				}
				else
				{
					if (!A_4)
					{
						O0_0_O__.o0OOo__._o.(a_, "Eval函数计算错误，表达式为：" + A_0);
					}
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06004F6B RID: 20331 RVA: 0x0020FB18 File Offset: 0x0020DD18
		[o_00__("1277")]
		public static object Eval(string Expr, Row Row)
		{
			return OO_00oOO.o__.OO0o.(Expr, Row.DataRow, false, false, false);
		}

		// Token: 0x06004F6C RID: 20332 RVA: 0x0020FB29 File Offset: 0x0020DD29
		[o_00__("1277")]
		public static object Eval(string Expr, DataRow DataRow)
		{
			return OO_00oOO.o__.OO0o.(Expr, DataRow, false, false, false);
		}

		// Token: 0x06004F6D RID: 20333 RVA: 0x0020FB35 File Offset: 0x0020DD35
		[o_00__("1277")]
		public static object Eval(string Expr)
		{
			return OO_00oOO.o__.OO0o.(Expr, null, false, false, false);
		}

		// Token: 0x06004F6E RID: 20334 RVA: 0x0020FB41 File Offset: 0x0020DD41
		[o_00__("1277")]
		public static object Eval2(string Expr, Row Row)
		{
			return OO_00oOO.o__.OO0o.(Expr, Row.DataRow, false, false, true);
		}

		// Token: 0x06004F6F RID: 20335 RVA: 0x0020FB52 File Offset: 0x0020DD52
		[o_00__("1277")]
		public static object Eval2(string Expr, DataRow DataRow)
		{
			return OO_00oOO.o__.OO0o.(Expr, DataRow, false, false, true);
		}

		// Token: 0x06004F70 RID: 20336 RVA: 0x0020FB5E File Offset: 0x0020DD5E
		[o_00__("1277")]
		public static object Eval2(string Expr)
		{
			return OO_00oOO.o__.OO0o.(Expr, null, false, false, true);
		}

		// Token: 0x06004F71 RID: 20337 RVA: 0x0020FB6A File Offset: 0x0020DD6A
		[o_00__("1277")]
		public static object TryEval(string Expr, Row Row)
		{
			return OO_00oOO.o__.OO0o.(Expr, Row.DataRow, false, true, false);
		}

		// Token: 0x06004F72 RID: 20338 RVA: 0x0020FB7B File Offset: 0x0020DD7B
		[o_00__("1277")]
		public static object TryEval(string Expr, DataRow DataRow)
		{
			return OO_00oOO.o__.OO0o.(Expr, DataRow, false, true, false);
		}

		// Token: 0x06004F73 RID: 20339 RVA: 0x0020FB87 File Offset: 0x0020DD87
		[o_00__("1277")]
		public static object TryEval(string Expr)
		{
			return OO_00oOO.o__.OO0o.(Expr, null, false, true, false);
		}

		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x06004F74 RID: 20340 RVA: 0x0020FB94 File Offset: 0x0020DD94
		// (set) Token: 0x06004F75 RID: 20341 RVA: 0x0020FBA2 File Offset: 0x0020DDA2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static VisualStyleEnum VisualStyle
		{
			get
			{
				VisualStyleEnum result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x06004F76 RID: 20342 RVA: 0x0020FBA4 File Offset: 0x0020DDA4
		[o_00__("2293")]
		public static void ShowHelpWindow()
		{
			if (OO_00oOO.OO.OoO0O0. == null)
			{
				Interlocked.CompareExchange<StaticLocalInitFlag>(ref OO_00oOO.OO.OoO0O0., new StaticLocalInitFlag(), null);
			}
			bool flag = false;
			try
			{
				Monitor.Enter(OO_00oOO.OO.OoO0O0., ref flag);
				if (OO_00oOO.OO.OoO0O0..State == 0)
				{
					OO_00oOO.OO.OoO0O0..State = 2;
					OO_00oOO.Oo0_oO.O. = "";
				}
				else if (OO_00oOO.OO.OoO0O0..State == 2)
				{
					throw new IncompleteInitialization();
				}
			}
			finally
			{
				OO_00oOO.OO.OoO0O0..State = 1;
				if (flag)
				{
					Monitor.Exit(OO_00oOO.OO.OoO0O0.);
				}
			}
			if (OO_00oOO.O0OO.0__0Oo. == null)
			{
				Interlocked.CompareExchange<StaticLocalInitFlag>(ref OO_00oOO.O0OO.0__0Oo., new StaticLocalInitFlag(), null);
			}
			bool flag2 = false;
			try
			{
				Monitor.Enter(OO_00oOO.O0OO.0__0Oo., ref flag2);
				if (OO_00oOO.O0OO.0__0Oo..State == 0)
				{
					OO_00oOO.O0OO.0__0Oo..State = 2;
					OO_00oOO.o__oooO.O. = "";
				}
				else if (OO_00oOO.O0OO.0__0Oo..State == 2)
				{
					throw new IncompleteInitialization();
				}
			}
			finally
			{
				OO_00oOO.O0OO.0__0Oo..State = 1;
				if (flag2)
				{
					Monitor.Exit(OO_00oOO.O0OO.0__0Oo.);
				}
			}
			if (OO_00oOO.ooO0_.0o. == null)
			{
				Interlocked.CompareExchange<StaticLocalInitFlag>(ref OO_00oOO.ooO0_.0o., new StaticLocalInitFlag(), null);
			}
			bool flag3 = false;
			try
			{
				Monitor.Enter(OO_00oOO.ooO0_.0o., ref flag3);
				if (OO_00oOO.ooO0_.0o..State == 0)
				{
					OO_00oOO.ooO0_.0o..State = 2;
					OO_00oOO.oO_00.O0_o__00. = new Process();
				}
				else if (OO_00oOO.ooO0_.0o..State == 2)
				{
					throw new IncompleteInitialization();
				}
			}
			finally
			{
				OO_00oOO.ooO0_.0o..State = 1;
				if (flag3)
				{
					Monitor.Exit(OO_00oOO.ooO0_.0o.);
				}
			}
			if (OO_00oOO.FileSys.FileExists(OO_00oOO.ProjectPath + Path.GetFileNameWithoutExtension(OO_00oOO.ProjectFile) + ".chm"))
			{
				OO_00oOO.Oo0_oO.O. = OO_00oOO.ProjectPath + Path.GetFileNameWithoutExtension(OO_00oOO.ProjectFile) + ".chm";
			}
			else
			{
				if (!OO_00oOO.FileSys.FileExists(Main.O0.oOO00.))
				{
					return;
				}
				OO_00oOO.Oo0_oO.O. = Main.O0.oOO00.;
			}
			if (Operators.CompareString(OO_00oOO.Oo0_oO.O., OO_00oOO.o__oooO.O., true) == 0 && Operators.CompareString(OO_00oOO.Oo0_oO.O., "", true) > 0 && !OO_00oOO.oO_00.O0_o__00..HasExited)
			{
				O0_0_O__.SetForegroundWindow(OO_00oOO.oO_00.O0_o__00..MainWindowHandle);
				return;
			}
			OO_00oOO.oO_00.O0_o__00..File = OO_00oOO.Oo0_oO.O.;
			OO_00oOO.oO_00.O0_o__00..Start();
			OO_00oOO.o__oooO.O. = OO_00oOO.Oo0_oO.O.;
		}

		// Token: 0x06004F77 RID: 20343 RVA: 0x0020FE04 File Offset: 0x0020E004
		[o_00__("2293")]
		public static void ShowHelpWindow(string Topic)
		{
			if (OO_00oOO.FileSys.FileExists(OO_00oOO.ProjectPath + Path.GetFileNameWithoutExtension(OO_00oOO.ProjectFile) + ".chm"))
			{
				Help.ShowHelp(null, OO_00oOO.ProjectPath + Path.GetFileNameWithoutExtension(OO_00oOO.ProjectFile) + ".chm", Topic);
				return;
			}
			if (OO_00oOO.FileSys.FileExists(Main.O0.oOO00.))
			{
				Help.ShowHelp(null, Main.O0.oOO00., Topic);
			}
		}

		// Token: 0x06004F78 RID: 20344 RVA: 0x0020FE74 File Offset: 0x0020E074
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void ShowHelpWindow2()
		{
			if (OO_00oOO.O0.0oo0oO00. == null)
			{
				Interlocked.CompareExchange<StaticLocalInitFlag>(ref OO_00oOO.O0.0oo0oO00., new StaticLocalInitFlag(), null);
			}
			bool flag = false;
			try
			{
				Monitor.Enter(OO_00oOO.O0.0oo0oO00., ref flag);
				if (OO_00oOO.O0.0oo0oO00..State == 0)
				{
					OO_00oOO.O0.0oo0oO00..State = 2;
					OO_00oOO.Oo.oO00o. = "";
				}
				else if (OO_00oOO.O0.0oo0oO00..State == 2)
				{
					throw new IncompleteInitialization();
				}
			}
			finally
			{
				OO_00oOO.O0.0oo0oO00..State = 1;
				if (flag)
				{
					Monitor.Exit(OO_00oOO.O0.0oo0oO00.);
				}
			}
			if (OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + "foxmobile.chm"))
			{
				if (Operators.CompareString(OO_00oOO.Oo.oO00o., "", true) == 0)
				{
					OO_00oOO.Oo.oO00o. = O00O0_oo_.Ooo_Oo.O0ooO.() + "foxmobile.chm";
					OO_00oOO.o.0oo__. = new Process();
				}
				else if (OO_00oOO.o.0oo__. != null && !OO_00oOO.o.0oo__..HasExited)
				{
					O0_0_O__.SetForegroundWindow(OO_00oOO.o.0oo__..MainWindowHandle);
					return;
				}
				OO_00oOO.o.0oo__..File = OO_00oOO.Oo.oO00o.;
				OO_00oOO.o.0oo__..Start();
			}
		}

		// Token: 0x06004F79 RID: 20345 RVA: 0x0020FF94 File Offset: 0x0020E194
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static object ExecuteCode(string Code, bool ReturnValue)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (Operators.CompareString(Code, "", true) > 0)
			{
				Code = Code.Trim(new char[]
				{
					' ',
					'\n',
					'\r',
					'\t',
					'\u3000'
				});
			}
			if (ReturnValue)
			{
				stringBuilder.Append("Public Function Test() As Object");
			}
			else if (Code.StartsWith("'''async", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Append("Public Async Sub Test()");
			}
			else
			{
				stringBuilder.Append("Public Sub Test()");
			}
			stringBuilder.Append("\r\n");
			stringBuilder.Append(Code);
			stringBuilder.Append("\r\n");
			if (ReturnValue)
			{
				stringBuilder.Append("End Function");
			}
			else
			{
				stringBuilder.Append("End Sub");
			}
			Assembly assembly = Ooo_.O._00o.(stringBuilder.ToString(), "", O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false, "", true);
			if (assembly != null)
			{
				MethodInfo method = assembly.GetType("UserCode").GetMethod("Test");
				try
				{
					if (ReturnValue)
					{
						return method.Invoke(null, null);
					}
					method.Invoke(null, null);
				}
				catch (Exception ex)
				{
					MessageBox.Show("代码执行出错，错误信息：\r\n\r\n" + ex.InnerException.ToString(), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			return null;
		}

		// Token: 0x06004F7A RID: 20346 RVA: 0x002100EC File Offset: 0x0020E2EC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void AddConnection(string ConnName, string ConnString)
		{
			OO_00oOO.Connections.Add(ConnName, ConnString);
		}

		// Token: 0x06004F7B RID: 20347 RVA: 0x002100FA File Offset: 0x0020E2FA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void DeleteConnection(string ConnName)
		{
			OO_00oOO.Connections.Delete(ConnName);
		}

		// Token: 0x06004F7C RID: 20348 RVA: 0x00210107 File Offset: 0x0020E307
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool ContainsConnection(string Connname)
		{
			return OO_00oOO.Connections.Contains(Connname);
		}

		// Token: 0x06004F7D RID: 20349 RVA: 0x00210114 File Offset: 0x0020E314
		public static string ApplicationVertion()
		{
			Version version = c.O000OO.O0___.().Info.Version;
			return string.Concat(new string[]
			{
				Conversions.ToString(version.Major),
				"-",
				Conversions.ToString(version.Minor),
				"-",
				Conversions.ToString(version.Build)
			});
		}

		// Token: 0x170011DD RID: 4573
		// (get) Token: 0x06004F7E RID: 20350 RVA: 0x00210176 File Offset: 0x0020E376
		// (set) Token: 0x06004F7F RID: 20351 RVA: 0x00210182 File Offset: 0x0020E382
		public static string ApplicationTitle
		{
			get
			{
				return Main.O0.oOO00..Text;
			}
			set
			{
				Main.O0.oOO00..Text = value;
			}
		}

		// Token: 0x06004F80 RID: 20352 RVA: 0x0021018F File Offset: 0x0020E38F
		public static DateTime PublishDate()
		{
			return O00O0_oo_.O__o00o0.Ooo..PublishDate;
		}

		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x06004F81 RID: 20353 RVA: 0x0021019B File Offset: 0x0020E39B
		// (set) Token: 0x06004F82 RID: 20354 RVA: 0x002101A7 File Offset: 0x0020E3A7
		public static string UpdatePath
		{
			get
			{
				return O00O0_oo_.O__o00o0.Ooo..UpdatePath;
			}
			set
			{
				O00O0_oo_.O__o00o0.Ooo..UpdatePath = value;
			}
		}

		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x06004F83 RID: 20355 RVA: 0x002101B4 File Offset: 0x0020E3B4
		// (set) Token: 0x06004F84 RID: 20356 RVA: 0x002101C0 File Offset: 0x0020E3C0
		public static bool RemoteUpdate
		{
			get
			{
				return O00O0_oo_.O__o00o0.Ooo..RemoteUpdate;
			}
			set
			{
				O00O0_oo_.O__o00o0.Ooo..RemoteUpdate = value;
			}
		}

		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x06004F85 RID: 20357 RVA: 0x002101CD File Offset: 0x0020E3CD
		[o_00__("1545")]
		public static string ComputerId
		{
			get
			{
				return O_0_O_00_.o.O00OOO_oo00.();
			}
		}

		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x06004F86 RID: 20358 RVA: 0x002101D4 File Offset: 0x0020E3D4
		[o_00__("1601")]
		public static List<string> InstalledPrinters
		{
			get
			{
				List<string> list = new List<string>();
				try
				{
					foreach (object value in PrinterSettings.InstalledPrinters)
					{
						string item = Conversions.ToString(value);
						list.Add(item);
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				return list;
			}
		}

		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x06004F87 RID: 20359 RVA: 0x00210238 File Offset: 0x0020E438
		public static string DefaultPrinter
		{
			get
			{
				return new PrinterSettings().PrinterName;
			}
		}

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x06004F88 RID: 20360 RVA: 0x00210244 File Offset: 0x0020E444
		public static List<string> GetPaperSources
		{
			get
			{
				PrinterSettings printerSettings = new PrinterSettings();
				printerSettings.PrinterName = A_0;
				List<string> list = new List<string>();
				int num = printerSettings.PaperSources.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					list.Add(printerSettings.PaperSources[i].SourceName);
				}
				return list;
			}
		}

		// Token: 0x06004F89 RID: 20361 RVA: 0x00210296 File Offset: 0x0020E496
		public static void CloseSplashForm()
		{
			Main.O0.oOO00. = SplashFormStateEnum.Hide;
		}

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x06004F8A RID: 20362 RVA: 0x0021029E File Offset: 0x0020E49E
		// (set) Token: 0x06004F8B RID: 20363 RVA: 0x002102A5 File Offset: 0x0020E4A5
		public static bool MarkModifedCell
		{
			get
			{
				return OO_00oOO.O0oO_.o_.;
			}
			set
			{
				OO_00oOO.O0oO_.o_. = value;
			}
		}

		// Token: 0x06004F8C RID: 20364 RVA: 0x002102B0 File Offset: 0x0020E4B0
		public static string EditConnectionString(string ConnectionString = "")
		{
			bool visible = Main.ProcessForm.Visible;
			o\u3000\u3002\u3002\u3000\u3000\u3000 o_u3000_u3002_u3002_u3000_u3000_u = new o\u3000\u3002\u3002\u3000\u3000\u3000();
			o_u3000_u3002_u3002_u3000_u3000_u.OoO_.__0oo.().Text = ConnectionString;
			o_u3000_u3002_u3002_u3000_u3000_u.OoO_.__0oo.().Text = "请输入链接字符串:";
			o_u3000_u3002_u3002_u3000_u3000_u.OoO_.__0oo.().Height = o_u3000_u3002_u3002_u3000_u3000_u.OoO_.__0oo.().Height + 30;
			o_u3000_u3002_u3002_u3000_u3000_u.o0_0.oo_OOo0.().Text = "";
			Main.ProcessForm.Hide();
			Main.O0.oOO00. = SplashFormStateEnum.Hide;
			if (o_u3000_u3002_u3002_u3000_u3000_u.ShowDialog() == DialogResult.OK)
			{
				ConnectionString = o_u3000_u3002_u3002_u3000_u3000_u.OoO_.__0oo.().Text;
			}
			return ConnectionString;
		}

		// Token: 0x06004F8D RID: 20365 RVA: 0x0021033A File Offset: 0x0020E53A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static List<string> GetTableNamesFromConnection(string ConnectionName)
		{
			return (List<string>)OO_00oOO.Connections[ConnectionName].GetTableNames();
		}

		// Token: 0x06004F8E RID: 20366 RVA: 0x00210351 File Offset: 0x0020E551
		public static double Round2(double value, int decimals)
		{
			return OO_00oOO.O.o0O0_OO.(new decimal(value), decimals);
		}

		// Token: 0x06004F8F RID: 20367 RVA: 0x0021035F File Offset: 0x0020E55F
		private static double <<EMPTY_NAME>>(decimal A_0, int A_1)
		{
			return Convert.ToDouble(Math.Round(A_0, A_1, MidpointRounding.AwayFromZero));
		}

		// Token: 0x06004F90 RID: 20368 RVA: 0x0021036E File Offset: 0x0020E56E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void ActiveFoxtable()
		{
			O_0_O_00_.o_0o0._o0.();
		}

		// Token: 0x06004F91 RID: 20369 RVA: 0x00210378 File Offset: 0x0020E578
		public static string HardDiskId()
		{
			StringBuilder stringBuilder = new StringBuilder(0, 500);
			string result;
			try
			{
				if (OO_00oOO.GetHardDiskId(stringBuilder, 0))
				{
					result = stringBuilder.ToString().Trim();
				}
				else if (OO_00oOO.GetHardDiskId(stringBuilder, 1))
				{
					result = stringBuilder.ToString().Trim();
				}
				else if (OO_00oOO.GetHardDiskId(stringBuilder, 2))
				{
					result = stringBuilder.ToString().Trim();
				}
				else if (OO_00oOO.GetHardDiskId(stringBuilder, 3))
				{
					result = stringBuilder.ToString().Trim();
				}
				else
				{
					result = "-1";
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x06004F92 RID: 20370 RVA: 0x00210410 File Offset: 0x0020E610
		public static string IssueName()
		{
			return "运行环境";
		}

		// Token: 0x06004F93 RID: 20371 RVA: 0x00210424 File Offset: 0x0020E624
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void ExportStructure()
		{
		}

		// Token: 0x06004F94 RID: 20372 RVA: 0x00210426 File Offset: 0x0020E626
		internal static void <<EMPTY_NAME>>(OO_00oOO.OOO0O__OOO A_0 = OO_00oOO.OOO0O__OOO.O_O0O._0o_O., string A_1 = "")
		{
		}

		// Token: 0x06004F95 RID: 20373 RVA: 0x00210428 File Offset: 0x0020E628
		private static void <<EMPTY_NAME>>(StringBuilder A_0, DataRow A_1, DataTable A_2, string A_3)
		{
			int num;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				string text = "\r\n\r\n";
				IL_0F:
				num2 = 3;
				string text2 = "\r\n";
				IL_18:
				num2 = 4;
				string text3 = "";
				IL_21:
				num2 = 5;
				string a_ = "";
				IL_2A:
				num2 = 6;
				if (A_1.IsNull("Code"))
				{
					goto IL_BC;
				}
				IL_3C:
				num2 = 7;
				text3 = Conversions.ToString(A_1["Code"]);
				IL_50:
				num2 = 8;
				a_ = o0oO0O0_0__.o0.oO_oo_o.();
				IL_59:
				num2 = 9;
				if (!text3.StartsWith("{") || !text3.EndsWith("}"))
				{
					goto IL_A9;
				}
				IL_78:
				num2 = 10;
				text3 = text3.TrimStart(new char[]
				{
					'{'
				}).TrimEnd(new char[]
				{
					'}'
				});
				IL_9F:
				num2 = 11;
				a_ = OooOOoOOo.OoO___._O0.();
				IL_A9:
				num2 = 12;
				text3 = o__Oo__OOO0_.oo00__O0_._oO.(text3, o0oO0O0_0__.o0.oO_oo_o.(), a_);
				IL_BC:
				num2 = 13;
				if (Operators.CompareString(text3, "", true) == 0)
				{
					goto IL_2E5;
				}
				IL_D1:
				num2 = 15;
				string[] array = text3.Split(new char[]
				{
					'\v'
				});
				IL_E8:
				num2 = 16;
				int num3 = array.Length - 2;
				for (int i = 0; i <= num3; i += 2)
				{
					IL_F8:
					num2 = 17;
					if (Operators.CompareString(array[i + 1].Trim(new char[]
					{
						'\n',
						'\r',
						' '
					}), "", true) != 0)
					{
						IL_125:
						num2 = 19;
						DataRow dataRow = A_2.NewRow();
						IL_130:
						num2 = 20;
						dataRow["Name"] = array[i];
						IL_144:
						num2 = 21;
						dataRow["Code"] = array[i + 1];
						IL_15A:
						num2 = 22;
						A_2.Rows.Add(dataRow);
					}
					IL_16A:
					num2 = 23;
				}
				IL_17C:
				num2 = 24;
				if (A_2.Rows.Count <= 0)
				{
					goto IL_238;
				}
				IL_190:
				num2 = 25;
				if (Conversions.ToInteger(A_1["type"]) == 229 || Conversions.ToInteger(A_1["type"]) == 233)
				{
					goto IL_238;
				}
				IL_1C4:
				num2 = 27;
				string str = string.Concat(new string[]
				{
					"控件名称[",
					A_1["Name"].ToString(),
					"], 控件类型[",
					((ControlTypeEnum)Conversions.ToInteger(A_1["type"])).ToString(),
					"]"
				});
				IL_221:
				num2 = 28;
				A_0.Append("## " + str + text);
				IL_238:
				num2 = 29;
				foreach (DataRow dataRow2 in A_2.Select("", "Name"))
				{
					IL_259:
					num2 = 30;
					A_0.Append("#### [" + dataRow2["Name"].ToString() + "]事件:" + text);
					IL_284:
					num2 = 31;
					A_0.Append("```vbnet " + text2 + dataRow2["Code"].ToString() + text2);
					IL_2AD:
					num2 = 32;
					A_0.Append("```" + text2);
					IL_2C3:
					num2 = 33;
				}
				IL_2D7:
				num2 = 34;
				A_2.Rows.Clear();
				IL_2E5:
				num2 = 35;
				DataRow[] childRows = A_1.GetChildRows("Component", DataRowVersion.Current);
				IL_2FA:
				num2 = 36;
				foreach (DataRow a_2 in childRows)
				{
					IL_30D:
					num2 = 37;
					OO_00oOO.o__.OO0o.(A_0, a_2, A_2, A_3);
					IL_31A:
					num2 = 38;
				}
				IL_32B:
				goto IL_419;
				IL_330:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_3DA:
				goto IL_40E;
				IL_3DC:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_3EC:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_3DC;
			}
			IL_40E:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_419:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x06004F96 RID: 20374 RVA: 0x00210874 File Offset: 0x0020EA74
		[o_00__("2051")]
		public static RegistryProxy Registry
		{
			get
			{
				return c.oo0o__o00O._.().Registry;
			}
		}

		// Token: 0x06004F97 RID: 20375 RVA: 0x00210880 File Offset: 0x0020EA80
		[o_00__("2435")]
		public static bool InputPassword(ref string passWord, string Text, string Description)
		{
			o\u3002_\u3002\u3000\u3002\u3000\u3000 o_u3002__u3002_u3000_u3002_u3000_u = new o\u3002_\u3002\u3000\u3002\u3000\u3000();
			C1TextBox c1TextBox = new C1TextBox();
			c1TextBox.Width = 399;
			c1TextBox.Location = new Point(12, 77);
			c1TextBox.PasswordChar = '*';
			o_u3002__u3002_u3000_u3002_u3000_u.Controls.Add(c1TextBox);
			o_u3002__u3002_u3000_u3002_u3000_u.Text = Text;
			o_u3002__u3002_u3000_u3002_u3000_u.o__o_o.O.().Text = Description;
			c1TextBox.Value = passWord;
			c1TextBox.Select();
			Main.O0.oOO00..O_00_ooO_o_.O.(o_u3002__u3002_u3000_u3002_u3000_u.Controls, "(default)");
			bool result;
			if (o_u3002__u3002_u3000_u3002_u3000_u.ShowDialog() == DialogResult.OK)
			{
				if (c1TextBox.Value == DBNull.Value)
				{
					passWord = null;
				}
				else
				{
					passWord = c1TextBox.Text;
				}
				Main.O0.oOO00..O.O_____00.(o_u3002__u3002_u3000_u3002_u3000_u.Controls);
				result = true;
			}
			else
			{
				Main.O0.oOO00..O.O_____00.(o_u3002__u3002_u3000_u3002_u3000_u.Controls);
				result = false;
			}
			return result;
		}

		// Token: 0x06004F98 RID: 20376 RVA: 0x00210947 File Offset: 0x0020EB47
		[o_00__("2063")]
		public static bool InputValue(ref object Value, string Text, string Description)
		{
			return OO_00oOO.O_0o._0_oO0oo_.(ref Value, Text, Description, false, "", false);
		}

		// Token: 0x06004F99 RID: 20377 RVA: 0x00210958 File Offset: 0x0020EB58
		[o_00__("2063")]
		public static bool InputValue(ref object Value, string Text, string Description, bool MultiLine)
		{
			return OO_00oOO.O_0o._0_oO0oo_.(ref Value, Text, Description, MultiLine, "", false);
		}

		// Token: 0x06004F9A RID: 20378 RVA: 0x00210969 File Offset: 0x0020EB69
		[o_00__("2063")]
		public static bool InputValue(ref object Value, string Text, string Description, string Items)
		{
			return OO_00oOO.O_0o._0_oO0oo_.(ref Value, Text, Description, false, Items, false);
		}

		// Token: 0x06004F9B RID: 20379 RVA: 0x00210976 File Offset: 0x0020EB76
		[o_00__("2063")]
		public static bool InputValue(ref object Value, string Text, string Description, string Items, bool MultiSelect)
		{
			return OO_00oOO.O_0o._0_oO0oo_.(ref Value, Text, Description, false, Items, MultiSelect);
		}

		// Token: 0x06004F9C RID: 20380 RVA: 0x00210984 File Offset: 0x0020EB84
		[EditorBrowsable(EditorBrowsableState.Never)]
		[o_00__("2063")]
		private static bool <<EMPTY_NAME>>(ref object A_0, string A_1, string A_2, bool A_3, string A_4, bool A_5)
		{
			o\u3002_\u3002\u3000\u3002\u3000\u3000 o_u3002__u3002_u3000_u3002_u3000_u = new o\u3002_\u3002\u3000\u3002\u3000\u3000();
			C1TextBox c1TextBox;
			if (A_0 == null)
			{
				c1TextBox = new C1TextBox();
			}
			else
			{
				string name = A_0.GetType().Name;
				if (Operators.CompareString(name, "DateTime", true) == 0)
				{
					c1TextBox = new o_000O_O00_();
				}
				else if (Operators.CompareString(name, "Byte", true) == 0 || Operators.CompareString(name, "Int16", true) == 0 || Operators.CompareString(name, "Int32", true) == 0 || Operators.CompareString(name, "Int64", true) == 0 || Operators.CompareString(name, "Single", true) == 0 || Operators.CompareString(name, "Double", true) == 0 || Operators.CompareString(name, "Decimal", true) == 0)
				{
					c1TextBox = new C1NumericEdit();
				}
				else if (Operators.CompareString(A_4, "", true) > 0)
				{
					if (!A_5)
					{
						C1ComboBox c1ComboBox = new C1ComboBox();
						foreach (string value in A_4.Split(new char[]
						{
							'|'
						}))
						{
							c1ComboBox.Items.Add(value);
						}
						c1TextBox = c1ComboBox;
					}
					else
					{
						O_0Oo_00o o_0Oo_00o = new O_0Oo_00o();
						o_0Oo_00o.Height += 3;
						foreach (string item in A_4.Split(new char[]
						{
							'|'
						}))
						{
							o_0Oo_00o.oo_oOO_._.().Add(item);
						}
						c1TextBox = o_0Oo_00o;
					}
				}
				else
				{
					c1TextBox = new C1TextBox();
				}
			}
			if (A_3 && Operators.CompareString(c1TextBox.GetType().Name, "C1TextBox", true) == 0)
			{
				c1TextBox.Multiline = true;
				o_u3002__u3002_u3000_u3002_u3000_u.Height = o_u3002__u3002_u3000_u3002_u3000_u.Height + 60 - c1TextBox.Height;
				c1TextBox.Height = 60;
				o_u3002__u3002_u3000_u3002_u3000_u.AcceptButton = null;
			}
			c1TextBox.Width = 399;
			c1TextBox.Location = new Point(12, 77);
			o_u3002__u3002_u3000_u3002_u3000_u.Controls.Add(c1TextBox);
			Main.O0.oOO00..O_00_ooO_o_.O.(o_u3002__u3002_u3000_u3002_u3000_u.Controls, "(default)");
			o_u3002__u3002_u3000_u3002_u3000_u.Text = A_1;
			o_u3002__u3002_u3000_u3002_u3000_u.o__o_o.O.().Text = A_2;
			c1TextBox.Value = RuntimeHelpers.GetObjectValue(A_0);
			c1TextBox.Select();
			bool result;
			if (o_u3002__u3002_u3000_u3002_u3000_u.ShowDialog() == DialogResult.OK)
			{
				if (c1TextBox.Value == DBNull.Value)
				{
					A_0 = null;
				}
				else
				{
					A_0 = RuntimeHelpers.GetObjectValue(c1TextBox.Value);
				}
				Main.O0.oOO00..O.O_____00.(o_u3002__u3002_u3000_u3002_u3000_u.Controls);
				result = true;
			}
			else
			{
				Main.O0.oOO00..O.O_____00.(o_u3002__u3002_u3000_u3002_u3000_u.Controls);
				result = false;
			}
			return result;
		}

		// Token: 0x06004F9D RID: 20381 RVA: 0x00210BF0 File Offset: 0x0020EDF0
		private static bool <<EMPTY_NAME>>(ref object A_0, string A_1, string A_2, bool A_3, string A_4)
		{
			return 100 - DateTime.Now.Second > 60;
		}

		// Token: 0x06004F9E RID: 20382 RVA: 0x00210C14 File Offset: 0x0020EE14
		[o_00__("2126")]
		public static bool FileIsOpened(string FName)
		{
			if (OO_00oOO.FileSys.FileExists(FName))
			{
				try
				{
					FileStream fileStream = new FileStream(FName, FileMode.Open, FileAccess.Read, FileShare.None);
					fileStream.Close();
					fileStream.Dispose();
				}
				catch (Exception ex)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x06004F9F RID: 20383 RVA: 0x00210C68 File Offset: 0x0020EE68
		public static Form BaseMainForm
		{
			get
			{
				return Main.O0.oOO00.;
			}
		}

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x06004FA0 RID: 20384 RVA: 0x00210C6F File Offset: 0x0020EE6F
		// (set) Token: 0x06004FA1 RID: 20385 RVA: 0x00210C80 File Offset: 0x0020EE80
		[o_00__("2306")]
		public static bool TableCaptionVisible
		{
			get
			{
				return Main.O0.oOO00..oO00_.O.().ShowTabs;
			}
			set
			{
				Main.O0.oOO00..oO00_.O.().ShowTabs = value;
			}
		}

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x06004FA2 RID: 20386 RVA: 0x00210C92 File Offset: 0x0020EE92
		// (set) Token: 0x06004FA3 RID: 20387 RVA: 0x00210CA3 File Offset: 0x0020EEA3
		[o_00__("2765")]
		public static bool ShowCloseButton
		{
			get
			{
				return Main.O0.oOO00..oO00_.O.().CanCloseTabs;
			}
			set
			{
				Main.O0.oOO00..oO00_.O.().CanCloseTabs = value;
			}
		}

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x06004FA4 RID: 20388 RVA: 0x00210CB8 File Offset: 0x0020EEB8
		[o_00__("0665")]
		public static long LastInputTickCount
		{
			get
			{
				O0_0_O__.o_o o_o;
				o_o.oo0O.OooOO0. = Microsoft.VisualBasic.Strings.Len(o_o);
				long result;
				if (O0_0_O__.GetLastInputInfo(ref o_o) != 0)
				{
					result = (long)(Environment.TickCount - o_o.O_o000OoO.O0O0.);
				}
				return result;
			}
		}

		// Token: 0x06004FA5 RID: 20389 RVA: 0x00210CF0 File Offset: 0x0020EEF0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void CreateBlankAccessFile()
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "Access(*.mdb)|*.MDB";
			if (saveFileDialog.ShowDialog() != DialogResult.Cancel)
			{
				if (c.oo0o__o00O._.().FileSystem.FileExists(saveFileDialog.FileName))
				{
					c.oo0o__o00O._.().FileSystem.DeleteFile(saveFileDialog.FileName);
				}
				CatalogClass catalogClass = new CatalogClass();
				((_Catalog)catalogClass).Create(OooOOoOOo.oo0OOooO0_o0._.(saveFileDialog.FileName));
				((Connection)((_Catalog)catalogClass).ActiveConnection).Close();
			}
		}

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x06004FA6 RID: 20390 RVA: 0x00210D69 File Offset: 0x0020EF69
		[o_00__("0609")]
		public static UserInfos Users
		{
			get
			{
				if (OO_00oOO.a == null)
				{
					OO_00oOO.a = new UserInfos();
				}
				return OO_00oOO.a;
			}
		}

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x06004FA7 RID: 20391 RVA: 0x00210D81 File Offset: 0x0020EF81
		public static FoxSMSControl FoxSMS
		{
			get
			{
				if (OO_00oOO.oO0OO__O.__O. == null)
				{
					OO_00oOO.oO0OO__O.__O. = new FoxSMSControl();
				}
				return OO_00oOO.oO0OO__O.__O.;
			}
		}

		// Token: 0x06004FA8 RID: 20392 RVA: 0x00210D9C File Offset: 0x0020EF9C
		[o_00__("1272")]
		public static bool CompactAccessFile(string FileName, string PassWord = "", bool backup = true)
		{
			JetEngine jetEngine = new JetEngineClass();
			string tempFileName = c.oo0o__o00O._.().FileSystem.GetTempFileName();
			string extension = Path.GetExtension(FileName);
			if (backup)
			{
				c.oo0o__o00O._.().FileSystem.CopyFile(FileName, FileName + ".bak", true);
			}
			string text;
			if (Operators.CompareString(extension, ".accdb", true) == 0)
			{
				text = "Microsoft.ACE.OLEDB.12.0";
			}
			else
			{
				text = "Microsoft.Jet.OLEDB.4.0";
			}
			string sourceConnection = string.Concat(new string[]
			{
				"Provider=",
				text,
				";Data Source=",
				FileName,
				";Jet OLEDB:Database Password=",
				PassWord
			});
			OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder();
			oleDbConnectionStringBuilder.Provider = text;
			oleDbConnectionStringBuilder.DataSource = tempFileName;
			oleDbConnectionStringBuilder.Add("Jet OLEDB:Database Password", PassWord);
			oleDbConnectionStringBuilder.Add("Jet OLEDB:Engine Type", 5);
			string connectionString = oleDbConnectionStringBuilder.ConnectionString;
			try
			{
				c.oo0o__o00O._.().FileSystem.DeleteFile(tempFileName);
				jetEngine.CompactDatabase(sourceConnection, connectionString);
				if (c.oo0o__o00O._.().FileSystem.FileExists(FileName))
				{
					c.oo0o__o00O._.().FileSystem.DeleteFile(FileName);
				}
				c.oo0o__o00O._.().FileSystem.MoveFile(tempFileName, FileName);
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
				return false;
			}
			finally
			{
				if (c.oo0o__o00O._.().FileSystem.FileExists(tempFileName))
				{
					c.oo0o__o00O._.().FileSystem.DeleteFile(tempFileName);
				}
			}
			return true;
		}

		// Token: 0x06004FA9 RID: 20393 RVA: 0x00210F18 File Offset: 0x0020F118
		[o_00__("0686")]
		public static bool CompactToAccess(string FileName, string Password)
		{
			JetEngine jetEngine = new JetEngineClass();
			OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder();
			string tempFileName = c.oo0o__o00O._.().FileSystem.GetTempFileName();
			if (!c.oo0o__o00O._.().FileSystem.DirectoryExists(c.oo0o__o00O._.().FileSystem.GetParentPath(FileName)))
			{
				c.oo0o__o00O._.().FileSystem.CreateDirectory(c.oo0o__o00O._.().FileSystem.GetParentPath(FileName));
			}
			string sourceConnection = O00O0_oo_.O_._0o_Oo0.().ConnectionString;
			oleDbConnectionStringBuilder.DataSource = tempFileName;
			oleDbConnectionStringBuilder.Provider = "Microsoft.Jet.OLEDB.4.0";
			oleDbConnectionStringBuilder.Add("Jet OLEDB:Engine Type", 5);
			if (Operators.CompareString(Password, "", true) > 0)
			{
				oleDbConnectionStringBuilder.Add("Jet OLEDB:Database Password", Password);
			}
			string connectionString = oleDbConnectionStringBuilder.ConnectionString;
			try
			{
				if (c.oo0o__o00O._.().FileSystem.FileExists(tempFileName))
				{
					c.oo0o__o00O._.().FileSystem.DeleteFile(tempFileName);
				}
				jetEngine.CompactDatabase(sourceConnection, connectionString);
				Connection connection = new ConnectionClass();
				Catalog catalog = new CatalogClass();
				connection.ConnectionString = oleDbConnectionStringBuilder.ConnectionString;
				connection.Open("", "", "", -1);
				catalog.ActiveConnection = connection;
				for (int i = catalog.Tables.Count - 1; i >= 0; i += -1)
				{
					if (catalog.Tables[i].Name.StartsWith("~TMPCLP") && O__OO0__O.O0O0.o_..Contains(catalog.Tables[i].Name))
					{
						catalog.Tables.Delete(catalog.Tables[i].Name);
					}
				}
				try
				{
					foreach (object obj in catalog.Tables)
					{
						Table table = (Table)obj;
						if (table.Name.StartsWith("~TMPCLP"))
						{
							table.Name = table.Name.Substring(7);
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				connection.Close();
				sourceConnection = connectionString;
				oleDbConnectionStringBuilder.DataSource = FileName;
				connectionString = oleDbConnectionStringBuilder.ConnectionString;
				if (c.oo0o__o00O._.().FileSystem.FileExists(FileName))
				{
					c.oo0o__o00O._.().FileSystem.DeleteFile(FileName);
				}
				jetEngine.CompactDatabase(sourceConnection, connectionString);
				c.oo0o__o00O._.().FileSystem.DeleteFile(tempFileName);
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
				return false;
			}
			return true;
		}

		// Token: 0x06004FAA RID: 20394 RVA: 0x002111DC File Offset: 0x0020F3DC
		[o_00__("2709")]
		public static bool TryConnectHost(string address)
		{
			bool result;
			try
			{
				int num = 0;
				if (OO_00oOO.InternetGetConnectedState(ref num, 0))
				{
					if (Dns.GetHostAddresses(address)[0].ToString().Length <= 6)
					{
						result = false;
					}
					else
					{
						result = true;
					}
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06004FAB RID: 20395 RVA: 0x00211238 File Offset: 0x0020F438
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static int FindAppWindow(string Caption)
		{
			OO_00oOO.O_O0O._0o_O. = IntPtr.Zero;
			OO_00oOO.O_O0O._0o_O. = Caption.ToLower();
			OO_00oOO.EnumWindows(new OO_00oOO.ooo(OO_00oOO.O0.000__.), 0);
			return (int)OO_00oOO.O_O0O._0o_O.;
		}

		// Token: 0x06004FAC RID: 20396 RVA: 0x0021126C File Offset: 0x0020F46C
		internal static bool <<EMPTY_NAME>>(IntPtr A_0, int A_1)
		{
			StringBuilder stringBuilder = new StringBuilder(512);
			O_0Oo00Oo0o.GetWindowText(A_0, stringBuilder, stringBuilder.Capacity);
			bool result;
			if (LikeOperator.LikeString(stringBuilder.ToString().ToLower(), "*" + OO_00oOO.O_O0O._0o_O. + "*", CompareMethod.Text))
			{
				OO_00oOO.O_O0O._0o_O. = A_0;
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06004FAD RID: 20397 RVA: 0x002112C6 File Offset: 0x0020F4C6
		[o_00__("2713")]
		public static bool ShowAppWindow(string Caption, int State)
		{
			OO_00oOO.O_O0O._0o_O. = IntPtr.Zero;
			OO_00oOO.O_O0O._0o_O. = Caption.ToLower();
			OO_00oOO.OOo0oOoO.0. = State;
			OO_00oOO.EnumWindows(new OO_00oOO.ooo(OO_00oOO.O_0o._0_oO0oo_.), 0);
			return OO_00oOO.O_O0O._0o_O. != IntPtr.Zero;
		}

		// Token: 0x06004FAE RID: 20398 RVA: 0x00211308 File Offset: 0x0020F508
		internal static bool <<EMPTY_NAME>>(IntPtr A_0, int A_1)
		{
			StringBuilder stringBuilder = new StringBuilder(512);
			O_0Oo00Oo0o.GetWindowText(A_0, stringBuilder, stringBuilder.Capacity);
			bool result;
			if (LikeOperator.LikeString(stringBuilder.ToString().ToLower(), "*" + OO_00oOO.O_O0O._0o_O. + "*", CompareMethod.Text))
			{
				switch (OO_00oOO.OOo0oOoO.0.)
				{
				case 1:
					O_0Oo00Oo0o.ShowWindow(A_0, 1);
					break;
				case 2:
					O_0Oo00Oo0o.ShowWindow(A_0, 3);
					break;
				case 3:
					O_0Oo00Oo0o.ShowWindow(A_0, 6);
					break;
				case 4:
					O_0Oo00Oo0o.ShowWindow(A_0, 0);
					break;
				case 5:
					OO_00oOO.SendMessage(A_0, 16, 0, 0);
					break;
				}
				if (OO_00oOO.OOo0oOoO.0. != 5)
				{
					O0_0_O__.SetForegroundWindow(A_0);
					OO_00oOO.O_O0O._0o_O. = A_0;
				}
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06004FAF RID: 20399 RVA: 0x002113C8 File Offset: 0x0020F5C8
		public static void LockBaseMainForm()
		{
			ShareLibriay.LockWindowUpdate(OO_00oOO.BaseMainForm.Handle);
		}

		// Token: 0x06004FB0 RID: 20400 RVA: 0x002113DA File Offset: 0x0020F5DA
		public static void UnlockBaseMainForm()
		{
			ShareLibriay.LockWindowUpdate(IntPtr.Zero);
		}

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x06004FB1 RID: 20401 RVA: 0x002113E7 File Offset: 0x0020F5E7
		// (set) Token: 0x06004FB2 RID: 20402 RVA: 0x002113EE File Offset: 0x0020F5EE
		[o_00__("1466")]
		public static bool SystemMenu
		{
			get
			{
				return OO_00oOO.o__O_.OO_00.;
			}
			internal set
			{
				OO_00oOO.o__O_.OO_00. = value;
			}
		}

		// Token: 0x06004FB3 RID: 20403 RVA: 0x002113F8 File Offset: 0x0020F5F8
		[o_00__("2919")]
		public static string CExp(string expr, params string[] values)
		{
			int num = values.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				expr = expr.Replace("{" + Conversions.ToString(i) + "}", values[i]);
			}
			return expr;
		}

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x06004FB4 RID: 20404 RVA: 0x00211438 File Offset: 0x0020F638
		// (set) Token: 0x06004FB5 RID: 20405 RVA: 0x00211457 File Offset: 0x0020F657
		[o_00__("2218")]
		public static bool SystemReady
		{
			get
			{
				return !O00O0_oo_.OO_0.0o. && OO_00oOO.OOo0oOoO.0.;
			}
			set
			{
				OO_00oOO.OOo0oOoO.0. = value;
			}
		}

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x06004FB6 RID: 20406 RVA: 0x0021145F File Offset: 0x0020F65F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IMServerCollections IMServers
		{
			get
			{
				return OO_00oOO.O0O.__00oO00.;
			}
		}

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x06004FB7 RID: 20407 RVA: 0x00211466 File Offset: 0x0020F666
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IMClientCollections IMClients
		{
			get
			{
				return OO_00oOO.O0O.__00oO00.;
			}
		}

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x06004FB8 RID: 20408 RVA: 0x0021146D File Offset: 0x0020F66D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IMServerCollections QQServers
		{
			get
			{
				return OO_00oOO.O0O.__00oO00.;
			}
		}

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x06004FB9 RID: 20409 RVA: 0x00211474 File Offset: 0x0020F674
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IMClientCollections QQClients
		{
			get
			{
				return OO_00oOO.O0O.__00oO00.;
			}
		}

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x06004FBA RID: 20410 RVA: 0x0021147B File Offset: 0x0020F67B
		public static OOOo_o UDPClients
		{
			get
			{
				return OO_00oOO.OOo0oOoO.0.;
			}
		}

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x06004FBB RID: 20411 RVA: 0x00211484 File Offset: 0x0020F684
		[o_00__("A2979")]
		public static IMServer QQServer
		{
			get
			{
				IMServer result;
				if (OO_00oOO.IMServers.Count == 0)
				{
					string text = "QQServer";
					OO_00oOO.IMServers.Add(text);
					result = OO_00oOO.IMServers[text];
				}
				else
				{
					try
					{
						Dictionary<string, IMServer>.KeyCollection.Enumerator enumerator = OO_00oOO.IMServers.Keys.GetEnumerator();
						if (enumerator.MoveNext())
						{
							string key = enumerator.Current;
							return OO_00oOO.IMServers[key];
						}
					}
					finally
					{
						Dictionary<string, IMServer>.KeyCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					result = null;
				}
				return result;
			}
		}

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x06004FBC RID: 20412 RVA: 0x00211514 File Offset: 0x0020F714
		[o_00__("A2987")]
		public static IMClient QQClient
		{
			get
			{
				IMClient result;
				if (OO_00oOO.IMClients.Count == 0)
				{
					string text = o00O_O.oo0.0o0_0.(5);
					OO_00oOO.IMClients.Add(text);
					result = OO_00oOO.IMClients[text];
				}
				else
				{
					try
					{
						Dictionary<string, IMClient>.KeyCollection.Enumerator enumerator = OO_00oOO.IMClients.Keys.GetEnumerator();
						if (enumerator.MoveNext())
						{
							string key = enumerator.Current;
							return OO_00oOO.IMClients[key];
						}
					}
					finally
					{
						Dictionary<string, IMClient>.KeyCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					result = null;
				}
				return result;
			}
		}

		// Token: 0x06004FBD RID: 20413 RVA: 0x002115A4 File Offset: 0x0020F7A4
		[o_00__("1270")]
		public static string GetPinYin(string hzStr, int mode = 0)
		{
			string text = "";
			foreach (char c in hzStr)
			{
				if (ChineseChar.IsValidChar(c))
				{
					ChineseChar chineseChar = new ChineseChar(c);
					int index = 0;
					if (c <= '家')
					{
						if (c == '地' || c == '塔' || c == '家')
						{
							goto IL_69;
						}
					}
					else if (c != '广')
					{
						if (c == '洋')
						{
							goto IL_69;
						}
						if (c == '选')
						{
							index = 3;
						}
					}
					else
					{
						index = 2;
					}
					IL_76:
					if (mode == 0)
					{
						text = text + " " + chineseChar.Pinyins[index].Substring(0, chineseChar.Pinyins[index].Length - 1);
						goto IL_FB;
					}
					if (mode == 1)
					{
						text += chineseChar.Pinyins[index].Substring(0, 1);
						goto IL_FB;
					}
					text = text + " " + chineseChar.Pinyins[index];
					goto IL_FB;
					IL_69:
					index = 1;
					goto IL_76;
				}
				text += Conversions.ToString(c);
				IL_FB:;
			}
			return text.Trim().ToLower();
		}

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x06004FBE RID: 20414 RVA: 0x002116C7 File Offset: 0x0020F8C7
		// (set) Token: 0x06004FBF RID: 20415 RVA: 0x002116CE File Offset: 0x0020F8CE
		[o_00__("A0143")]
		public static HttpListenter HttpServer
		{
			get
			{
				return OO_00oOO.O0O.__00oO00.;
			}
			internal set
			{
				OO_00oOO.O0O.__00oO00. = value;
			}
		}

		// Token: 0x06004FC0 RID: 20416 RVA: 0x002116D6 File Offset: 0x0020F8D6
		[o_00__("3043")]
		public static void PopMessage(string Message, string Caption = "提示", PopiconEnum Icon = PopiconEnum.Infomation, int Duration = -1)
		{
			if (O00O0_oo_.OO.o0o. == null)
			{
				O00O0_oo_.OO.o0o. = new o\u3002\u3000\u3000O\u3002();
				O00O0_oo_.OO.o0o..Owner = OO_00oOO.BaseMainForm;
			}
			if (Icon < PopiconEnum.Infomation || Icon > PopiconEnum.Question)
			{
				Icon = PopiconEnum.Infomation;
			}
			O00O0_oo_.OO.o0o..OO0o0._.(Message, Caption, (int)Icon, Duration);
		}

		// Token: 0x06004FC1 RID: 20417 RVA: 0x00211711 File Offset: 0x0020F911
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static object ParseJSON(string json)
		{
			return null;
		}

		// Token: 0x06004FC2 RID: 20418 RVA: 0x00211714 File Offset: 0x0020F914
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			return HttpUtility.UrlEncode(A_0);
		}

		// Token: 0x06004FC3 RID: 20419 RVA: 0x0021171C File Offset: 0x0020F91C
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			return HttpUtility.UrlDecode(A_0);
		}

		// Token: 0x06004FC4 RID: 20420 RVA: 0x00211724 File Offset: 0x0020F924
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			return HttpUtility.HtmlEncode(A_0);
		}

		// Token: 0x06004FC5 RID: 20421 RVA: 0x0021172C File Offset: 0x0020F92C
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			return HttpUtility.HtmlDecode(A_0);
		}

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x06004FC6 RID: 20422 RVA: 0x00211734 File Offset: 0x0020F934
		public static string DongleID
		{
			get
			{
				string str = null;
				string str2 = null;
				o_0_oOO__.o0.0oO0.(ref str, ref str2);
				return Microsoft.VisualBasic.Strings.Format(Conversions.ToLong(str + str2), "0000-0000-0000-0000");
			}
		}

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x06004FC7 RID: 20423 RVA: 0x00211769 File Offset: 0x0020F969
		public static string ProjectID
		{
			get
			{
				return O00O0_oo_.O.oO__o.();
			}
		}

		// Token: 0x06004FC8 RID: 20424 RVA: 0x00211770 File Offset: 0x0020F970
		public static void Sleep(int msec)
		{
			Thread.Sleep(msec);
		}

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x06004FC9 RID: 20425 RVA: 0x00211778 File Offset: 0x0020F978
		internal static string HttpUpdatePath
		{
			get
			{
				return "http://www.foxtable.com/update/newversion.txt";
			}
		}

		// Token: 0x06004FCA RID: 20426 RVA: 0x00211780 File Offset: 0x0020F980
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static int OSVersion()
		{
			if (OO_00oOO.Oo0_oO.O. == null)
			{
				Interlocked.CompareExchange<StaticLocalInitFlag>(ref OO_00oOO.Oo0_oO.O., new StaticLocalInitFlag(), null);
			}
			bool flag = false;
			try
			{
				Monitor.Enter(OO_00oOO.Oo0_oO.O., ref flag);
				if (OO_00oOO.Oo0_oO.O..State == 0)
				{
					OO_00oOO.Oo0_oO.O..State = 2;
					OO_00oOO.OO.OoO0O0. = -1;
				}
				else if (OO_00oOO.Oo0_oO.O..State == 2)
				{
					throw new IncompleteInitialization();
				}
			}
			finally
			{
				OO_00oOO.Oo0_oO.O..State = 1;
				if (flag)
				{
					Monitor.Exit(OO_00oOO.Oo0_oO.O.);
				}
			}
			if (OO_00oOO.OO.OoO0O0. == -1)
			{
				OO_00oOO.OO.OoO0O0. = Environment.OSVersion.Version.Major;
			}
			return OO_00oOO.OO.OoO0O0.;
		}

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x06004FCB RID: 20427 RVA: 0x00211834 File Offset: 0x0020FA34
		// (set) Token: 0x06004FCC RID: 20428 RVA: 0x00211840 File Offset: 0x0020FA40
		[o_00__("3305")]
		public static string ControlTheme
		{
			get
			{
				return Main.O0.oOO00..oO00_.O.();
			}
			set
			{
				Main.O0.oOO00..OOOo_O.o_.(value);
			}
		}

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x06004FCD RID: 20429 RVA: 0x0021184D File Offset: 0x0020FA4D
		// (set) Token: 0x06004FCE RID: 20430 RVA: 0x00211859 File Offset: 0x0020FA59
		[o_00__("3305")]
		public static string RibbonTheme
		{
			get
			{
				return Main.O0.oOO00..O_o.00O_00_O_0.();
			}
			set
			{
				Main.O0.oOO00..o0O._0OoOoOo.(value);
			}
		}

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x06004FCF RID: 20431 RVA: 0x00211866 File Offset: 0x0020FA66
		// (set) Token: 0x06004FD0 RID: 20432 RVA: 0x00211874 File Offset: 0x0020FA74
		[o_00__("3305")]
		public static string GridTheme
		{
			get
			{
				return O00O0_oo_.O__o00o0.Ooo..GridTheme;
			}
			set
			{
				O00O0_oo_.O__o00o0.Ooo..GridTheme = value;
				try
				{
					foreach (DataTable dataTable in OO_00oOO.DataTables)
					{
						dataTable.oo.0_0.();
					}
				}
				finally
				{
					IEnumerator<DataTable> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x06004FD1 RID: 20433 RVA: 0x002118C8 File Offset: 0x0020FAC8
		public static List<string> Themes
		{
			get
			{
				if (OO_00oOO.oOo_0.000OOoO0. == null)
				{
					Interlocked.CompareExchange<StaticLocalInitFlag>(ref OO_00oOO.oOo_0.000OOoO0., new StaticLocalInitFlag(), null);
				}
				bool flag = false;
				try
				{
					Monitor.Enter(OO_00oOO.oOo_0.000OOoO0., ref flag);
					if (OO_00oOO.oOo_0.000OOoO0..State == 0)
					{
						OO_00oOO.oOo_0.000OOoO0..State = 2;
						OO_00oOO.oOoO__O.00. = null;
					}
					else if (OO_00oOO.oOo_0.000OOoO0..State == 2)
					{
						throw new IncompleteInitialization();
					}
				}
				finally
				{
					OO_00oOO.oOo_0.000OOoO0..State = 1;
					if (flag)
					{
						Monitor.Exit(OO_00oOO.oOo_0.000OOoO0.);
					}
				}
				if (OO_00oOO.oOoO__O.00. == null)
				{
					OO_00oOO.oOoO__O.00. = new List<string>(C1ThemeController.GetThemes());
					OO_00oOO.oOoO__O.00..Remove("Foxtable经典蓝");
					OO_00oOO.oOoO__O.00..Remove("Foxtable经典银");
					OO_00oOO.oOoO__O.00..Remove("Foxtable经典黑");
					OO_00oOO.oOoO__O.00..Add("Foxtable经典蓝");
					OO_00oOO.oOoO__O.00..Add("Foxtable经典银");
					OO_00oOO.oOoO__O.00..Add("Foxtable经典黑");
				}
				return OO_00oOO.oOoO__O.00.;
			}
		}

		// Token: 0x06004FD2 RID: 20434 RVA: 0x002119D0 File Offset: 0x0020FBD0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool isUserColdeRunning()
		{
			StackTrace stackTrace = new StackTrace(true);
			int num = stackTrace.FrameCount - 1;
			for (int i = 0; i <= num; i++)
			{
				string name = stackTrace.GetFrame(i).GetMethod().Module.Name;
				if (name.StartsWith("<") && name.EndsWith(">"))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04002108 RID: 8456
		private static string <<EMPTY_NAME>>;

		// Token: 0x04002109 RID: 8457
		private static int <<EMPTY_NAME>>;

		// Token: 0x0400210A RID: 8458
		private static IntPtr <<EMPTY_NAME>> = IntPtr.Zero;

		// Token: 0x0400210B RID: 8459
		private static bool <<EMPTY_NAME>>;

		// Token: 0x0400210C RID: 8460
		private static List<object> <<EMPTY_NAME>> = new List<object>();

		// Token: 0x0400210D RID: 8461
		private static DataTableCollection <<EMPTY_NAME>>;

		// Token: 0x0400210E RID: 8462
		private static TableCollection <<EMPTY_NAME>>;

		// Token: 0x0400210F RID: 8463
		private static string <<EMPTY_NAME>>;

		// Token: 0x04002110 RID: 8464
		private static string <<EMPTY_NAME>>;

		// Token: 0x04002111 RID: 8465
		private static string <<EMPTY_NAME>>;

		// Token: 0x04002112 RID: 8466
		internal static UserInfo <<EMPTY_NAME>>;

		// Token: 0x04002113 RID: 8467
		internal static Table <<EMPTY_NAME>>;

		// Token: 0x04002114 RID: 8468
		internal static Table <<EMPTY_NAME>>;

		// Token: 0x04002115 RID: 8469
		private static DataRelationCollection <<EMPTY_NAME>> = new DataRelationCollection();

		// Token: 0x04002116 RID: 8470
		private static ConnectionCollection <<EMPTY_NAME>> = new ConnectionCollection();

		// Token: 0x04002117 RID: 8471
		private static UserFunctions <<EMPTY_NAME>> = new UserFunctions();

		// Token: 0x04002118 RID: 8472
		private static RibbonTabCollection <<EMPTY_NAME>>;

		// Token: 0x04002119 RID: 8473
		private static RibbonTabGroupCollection <<EMPTY_NAME>>;

		// Token: 0x0400211A RID: 8474
		private static ContextMenuCollection <<EMPTY_NAME>>;

		// Token: 0x0400211B RID: 8475
		private static Foxtable.RibbonMenu.StatusBar <<EMPTY_NAME>>;

		// Token: 0x0400211C RID: 8476
		private static VarsCollection <<EMPTY_NAME>> = new VarsCollection();

		// Token: 0x0400211D RID: 8477
		private static TimerCollection <<EMPTY_NAME>> = new TimerCollection();

		// Token: 0x0400211E RID: 8478
		private static FormCollection <<EMPTY_NAME>> = new FormCollection();

		// Token: 0x0400211F RID: 8479
		private static ReportCollection <<EMPTY_NAME>> = new ReportCollection();

		// Token: 0x04002120 RID: 8480
		private static HardWare <<EMPTY_NAME>> = new HardWare();

		// Token: 0x04002121 RID: 8481
		private static bool <<EMPTY_NAME>>;

		// Token: 0x04002122 RID: 8482
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x04002123 RID: 8483
		private static bool <<EMPTY_NAME>>;

		// Token: 0x04002124 RID: 8484
		private static FileSystemWatcher <<EMPTY_NAME>> = new FileSystemWatcher();

		// Token: 0x04002125 RID: 8485
		private static MyPortCollections <<EMPTY_NAME>> = new MyPortCollections();

		// Token: 0x04002126 RID: 8486
		internal static FoxSMSControl <<EMPTY_NAME>>;

		// Token: 0x04002127 RID: 8487
		[CompilerGenerated]
		private static OO_00oOO.oo_O_0 <<EMPTY_NAME>>;

		// Token: 0x04002128 RID: 8488
		[CompilerGenerated]
		private static OO_00oOO.o0_oo_OO00_ <<EMPTY_NAME>>;

		// Token: 0x04002129 RID: 8489
		private static IMServerCollections <<EMPTY_NAME>> = new IMServerCollections();

		// Token: 0x0400212A RID: 8490
		private static IMClientCollections <<EMPTY_NAME>> = new IMClientCollections();

		// Token: 0x0400212B RID: 8491
		private static OOOo_o <<EMPTY_NAME>> = new OOOo_o();

		// Token: 0x0400212C RID: 8492
		private static IMServer <<EMPTY_NAME>>;

		// Token: 0x0400212D RID: 8493
		private static IMClient <<EMPTY_NAME>>;

		// Token: 0x0400212E RID: 8494
		private static HttpListenter <<EMPTY_NAME>> = new HttpListenter();

		// Token: 0x0400212F RID: 8495
		private static MRPTableCols <<EMPTY_NAME>> = new MRPTableCols();

		// Token: 0x04002130 RID: 8496
		private static string <<EMPTY_NAME>>;

		// Token: 0x04002131 RID: 8497
		private static ScriptControl a;

		// Token: 0x04002132 RID: 8498
		private static StaticLocalInitFlag a;

		// Token: 0x04002133 RID: 8499
		private static Dictionary<string, string> a;

		// Token: 0x04002134 RID: 8500
		private static string <<EMPTY_NAME>>;

		// Token: 0x04002135 RID: 8501
		private static StaticLocalInitFlag <<EMPTY_NAME>>;

		// Token: 0x04002136 RID: 8502
		private static string <<EMPTY_NAME>>;

		// Token: 0x04002137 RID: 8503
		private static StaticLocalInitFlag <<EMPTY_NAME>>;

		// Token: 0x04002138 RID: 8504
		private static Process <<EMPTY_NAME>>;

		// Token: 0x04002139 RID: 8505
		private static StaticLocalInitFlag <<EMPTY_NAME>>;

		// Token: 0x0400213A RID: 8506
		private static string <<EMPTY_NAME>>;

		// Token: 0x0400213B RID: 8507
		private static StaticLocalInitFlag <<EMPTY_NAME>>;

		// Token: 0x0400213C RID: 8508
		private static Process <<EMPTY_NAME>>;

		// Token: 0x0400213D RID: 8509
		private static UserInfos a;

		// Token: 0x0400213E RID: 8510
		private static int <<EMPTY_NAME>>;

		// Token: 0x0400213F RID: 8511
		private static StaticLocalInitFlag <<EMPTY_NAME>>;

		// Token: 0x04002140 RID: 8512
		private static List<string> <<EMPTY_NAME>>;

		// Token: 0x04002141 RID: 8513
		private static StaticLocalInitFlag <<EMPTY_NAME>>;

		// Token: 0x020004D2 RID: 1234
		// (Invoke) Token: 0x06004FD6 RID: 20438
		private delegate bool ooo(IntPtr A_0, int A_1);

		// Token: 0x020004D3 RID: 1235
		// (Invoke) Token: 0x06004FDA RID: 20442
		internal delegate void oo_O_0();

		// Token: 0x020004D4 RID: 1236
		// (Invoke) Token: 0x06004FDE RID: 20446
		internal delegate void o0_oo_OO00_();

		// Token: 0x020004D5 RID: 1237
		[EditorBrowsable(EditorBrowsableState.Never)]
		public enum OOO0O__OOO
		{
			// Token: 0x04002143 RID: 8515
			<<EMPTY_NAME>>,
			// Token: 0x04002144 RID: 8516
			<<EMPTY_NAME>>,
			// Token: 0x04002145 RID: 8517
			<<EMPTY_NAME>>,
			// Token: 0x04002146 RID: 8518
			<<EMPTY_NAME>>,
			// Token: 0x04002147 RID: 8519
			<<EMPTY_NAME>>,
			// Token: 0x04002148 RID: 8520
			<<EMPTY_NAME>>,
			// Token: 0x04002149 RID: 8521
			<<EMPTY_NAME>>,
			// Token: 0x0400214A RID: 8522
			<<EMPTY_NAME>>
		}
	}
}
