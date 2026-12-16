using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using C1.C1Preview;
using C1.Win.C1Command;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using C1.Win.C1Ribbon;
using Foxtable.My;
using Foxtable.WinForm;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using Neodynamic.WinControls.BarcodeProfessional;

namespace Foxtable
{
	// Token: 0x02000442 RID: 1090
	[StandardModule]
	internal sealed class O0_0_O__
	{
		// Token: 0x060047CC RID: 18380
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		public static extern int SetForegroundWindow(IntPtr A_0);

		// Token: 0x060047CD RID: 18381
		[DllImport("user32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		public static extern int GetLastInputInfo(ref O0_0_O__.o_o A_0);

		// Token: 0x060047CE RID: 18382
		[DllImport("shell32.dll", CallingConvention = CallingConvention.StdCall)]
		private static extern uint ExtractIconExW([MarshalAs(UnmanagedType.LPWStr)] [In] string A_0, int A_1, ref IntPtr A_2, ref IntPtr A_3, uint A_4);

		// Token: 0x060047CF RID: 18383 RVA: 0x001DB0E4 File Offset: 0x001D92E4
		internal static string <<EMPTY_NAME>>(ColumnDataTypeEnum A_0)
		{
			if (A_0 <= ColumnDataTypeEnum.Long)
			{
				switch (A_0)
				{
				case ColumnDataTypeEnum.Short:
					return "介于 –32,768 到 32,767 之间的短整型";
				case ColumnDataTypeEnum.Integer:
					return "介于 –2,147,483,648 到 2,147,483,647 之间的整数，超过此范围的整数可以考虑用双精度小数代替";
				case ColumnDataTypeEnum.Single:
					return "单精度小数，有效数字为7位，负数范围是从 –3.402823E38 到 –1.401298E-45，正数范围从1.401298E-45 到 3.402823E38";
				case ColumnDataTypeEnum.Double:
					return "双精度小数，有效数字为15位，负数范围是从 –1.79769313486232E308 到 –4.94065645841247E-324，正数范围从 4.94065645841247E-324 到 1.79769313486232E308";
				case (ColumnDataTypeEnum)6:
				case (ColumnDataTypeEnum)8:
				case (ColumnDataTypeEnum)9:
				case (ColumnDataTypeEnum)10:
					break;
				case ColumnDataTypeEnum.DateTime:
					return "日期时间列默认只允许输入日期，如果要输入时间型数据，请在列属性设置中，将\"日期时间格式\"属性设置为\"Time\"或者\"LongTime\"";
				case ColumnDataTypeEnum.Boolean:
					return "逻辑列只有两个值，分别为True(是)和False(否)";
				default:
					if (A_0 == ColumnDataTypeEnum.Byte)
					{
						return "介于 0 到 255 之间的微整数";
					}
					if (A_0 == ColumnDataTypeEnum.Long)
					{
						return "介于 -9,223,372,036,854,775,808 到 9,223,372,036,854,775,807之间的长整数";
					}
					break;
				}
			}
			else
			{
				if (A_0 == ColumnDataTypeEnum.Decimal)
				{
					return "高精度小数，有高达28位的有效数字，适用于要求使用大量有效的整数及小数位数并且没有舍入错误的财务计算，可存储的小数位数默认为4，可根据需要调整。";
				}
				if (A_0 == ColumnDataTypeEnum.String)
				{
					return "字符列用于储存长度少于等于255的字符型数据，如果长度可能超过255，请改用备注型";
				}
				if (A_0 == ColumnDataTypeEnum.Text)
				{
					return "用于输入超过255个字符的文本内容，备注型数据还可以扩展为文档型或者图片性，请在列属性设置中，选择相应的\"扩展类型\"即可";
				}
			}
			return "";
		}

		// Token: 0x060047D0 RID: 18384 RVA: 0x001DB1B0 File Offset: 0x001D93B0
		internal static string <<EMPTY_NAME>>(string A_0, DataRow A_1, DataCol A_2)
		{
			string result;
			if (Operators.CompareString(A_0, "", true) == 0)
			{
				result = "";
			}
			else
			{
				if (A_2 != null)
				{
					BooleanEnum booleanEnum = A_2.AutoCopyAttachFile;
					if (booleanEnum == BooleanEnum.Default)
					{
						O\u30020\u3000 o_u30020_u = new O\u30020\u3000();
						o_u30020_u.ShowDialog();
						if (o_u30020_u.o___oO0o0.O_.().Checked)
						{
							booleanEnum = BooleanEnum.True;
						}
						else
						{
							booleanEnum = BooleanEnum.False;
						}
						if (o_u30020_u.o___oO0o0.O_.().Checked)
						{
							A_2.AutoCopyAttachFile = booleanEnum;
						}
					}
					if (booleanEnum == BooleanEnum.False)
					{
						if (A_0.StartsWith(OO_00oOO.AttachPath))
						{
							A_0 = A_0.Substring(OO_00oOO.AttachPath.Length);
						}
						else if (A_0.StartsWith(OO_00oOO.ProjectPath))
						{
							A_0 = A_0.Substring(OO_00oOO.ProjectPath.Length);
						}
						return A_0;
					}
				}
				if (A_0.StartsWith("\\\\"))
				{
					A_0 = O0_0_O__.Oo_ooOoo0o0.0.(A_0);
				}
				try
				{
					string text = "";
					string text2 = "";
					string text3 = "";
					if (A_2 != null)
					{
						text = A_2.DefaultFolder;
						BeforeAttachFileEvents beforeAttachFileEvents = new BeforeAttachFileEvents(A_2.DataTable, A_1, A_2, OO_00oOO.FileSys.GetParentPath(A_0), OO_00oOO.FileSys.GetName(A_0), "");
						string a_ = "BeforeAttachFile";
						O00O0_oo_.OOoo0_00.O0o_O.(A_2.DataTable.O.O00_O., a_, new object[]
						{
							beforeAttachFileEvents
						}, false, A_2.DataTable.Name, false);
						if (A_2.DataTable.GlobalHandler.BeforeAttachFile)
						{
							O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
							{
								beforeAttachFileEvents
							}, false, "全局表事件", false);
						}
						if (beforeAttachFileEvents.Cancel)
						{
							return "";
						}
						text2 = beforeAttachFileEvents.SubFolder;
						text3 = beforeAttachFileEvents.FileName;
					}
					if (Operators.CompareString(text, "", true) > 0)
					{
						if (Operators.CompareString(text.Substring(1, 1), ":", true) != 0)
						{
							if (text.StartsWith("\\\\"))
							{
								text = O0_0_O__.Oo_ooOoo0o0.0.(text);
							}
							else
							{
								text = OO_00oOO.AttachPath + text;
							}
						}
					}
					else
					{
						text = OO_00oOO.AttachPath;
					}
					text = text.TrimEnd(new char[]
					{
						'\\'
					}) + "\\";
					if (!A_0.StartsWith(text, StringComparison.CurrentCultureIgnoreCase) || Operators.CompareString(text3, OO_00oOO.FileSys.GetName(A_0), true) != 0 || Operators.CompareString(text2, "", true) > 0)
					{
						string text4;
						if (Operators.CompareString(text2, "", true) > 0)
						{
							text4 = text + text2.Trim(new char[]
							{
								'\\'
							}) + "\\";
						}
						else
						{
							text4 = text;
						}
						if (!OO_00oOO.FileSys.DirectoryExists(text4))
						{
							OO_00oOO.FileSys.CreateDirectory(text4);
						}
						string text5;
						if (Operators.CompareString(text3, "", true) > 0)
						{
							text5 = text4 + text3;
						}
						else
						{
							text5 = text4 + OO_00oOO.FileSys.GetName(A_0);
						}
						if (Operators.CompareString(A_0, text5, true) != 0)
						{
							if (OO_00oOO.FileSys.FileExists(text5))
							{
								O\u3002\u3000\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3000 o_u3002_u3000_u3002_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u = new O\u3002\u3000\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3000(text5);
								if (o_u3002_u3000_u3002_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.ShowDialog() != DialogResult.OK)
								{
									return "";
								}
								c.oo0o__o00O._.().FileSystem.CopyFile(A_0, o_u3002_u3000_u3002_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.o_0__.oOo__o0., true);
								text5 = o_u3002_u3000_u3002_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.o_0__.oOo__o0.;
							}
							else
							{
								c.oo0o__o00O._.().FileSystem.CopyFile(A_0, text5, true);
							}
						}
						result = text5.Substring(text.Length);
					}
					else
					{
						result = A_0.Substring(text.Length);
					}
				}
				catch (Exception a_2)
				{
					O0_0_O__.o0OOo__._o.(a_2, "");
					result = A_0;
				}
			}
			return result;
		}

		// Token: 0x060047D1 RID: 18385 RVA: 0x001DB52C File Offset: 0x001D972C
		private static string <<EMPTY_NAME>>(string A_0)
		{
			string text = A_0.Substring(2);
			if (text.IndexOf("\\") > 0)
			{
				text = text.Substring(0, text.IndexOf("\\"));
			}
			if (Operators.CompareString(text, SysInfo.ComputerName, true) == 0)
			{
				Dictionary<string, string> sharePath = OO_00oOO.HardWareInfo.SharePath;
				string text2 = A_0.Substring(A_0.IndexOf("\\", 2) + 1);
				if (text2.IndexOf("\\") > 0)
				{
					text2 = text2.Substring(0, text2.IndexOf("\\"));
				}
				try
				{
					foreach (string text3 in sharePath.Keys)
					{
						if (Operators.CompareString(text3, text2, true) == 0)
						{
							A_0 = sharePath[text3] + A_0.Substring(("\\\\" + text + "\\" + text2).Length);
						}
					}
				}
				finally
				{
					Dictionary<string, string>.KeyCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
			return A_0;
		}

		// Token: 0x060047D2 RID: 18386 RVA: 0x001DB62C File Offset: 0x001D982C
		internal static DialogResult <<EMPTY_NAME>>(DataCol A_0)
		{
			DialogResult result;
			if (A_0.AutoDeleteAttachFile == BooleanEnum.False)
			{
				result = DialogResult.No;
			}
			else if (A_0.AutoDeleteAttachFile == BooleanEnum.True)
			{
				result = DialogResult.Yes;
			}
			else if (A_0.AutoCopyAttachFile == BooleanEnum.False)
			{
				result = DialogResult.No;
			}
			else if (A_0.AutoDeleteAttachFile == BooleanEnum.Default)
			{
				o\u3000\u3000 o_u3000_u = new o\u3000\u3000();
				if (o_u3000_u.ShowDialog() == DialogResult.OK)
				{
					if (o_u3000_u.o0.o0OOo.().Checked)
					{
						if (o_u3000_u.o0.o0OOo.().Checked)
						{
							A_0.AutoDeleteAttachFile = BooleanEnum.True;
						}
						else
						{
							A_0.AutoDeleteAttachFile = BooleanEnum.False;
						}
					}
					if (o_u3000_u.o0.o0OOo.().Checked)
					{
						result = DialogResult.Yes;
					}
					else
					{
						result = DialogResult.No;
					}
				}
				else
				{
					result = DialogResult.Cancel;
				}
			}
			return result;
		}

		// Token: 0x060047D3 RID: 18387 RVA: 0x001DB6BC File Offset: 0x001D98BC
		internal static void <<EMPTY_NAME>>(string A_0)
		{
			try
			{
				if (c.oo0o__o00O._.().FileSystem.FileExists(A_0) && (Operators.CompareString(A_0.Substring(1, 1), ":", true) == 0 || A_0.StartsWith("\\\\")))
				{
					Process.Start(A_0);
				}
				else if (c.oo0o__o00O._.().FileSystem.FileExists(OO_00oOO.AttachPath + A_0))
				{
					Process.Start(OO_00oOO.AttachPath + A_0);
				}
				else if (c.oo0o__o00O._.().FileSystem.FileExists(OO_00oOO.ProjectPath + A_0))
				{
					Process.Start(OO_00oOO.ProjectPath + A_0);
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x060047D4 RID: 18388 RVA: 0x001DB790 File Offset: 0x001D9990
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			string result;
			if (A_0.StartsWith("http://", StringComparison.CurrentCultureIgnoreCase) || A_0.StartsWith("https://", StringComparison.CurrentCultureIgnoreCase))
			{
				result = A_0;
			}
			else if (!string.IsNullOrEmpty(Path.GetPathRoot(A_0)))
			{
				result = A_0;
			}
			else if (c.oo0o__o00O._.().FileSystem.FileExists(OO_00oOO.AttachPath + A_0))
			{
				result = OO_00oOO.AttachPath + A_0;
			}
			else if (c.oo0o__o00O._.().FileSystem.FileExists(OO_00oOO.ProjectPath + A_0))
			{
				result = OO_00oOO.ProjectPath + A_0;
			}
			else if (c.oo0o__o00O._.().FileSystem.FileExists(O00O0_oo_.Oo.O_. + A_0))
			{
				result = O00O0_oo_.Oo.O_. + A_0;
			}
			else
			{
				result = A_0;
			}
			return result;
		}

		// Token: 0x060047D5 RID: 18389 RVA: 0x001DB858 File Offset: 0x001D9A58
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			if (!OO_00oOO.FileSys.DirectoryExists(O00O0_oo_.Oo.O_.))
			{
				OO_00oOO.FileSys.CreateDirectory(O00O0_oo_.Oo.O_.);
			}
			if (Operators.CompareString(A_0, "", true) > 0 && Operators.CompareString(c.oo0o__o00O._.().FileSystem.GetParentPath(A_0), "", true) > 0 && Operators.CompareString(A_0.Substring(1, 1), ":", true) == 0)
			{
				if ((c.oo0o__o00O._.().FileSystem.GetParentPath(A_0) + "\\").StartsWith(O00O0_oo_.Oo.O_., StringComparison.CurrentCultureIgnoreCase))
				{
					A_0 = A_0.Substring(O00O0_oo_.Oo.O_..Length);
				}
				else if ((c.oo0o__o00O._.().FileSystem.GetParentPath(A_0) + "\\").StartsWith(OO_00oOO.ProjectPath, StringComparison.CurrentCultureIgnoreCase))
				{
					A_0 = A_0.Substring(OO_00oOO.ProjectPath.Length);
				}
				else
				{
					try
					{
						if (c.oo0o__o00O._.().FileSystem.FileExists(O00O0_oo_.Oo.O_. + c.oo0o__o00O._.().FileSystem.GetName(A_0)))
						{
							O\u3002\u3000\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3000 o_u3002_u3000_u3002_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u = new O\u3002\u3000\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3000(O00O0_oo_.Oo.O_. + c.oo0o__o00O._.().FileSystem.GetName(A_0));
							if (o_u3002_u3000_u3002_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.ShowDialog() != DialogResult.OK)
							{
								return "";
							}
							c.oo0o__o00O._.().FileSystem.CopyFile(A_0, o_u3002_u3000_u3002_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.o_0__.oOo__o0., true);
							A_0 = o_u3002_u3000_u3002_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.o_0__.oOo__o0.;
						}
						else
						{
							c.oo0o__o00O._.().FileSystem.CopyFile(A_0, O00O0_oo_.Oo.O_. + c.oo0o__o00O._.().FileSystem.GetName(A_0), true);
						}
					}
					catch (Exception ex)
					{
						return "";
					}
					A_0 = c.oo0o__o00O._.().FileSystem.GetName(A_0);
				}
			}
			return A_0;
		}

		// Token: 0x060047D6 RID: 18390 RVA: 0x001DBA30 File Offset: 0x001D9C30
		internal static void <<EMPTY_NAME>>(System.Windows.Forms.Control A_0)
		{
			for (A_0 = A_0.Parent; A_0 != null; A_0 = A_0.Parent)
			{
				if (A_0 is C1DockingTabPage)
				{
					C1DockingTabPage c1DockingTabPage = (C1DockingTabPage)A_0;
					((C1DockingTab)c1DockingTabPage.Parent).SelectedTab = c1DockingTabPage;
					return;
				}
			}
		}

		// Token: 0x060047D7 RID: 18391 RVA: 0x001DBA74 File Offset: 0x001D9C74
		internal static string <<EMPTY_NAME>>(AggregateEnum A_0)
		{
			string result = "";
			switch (A_0)
			{
			case AggregateEnum.Sum:
				result = "Sum(";
				break;
			case AggregateEnum.Count:
				result = "Count(";
				break;
			case AggregateEnum.Average:
				result = "Avg(";
				break;
			case AggregateEnum.Max:
				result = "Max(";
				break;
			case AggregateEnum.Min:
				result = "Min(";
				break;
			case AggregateEnum.Std:
				result = "StDev(";
				break;
			case AggregateEnum.Var:
				result = "Var(";
				break;
			}
			return result;
		}

		// Token: 0x060047D8 RID: 18392 RVA: 0x001DBAF0 File Offset: 0x001D9CF0
		internal static System.Windows.Forms.Control <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0)
		{
			try
			{
				foreach (object obj in A_0)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control.ContainsFocus)
					{
						if (control.Focused)
						{
							return control;
						}
						if (control.HasChildren)
						{
							return O0_0_O__.oO.0oO_0O.(control.Controls);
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
			return null;
		}

		// Token: 0x060047D9 RID: 18393 RVA: 0x001DBB70 File Offset: 0x001D9D70
		internal static CursorEnum <<EMPTY_NAME>>(Cursor A_0)
		{
			CursorEnum result;
			if (A_0 == Cursors.AppStarting)
			{
				result = CursorEnum.AppStarting;
			}
			else if (A_0 == Cursors.Arrow)
			{
				result = CursorEnum.Arrow;
			}
			else if (A_0 == Cursors.Cross)
			{
				result = CursorEnum.Cross;
			}
			else if (A_0 == Cursors.Default)
			{
				result = CursorEnum.Default;
			}
			else if (A_0 == Cursors.Hand)
			{
				result = CursorEnum.Hand;
			}
			else if (A_0 == Cursors.Help)
			{
				result = CursorEnum.Help;
			}
			else if (A_0 == Cursors.HSplit)
			{
				result = CursorEnum.HSplit;
			}
			else if (A_0 == Cursors.IBeam)
			{
				result = CursorEnum.IBeam;
			}
			else if (A_0 == Cursors.No)
			{
				result = CursorEnum.No;
			}
			else if (A_0 == Cursors.NoMove2D)
			{
				result = CursorEnum.NoMove2D;
			}
			else if (A_0 == Cursors.NoMoveHoriz)
			{
				result = CursorEnum.NoMoveHoriz;
			}
			else if (A_0 == Cursors.NoMoveVert)
			{
				result = CursorEnum.NoMoveVert;
			}
			else if (A_0 == Cursors.PanEast)
			{
				result = CursorEnum.PanEast;
			}
			else if (A_0 == Cursors.PanNE)
			{
				result = CursorEnum.PanNE;
			}
			else if (A_0 == Cursors.PanNorth)
			{
				result = CursorEnum.PanNorth;
			}
			else if (A_0 == Cursors.PanNW)
			{
				result = CursorEnum.PanNW;
			}
			else if (A_0 == Cursors.PanSE)
			{
				result = CursorEnum.PanSE;
			}
			else if (A_0 == Cursors.PanSouth)
			{
				result = CursorEnum.PanSouth;
			}
			else if (A_0 == Cursors.PanSW)
			{
				result = CursorEnum.PanSW;
			}
			else if (A_0 == Cursors.PanWest)
			{
				result = CursorEnum.PanWest;
			}
			else if (A_0 == Cursors.SizeAll)
			{
				result = CursorEnum.SizeAll;
			}
			else if (A_0 == Cursors.SizeNESW)
			{
				result = CursorEnum.SizeNESW;
			}
			else if (A_0 == Cursors.SizeNS)
			{
				result = CursorEnum.SizeNS;
			}
			else if (A_0 == Cursors.SizeNWSE)
			{
				result = CursorEnum.SizeNWSE;
			}
			else if (A_0 == Cursors.SizeWE)
			{
				result = CursorEnum.SizeWE;
			}
			else if (A_0 == Cursors.UpArrow)
			{
				result = CursorEnum.UpArrow;
			}
			else if (A_0 == Cursors.VSplit)
			{
				result = CursorEnum.VSplit;
			}
			else if (A_0 == Cursors.WaitCursor)
			{
				result = CursorEnum.WaitCursor;
			}
			return result;
		}

		// Token: 0x060047DA RID: 18394 RVA: 0x001DBDAC File Offset: 0x001D9FAC
		internal static Cursor <<EMPTY_NAME>>(CursorEnum A_0)
		{
			Cursor result;
			switch (A_0)
			{
			case CursorEnum.AppStarting:
				result = Cursors.AppStarting;
				break;
			case CursorEnum.Arrow:
				result = Cursors.Arrow;
				break;
			case CursorEnum.Cross:
				result = Cursors.Cross;
				break;
			case CursorEnum.Default:
				result = Cursors.Default;
				break;
			case CursorEnum.Hand:
				result = Cursors.Hand;
				break;
			case CursorEnum.Help:
				result = Cursors.Help;
				break;
			case CursorEnum.HSplit:
				result = Cursors.HSplit;
				break;
			case CursorEnum.IBeam:
				result = Cursors.IBeam;
				break;
			case CursorEnum.No:
				result = Cursors.No;
				break;
			case CursorEnum.NoMove2D:
				result = Cursors.NoMove2D;
				break;
			case CursorEnum.NoMoveHoriz:
				result = Cursors.NoMoveHoriz;
				break;
			case CursorEnum.NoMoveVert:
				result = Cursors.NoMoveVert;
				break;
			case CursorEnum.PanEast:
				result = Cursors.PanEast;
				break;
			case CursorEnum.PanNE:
				result = Cursors.PanNE;
				break;
			case CursorEnum.PanNorth:
				result = Cursors.PanNorth;
				break;
			case CursorEnum.PanNW:
				result = Cursors.PanNW;
				break;
			case CursorEnum.PanSE:
				result = Cursors.PanSE;
				break;
			case CursorEnum.PanSouth:
				result = Cursors.PanSouth;
				break;
			case CursorEnum.PanSW:
				result = Cursors.PanNW;
				break;
			case CursorEnum.PanWest:
				result = Cursors.PanWest;
				break;
			case CursorEnum.SizeAll:
				result = Cursors.SizeAll;
				break;
			case CursorEnum.SizeNESW:
				result = Cursors.SizeNESW;
				break;
			case CursorEnum.SizeNS:
				result = Cursors.SizeNS;
				break;
			case CursorEnum.SizeNWSE:
				result = Cursors.SizeNWSE;
				break;
			case CursorEnum.SizeWE:
				result = Cursors.SizeWE;
				break;
			case CursorEnum.UpArrow:
				result = Cursors.UpArrow;
				break;
			case CursorEnum.VSplit:
				result = Cursors.VSplit;
				break;
			case CursorEnum.WaitCursor:
				result = Cursors.WaitCursor;
				break;
			default:
				result = Cursors.Default;
				break;
			}
			return result;
		}

		// Token: 0x060047DB RID: 18395 RVA: 0x001DBF44 File Offset: 0x001DA144
		internal static bool <<EMPTY_NAME>>()
		{
			bool result;
			if (OO_00oOO.User.Type == UserTypeEnum.Developer)
			{
				result = true;
			}
			else if (O00O0_oo_.O__o00o0.Ooo..DisableDevelop)
			{
				MessageBox.Show("本项目的开发功能已经关闭，您无法使用此功能！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060047DC RID: 18396 RVA: 0x001DBF87 File Offset: 0x001DA187
		internal static void <<EMPTY_NAME>>()
		{
			Process.Start("iexplore.exe", "http://www.foxtable.com");
		}

		// Token: 0x060047DD RID: 18397 RVA: 0x001DBF9C File Offset: 0x001DA19C
		internal static void <<EMPTY_NAME>>()
		{
			int num;
			int num4;
			object obj3;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				IEnumerator<Table> enumerator = OO_00oOO.Tables.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Table table = enumerator.Current;
					IL_1E:
					num2 = 3;
					table.foxGrid.Enabled = false;
					IL_2D:
					num2 = 4;
					IEnumerator enumerator2 = ((IEnumerable)table.foxGrid.Styles).GetEnumerator();
					while (enumerator2.MoveNext())
					{
						object obj = enumerator2.Current;
						CellStyle cellStyle = (CellStyle)obj;
						IL_52:
						num2 = 5;
						cellStyle.ForeColor = Color.Gray;
						IL_60:
						num2 = 6;
					}
					IL_6B:
					num2 = 7;
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
					IL_82:
					num2 = 8;
				}
				IL_8C:
				num2 = 9;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_98:
				num2 = 10;
				IEnumerator<Foxtable.WinForm.Form> enumerator3 = OO_00oOO.Forms.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					Foxtable.WinForm.Form form = enumerator3.Current;
					IL_B2:
					num2 = 11;
					if (form.Opened)
					{
						IL_BE:
						num2 = 12;
						form.Pane.Enabled = false;
					}
					IL_CE:
					num2 = 13;
				}
				IL_DA:
				num2 = 14;
				if (enumerator3 != null)
				{
					enumerator3.Dispose();
				}
				IL_E8:
				num2 = 15;
				IEnumerator enumerator4 = Main.O0.oOO00..oOo_Oo.0Oooo.().Tabs.GetEnumerator();
				while (enumerator4.MoveNext())
				{
					object obj2 = enumerator4.Current;
					RibbonTab ribbonTab = (RibbonTab)obj2;
					IL_111:
					num2 = 16;
					ribbonTab.Enabled = false;
					IL_11C:
					num2 = 17;
				}
				IL_128:
				num2 = 18;
				if (enumerator4 is IDisposable)
				{
					(enumerator4 as IDisposable).Dispose();
				}
				IL_140:
				num2 = 19;
				Main.O0.oOO00..oOo_Oo.0Oooo.().Qat.Enabled = false;
				IL_158:
				num2 = 20;
				Main.O0.oOO00..oOo_Oo.0Oooo.().ConfigToolBar.Enabled = false;
				IL_170:
				num2 = 21;
				Main.O0.oOO00..oOo_Oo.0Oooo.().ApplicationMenu.Enabled = false;
				IL_188:
				num2 = 22;
				O00O0_oo_.OO_0.0o. = Ooo_.O._00o.("", "", O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false, "", true);
				IL_1BA:
				num2 = 23;
				OO_00oOO.SystemReady = false;
				IL_1C3:
				goto IL_275;
				IL_1C8:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_236:
				goto IL_26A;
				IL_238:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_248:;
			}
			catch when (endfilter(obj3 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_238;
			}
			IL_26A:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_275:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060047DE RID: 18398 RVA: 0x001DC244 File Offset: 0x001DA444
		internal static void <<EMPTY_NAME>>(Exception A_0)
		{
			ShowErrorMessageEventArgs showErrorMessageEventArgs = new ShowErrorMessageEventArgs(A_0, "");
			if (O00O0_oo_.O___.O_0OoO. != null)
			{
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeShowErrorMessage", new object[]
				{
					showErrorMessageEventArgs
				}, true, "项目", false);
			}
		}

		// Token: 0x060047DF RID: 18399 RVA: 0x001DC285 File Offset: 0x001DA485
		internal static void <<EMPTY_NAME>>(Exception A_0, string A_1 = "")
		{
			if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
			{
				OO_00oOO.BaseMainForm.Invoke(new O0_0_O__.o_0o__o_(O0_0_O__.oO.oO_o__.), new object[]
				{
					A_0,
					A_1
				});
			}
		}

		// Token: 0x060047E0 RID: 18400 RVA: 0x001DC2C0 File Offset: 0x001DA4C0
		internal static void <<EMPTY_NAME>>(Exception A_0, string A_1 = "")
		{
			ShowErrorMessageEventArgs showErrorMessageEventArgs = new ShowErrorMessageEventArgs(A_0, A_1);
			if (O00O0_oo_.O___.O_0OoO. != null)
			{
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeShowErrorMessage", new object[]
				{
					showErrorMessageEventArgs
				}, true, "项目", false);
			}
			if (!showErrorMessageEventArgs.Cancel)
			{
				Main.O0.oOO00. = SplashFormStateEnum.Hide;
				new O\u3002\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3002\u3000\u3000(A_1, A_0)
				{
					TopMost = true
				}.ShowDialog();
			}
		}

		// Token: 0x060047E1 RID: 18401 RVA: 0x001DC320 File Offset: 0x001DA520
		internal static Image <<EMPTY_NAME>>(C1FlexGrid A_0, CheckEnum A_1)
		{
			switch (A_1)
			{
			case CheckEnum.Checked:
			case CheckEnum.TSChecked:
				return A_0.Glyphs[GlyphEnum.Checked];
			case CheckEnum.Unchecked:
			case CheckEnum.TSUnchecked:
				return A_0.Glyphs[GlyphEnum.Unchecked];
			case CheckEnum.TSGrayed:
				return A_0.Glyphs[GlyphEnum.Grayed];
			}
			return null;
		}

		// Token: 0x060047E2 RID: 18402 RVA: 0x001DC384 File Offset: 0x001DA584
		internal static void <<EMPTY_NAME>>()
		{
			DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
			{
				"Variables",
				oooOo.OooO0O_OO_O.o.
			});
			checked
			{
				if (dataRow != null && !dataRow.IsNull("Config"))
				{
					string[] array = Conversions.ToString(dataRow["Config"]).Split(new char[]
					{
						'\r',
						'\n'
					}, StringSplitOptions.RemoveEmptyEntries);
					for (int i = 0; i < array.Length; i++)
					{
						string[] array2 = array[i].Split(new char[]
						{
							'\t'
						});
						string left = array2[1];
						if (Operators.CompareString(left, "String", true) == 0)
						{
							OO_00oOO.Vars.Add(array2[0], typeof(string), array2[2]);
						}
						else if (Operators.CompareString(left, "Date", true) == 0)
						{
							OO_00oOO.Vars.Add(array2[0], typeof(DateTime), array2[2]);
						}
						else if (Operators.CompareString(left, "Boolean", true) == 0)
						{
							OO_00oOO.Vars.Add(array2[0], typeof(bool), array2[2]);
						}
						else if (Operators.CompareString(left, "Integer", true) == 0)
						{
							OO_00oOO.Vars.Add(array2[0], typeof(int), array2[2]);
						}
						else if (Operators.CompareString(left, "Long", true) == 0)
						{
							OO_00oOO.Vars.Add(array2[0], typeof(long), array2[2]);
						}
						else if (Operators.CompareString(left, "Single", true) == 0)
						{
							OO_00oOO.Vars.Add(array2[0], typeof(float), array2[2]);
						}
						else if (Operators.CompareString(left, "Double", true) == 0)
						{
							OO_00oOO.Vars.Add(array2[0], typeof(double), array2[2]);
						}
						else if (Operators.CompareString(left, "Decimal", true) == 0)
						{
							OO_00oOO.Vars.Add(array2[0], typeof(decimal), array2[2]);
						}
					}
				}
			}
		}

		// Token: 0x060047E3 RID: 18403 RVA: 0x001DC594 File Offset: 0x001DA794
		internal static bool <<EMPTY_NAME>>(object A_0, PropertyDescriptor A_1)
		{
			int num;
			bool result;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				string category = A_1.Category;
				IL_11:
				num2 = 3;
				string name = A_1.Name;
				IL_1B:
				num2 = 4;
				if (!(A_0 is DataColumnProperty))
				{
					goto IL_7E2;
				}
				IL_28:
				num2 = 5;
				DataColumnProperty dataColumnProperty = (DataColumnProperty)A_0;
				IL_32:
				num2 = 6;
				DataCol o_.OOOo. = dataColumnProperty.O_.OOOo.;
				IL_3C:
				num2 = 7;
				string left = name;
				IL_42:
				num2 = 9;
				if (Operators.CompareString(left, "EditMask", true) != 0)
				{
					goto IL_9E;
				}
				IL_54:
				num2 = 10;
				if (dataColumnProperty.O_.OOOo..DataType == typeof(string) && dataColumnProperty.O_.OOOo..MaxLength != -1 && dataColumnProperty.O_.OOOo..MaxLength <= 255)
				{
					goto IL_7DA;
				}
				IL_94:
				num2 = 11;
				result = false;
				goto IL_22A4;
				IL_9E:
				num2 = 13;
				if (Operators.CompareString(left, "BooleanFormat", true) != 0)
				{
					goto IL_D8;
				}
				IL_B0:
				num2 = 14;
				if (dataColumnProperty.O_.OOOo..DataType == typeof(bool))
				{
					goto IL_7DA;
				}
				IL_CE:
				num2 = 15;
				result = false;
				goto IL_22A4;
				IL_D8:
				num2 = 17;
				if (Operators.CompareString(left, "DateTimeFormat", true) != 0)
				{
					goto IL_112;
				}
				IL_EA:
				num2 = 18;
				if (dataColumnProperty.O_.OOOo..DataType == typeof(DateTime))
				{
					goto IL_7DA;
				}
				IL_108:
				num2 = 19;
				result = false;
				goto IL_22A4;
				IL_112:
				num2 = 21;
				if (Operators.CompareString(left, "FixedDigits", true) != 0)
				{
					goto IL_167;
				}
				IL_124:
				num2 = 22;
				if (dataColumnProperty.O_.OOOo..DataType == typeof(int) || dataColumnProperty.O_.OOOo..DataType == typeof(long))
				{
					goto IL_7DA;
				}
				IL_15D:
				num2 = 23;
				result = false;
				goto IL_22A4;
				IL_167:
				num2 = 25;
				if (Operators.CompareString(left, "PercentStyle", true) != 0 && Operators.CompareString(left, "FixedDecimals", true) != 0 && Operators.CompareString(left, "Decimals", true) != 0)
				{
					goto IL_206;
				}
				IL_197:
				num2 = 26;
				if (dataColumnProperty.O_.OOOo..DataType == typeof(float) || dataColumnProperty.O_.OOOo..DataType == typeof(double) || dataColumnProperty.O_.OOOo..DataType == typeof(decimal))
				{
					goto IL_1EC;
				}
				IL_1E2:
				num2 = 27;
				result = false;
				goto IL_22A4;
				IL_1EC:
				num2 = 29;
				if (dataColumnProperty.ExtendColumnType != ExtendColumnTypeEnum.时段)
				{
					goto IL_7DA;
				}
				IL_1FC:
				num2 = 30;
				result = false;
				goto IL_22A4;
				IL_206:
				num2 = 32;
				if (Operators.CompareString(left, "ThousandSeparator", true) != 0 && Operators.CompareString(left, "CurrencySymbol", true) != 0 && Operators.CompareString(left, "ShowCurrencySymbol", true) != 0)
				{
					goto IL_30E;
				}
				IL_239:
				num2 = 33;
				if (dataColumnProperty.O_.OOOo..DataType == typeof(float) || dataColumnProperty.O_.OOOo..DataType == typeof(double) || dataColumnProperty.O_.OOOo..DataType == typeof(decimal) || dataColumnProperty.O_.OOOo..DataType == typeof(long) || dataColumnProperty.O_.OOOo..DataType == typeof(int) || dataColumnProperty.O_.OOOo..DataType == typeof(short) || dataColumnProperty.O_.OOOo..DataType == typeof(byte))
				{
					goto IL_2F4;
				}
				IL_2EA:
				num2 = 34;
				result = false;
				goto IL_22A4;
				IL_2F4:
				num2 = 36;
				if (dataColumnProperty.ExtendColumnType != ExtendColumnTypeEnum.时段)
				{
					goto IL_7DA;
				}
				IL_304:
				num2 = 37;
				result = false;
				goto IL_22A4;
				IL_30E:
				num2 = 39;
				if (Operators.CompareString(left, "ExtendColumnType", true) != 0)
				{
					goto IL_37E;
				}
				IL_320:
				num2 = 40;
				if (dataColumnProperty.O_.OOOo..DataType == typeof(int) || dataColumnProperty.O_.OOOo..DataType == typeof(string) || dataColumnProperty.O_.OOOo..DataType == typeof(double))
				{
					goto IL_7DA;
				}
				IL_374:
				num2 = 41;
				result = false;
				goto IL_22A4;
				IL_37E:
				num2 = 43;
				if (Operators.CompareString(left, "Remote", true) != 0 && Operators.CompareString(left, "AutoDeleteAttachFile", true) != 0)
				{
					goto IL_3E5;
				}
				IL_39F:
				num2 = 44;
				if ((dataColumnProperty.ExtendColumnType == ExtendColumnTypeEnum.文件 || dataColumnProperty.ExtendColumnType == ExtendColumnTypeEnum.多文件 || dataColumnProperty.ExtendColumnType == ExtendColumnTypeEnum.图片) && dataColumnProperty.O_.OOOo..DataType == typeof(string))
				{
					goto IL_7DA;
				}
				IL_3DB:
				num2 = 45;
				result = false;
				goto IL_22A4;
				IL_3E5:
				num2 = 47;
				if (Operators.CompareString(left, "Host", true) != 0 && Operators.CompareString(left, "Account", true) != 0 && Operators.CompareString(left, "Password", true) != 0 && Operators.CompareString(left, "RootDir", true) != 0 && Operators.CompareString(left, "UTF8", true) != 0 && Operators.CompareString(left, "AutoDownload", true) != 0 && Operators.CompareString(left, "AutoUpdate", true) != 0 && Operators.CompareString(left, "Port", true) != 0)
				{
					goto IL_4DB;
				}
				IL_460:
				num2 = 48;
				if ((dataColumnProperty.ExtendColumnType == ExtendColumnTypeEnum.文件 || dataColumnProperty.ExtendColumnType == ExtendColumnTypeEnum.多文件 || dataColumnProperty.ExtendColumnType == ExtendColumnTypeEnum.图片) && dataColumnProperty.O_.OOOo..DataType == typeof(string) && dataColumnProperty.Remote)
				{
					goto IL_4AC;
				}
				IL_4A2:
				num2 = 49;
				result = false;
				goto IL_22A4;
				IL_4AC:
				num2 = 51;
				if (Operators.CompareString(name, "AutoDownload", true) != 0)
				{
					goto IL_7DA;
				}
				IL_4C1:
				num2 = 52;
				if (dataColumnProperty.ExtendColumnType == ExtendColumnTypeEnum.图片)
				{
					goto IL_7DA;
				}
				IL_4D1:
				num2 = 53;
				result = false;
				goto IL_22A4;
				IL_4DB:
				num2 = 55;
				if (Operators.CompareString(left, "AutoCopyAttachFile", true) != 0 && Operators.CompareString(left, "FileFilter", true) != 0 && Operators.CompareString(left, "FolderName", true) != 0 && Operators.CompareString(left, "SourceFolder", true) != 0)
				{
					goto IL_569;
				}
				IL_51A:
				num2 = 56;
				if ((dataColumnProperty.ExtendColumnType == ExtendColumnTypeEnum.文件 || dataColumnProperty.ExtendColumnType == ExtendColumnTypeEnum.多文件 || dataColumnProperty.ExtendColumnType == ExtendColumnTypeEnum.图片) && dataColumnProperty.O_.OOOo..DataType == typeof(string) && !dataColumnProperty.Remote)
				{
					goto IL_7DA;
				}
				IL_55F:
				num2 = 57;
				result = false;
				goto IL_22A4;
				IL_569:
				num2 = 59;
				if (Operators.CompareString(left, "DockImage", true) != 0 && Operators.CompareString(left, "DockArea", true) != 0 && Operators.CompareString(left, "DockTitle", true) != 0 && Operators.CompareString(left, "AutoOpen", true) != 0 && Operators.CompareString(left, "AutoHide", true) != 0 && Operators.CompareString(left, "ShowCaption", true) != 0 && Operators.CompareString(left, "AllowClose", true) != 0)
				{
					goto IL_633;
				}
				IL_5D5:
				num2 = 60;
				if ((dataColumnProperty.ExtendColumnType == ExtendColumnTypeEnum.多文件 || dataColumnProperty.ExtendColumnType == ExtendColumnTypeEnum.图片 || dataColumnProperty.O_.OOOo..MaxLength < 0 || dataColumnProperty.O_.OOOo..MaxLength > 255) && dataColumnProperty.O_.OOOo..DataType == typeof(string))
				{
					goto IL_7DA;
				}
				IL_629:
				num2 = 61;
				result = false;
				goto IL_22A4;
				IL_633:
				num2 = 63;
				if (Operators.CompareString(left, "UsetBuildInEditor", true) != 0)
				{
					goto IL_760;
				}
				IL_648:
				num2 = 64;
				if (dataColumnProperty.O_.OOOo..DataType == typeof(float) || dataColumnProperty.O_.OOOo..DataType == typeof(double) || dataColumnProperty.O_.OOOo..DataType == typeof(decimal) || dataColumnProperty.O_.OOOo..DataType == typeof(long) || dataColumnProperty.O_.OOOo..DataType == typeof(int) || dataColumnProperty.O_.OOOo..DataType == typeof(short) || dataColumnProperty.O_.OOOo..DataType == typeof(byte) || dataColumnProperty.O_.OOOo..DataType == typeof(DateTime))
				{
					goto IL_71E;
				}
				IL_714:
				num2 = 65;
				result = false;
				goto IL_22A4;
				IL_71E:
				num2 = 66;
				if (dataColumnProperty.O_.OOOo..DataType != typeof(DateTime))
				{
					goto IL_7DA;
				}
				IL_73C:
				num2 = 67;
				if (dataColumnProperty.DateTimeFormat != DateTimeFormatEnum.Time && dataColumnProperty.DateTimeFormat != DateTimeFormatEnum.LongTime)
				{
					goto IL_7DA;
				}
				IL_756:
				num2 = 68;
				result = false;
				goto IL_22A4;
				IL_760:
				num2 = 70;
				if (Operators.CompareString(left, "DataMapType", true) != 0 && Operators.CompareString(left, "ImageMapType", true) != 0 && Operators.CompareString(left, "ItemSpacing", true) != 0)
				{
					goto IL_7AC;
				}
				IL_790:
				num2 = 71;
				if (dataColumnProperty.O_.OOOo..ExtendColumnType != ExtendColumnTypeEnum.多值字段)
				{
					goto IL_7DA;
				}
				IL_7A2:
				num2 = 72;
				result = false;
				goto IL_22A4;
				IL_7AC:
				num2 = 74;
				if (Operators.CompareString(left, "Separator", true) != 0)
				{
					goto IL_7DA;
				}
				IL_7BE:
				num2 = 75;
				if (dataColumnProperty.O_.OOOo..ExtendColumnType == ExtendColumnTypeEnum.多值字段)
				{
					goto IL_7DA;
				}
				IL_7D0:
				num2 = 76;
				result = false;
				goto IL_22A4;
				IL_7DA:
				dataColumnProperty = null;
				goto IL_229C;
				IL_7E2:
				num2 = 79;
				if (!(A_0 is TableGridProperty))
				{
					goto IL_9C1;
				}
				IL_7F0:
				num2 = 80;
				TableGridProperty tableGridProperty = (TableGridProperty)A_0;
				IL_7FB:
				num2 = 81;
				string left2 = name;
				IL_802:
				num2 = 83;
				if (Operators.CompareString(left2, "Connection", true) != 0 && Operators.CompareString(left2, "SelectString", true) != 0)
				{
					goto IL_83C;
				}
				IL_823:
				num2 = 84;
				if (tableGridProperty.TableType != TableTypeEnum.Normal)
				{
					goto IL_8CD;
				}
				IL_832:
				num2 = 85;
				result = false;
				goto IL_22A4;
				IL_83C:
				num2 = 87;
				if (Operators.CompareString(left2, "RelationTable", true) != 0 && Operators.CompareString(left2, "IsCopy", true) != 0)
				{
					goto IL_873;
				}
				IL_85D:
				num2 = 88;
				if (tableGridProperty.TableType == TableTypeEnum.Normal)
				{
					goto IL_8CD;
				}
				IL_869:
				num2 = 89;
				result = false;
				goto IL_22A4;
				IL_873:
				num2 = 91;
				if (Operators.CompareString(left2, "AllowEdit", true) != 0)
				{
					goto IL_89C;
				}
				IL_885:
				num2 = 92;
				if (tableGridProperty.TableType != TableTypeEnum.SQLQuery)
				{
					goto IL_8CD;
				}
				IL_892:
				num2 = 93;
				result = false;
				goto IL_22A4;
				IL_89C:
				num2 = 95;
				if (Operators.CompareString(left2, "Font", true) != 0)
				{
					goto IL_8CD;
				}
				IL_8AE:
				num2 = 96;
				if (tableGridProperty.TableType != TableTypeEnum.Normal || tableGridProperty.IsCopy)
				{
					goto IL_8CD;
				}
				IL_8C3:
				num2 = 97;
				result = false;
				goto IL_22A4;
				IL_8CD:
				num2 = 98;
				if (A_1 == null || !oo0_0OO00O.o0___00_oo_.o.(A_1))
				{
					goto IL_9B9;
				}
				IL_8E1:
				num2 = 99;
				if (tableGridProperty.TableType != TableTypeEnum.Normal)
				{
					goto IL_9B9;
				}
				IL_8F0:
				num2 = 100;
				if (!tableGridProperty.IsCopy)
				{
					goto IL_9AF;
				}
				IL_8FF:
				num2 = 101;
				string left3 = name;
				IL_906:
				num2 = 103;
				if (Operators.CompareString(left3, "CurrentChanged", true) == 0 || Operators.CompareString(left3, "PositionChanged", true) == 0 || Operators.CompareString(left3, "DoubleClick", true) == 0 || Operators.CompareString(left3, "KeyUp", true) == 0 || Operators.CompareString(left3, "KeyDown", true) == 0 || Operators.CompareString(left3, "BeforeCheckRow", true) == 0 || Operators.CompareString(left3, "AfterCheckRow", true) == 0 || Operators.CompareString(left3, "AfterScroll", true) == 0 || Operators.CompareString(left3, "Click", true) == 0 || Operators.CompareString(left3, "DoubleClickRowHeader", true) == 0)
				{
					goto IL_9B9;
				}
				IL_9A5:
				num2 = 105;
				result = false;
				goto IL_22A4;
				IL_9AF:
				num2 = 107;
				result = false;
				goto IL_22A4;
				IL_9B9:
				tableGridProperty = null;
				goto IL_229C;
				IL_9C1:
				num2 = 110;
				if (!(A_0 is FormProperty))
				{
					goto IL_C7D;
				}
				IL_9CF:
				num2 = 111;
				FormProperty formProperty = (FormProperty)A_0;
				IL_9DA:
				num2 = 112;
				string left4 = category;
				IL_9E1:
				num2 = 114;
				if (Operators.CompareString(left4, "停靠", true) != 0)
				{
					goto IL_A4A;
				}
				IL_9F3:
				num2 = 115;
				if (Operators.CompareString(A_1.Name, "DockTitle", true) != 0)
				{
					goto IL_A23;
				}
				IL_A09:
				num2 = 116;
				if (formProperty.FormStyle == FormStyleEnum.停靠)
				{
					goto IL_C75;
				}
				IL_A19:
				num2 = 117;
				result = false;
				goto IL_22A4;
				IL_A23:
				num2 = 119;
				if (formProperty.FormStyle == FormStyleEnum.停靠 || formProperty.FormStyle == FormStyleEnum.共有)
				{
					goto IL_C75;
				}
				IL_A40:
				num2 = 120;
				result = false;
				goto IL_22A4;
				IL_A4A:
				num2 = 122;
				if (Operators.CompareString(left4, "位置", true) != 0 && Operators.CompareString(left4, "行为", true) != 0)
				{
					goto IL_ACE;
				}
				IL_A6B:
				num2 = 123;
				if (formProperty.FormStyle == FormStyleEnum.独立 || formProperty.FormStyle == FormStyleEnum.模式 || formProperty.FormStyle == FormStyleEnum.PopupForm)
				{
					goto IL_C75;
				}
				IL_A95:
				num2 = 124;
				if (Operators.CompareString(A_1.Name, "Height", true) == 0 || Operators.CompareString(A_1.Name, "Width", true) == 0)
				{
					goto IL_C75;
				}
				IL_AC4:
				num2 = 125;
				result = false;
				goto IL_22A4;
				IL_ACE:
				num2 = 127;
				string name2 = A_1.Name;
				IL_AD9:
				num2 = 129;
				if (Operators.CompareString(name2, "ShowIcon", true) != 0 && Operators.CompareString(name2, "ControlBox", true) != 0)
				{
					goto IL_B37;
				}
				IL_AFD:
				num2 = 130;
				if (formProperty.FormStyle == FormStyleEnum.独立 || formProperty.FormStyle == FormStyleEnum.模式 || formProperty.FormStyle == FormStyleEnum.PopupForm)
				{
					goto IL_C75;
				}
				IL_B2A:
				num2 = 131;
				result = false;
				goto IL_22A4;
				IL_B37:
				num2 = 133;
				if (Operators.CompareString(name2, "MaximizeBox", true) != 0 && Operators.CompareString(name2, "MinimizeBox", true) != 0 && Operators.CompareString(name2, "ResizingControl", true) != 0 && Operators.CompareString(name2, "ResizingFont", true) != 0 && Operators.CompareString(name2, "AutoLayout", true) != 0)
				{
					goto IL_BB5;
				}
				IL_B88:
				num2 = 134;
				if (formProperty.FormStyle == FormStyleEnum.独立 || formProperty.FormStyle == FormStyleEnum.模式)
				{
					goto IL_C75;
				}
				IL_BA8:
				num2 = 135;
				result = false;
				goto IL_22A4;
				IL_BB5:
				num2 = 137;
				if (Operators.CompareString(name2, "TabAlignment", true) != 0)
				{
					goto IL_BE9;
				}
				IL_BCA:
				num2 = 138;
				if (formProperty.FormStyle == FormStyleEnum.并列)
				{
					goto IL_C75;
				}
				IL_BDC:
				num2 = 139;
				result = false;
				goto IL_22A4;
				IL_BE9:
				num2 = 141;
				if (Operators.CompareString(name2, "AutoOpen", true) != 0)
				{
					goto IL_C25;
				}
				IL_BFE:
				num2 = 142;
				if (formProperty.FormStyle != FormStyleEnum.模式 && formProperty.FormStyle != FormStyleEnum.DropDownForm)
				{
					goto IL_C75;
				}
				IL_C18:
				num2 = 143;
				result = false;
				goto IL_22A4;
				IL_C25:
				num2 = 145;
				if (Operators.CompareString(name2, "DropDownOpened", true) != 0 && Operators.CompareString(name2, "DropDownOpening", true) != 0 && Operators.CompareString(name2, "DropDownClosed", true) != 0)
				{
					goto IL_C75;
				}
				IL_C58:
				num2 = 146;
				if (formProperty.FormStyle == FormStyleEnum.DropDownForm)
				{
					goto IL_C75;
				}
				IL_C68:
				num2 = 147;
				result = false;
				goto IL_22A4;
				IL_C75:
				formProperty = null;
				goto IL_229C;
				IL_C7D:
				num2 = 150;
				if (!(A_0 is BarCodeProperty) && !(A_0 is BarcodeProfessionalProperty))
				{
					goto IL_1489;
				}
				IL_C96:
				num2 = 151;
				if (!(A_0 is BarCodeProperty))
				{
					goto IL_CC3;
				}
				IL_CA4:
				num2 = 152;
				BarCodeProperty barCodeProperty = (BarCodeProperty)A_0;
				IL_CB2:
				num2 = 153;
				Symbology symbology = barCodeProperty.Symbology;
				goto IL_CE0;
				IL_CC3:
				num2 = 155;
				BarcodeProfessionalProperty barcodeProfessionalProperty = (BarcodeProfessionalProperty)A_0;
				IL_CD1:
				num2 = 156;
				symbology = barcodeProfessionalProperty.Symbology;
				IL_CE0:
				num2 = 157;
				string left5 = category;
				IL_CEA:
				num2 = 159;
				if (Operators.CompareString(left5, "条码设置 - AztecCode", true) != 0)
				{
					goto IL_D1B;
				}
				IL_CFF:
				num2 = 160;
				if (symbology == Symbology.AztecCode)
				{
					goto IL_229C;
				}
				IL_D0E:
				num2 = 161;
				result = false;
				goto IL_22A4;
				IL_D1B:
				num2 = 163;
				if (Operators.CompareString(left5, "条码设置 - Codabar", true) != 0)
				{
					goto IL_D4A;
				}
				IL_D30:
				num2 = 164;
				if (symbology == Symbology.Codabar)
				{
					goto IL_229C;
				}
				IL_D3D:
				num2 = 165;
				result = false;
				goto IL_22A4;
				IL_D4A:
				num2 = 167;
				if (Operators.CompareString(left5, "条码设置 - Code128", true) != 0)
				{
					goto IL_D7A;
				}
				IL_D5F:
				num2 = 168;
				if (symbology == Symbology.Code128)
				{
					goto IL_229C;
				}
				IL_D6D:
				num2 = 169;
				result = false;
				goto IL_22A4;
				IL_D7A:
				num2 = 171;
				if (Operators.CompareString(left5, "条码设置 - Code16K", true) != 0)
				{
					goto IL_DAA;
				}
				IL_D8F:
				num2 = 172;
				if (symbology == Symbology.Code16k)
				{
					goto IL_229C;
				}
				IL_D9D:
				num2 = 173;
				result = false;
				goto IL_22A4;
				IL_DAA:
				num2 = 175;
				if (Operators.CompareString(left5, "条码设置 - DataMatrix", true) != 0)
				{
					goto IL_DDA;
				}
				IL_DBF:
				num2 = 176;
				if (symbology == Symbology.DataMatrix)
				{
					goto IL_229C;
				}
				IL_DCD:
				num2 = 177;
				result = false;
				goto IL_22A4;
				IL_DDA:
				num2 = 179;
				if (Operators.CompareString(left5, "条码设置 - Ean And Upc", true) != 0)
				{
					goto IL_E72;
				}
				IL_DF2:
				num2 = 180;
				if (symbology <= Symbology.UpcA)
				{
					switch (symbology)
					{
					case Symbology.Ean8:
					case Symbology.Ean13:
					case Symbology.Isbn:
						goto IL_229C;
					case Symbology.Industrial2of5:
					case Symbology.Interleaved2of5:
						break;
					default:
						if (symbology == Symbology.UpcA)
						{
							goto IL_229C;
						}
						break;
					}
				}
				else
				{
					if (symbology == Symbology.UpcE)
					{
						goto IL_229C;
					}
					switch (symbology)
					{
					case Symbology.EanVelocity:
					case Symbology.Jan8:
					case Symbology.Jan13:
					case Symbology.Ean99:
					case Symbology.Issn:
					case Symbology.Ismn:
						goto IL_229C;
					}
				}
				IL_E65:
				num2 = 193;
				result = false;
				goto IL_22A4;
				IL_E72:
				num2 = 196;
				if (Operators.CompareString(left5, "条码设置 - ExpandedStacked", true) != 0)
				{
					goto IL_EB2;
				}
				IL_E87:
				num2 = 197;
				if (!(symbology != Symbology.GS1DataBarExpandedStacked & symbology != Symbology.RssExpandedStacked))
				{
					goto IL_229C;
				}
				IL_EA5:
				num2 = 198;
				result = false;
				goto IL_22A4;
				IL_EB2:
				num2 = 200;
				if (Operators.CompareString(left5, "条码设置 - HIBC", true) != 0)
				{
					goto IL_EF4;
				}
				IL_EC7:
				num2 = 201;
				switch (symbology)
				{
				case Symbology.HibcLic39:
				case Symbology.HibcLic128:
				case Symbology.HibcPas39:
				case Symbology.HibcPas128:
					IL_229C:
					num2 = 525;
					result = true;
					goto IL_22A4;
				default:
					IL_EE7:
					num2 = 207;
					result = false;
					goto IL_22A4;
				}
				IL_EF4:
				num2 = 210;
				if (Operators.CompareString(left5, "条码设置 - ISBT", true) != 0)
				{
					goto IL_F25;
				}
				IL_F09:
				num2 = 211;
				if (symbology == Symbology.Isbt128)
				{
					goto IL_229C;
				}
				IL_F18:
				num2 = 212;
				result = false;
				goto IL_22A4;
				IL_F25:
				num2 = 214;
				if (Operators.CompareString(left5, "条码设置 - MaxiCode", true) != 0)
				{
					goto IL_F56;
				}
				IL_F3A:
				num2 = 215;
				if (symbology == Symbology.MaxiCode)
				{
					goto IL_229C;
				}
				IL_F49:
				num2 = 216;
				result = false;
				goto IL_22A4;
				IL_F56:
				num2 = 218;
				if (Operators.CompareString(left5, "条码设置 - MSI", true) != 0)
				{
					goto IL_F87;
				}
				IL_F6B:
				num2 = 219;
				if (symbology == Symbology.Msi)
				{
					goto IL_229C;
				}
				IL_F7A:
				num2 = 220;
				result = false;
				goto IL_22A4;
				IL_F87:
				num2 = 222;
				if (Operators.CompareString(left5, "条码设置 - PDF417", true) != 0)
				{
					goto IL_1055;
				}
				IL_F9F:
				num2 = 223;
				string left6 = name;
				IL_FA9:
				num2 = 225;
				if (Operators.CompareString(left6, "MicroPdf417Version", true) != 0)
				{
					goto IL_FD7;
				}
				IL_FBE:
				num2 = 226;
				if (symbology == Symbology.MicroPdf417)
				{
					goto IL_1023;
				}
				IL_FCA:
				num2 = 227;
				result = false;
				goto IL_22A4;
				IL_FD7:
				num2 = 229;
				if (Operators.CompareString(left6, "Pdf417FileId", true) != 0 && Operators.CompareString(left6, "Pdf417SegmentCount", true) != 0 && Operators.CompareString(left6, "Pdf417SegmentIndex", true) != 0)
				{
					goto IL_1023;
				}
				IL_100A:
				num2 = 230;
				if (symbology == Symbology.MacroPdf417)
				{
					goto IL_1023;
				}
				IL_1016:
				num2 = 231;
				result = false;
				goto IL_22A4;
				IL_1023:
				num2 = 232;
				if (symbology == Symbology.Pdf417)
				{
					goto IL_229C;
				}
				switch (symbology)
				{
				case Symbology.CompactPdf417:
				case Symbology.MacroPdf417:
				case Symbology.MicroPdf417:
					goto IL_229C;
				default:
					IL_1048:
					num2 = 238;
					result = false;
					goto IL_22A4;
				}
				IL_1055:
				num2 = 241;
				if (Operators.CompareString(left5, "条码设置 - Pharmacode", true) != 0)
				{
					goto IL_1086;
				}
				IL_106A:
				num2 = 242;
				if (symbology == Symbology.Pharmacode)
				{
					goto IL_229C;
				}
				IL_1079:
				num2 = 243;
				result = false;
				goto IL_22A4;
				IL_1086:
				num2 = 245;
				if (Operators.CompareString(left5, "条码设置 - Planet", true) != 0)
				{
					goto IL_10B7;
				}
				IL_109B:
				num2 = 246;
				if (symbology == Symbology.Planet)
				{
					goto IL_229C;
				}
				IL_10AA:
				num2 = 247;
				result = false;
				goto IL_22A4;
				IL_10B7:
				num2 = 249;
				if (Operators.CompareString(left5, "条码设置 - Postal 4-State", true) != 0)
				{
					goto IL_1136;
				}
				IL_10CC:
				num2 = 250;
				if (Operators.CompareString(name, "Postal4StateAddStartStopChar", true) != 0)
				{
					goto IL_1100;
				}
				IL_10E1:
				num2 = 251;
				if (symbology == Symbology.SingaporePost || symbology == Symbology.RoyalMail)
				{
					goto IL_1100;
				}
				IL_10F3:
				num2 = 252;
				result = false;
				goto IL_22A4;
				IL_1100:
				num2 = 253;
				switch (symbology)
				{
				case Symbology.UspsOneCode4CB:
				case Symbology.RoyalMail:
				case Symbology.AustraliaPost:
				case Symbology.RoyalTpgPostKix:
					goto IL_229C;
				default:
					if (symbology == Symbology.SingaporePost)
					{
						goto IL_229C;
					}
					IL_1129:
					num2 = 260;
					result = false;
					goto IL_22A4;
				}
				IL_1136:
				num2 = 263;
				if (Operators.CompareString(left5, "条码设置 - Postnet", true) != 0)
				{
					goto IL_1167;
				}
				IL_114B:
				num2 = 264;
				if (symbology == Symbology.Postnet)
				{
					goto IL_229C;
				}
				IL_115A:
				num2 = 265;
				result = false;
				goto IL_22A4;
				IL_1167:
				num2 = 267;
				if (Operators.CompareString(left5, "条码设置 - QR Code", true) != 0)
				{
					goto IL_120C;
				}
				IL_117F:
				num2 = 268;
				if (!(symbology != Symbology.QRCode & symbology != Symbology.MicroQRCode))
				{
					goto IL_11A7;
				}
				IL_119A:
				num2 = 269;
				result = false;
				goto IL_22A4;
				IL_11A7:
				num2 = 271;
				if (symbology != Symbology.MicroQRCode)
				{
					goto IL_11D8;
				}
				IL_11B3:
				num2 = 272;
				if (Operators.CompareString(name, "QRCodeVersion", true) != 0)
				{
					goto IL_229C;
				}
				IL_11CB:
				num2 = 273;
				result = false;
				goto IL_22A4;
				IL_11D8:
				num2 = 275;
				if (symbology != Symbology.QRCode)
				{
					goto IL_229C;
				}
				IL_11E7:
				num2 = 276;
				if (Operators.CompareString(name, "MicroQRCodeVersion", true) != 0)
				{
					goto IL_229C;
				}
				IL_11FF:
				num2 = 277;
				result = false;
				goto IL_22A4;
				IL_120C:
				num2 = 279;
				if (Operators.CompareString(left5, "条码设置 - Telepen", true) != 0)
				{
					goto IL_123D;
				}
				IL_1221:
				num2 = 280;
				if (symbology == Symbology.Telepen)
				{
					goto IL_229C;
				}
				IL_1230:
				num2 = 281;
				result = false;
				goto IL_22A4;
				IL_123D:
				num2 = 283;
				if (Operators.CompareString(left5, "条码设置 - USPS FIM", true) != 0)
				{
					goto IL_126E;
				}
				IL_1252:
				num2 = 284;
				if (symbology == Symbology.UspsFim)
				{
					goto IL_229C;
				}
				IL_1261:
				num2 = 285;
				result = false;
				goto IL_22A4;
				IL_126E:
				num2 = 287;
				if (Operators.CompareString(left5, "条码设置 - USPS Horizontal Bars", true) != 0)
				{
					goto IL_129F;
				}
				IL_1283:
				num2 = 288;
				if (symbology == Symbology.UspsHorizontalBars)
				{
					goto IL_229C;
				}
				IL_1292:
				num2 = 289;
				result = false;
				goto IL_22A4;
				IL_129F:
				num2 = 291;
				if (Operators.CompareString(left5, "条码设置 - 文本", true) != 0)
				{
					goto IL_1340;
				}
				IL_12B7:
				num2 = 292;
				if (symbology <= Symbology.Pdf417)
				{
					if (symbology != Symbology.Code16k && symbology != Symbology.DataMatrix && symbology != Symbology.Pdf417)
					{
						goto IL_229C;
					}
				}
				else if (symbology <= Symbology.Semacode)
				{
					if (symbology != Symbology.QRCode && symbology != Symbology.Semacode)
					{
						goto IL_229C;
					}
				}
				else if (symbology - Symbology.AztecCode > 3 && symbology - Symbology.MaxiCode > 1)
				{
					goto IL_229C;
				}
				IL_1302:
				num2 = 294;
				string left7 = name;
				IL_130C:
				num2 = 296;
				if (Operators.CompareString(left7, "DisplayChecksum", true) != 0 && Operators.CompareString(left7, "DisplayStartStopChar", true) != 0)
				{
					goto IL_229C;
				}
				IL_1333:
				num2 = 297;
				result = false;
				goto IL_22A4;
				IL_1340:
				num2 = 300;
				if (Operators.CompareString(left5, "条码设置", true) != 0)
				{
					goto IL_229C;
				}
				IL_1358:
				num2 = 301;
				if (symbology <= Symbology.DataMatrix)
				{
					if (symbology != Symbology.Code16k)
					{
						if (symbology != Symbology.DataMatrix)
						{
							goto IL_229C;
						}
						goto IL_1424;
					}
				}
				else
				{
					switch (symbology)
					{
					case Symbology.QRCode:
					case Symbology.Semacode:
						goto IL_1424;
					case Symbology.UspsFim:
					case Symbology.UspsHorizontalBars:
						break;
					case Symbology.Telepen:
					case Symbology.Pharmacode:
						goto IL_229C;
					default:
						if (symbology != Symbology.AztecCode && symbology - Symbology.MaxiCode > 1)
						{
							goto IL_229C;
						}
						goto IL_1424;
					}
				}
				IL_13AD:
				num2 = 303;
				string left8 = name;
				IL_13B7:
				num2 = 305;
				if (Operators.CompareString(left8, "CodeType", true) == 0 || Operators.CompareString(left8, "Rotate", true) == 0 || Operators.CompareString(left8, "BarWidth", true) == 0 || Operators.CompareString(left8, "BarHeight", true) == 0 || Operators.CompareString(left8, "QuietZoneWidth", true) == 0)
				{
					goto IL_229C;
				}
				IL_1417:
				num2 = 307;
				result = false;
				goto IL_22A4;
				IL_1424:
				num2 = 309;
				string left9 = name;
				IL_142E:
				num2 = 311;
				if (Operators.CompareString(left9, "CodeType", true) == 0 || Operators.CompareString(left9, "Code", true) == 0 || Operators.CompareString(left9, "Rotate", true) == 0 || Operators.CompareString(left9, "QuietZoneWidth", true) == 0)
				{
					goto IL_229C;
				}
				IL_147C:
				num2 = 313;
				result = false;
				goto IL_22A4;
				IL_1489:
				num2 = 316;
				if (!(A_0 is TreeViewProperty))
				{
					goto IL_152A;
				}
				IL_149A:
				num2 = 317;
				System.Windows.Forms.TreeView treeView = (System.Windows.Forms.TreeView)((TreeViewProperty)A_0).o_0o_.oOOoo0o.;
				IL_14B2:
				num2 = 318;
				if (!name.StartsWith("Node") || Operators.CompareString(category, "事件", true) == 0 || Operators.CompareString(name, "NodesSettingString", true) == 0)
				{
					goto IL_1500;
				}
				IL_14E4:
				num2 = 319;
				if (treeView.SelectedNode != null)
				{
					goto IL_1500;
				}
				IL_14F3:
				num2 = 320;
				result = false;
				goto IL_22A4;
				IL_1500:
				num2 = 321;
				if (Operators.CompareString(category, "输出", true) != 0)
				{
					goto IL_1522;
				}
				IL_1515:
				num2 = 322;
				result = false;
				goto IL_22A4;
				IL_1522:
				treeView = null;
				goto IL_229C;
				IL_152A:
				num2 = 325;
				if (!(A_0 is ChartProperty))
				{
					goto IL_155D;
				}
				IL_1538:
				num2 = 326;
				if (Operators.CompareString(category, "事件", true) != 0)
				{
					goto IL_229C;
				}
				IL_1550:
				num2 = 327;
				result = false;
				goto IL_22A4;
				IL_155D:
				num2 = 329;
				if (!(A_0 is FileManagerProperty))
				{
					goto IL_1677;
				}
				IL_156E:
				num2 = 330;
				FileManagerProperty fileManagerProperty = (FileManagerProperty)A_0;
				IL_157C:
				num2 = 331;
				string left10 = name;
				IL_1586:
				num2 = 333;
				if (Operators.CompareString(left10, "Host", true) != 0 && Operators.CompareString(left10, "Account", true) != 0 && Operators.CompareString(left10, "Password", true) != 0 && Operators.CompareString(left10, "RootDir", true) != 0 && Operators.CompareString(left10, "UTF8", true) != 0 && Operators.CompareString(left10, "AutoUpdate", true) != 0 && Operators.CompareString(left10, "Port", true) != 0)
				{
					goto IL_1611;
				}
				IL_15F5:
				num2 = 334;
				if (fileManagerProperty.Remote)
				{
					goto IL_166F;
				}
				IL_1604:
				num2 = 335;
				result = false;
				goto IL_22A4;
				IL_1611:
				num2 = 337;
				if (Operators.CompareString(left10, "AutoCopyAttachFile", true) != 0 && Operators.CompareString(left10, "FileFilter", true) != 0 && Operators.CompareString(left10, "FolderName", true) != 0 && Operators.CompareString(left10, "SourceFolder", true) != 0)
				{
					goto IL_166F;
				}
				IL_1653:
				num2 = 338;
				if (!fileManagerProperty.Remote)
				{
					goto IL_166F;
				}
				IL_1662:
				num2 = 339;
				result = false;
				goto IL_22A4;
				IL_166F:
				fileManagerProperty = null;
				goto IL_229C;
				IL_1677:
				num2 = 342;
				if (!(A_0 is PictureViewerProperty))
				{
					goto IL_17A0;
				}
				IL_1688:
				num2 = 343;
				PictureViewerProperty pictureViewerProperty = (PictureViewerProperty)A_0;
				IL_1696:
				num2 = 344;
				string left11 = name;
				IL_16A0:
				num2 = 346;
				if (Operators.CompareString(left11, "Host", true) != 0 && Operators.CompareString(left11, "Account", true) != 0 && Operators.CompareString(left11, "Password", true) != 0 && Operators.CompareString(left11, "RootDir", true) != 0 && Operators.CompareString(left11, "UTF8", true) != 0 && Operators.CompareString(left11, "AutoDownload", true) != 0 && Operators.CompareString(left11, "AutoUpdate", true) != 0 && Operators.CompareString(left11, "Port", true) != 0)
				{
					goto IL_173A;
				}
				IL_171E:
				num2 = 347;
				if (pictureViewerProperty.Remote)
				{
					goto IL_1798;
				}
				IL_172D:
				num2 = 348;
				result = false;
				goto IL_22A4;
				IL_173A:
				num2 = 350;
				if (Operators.CompareString(left11, "AutoCopyAttachFile", true) != 0 && Operators.CompareString(left11, "FileFilter", true) != 0 && Operators.CompareString(left11, "FolderName", true) != 0 && Operators.CompareString(left11, "SourceFolder", true) != 0)
				{
					goto IL_1798;
				}
				IL_177C:
				num2 = 351;
				if (!pictureViewerProperty.Remote)
				{
					goto IL_1798;
				}
				IL_178B:
				num2 = 352;
				result = false;
				goto IL_22A4;
				IL_1798:
				pictureViewerProperty = null;
				goto IL_229C;
				IL_17A0:
				num2 = 355;
				if (!(A_0 is PictureBoxProperty))
				{
					goto IL_187E;
				}
				IL_17B1:
				num2 = 356;
				PictureBoxProperty pictureBoxProperty = (PictureBoxProperty)A_0;
				IL_17BF:
				num2 = 357;
				string left12 = name;
				IL_17C9:
				num2 = 359;
				if (Operators.CompareString(left12, "Host", true) != 0 && Operators.CompareString(left12, "Account", true) != 0 && Operators.CompareString(left12, "Password", true) != 0 && Operators.CompareString(left12, "UTF8", true) != 0 && Operators.CompareString(left12, "AutoUpdate", true) != 0 && Operators.CompareString(left12, "Port", true) != 0)
				{
					goto IL_1845;
				}
				IL_1829:
				num2 = 360;
				if (pictureBoxProperty.Remote)
				{
					goto IL_1876;
				}
				IL_1838:
				num2 = 361;
				result = false;
				goto IL_22A4;
				IL_1845:
				num2 = 363;
				if (Operators.CompareString(left12, "FolderName", true) != 0)
				{
					goto IL_1876;
				}
				IL_185A:
				num2 = 364;
				if (!pictureBoxProperty.Remote)
				{
					goto IL_1876;
				}
				IL_1869:
				num2 = 365;
				result = false;
				goto IL_22A4;
				IL_1876:
				pictureBoxProperty = null;
				goto IL_229C;
				IL_187E:
				num2 = 368;
				if (!(A_0 is ControlPropertyBase))
				{
					goto IL_1EEC;
				}
				IL_188F:
				num2 = 369;
				ControlPropertyBase controlPropertyBase = (ControlPropertyBase)A_0;
				IL_189D:
				num2 = 370;
				if (!(controlPropertyBase.o_0o_.oOOoo0o. is C1TextBox))
				{
					goto IL_1953;
				}
				IL_18B4:
				num2 = 371;
				string left13 = name;
				IL_18BE:
				num2 = 373;
				if (Operators.CompareString(left13, "BackColor", true) != 0 && Operators.CompareString(left13, "ForeColor", true) != 0 && Operators.CompareString(left13, "BorderColor", true) != 0 && Operators.CompareString(left13, "BorderStyle", true) != 0)
				{
					goto IL_19D3;
				}
				IL_1903:
				num2 = 374;
				string left14 = Main.O0.oOO00..o0_O._oO00_0O.(controlPropertyBase.o_0o_.oOOoo0o.);
				IL_191C:
				num2 = 375;
				if (Operators.CompareString(left14, "(none)", true) == 0 || Operators.CompareString(left14, "", true) == 0)
				{
					goto IL_19D3;
				}
				IL_1946:
				num2 = 376;
				result = false;
				goto IL_22A4;
				IL_1953:
				num2 = 378;
				if (!(controlPropertyBase.o_0o_.oOOoo0o. is OO_O0))
				{
					goto IL_19D3;
				}
				IL_1967:
				num2 = 379;
				string left15 = name;
				IL_1971:
				num2 = 381;
				if (Operators.CompareString(left15, "Cursor", true) != 0 && Operators.CompareString(left15, "ForeColor", true) != 0 && Operators.CompareString(left15, "Font", true) != 0)
				{
					goto IL_19B1;
				}
				IL_19A4:
				num2 = 382;
				result = false;
				goto IL_22A4;
				IL_19B1:
				num2 = 383;
				if (Operators.CompareString(category, "事件", true) != 0)
				{
					goto IL_19D3;
				}
				IL_19C6:
				num2 = 384;
				result = false;
				goto IL_22A4;
				IL_19D3:
				controlPropertyBase = null;
				IL_19D6:
				num2 = 386;
				string left16 = name;
				IL_19E0:
				num2 = 388;
				if (Operators.CompareString(left16, "ForeColor", true) != 0 && Operators.CompareString(left16, "Font", true) != 0)
				{
					goto IL_1ADB;
				}
				IL_1A07:
				num2 = 389;
				if (!(A_0 is CheckBoxProperty))
				{
					goto IL_1A51;
				}
				IL_1A15:
				num2 = 390;
				if (Operators.CompareString(name, "ForeColor", true) != 0)
				{
					goto IL_1EB6;
				}
				IL_1A2D:
				num2 = 391;
				if (((CheckBoxProperty)A_0).Appearance != Appearance.Button)
				{
					goto IL_1EB6;
				}
				IL_1A44:
				num2 = 392;
				result = false;
				goto IL_22A4;
				IL_1A51:
				num2 = 394;
				ControlTypeEnum controlTypeEnum = ((ControlPropertyBase)A_0).Type;
				if (controlTypeEnum <= ControlTypeEnum.PictureBox)
				{
					if (controlTypeEnum != ControlTypeEnum.Button)
					{
						if (controlTypeEnum - ControlTypeEnum.Panel > 2)
						{
							goto IL_1EB6;
						}
						goto IL_1A93;
					}
					IL_1AA0:
					num2 = 398;
					if (Operators.CompareString(name, "ForeColor", true) != 0)
					{
						goto IL_1EB6;
					}
					IL_1AB8:
					num2 = 399;
					if (((ButtonProperty)A_0).FlatStyle == FlatStyle.Flat)
					{
						goto IL_1EB6;
					}
					IL_1ACE:
					num2 = 400;
					result = false;
					goto IL_22A4;
				}
				if (controlTypeEnum != ControlTypeEnum.ColorLabel && controlTypeEnum - ControlTypeEnum.WebBrowser > 1 && controlTypeEnum != ControlTypeEnum.PDFViewer)
				{
					goto IL_1EB6;
				}
				IL_1A93:
				num2 = 396;
				result = false;
				goto IL_22A4;
				IL_1ADB:
				num2 = 403;
				if (Operators.CompareString(left16, "Cursor", true) != 0)
				{
					goto IL_1B15;
				}
				IL_1AF0:
				num2 = 404;
				if (((ControlPropertyBase)A_0).Type != ControlTypeEnum.WebBrowser)
				{
					goto IL_1EB6;
				}
				IL_1B08:
				num2 = 405;
				result = false;
				goto IL_22A4;
				IL_1B15:
				num2 = 407;
				if (Operators.CompareString(left16, "Printable", true) != 0 && Operators.CompareString(left16, "NewPage", true) != 0)
				{
					goto IL_1C03;
				}
				IL_1B3C:
				num2 = 408;
				ControlTypeEnum controlTypeEnum2 = ((ControlPropertyBase)A_0).Type;
				if (controlTypeEnum2 <= ControlTypeEnum.DropDownBox)
				{
					switch (controlTypeEnum2)
					{
					case ControlTypeEnum.Label:
					case ControlTypeEnum.TextBox:
					case ControlTypeEnum.CheckBox:
					case ControlTypeEnum.RadioButton:
					case ControlTypeEnum.ComboBox:
					case ControlTypeEnum.NumericComboBox:
					case ControlTypeEnum.DateTimePicker:
					case ControlTypeEnum.PictureBox:
						goto IL_1EB6;
					case ControlTypeEnum.Button:
					case ControlTypeEnum.TopicBar:
					case ControlTypeEnum.ListBox:
					case ControlTypeEnum.CheckedListBox:
					case ControlTypeEnum.GroupBox:
					case ControlTypeEnum.Panel:
					case ControlTypeEnum.SplitContainer:
						break;
					default:
						switch (controlTypeEnum2)
						{
						case ControlTypeEnum.Chart:
						case ControlTypeEnum.ColorLabel:
						case ControlTypeEnum.CheckedComboBox:
						case ControlTypeEnum.Painter:
						case ControlTypeEnum.Line:
						case ControlTypeEnum.BarCode:
						case ControlTypeEnum.DropDownBox:
							goto IL_1EB6;
						}
						break;
					}
				}
				else if (controlTypeEnum2 == ControlTypeEnum.TimeSpanBox || controlTypeEnum2 == ControlTypeEnum.Gauges || controlTypeEnum2 == ControlTypeEnum.Map)
				{
					goto IL_1EB6;
				}
				IL_1BF6:
				num2 = 411;
				result = false;
				goto IL_22A4;
				IL_1C03:
				num2 = 414;
				if (Operators.CompareString(left16, "PrintBorder", true) != 0)
				{
					goto IL_1C86;
				}
				IL_1C18:
				num2 = 415;
				ControlTypeEnum controlTypeEnum3 = ((ControlPropertyBase)A_0).Type;
				if (controlTypeEnum3 <= ControlTypeEnum.CheckedComboBox)
				{
					switch (controlTypeEnum3)
					{
					case ControlTypeEnum.Label:
					case ControlTypeEnum.TextBox:
					case ControlTypeEnum.ComboBox:
					case ControlTypeEnum.NumericComboBox:
					case ControlTypeEnum.DateTimePicker:
						goto IL_1EB6;
					case ControlTypeEnum.Button:
					case ControlTypeEnum.CheckBox:
					case ControlTypeEnum.RadioButton:
					case ControlTypeEnum.TopicBar:
						break;
					default:
						if (controlTypeEnum3 == ControlTypeEnum.CheckedComboBox)
						{
							goto IL_1EB6;
						}
						break;
					}
				}
				else if (controlTypeEnum3 == ControlTypeEnum.DropDownBox || controlTypeEnum3 == ControlTypeEnum.TimeSpanBox)
				{
					goto IL_1EB6;
				}
				IL_1C79:
				num2 = 418;
				result = false;
				goto IL_22A4;
				IL_1C86:
				num2 = 421;
				if (Operators.CompareString(left16, "MinRows", true) != 0 && Operators.CompareString(left16, "MaxRows", true) != 0)
				{
					goto IL_1CD6;
				}
				IL_1CAA:
				num2 = 422;
				ControlTypeEnum controlTypeEnum4 = ((ControlPropertyBase)A_0).Type;
				if (controlTypeEnum4 == ControlTypeEnum.Table)
				{
					goto IL_1EB6;
				}
				IL_1CC9:
				num2 = 425;
				result = false;
				goto IL_22A4;
				IL_1CD6:
				num2 = 428;
				if (Operators.CompareString(left16, "BackColor", true) != 0 && Operators.CompareString(left16, "BorderColor", true) != 0 && Operators.CompareString(left16, "BorderSize", true) != 0 && Operators.CompareString(left16, "MouseDownBackColor", true) != 0 && Operators.CompareString(left16, "MouseOverBackColor", true) != 0)
				{
					goto IL_1DAB;
				}
				IL_1D2A:
				num2 = 429;
				if (!(A_0 is ButtonProperty))
				{
					goto IL_1D5B;
				}
				IL_1D38:
				num2 = 430;
				if (((ButtonProperty)A_0).FlatStyle == FlatStyle.Flat)
				{
					goto IL_1EB6;
				}
				IL_1D4E:
				num2 = 431;
				result = false;
				goto IL_22A4;
				IL_1D5B:
				num2 = 433;
				if (!(A_0 is WebBrowserProperty))
				{
					goto IL_1D76;
				}
				IL_1D69:
				num2 = 434;
				result = false;
				goto IL_22A4;
				IL_1D76:
				num2 = 436;
				if (!(A_0 is CheckBoxProperty))
				{
					goto IL_1EB6;
				}
				IL_1D87:
				num2 = 437;
				if (((CheckBoxProperty)A_0).Appearance != Appearance.Button)
				{
					goto IL_1EB6;
				}
				IL_1D9E:
				num2 = 438;
				result = false;
				goto IL_22A4;
				IL_1DAB:
				num2 = 440;
				if (Operators.CompareString(left16, "VisualStyle", true) != 0)
				{
					goto IL_1DF5;
				}
				IL_1DC0:
				num2 = 441;
				if (!(A_0 is ButtonProperty))
				{
					goto IL_1EB6;
				}
				IL_1DD1:
				num2 = 442;
				if (((ButtonProperty)A_0).FlatStyle == FlatStyle.Standard)
				{
					goto IL_1EB6;
				}
				IL_1DE8:
				num2 = 443;
				result = false;
				goto IL_22A4;
				IL_1DF5:
				num2 = 445;
				if (Operators.CompareString(left16, "DataFormat", true) != 0)
				{
					goto IL_1E5E;
				}
				IL_1E0A:
				num2 = 446;
				if (A_0 is TextBoxProperty || A_0 is ComboboxProperty || A_0 is CheckedComboBoxProperty || A_0 is NumericComboBoxProperty || A_0 is DateTimePickerProperty || A_0 is TimeSpanBoxProperty || A_0 is LabelProperty)
				{
					goto IL_1EB6;
				}
				IL_1E51:
				num2 = 448;
				result = false;
				goto IL_22A4;
				IL_1E5E:
				num2 = 450;
				if (Operators.CompareString(left16, "DataParse", true) != 0)
				{
					goto IL_1EB6;
				}
				IL_1E73:
				num2 = 451;
				if (A_0 is TextBoxProperty || A_0 is ComboboxProperty || A_0 is CheckedComboBoxProperty || A_0 is NumericComboBoxProperty || A_0 is DateTimePickerProperty || A_0 is TimeSpanBoxProperty)
				{
					goto IL_1EB6;
				}
				IL_1EA9:
				num2 = 453;
				result = false;
				goto IL_22A4;
				IL_1EB6:
				num2 = 454;
				if (Operators.CompareString(category, "外观", true) != 0)
				{
					goto IL_229C;
				}
				IL_1ECE:
				num2 = 455;
				if (!(A_0 is ProgressBarProperty))
				{
					goto IL_229C;
				}
				IL_1EDF:
				num2 = 456;
				result = false;
				goto IL_22A4;
				IL_1EEC:
				num2 = 458;
				if (!(A_0 is RibbonItem))
				{
					goto IL_1F56;
				}
				IL_1EFA:
				num2 = 459;
				RibbonItemTypeEnum ribbonItemTypeEnum = (RibbonItemTypeEnum)Conversions.ToInteger(((RibbonItem)A_0).DataRow["Type"]);
				if (ribbonItemTypeEnum != RibbonItemTypeEnum.PaperList && ribbonItemTypeEnum != RibbonItemTypeEnum.WindowList && ribbonItemTypeEnum - RibbonItemTypeEnum.TableViewList > 5)
				{
					goto IL_229C;
				}
				IL_1F31:
				num2 = 461;
				if (Operators.CompareString(category, "事件", true) != 0)
				{
					goto IL_229C;
				}
				IL_1F49:
				num2 = 462;
				result = false;
				goto IL_22A4;
				IL_1F56:
				num2 = 465;
				if (!(A_0 is PrintInfo))
				{
					goto IL_1FB8;
				}
				IL_1F64:
				num2 = 466;
				string left17 = name;
				IL_1F6E:
				num2 = 468;
				if (Operators.CompareString(left17, "PaperWidth", true) != 0 && Operators.CompareString(left17, "PaperHeight", true) != 0)
				{
					goto IL_229C;
				}
				IL_1F95:
				num2 = 469;
				if (((PrintInfo)A_0).PaperRawKind == 0)
				{
					goto IL_229C;
				}
				IL_1FAB:
				num2 = 470;
				result = false;
				goto IL_22A4;
				IL_1FB8:
				num2 = 472;
				if (!(A_0 is PrintPageProperty))
				{
					goto IL_201A;
				}
				IL_1FC6:
				num2 = 473;
				string left18 = name;
				IL_1FD0:
				num2 = 475;
				if (Operators.CompareString(left18, "Width", true) != 0 && Operators.CompareString(left18, "Height", true) != 0)
				{
					goto IL_229C;
				}
				IL_1FF7:
				num2 = 476;
				if (((PrintPageProperty)A_0).PaperKind == PaperKind.Custom)
				{
					goto IL_229C;
				}
				IL_200D:
				num2 = 477;
				result = false;
				goto IL_22A4;
				IL_201A:
				num2 = 479;
				if (!(A_0 is FormMenuProperty))
				{
					goto IL_206E;
				}
				IL_2028:
				num2 = 480;
				string left19 = name;
				IL_2032:
				num2 = 482;
				if (Operators.CompareString(left19, "Dock", true) != 0)
				{
					goto IL_229C;
				}
				IL_204A:
				num2 = 483;
				if (((FormMenuProperty)A_0).Type == StripTypeEnum2.工具栏)
				{
					goto IL_229C;
				}
				IL_2061:
				num2 = 484;
				result = false;
				goto IL_22A4;
				IL_206E:
				num2 = 486;
				if (!(A_0 is FormMenuItemProperty))
				{
					goto IL_2243;
				}
				IL_207F:
				num2 = 487;
				if (((FormMenuItemProperty)A_0).Type != StripItemTypeEnum.Separator)
				{
					goto IL_210A;
				}
				IL_2093:
				num2 = 488;
				string left20 = name;
				IL_209D:
				num2 = 490;
				if (Operators.CompareString(left20, "Name", true) == 0 || Operators.CompareString(left20, "Alignment", true) == 0 || Operators.CompareString(left20, "Type", true) == 0 || Operators.CompareString(left20, "Type2", true) == 0 || Operators.CompareString(left20, "Enabled", true) == 0 || Operators.CompareString(left20, "Visible", true) == 0)
				{
					goto IL_210A;
				}
				IL_20FD:
				num2 = 492;
				result = false;
				goto IL_22A4;
				IL_210A:
				num2 = 493;
				string left21 = name;
				IL_2114:
				num2 = 495;
				if (Operators.CompareString(left21, "Checked", true) != 0)
				{
					goto IL_2165;
				}
				IL_2129:
				num2 = 496;
				FormMenuItemProperty formMenuItemProperty = (FormMenuItemProperty)A_0;
				IL_2137:
				num2 = 497;
				if (formMenuItemProperty.Type == StripItemTypeEnum.MenuItem || formMenuItemProperty.Type == StripItemTypeEnum.Button)
				{
					goto IL_215D;
				}
				IL_2150:
				num2 = 498;
				result = false;
				goto IL_22A4;
				IL_215D:
				formMenuItemProperty = null;
				goto IL_229C;
				IL_2165:
				num2 = 501;
				if (Operators.CompareString(left21, "ComboList", true) != 0)
				{
					goto IL_21AD;
				}
				IL_217A:
				num2 = 502;
				FormMenuItemProperty formMenuItemProperty2 = (FormMenuItemProperty)A_0;
				IL_2188:
				num2 = 503;
				if (formMenuItemProperty2.Type == StripItemTypeEnum.ComboBox)
				{
					goto IL_21A5;
				}
				IL_2198:
				num2 = 504;
				result = false;
				goto IL_22A4;
				IL_21A5:
				formMenuItemProperty2 = null;
				goto IL_229C;
				IL_21AD:
				num2 = 507;
				if (Operators.CompareString(left21, "ShortcutKeys", true) != 0)
				{
					goto IL_21E5;
				}
				IL_21C2:
				num2 = 508;
				if (((FormMenuItemProperty)A_0).Type == StripItemTypeEnum.MenuItem)
				{
					goto IL_229C;
				}
				IL_21D8:
				num2 = 509;
				result = false;
				goto IL_22A4;
				IL_21E5:
				num2 = 511;
				if (Operators.CompareString(left21, "DisplayText", true) != 0 && Operators.CompareString(left21, "TextPosition", true) != 0)
				{
					goto IL_229C;
				}
				IL_220C:
				num2 = 512;
				FormMenuItemProperty formMenuItemProperty3 = (FormMenuItemProperty)A_0;
				IL_221A:
				num2 = 513;
				if (formMenuItemProperty3.Type == StripItemTypeEnum.Button || formMenuItemProperty3.Type == StripItemTypeEnum.SplitButton)
				{
					goto IL_223E;
				}
				IL_2234:
				num2 = 514;
				result = false;
				goto IL_22A4;
				IL_223E:
				formMenuItemProperty3 = null;
				goto IL_229C;
				IL_2243:
				num2 = 517;
				if (!(A_0 is ProjectProperty))
				{
					goto IL_229C;
				}
				IL_2251:
				num2 = 518;
				if (!oo0_0OO00O.O0oo.0.(A_1))
				{
					goto IL_229C;
				}
				IL_225F:
				num2 = 519;
				if (o_0_oOO__.o0.0oO0.())
				{
					goto IL_2276;
				}
				IL_226C:
				num2 = 520;
				result = false;
				goto IL_22A4;
				IL_2276:
				num2 = 522;
				OooOOoOOo.O0O_O0O o0O_O0O = new OooOOoOOo.O0O_O0O();
				IL_2283:
				num2 = 523;
				if (o0O_O0O.O0_.o___0.())
				{
					goto IL_229C;
				}
				IL_2292:
				num2 = 524;
				result = false;
				IL_22A4:
				goto IL_2B2E;
				IL_22A9:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_2AEF:
				goto IL_2B23;
				IL_2AF1:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_2B01:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_2AF1;
			}
			IL_2B23:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2B2E:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x060047E4 RID: 18404 RVA: 0x001DF0F4 File Offset: 0x001DD2F4
		internal static string <<EMPTY_NAME>>(Font A_0)
		{
			return string.Concat(new string[]
			{
				A_0.Name,
				",",
				Conversions.ToString(A_0.Size),
				",",
				A_0.Style.ToString()
			}).Trim(new char[]
			{
				','
			});
		}

		// Token: 0x060047E5 RID: 18405 RVA: 0x001DF15C File Offset: 0x001DD35C
		internal static string <<EMPTY_NAME>>(Font A_0)
		{
			string text = "New Font(\"" + A_0.Name + "\"," + Conversions.ToString(A_0.Size);
			string[] array = A_0.Style.ToString().Split(new char[]
			{
				','
			});
			int num = array.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				if (i == 0)
				{
					text += ",";
				}
				else
				{
					text += " Or ";
				}
				string left = array[i].Trim();
				if (Operators.CompareString(left, "Bold", true) == 0)
				{
					text += "FontStyle.Bold";
				}
				else if (Operators.CompareString(left, "Italic", true) == 0)
				{
					text += "FontStyle.Italic";
				}
				else if (Operators.CompareString(left, "Strikeout", true) == 0)
				{
					text += "FontStyle.Strikeout";
				}
				else if (Operators.CompareString(left, "Underline", true) == 0)
				{
					text += "FontStyle.Underline";
				}
			}
			return text.Trim(new char[]
			{
				','
			}) + ")";
		}

		// Token: 0x060047E6 RID: 18406 RVA: 0x001DF284 File Offset: 0x001DD484
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			string text = "";
			foreach (char c in A_0)
			{
				if (char.IsLetterOrDigit(c))
				{
					text += Conversions.ToString(c);
				}
			}
			return text;
		}

		// Token: 0x060047E7 RID: 18407 RVA: 0x001DF2C8 File Offset: 0x001DD4C8
		internal static void <<EMPTY_NAME>>(C1PrintDocument A_0)
		{
			RenderText renderText = new RenderText();
			renderText.Text = "www.foxtable.com";
			renderText.Width = "Parent.Width";
			renderText.Height = "Parent.Height";
			renderText.Style.TextAngle = 45f;
			renderText.Style.TextAlignHorz = AlignHorzEnum.Center;
			renderText.Style.TextAlignVert = AlignVertEnum.Center;
			renderText.Style.FontSize = 24f;
			renderText.Style.TextColor = Color.Gray;
			A_0.PageLayout.Watermark = renderText;
		}

		// Token: 0x060047E8 RID: 18408 RVA: 0x001DF35C File Offset: 0x001DD55C
		internal static Bitmap <<EMPTY_NAME>>(string A_0)
		{
			RegistryKey registryKey = OO_00oOO.Registry.ClassesRoot.OpenSubKey(A_0);
			if (registryKey != null)
			{
				string text = (string)registryKey.GetValue(null);
				if (text == null)
				{
					return null;
				}
				RegistryKey registryKey2 = OO_00oOO.Registry.ClassesRoot.OpenSubKey(text);
				if (registryKey2 != null)
				{
					string text2 = (string)registryKey2.GetValue(null);
					RegistryKey registryKey3 = registryKey2.OpenSubKey("DefaultIcon");
					if (registryKey3 != null)
					{
						string[] array = ((string)registryKey3.GetValue(null)).Split(new char[]
						{
							','
						});
						int a_ = 0;
						if (array.Length > 1)
						{
							int.TryParse(array[1], out a_);
						}
						IntPtr intPtr = 0;
						IntPtr handle = 0;
						O0_0_O__.ExtractIconExW(array[0].Trim(new char[]
						{
							'"'
						}), a_, ref intPtr, ref handle, 1u);
						if (handle.ToInt32() != 0)
						{
							Icon icon = Icon.FromHandle(handle);
							if (icon != null)
							{
								return icon.ToBitmap();
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060047E9 RID: 18409 RVA: 0x001DF458 File Offset: 0x001DD658
		internal static Bitmap <<EMPTY_NAME>>(string A_0)
		{
			RegistryKey registryKey = OO_00oOO.Registry.ClassesRoot.OpenSubKey(A_0);
			if (registryKey != null)
			{
				string text = (string)registryKey.GetValue(null);
				if (text == null)
				{
					Image image = OO_00oOO.GetImage("Unknow.ico");
					if (image != null)
					{
						return new Bitmap(image);
					}
					return null;
				}
				else
				{
					RegistryKey registryKey2 = OO_00oOO.Registry.ClassesRoot.OpenSubKey(text);
					if (registryKey2 != null)
					{
						string text2 = (string)registryKey2.GetValue(null);
						RegistryKey registryKey3 = registryKey2.OpenSubKey("DefaultIcon");
						if (registryKey3 != null)
						{
							string[] array = ((string)registryKey3.GetValue(null)).Split(new char[]
							{
								','
							});
							int a_ = 0;
							if (array.Length > 1)
							{
								int.TryParse(array[1], out a_);
							}
							IntPtr handle = 0;
							IntPtr intPtr = 0;
							O0_0_O__.ExtractIconExW(array[0].Trim(new char[]
							{
								'"'
							}), a_, ref handle, ref intPtr, 1u);
							if (handle.ToInt32() != 0)
							{
								Icon icon = Icon.FromHandle(handle);
								if (icon != null)
								{
									return icon.ToBitmap();
								}
							}
						}
					}
				}
			}
			Image image2 = OO_00oOO.GetImage("Unknow.ico");
			Bitmap result;
			if (image2 != null)
			{
				result = new Bitmap(image2);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060047EA RID: 18410 RVA: 0x001DF58C File Offset: 0x001DD78C
		public static List<string> <<EMPTY_NAME>>()
		{
			List<string> list = new List<string>();
			foreach (IPAddress ipaddress in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
			{
				if (ipaddress.AddressFamily == AddressFamily.InterNetwork)
				{
					list.Add(ipaddress.ToString());
				}
			}
			return list;
		}

		// Token: 0x060047EB RID: 18411 RVA: 0x001DF5D8 File Offset: 0x001DD7D8
		internal static Type <<EMPTY_NAME>>(string A_0)
		{
			string left = Microsoft.VisualBasic.Strings.LCase(A_0);
			Type typeFromHandle;
			if (Operators.CompareString(left, "string", true) == 0)
			{
				typeFromHandle = typeof(string);
			}
			else if (Operators.CompareString(left, "date", true) == 0)
			{
				typeFromHandle = typeof(DateTime);
			}
			else if (Operators.CompareString(left, "boolean", true) == 0)
			{
				typeFromHandle = typeof(bool);
			}
			else if (Operators.CompareString(left, "byte", true) == 0)
			{
				typeFromHandle = typeof(byte);
			}
			else if (Operators.CompareString(left, "short", true) == 0)
			{
				typeFromHandle = typeof(short);
			}
			else if (Operators.CompareString(left, "integer", true) == 0)
			{
				typeFromHandle = typeof(int);
			}
			else if (Operators.CompareString(left, "long", true) == 0)
			{
				typeFromHandle = typeof(long);
			}
			else if (Operators.CompareString(left, "single", true) == 0)
			{
				typeFromHandle = typeof(float);
			}
			else if (Operators.CompareString(left, "double", true) == 0)
			{
				typeFromHandle = typeof(double);
			}
			else if (Operators.CompareString(left, "decimal", true) == 0)
			{
				typeFromHandle = typeof(decimal);
			}
			else
			{
				typeFromHandle = typeof(object);
			}
			return typeFromHandle;
		}

		// Token: 0x060047EC RID: 18412 RVA: 0x001DF718 File Offset: 0x001DD918
		internal static string[] <<EMPTY_NAME>>(object[] A_0)
		{
			List<string> list = new List<string>();
			checked
			{
				for (int i = 0; i < A_0.Length; i++)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(A_0[i]);
					list.Add(Conversions.ToString(objectValue));
				}
				return list.ToArray();
			}
		}

		// Token: 0x060047ED RID: 18413 RVA: 0x001DF758 File Offset: 0x001DD958
		public static bool <<EMPTY_NAME>>()
		{
			bool result;
			try
			{
				new StringBuilder();
				StackFrame[] frames = new StackTrace(true).GetFrames();
				if (frames.Length < 3)
				{
					result = false;
				}
				else
				{
					StackFrame stackFrame = frames[1];
					if (Operators.CompareString(frames[2].GetMethod().Name, "InvokeMethod", true) == 0 && !stackFrame.GetMethod().DeclaringType.FullName.ToLower().Contains("usercode"))
					{
						result = true;
					}
					else
					{
						result = false;
					}
				}
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x02000443 RID: 1091
		internal struct o_o
		{
			// Token: 0x04001D5D RID: 7517
			public int <<EMPTY_NAME>>;

			// Token: 0x04001D5E RID: 7518
			public int <<EMPTY_NAME>>;
		}

		// Token: 0x02000444 RID: 1092
		// (Invoke) Token: 0x060047F1 RID: 18417
		public delegate void o_0o__o_(Exception A_0, string A_1);
	}
}
