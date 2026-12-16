using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.RibbonMenu;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.MyServices;

namespace Foxtable
{
	// Token: 0x020001D4 RID: 468
	[ComVisible(true)]
	public class DataToTable
	{
		// Token: 0x060015E8 RID: 5608 RVA: 0x000912E8 File Offset: 0x0008F4E8
		public DataToTable(WebViewer A_0)
		{
			this.o0.0. = new List<Assembly>();
			this.o0oo0O._. = new List<string>();
			this.o0oo0O._. = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);
			this.AccessData = true;
			this.o0.0..Add(Assembly.GetExecutingAssembly());
			this.o0oo0O._..Add("Foxtable");
			this.o0.0..Add(typeof(DateGroupEnum).Assembly);
			this.o0oo0O._..Add("Foxtable");
			this.o0oo0O._. = A_0;
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x00091379 File Offset: 0x0008F579
		public void Add(Assembly assembly, string SpaceName)
		{
			this.o0.0..Add(assembly);
			this.o0oo0O._..Add(SpaceName);
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x00091394 File Offset: 0x0008F594
		private Type <<EMPTY_NAME>>(string A_0)
		{
			Type result;
			if (this.o0oo0O._..ContainsKey(A_0))
			{
				result = this.o0oo0O._.[A_0];
			}
			else
			{
				Type type = null;
				string left = A_0.ToLower();
				if (Operators.CompareString(left, "color", true) == 0)
				{
					type = typeof(Color);
				}
				else if (Operators.CompareString(left, "dialogresult", true) == 0)
				{
					type = typeof(DialogResult);
				}
				else if (Operators.CompareString(left, "messageboxbuttons", true) == 0)
				{
					type = typeof(MessageBoxButtons);
				}
				else if (Operators.CompareString(left, "messageboxicon", true) == 0)
				{
					type = typeof(MessageBoxIcon);
				}
				else if (Operators.CompareString(left, "messageboxdefaultbutton", true) == 0)
				{
					type = typeof(MessageBoxDefaultButton);
				}
				else if (Operators.CompareString(left, "FontStyle", true) == 0)
				{
					type = typeof(FontStyle);
				}
				else if (Operators.CompareString(left, "AudioPlayMode", true) == 0)
				{
					type = typeof(AudioPlayMode);
				}
				else
				{
					if (Operators.CompareString(left, "viewmode", true) == 0)
					{
						return typeof(View);
					}
					if (Operators.CompareString(left, "textimagerelation", true) == 0)
					{
						return typeof(TextImageRelation);
					}
					if (Operators.CompareString(left, "flatstyle", true) == 0)
					{
						return typeof(FlatStyle);
					}
					if (Operators.CompareString(left, "horizontalalignment", true) == 0)
					{
						return typeof(HorizontalAlignment);
					}
					if (Operators.CompareString(left, "appearance", true) == 0)
					{
						return typeof(Appearance);
					}
					if (Operators.CompareString(left, "borderstyle", true) == 0)
					{
						return typeof(BorderStyle);
					}
					if (Operators.CompareString(left, "mousebuttons", true) == 0)
					{
						return typeof(MouseButtons);
					}
					if (Operators.CompareString(left, "imagelayout", true) == 0)
					{
						return typeof(ImageLayout);
					}
					if (Operators.CompareString(left, "ivisualstyle", true) == 0)
					{
						return typeof(VisualStyle);
					}
					if (Operators.CompareString(left, "keys", true) == 0)
					{
						return typeof(Keys);
					}
					if (Operators.CompareString(left, "textdataformat", true) == 0)
					{
						return typeof(TextDataFormat);
					}
					int num = this.o0.0..Count - 1;
					for (int i = 0; i <= num; i++)
					{
						type = this.o0.0.[i].GetType(this.o0oo0O._.[i] + "." + A_0, false, true);
						if (type != null)
						{
							break;
						}
					}
				}
				if (type != null)
				{
					this.o0oo0O._..Add(A_0, type);
					result = type;
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x1700049C RID: 1180
		public object this[string A_0]
		{
			get
			{
				Type type = this.O00_._o.(A_0);
				object result;
				if (type != null)
				{
					result = new DyncMemberAccessor(type);
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x0009166C File Offset: 0x0008F86C
		public IEnumerator GetEnumerator()
		{
			return Enumerable.Empty<object>().GetEnumerator();
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x00091678 File Offset: 0x0008F878
		// (set) Token: 0x060015EE RID: 5614 RVA: 0x00091680 File Offset: 0x0008F880
		public bool AccessData { get; set; }

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060015EF RID: 5615 RVA: 0x0009168C File Offset: 0x0008F88C
		public DataTableCollection DataTables
		{
			get
			{
				DataTableCollection result;
				if (this.AccessData)
				{
					result = OO_00oOO.DataTables;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060015F0 RID: 5616 RVA: 0x000916AC File Offset: 0x0008F8AC
		public TableCollection Tables
		{
			get
			{
				TableCollection result;
				if (this.AccessData)
				{
					result = OO_00oOO.Tables;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060015F1 RID: 5617 RVA: 0x000916CC File Offset: 0x0008F8CC
		public Randjs Rand
		{
			get
			{
				if (this.o0oo0O._. == null)
				{
					this.o0oo0O._. = new Randjs();
				}
				return this.o0oo0O._.;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060015F2 RID: 5618 RVA: 0x000916E7 File Offset: 0x0008F8E7
		public PYJS PY
		{
			get
			{
				if (this.o0oo0O._. == null)
				{
					this.o0oo0O._. = new PYJS();
				}
				return this.o0oo0O._.;
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060015F3 RID: 5619 RVA: 0x00091702 File Offset: 0x0008F902
		public MRPTableCols MRP
		{
			get
			{
				return OO_00oOO.MRP;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060015F4 RID: 5620 RVA: 0x00091709 File Offset: 0x0008F909
		public MRPTableCols MRPCols
		{
			get
			{
				return OO_00oOO.MRPCols;
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060015F5 RID: 5621 RVA: 0x00091710 File Offset: 0x0008F910
		public List<object> OpenFileArgs
		{
			get
			{
				return OO_00oOO.OpenFileArgs;
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060015F6 RID: 5622 RVA: 0x00091717 File Offset: 0x0008F917
		public FormCollection Forms
		{
			get
			{
				return OO_00oOO.Forms;
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060015F7 RID: 5623 RVA: 0x0009171E File Offset: 0x0008F91E
		public ReportCollection Reports
		{
			get
			{
				return OO_00oOO.Reports;
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x060015F8 RID: 5624 RVA: 0x00091725 File Offset: 0x0008F925
		public UserFunctions Functions
		{
			get
			{
				return OO_00oOO.Functions;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060015F9 RID: 5625 RVA: 0x0009172C File Offset: 0x0008F92C
		public HardWare HardWareInfo
		{
			get
			{
				return OO_00oOO.HardWareInfo;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060015FA RID: 5626 RVA: 0x00091733 File Offset: 0x0008F933
		// (set) Token: 0x060015FB RID: 5627 RVA: 0x0009173A File Offset: 0x0008F93A
		public string ProjectFile
		{
			get
			{
				return OO_00oOO.ProjectFile;
			}
			set
			{
				OO_00oOO.ProjectFile = value;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060015FC RID: 5628 RVA: 0x00091742 File Offset: 0x0008F942
		public string ApplicationPath
		{
			get
			{
				return OO_00oOO.ApplicationPath;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060015FD RID: 5629 RVA: 0x00091749 File Offset: 0x0008F949
		public string ProjectPath
		{
			get
			{
				return OO_00oOO.ProjectPath;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060015FE RID: 5630 RVA: 0x00091750 File Offset: 0x0008F950
		public string AttachPath
		{
			get
			{
				return OO_00oOO.AttachPath;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060015FF RID: 5631 RVA: 0x00091758 File Offset: 0x0008F958
		public Table CurrentTable
		{
			get
			{
				Table result;
				if (this.AccessData)
				{
					result = OO_00oOO.CurrentTable;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06001600 RID: 5632 RVA: 0x00091778 File Offset: 0x0008F978
		// (set) Token: 0x06001601 RID: 5633 RVA: 0x00091798 File Offset: 0x0008F998
		public Table MainTable
		{
			get
			{
				Table result;
				if (this.AccessData)
				{
					result = OO_00oOO.MainTable;
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				OO_00oOO.MainTable = value;
			}
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x000917A0 File Offset: 0x0008F9A0
		public void RaiseSystemEvent(Table Table, params SystemEventTypeEnum[] EventType)
		{
			OO_00oOO.RaiseSystemEvent(Table, EventType);
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06001603 RID: 5635 RVA: 0x000917A9 File Offset: 0x0008F9A9
		public DataRelationCollection Relations
		{
			get
			{
				return OO_00oOO.Relations;
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06001604 RID: 5636 RVA: 0x000917B0 File Offset: 0x0008F9B0
		public ConnectionCollection Connections
		{
			get
			{
				return OO_00oOO.Connections;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06001605 RID: 5637 RVA: 0x000917B7 File Offset: 0x0008F9B7
		public FileSystemWatcher FileWatcher
		{
			get
			{
				return OO_00oOO.FileWatcher;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06001606 RID: 5638 RVA: 0x000917BE File Offset: 0x0008F9BE
		public MyPortCollections Ports
		{
			get
			{
				return OO_00oOO.Ports;
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06001607 RID: 5639 RVA: 0x000917C5 File Offset: 0x0008F9C5
		public ContextMenuCollection ContextMenus
		{
			get
			{
				return OO_00oOO.ContextMenus;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06001608 RID: 5640 RVA: 0x000917CC File Offset: 0x0008F9CC
		public RibbonTabCollection RibbonTabs
		{
			get
			{
				return OO_00oOO.RibbonTabs;
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06001609 RID: 5641 RVA: 0x000917D3 File Offset: 0x0008F9D3
		public RibbonTabGroupCollection RibbonTabGroups
		{
			get
			{
				return OO_00oOO.RibbonTabGroups;
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x0600160A RID: 5642 RVA: 0x000917DA File Offset: 0x0008F9DA
		public ApplicationMenu ApplicationMenu
		{
			get
			{
				return OO_00oOO.ApplicationMenu;
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x0600160B RID: 5643 RVA: 0x000917E1 File Offset: 0x0008F9E1
		public Qat QAT
		{
			get
			{
				return OO_00oOO.QAT;
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x0600160C RID: 5644 RVA: 0x000917E8 File Offset: 0x0008F9E8
		public ConfigBar ConfigBar
		{
			get
			{
				return OO_00oOO.ConfigBar;
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x0600160D RID: 5645 RVA: 0x000917EF File Offset: 0x0008F9EF
		public TopToolBar TopToolBar
		{
			get
			{
				return OO_00oOO.TopToolBar;
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x0600160E RID: 5646 RVA: 0x000917F6 File Offset: 0x0008F9F6
		public BottomToolBar BottomToolBar
		{
			get
			{
				return OO_00oOO.BottomToolBar;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x0600160F RID: 5647 RVA: 0x000917FD File Offset: 0x0008F9FD
		public UserInfo User
		{
			get
			{
				return OO_00oOO.User;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06001610 RID: 5648 RVA: 0x00091804 File Offset: 0x0008FA04
		public Keys ModifierKey
		{
			get
			{
				return OO_00oOO.ModifierKey;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06001611 RID: 5649 RVA: 0x0009180B File Offset: 0x0008FA0B
		public MouseButtons MouseButton
		{
			get
			{
				return OO_00oOO.MouseButton;
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06001612 RID: 5650 RVA: 0x00091812 File Offset: 0x0008FA12
		public TimerCollection MyTimers
		{
			get
			{
				return OO_00oOO.MyTimers;
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06001613 RID: 5651 RVA: 0x00091819 File Offset: 0x0008FA19
		public VarsCollection Vars
		{
			get
			{
				return OO_00oOO.Vars;
			}
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x00091820 File Offset: 0x0008FA20
		public Image GetImage(string ImageFile)
		{
			return OO_00oOO.GetImage(ImageFile);
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06001615 RID: 5653 RVA: 0x00091828 File Offset: 0x0008FA28
		public DataView BindTables
		{
			get
			{
				return OO_00oOO.OOOo0.o__.(A_0);
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06001616 RID: 5654 RVA: 0x00091830 File Offset: 0x0008FA30
		public AudioJs Audio
		{
			get
			{
				if (this.o0oo0O._. == null)
				{
					this.o0oo0O._. = new AudioJs();
				}
				return this.o0oo0O._.;
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06001617 RID: 5655 RVA: 0x0009184B File Offset: 0x0008FA4B
		public FileSystemProxy FileSys
		{
			get
			{
				return OO_00oOO.FileSys;
			}
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x00091852 File Offset: 0x0008FA52
		public double InTax(double x)
		{
			return OO_00oOO.InTax(x);
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x0009185A File Offset: 0x0008FA5A
		public object Eval(string Expr, Row Row)
		{
			return OO_00oOO.Eval(Expr, Row);
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x00091863 File Offset: 0x0008FA63
		public object Eval(string Expr, DataRow DataRow)
		{
			return OO_00oOO.Eval(Expr, DataRow);
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x0009186C File Offset: 0x0008FA6C
		public object Eval(string Expr)
		{
			return OO_00oOO.Eval(Expr);
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x00091874 File Offset: 0x0008FA74
		public object Eval2(string Expr, Row Row)
		{
			return OO_00oOO.Eval2(Expr, Row);
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x0009187D File Offset: 0x0008FA7D
		public object Eval2(string Expr, DataRow DataRow)
		{
			return OO_00oOO.Eval2(Expr, DataRow);
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x00091886 File Offset: 0x0008FA86
		public object Eval2(string Expr)
		{
			return OO_00oOO.Eval2(Expr);
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x0009188E File Offset: 0x0008FA8E
		public object TryEval(string Expr, Row Row)
		{
			return OO_00oOO.TryEval(Expr, Row);
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x00091897 File Offset: 0x0008FA97
		public object TryEval(string Expr, DataRow DataRow)
		{
			return OO_00oOO.TryEval(Expr, DataRow);
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x000918A0 File Offset: 0x0008FAA0
		public object TryEval(string Expr)
		{
			return OO_00oOO.TryEval(Expr);
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06001622 RID: 5666 RVA: 0x000918A8 File Offset: 0x0008FAA8
		// (set) Token: 0x06001623 RID: 5667 RVA: 0x000918AF File Offset: 0x0008FAAF
		public VisualStyleEnum VisualStyle
		{
			get
			{
				return OO_00oOO.VisualStyle;
			}
			set
			{
				OO_00oOO.VisualStyle = value;
			}
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x000918B7 File Offset: 0x0008FAB7
		public void ShowHelpWindow()
		{
			OO_00oOO.ShowHelpWindow();
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x000918BE File Offset: 0x0008FABE
		public void ShowHelpWindow(string Topic)
		{
			OO_00oOO.ShowHelpWindow(Topic);
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x000918C6 File Offset: 0x0008FAC6
		public void ShowHelpWindow2()
		{
			OO_00oOO.ShowHelpWindow2();
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x000918CD File Offset: 0x0008FACD
		public object ExecuteCode(string Code, bool ReturnValue)
		{
			return OO_00oOO.ExecuteCode(Code, ReturnValue);
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x000918D6 File Offset: 0x0008FAD6
		public void AddConnection(string ConnName, string ConnString)
		{
			OO_00oOO.AddConnection(ConnName, ConnString);
		}

		// Token: 0x06001629 RID: 5673 RVA: 0x000918DF File Offset: 0x0008FADF
		public void DeleteConnection(string ConnName)
		{
			OO_00oOO.DeleteConnection(ConnName);
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x000918E7 File Offset: 0x0008FAE7
		public bool ContainsConnection(string Connname)
		{
			return OO_00oOO.ContainsConnection(Connname);
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x000918EF File Offset: 0x0008FAEF
		public string ApplicationVertion()
		{
			return OO_00oOO.ApplicationVertion();
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x0600162C RID: 5676 RVA: 0x000918F6 File Offset: 0x0008FAF6
		// (set) Token: 0x0600162D RID: 5677 RVA: 0x000918FD File Offset: 0x0008FAFD
		public string ApplicationTitle
		{
			get
			{
				return OO_00oOO.ApplicationTitle;
			}
			set
			{
				OO_00oOO.ApplicationTitle = value;
			}
		}

		// Token: 0x0600162E RID: 5678 RVA: 0x00091905 File Offset: 0x0008FB05
		public DateTime PublishDate()
		{
			return OO_00oOO.PublishDate();
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x0600162F RID: 5679 RVA: 0x0009190C File Offset: 0x0008FB0C
		// (set) Token: 0x06001630 RID: 5680 RVA: 0x00091913 File Offset: 0x0008FB13
		public string UpdatePath
		{
			get
			{
				return OO_00oOO.UpdatePath;
			}
			set
			{
				OO_00oOO.UpdatePath = value;
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06001631 RID: 5681 RVA: 0x0009191B File Offset: 0x0008FB1B
		// (set) Token: 0x06001632 RID: 5682 RVA: 0x00091922 File Offset: 0x0008FB22
		public bool RemoteUpdate
		{
			get
			{
				return OO_00oOO.RemoteUpdate;
			}
			set
			{
				OO_00oOO.RemoteUpdate = value;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06001633 RID: 5683 RVA: 0x0009192A File Offset: 0x0008FB2A
		public string ComputerId
		{
			get
			{
				return O_0_O_00_.o.O00OOO_oo00.();
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06001634 RID: 5684 RVA: 0x00091931 File Offset: 0x0008FB31
		public List<string> InstalledPrinters
		{
			get
			{
				return OO_00oOO.InstalledPrinters;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001635 RID: 5685 RVA: 0x00091938 File Offset: 0x0008FB38
		public string DefaultPrinter
		{
			get
			{
				return OO_00oOO.DefaultPrinter;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001636 RID: 5686 RVA: 0x0009193F File Offset: 0x0008FB3F
		public List<string> GetPaperSources
		{
			get
			{
				return OO_00oOO.O._Oo_.(A_0);
			}
		}

		// Token: 0x06001637 RID: 5687 RVA: 0x00091947 File Offset: 0x0008FB47
		public void CloseSplashForm()
		{
			OO_00oOO.CloseSplashForm();
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001638 RID: 5688 RVA: 0x0009194E File Offset: 0x0008FB4E
		// (set) Token: 0x06001639 RID: 5689 RVA: 0x00091955 File Offset: 0x0008FB55
		public bool MarkModifedCell
		{
			get
			{
				return OO_00oOO.MarkModifedCell;
			}
			set
			{
				OO_00oOO.MarkModifedCell = value;
			}
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x0009195D File Offset: 0x0008FB5D
		public string EditConnectionString(string ConnectionString = "")
		{
			return OO_00oOO.EditConnectionString(ConnectionString);
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x00091965 File Offset: 0x0008FB65
		public List<string> GetTableNamesFromConnection(string ConnectionName)
		{
			return OO_00oOO.GetTableNamesFromConnection(ConnectionName);
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x0009196D File Offset: 0x0008FB6D
		public double Round2(double x, int y)
		{
			return OO_00oOO.Round2(x, y);
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x00091976 File Offset: 0x0008FB76
		public string HardDiskId()
		{
			return OO_00oOO.HardDiskId();
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x0009197D File Offset: 0x0008FB7D
		public string IssueName()
		{
			return OO_00oOO.IssueName();
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x00091984 File Offset: 0x0008FB84
		public void ExportStructure()
		{
			OO_00oOO.ExportStructure();
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x0009198B File Offset: 0x0008FB8B
		public void ExportEventCode(OO_00oOO.OOO0O__OOO tpe = OO_00oOO.OOO0O__OOO.O_O0O._0o_O., string nm = "")
		{
			OO_00oOO.o__.OO0o.(tpe, nm);
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001641 RID: 5697 RVA: 0x00091994 File Offset: 0x0008FB94
		public RegistryProxy Registry
		{
			get
			{
				return OO_00oOO.Registry;
			}
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x0009199C File Offset: 0x0008FB9C
		public string InputPassword(ref string passWord, string Text, string Description)
		{
			string result;
			if (OO_00oOO.InputPassword(ref passWord, Text, Description))
			{
				result = passWord;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x000919C0 File Offset: 0x0008FBC0
		public string InputValue(params object[] args)
		{
			if (args.Length >= 3)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(args[0]);
				string text = args[1].ToString();
				string description = args[2].ToString();
				if (args.Length == 3)
				{
					if (OO_00oOO.InputValue(ref objectValue, text, description))
					{
						return objectValue.ToString();
					}
					return null;
				}
				else if (args.Length >= 4)
				{
					if (args[3] is bool)
					{
						if (OO_00oOO.InputValue(ref objectValue, text, description, Conversions.ToBoolean(args[3])))
						{
							return objectValue.ToString();
						}
						return null;
					}
					else if (args[3] is string)
					{
						if (args.Length == 4)
						{
							if (OO_00oOO.InputValue(ref objectValue, text, description, args[3].ToString()))
							{
								return objectValue.ToString();
							}
							return null;
						}
						else if (args.Length >= 5 && args[4] is bool)
						{
							bool multiSelect = Conversions.ToBoolean(args[4]);
							if (OO_00oOO.InputValue(ref objectValue, text, description, args[3].ToString(), multiSelect))
							{
								return objectValue.ToString();
							}
							return null;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x00091AB7 File Offset: 0x0008FCB7
		public bool FileIsOpened(string FName)
		{
			return OO_00oOO.FileIsOpened(FName);
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001645 RID: 5701 RVA: 0x00091ABF File Offset: 0x0008FCBF
		public Form BaseMainForm
		{
			get
			{
				return OO_00oOO.BaseMainForm;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001646 RID: 5702 RVA: 0x00091AC6 File Offset: 0x0008FCC6
		// (set) Token: 0x06001647 RID: 5703 RVA: 0x00091ACD File Offset: 0x0008FCCD
		public bool TableCaptionVisible
		{
			get
			{
				return OO_00oOO.TableCaptionVisible;
			}
			set
			{
				OO_00oOO.TableCaptionVisible = value;
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06001648 RID: 5704 RVA: 0x00091AD5 File Offset: 0x0008FCD5
		// (set) Token: 0x06001649 RID: 5705 RVA: 0x00091ADC File Offset: 0x0008FCDC
		public bool ShowCloseButton
		{
			get
			{
				return OO_00oOO.ShowCloseButton;
			}
			set
			{
				OO_00oOO.ShowCloseButton = value;
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x0600164A RID: 5706 RVA: 0x00091AE4 File Offset: 0x0008FCE4
		public long LastInputTickCount
		{
			get
			{
				return OO_00oOO.LastInputTickCount;
			}
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x00091AEB File Offset: 0x0008FCEB
		public void CreateBlankAccessFile()
		{
			OO_00oOO.CreateBlankAccessFile();
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x0600164C RID: 5708 RVA: 0x00091AF2 File Offset: 0x0008FCF2
		public UserInfos Users
		{
			get
			{
				return OO_00oOO.Users;
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x0600164D RID: 5709 RVA: 0x00091AF9 File Offset: 0x0008FCF9
		public FoxSMSControl FoxSMS
		{
			get
			{
				return OO_00oOO.FoxSMS;
			}
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x00091B00 File Offset: 0x0008FD00
		public bool CompactAccessFile(string FileName, string PassWord = "", bool backup = true)
		{
			return OO_00oOO.CompactAccessFile(FileName, PassWord, backup);
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x00091B0A File Offset: 0x0008FD0A
		public bool CompactToAccess(string FileName, string Password)
		{
			return OO_00oOO.CompactToAccess(FileName, Password);
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x00091B13 File Offset: 0x0008FD13
		public bool TryConnectHost(string address)
		{
			return OO_00oOO.TryConnectHost(address);
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00091B1B File Offset: 0x0008FD1B
		public int FindAppWindow(string Caption)
		{
			return OO_00oOO.FindAppWindow(Caption);
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x00091B23 File Offset: 0x0008FD23
		public bool ShowAppWindow(string Caption, int State)
		{
			return OO_00oOO.ShowAppWindow(Caption, State);
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x00091B2C File Offset: 0x0008FD2C
		public void LockBaseMainForm()
		{
			OO_00oOO.LockBaseMainForm();
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x00091B33 File Offset: 0x0008FD33
		public void UnlockBaseMainForm()
		{
			OO_00oOO.UnlockBaseMainForm();
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06001655 RID: 5717 RVA: 0x00091B3A File Offset: 0x0008FD3A
		// (set) Token: 0x06001656 RID: 5718 RVA: 0x00091B41 File Offset: 0x0008FD41
		public bool SystemMenu
		{
			get
			{
				return OO_00oOO.SystemMenu;
			}
			set
			{
				OO_00oOO.SystemMenu = value;
			}
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x00091B49 File Offset: 0x0008FD49
		public string CExp(string expr, params string[] values)
		{
			return OO_00oOO.CExp(expr, values);
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06001658 RID: 5720 RVA: 0x00091B52 File Offset: 0x0008FD52
		// (set) Token: 0x06001659 RID: 5721 RVA: 0x00091B59 File Offset: 0x0008FD59
		public bool SystemReady
		{
			get
			{
				return OO_00oOO.SystemReady;
			}
			set
			{
				OO_00oOO.SystemReady = value;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x0600165A RID: 5722 RVA: 0x00091B61 File Offset: 0x0008FD61
		public IMServerCollections IMServers
		{
			get
			{
				return OO_00oOO.IMServers;
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x0600165B RID: 5723 RVA: 0x00091B68 File Offset: 0x0008FD68
		public IMClientCollections IMClients
		{
			get
			{
				return OO_00oOO.IMClients;
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x0600165C RID: 5724 RVA: 0x00091B6F File Offset: 0x0008FD6F
		public IMServerCollections QQServers
		{
			get
			{
				return OO_00oOO.QQServers;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x0600165D RID: 5725 RVA: 0x00091B76 File Offset: 0x0008FD76
		public IMClientCollections QQClients
		{
			get
			{
				return OO_00oOO.QQClients;
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x0600165E RID: 5726 RVA: 0x00091B7D File Offset: 0x0008FD7D
		public OOOo_o UDPClients
		{
			get
			{
				return OO_00oOO.UDPClients;
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x0600165F RID: 5727 RVA: 0x00091B84 File Offset: 0x0008FD84
		public IMServer QQServer
		{
			get
			{
				return OO_00oOO.QQServer;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001660 RID: 5728 RVA: 0x00091B8B File Offset: 0x0008FD8B
		public IMClient QQClient
		{
			get
			{
				return OO_00oOO.QQClient;
			}
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x00091B92 File Offset: 0x0008FD92
		public string GetPinYin(string hzStr, int mode = 0)
		{
			return OO_00oOO.GetPinYin(hzStr, mode);
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x00091B9B File Offset: 0x0008FD9B
		public DateTime ReadBirthDay(string PIN)
		{
			return ChinesFunctions.ReadBirthDay(PIN);
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x00091BA3 File Offset: 0x0008FDA3
		public string ReadSex(string PIN)
		{
			return ChinesFunctions.ReadSex(PIN);
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x00091BAB File Offset: 0x0008FDAB
		public bool ValidPIN(string PIN)
		{
			return ChinesFunctions.ValidPIN(PIN);
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x00091BB3 File Offset: 0x0008FDB3
		public string CLDate(DateTime value)
		{
			return ChinesFunctions.CLDate(value);
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x00091BBB File Offset: 0x0008FDBB
		public string CUDate(DateTime Value)
		{
			return ChinesFunctions.CUDate(Value);
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x00091BC3 File Offset: 0x0008FDC3
		public string CCDate(DateTime value)
		{
			return ChinesFunctions.CCDate(value);
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x00091BCB File Offset: 0x0008FDCB
		public string CUMoney(string Value)
		{
			return ChinesFunctions.CUMoney(Value);
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x00091BD3 File Offset: 0x0008FDD3
		public string CUNumber(string value)
		{
			return ChinesFunctions.CUNumber(value);
		}

		// Token: 0x0600166A RID: 5738 RVA: 0x00091BDB File Offset: 0x0008FDDB
		public string CUNUM(int value)
		{
			return ChinesFunctions.CUNUM(value);
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x00091BE3 File Offset: 0x0008FDE3
		public string CLNUM(int value)
		{
			return ChinesFunctions.CLNUM(value);
		}

		// Token: 0x0600166C RID: 5740 RVA: 0x00091BEB File Offset: 0x0008FDEB
		public string CCNumber(string Value)
		{
			return ChinesFunctions.CCNumber(Value);
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x00091BF3 File Offset: 0x0008FDF3
		public string EUMoney(string Value)
		{
			return ChinesFunctions.EUMoney(Value);
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x00091BFB File Offset: 0x0008FDFB
		public string EUNumber(string Value)
		{
			return ChinesFunctions.EUMoney(Value);
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x00091C04 File Offset: 0x0008FE04
		public char GetDigit(params object[] args)
		{
			char digit;
			if (args.Length == 2)
			{
				digit = ChinesFunctions.GetDigit(Conversions.ToString(args[0]), Conversions.ToInteger(args[1]), '￥');
			}
			else if (args.Length == 3)
			{
				digit = ChinesFunctions.GetDigit(Conversions.ToString(args[0]), Conversions.ToInteger(args[1]), Conversions.ToChar(args[2]));
			}
			return digit;
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x00091C59 File Offset: 0x0008FE59
		public string StrToWide(string str)
		{
			return ChinesFunctions.StrToWide(str);
		}

		// Token: 0x06001671 RID: 5745 RVA: 0x00091C61 File Offset: 0x0008FE61
		public string StrToNarrow(string str)
		{
			return ChinesFunctions.StrToNarrow(str);
		}

		// Token: 0x06001672 RID: 5746 RVA: 0x00091C69 File Offset: 0x0008FE69
		public string StrToSimplified(string str)
		{
			return ChinesFunctions.StrToSimplified(str);
		}

		// Token: 0x06001673 RID: 5747 RVA: 0x00091C71 File Offset: 0x0008FE71
		public string StrToTraditional(string str)
		{
			return ChinesFunctions.StrToTraditional(str);
		}

		// Token: 0x06001674 RID: 5748 RVA: 0x00091C79 File Offset: 0x0008FE79
		public void DateYMD(DateTime dt1, DateTime dt2, ref int y, ref int m, ref int d)
		{
			ChinesFunctions.DateYMD(dt1, dt2, ref y, ref m, ref d);
		}

		// Token: 0x06001675 RID: 5749 RVA: 0x00091C87 File Offset: 0x0008FE87
		public string DecToBin(long Dec)
		{
			return ChinesFunctions.DecToBin(Dec);
		}

		// Token: 0x06001676 RID: 5750 RVA: 0x00091C8F File Offset: 0x0008FE8F
		public string DecToHex(long Dec)
		{
			return ChinesFunctions.DecToHex(Dec);
		}

		// Token: 0x06001677 RID: 5751 RVA: 0x00091C97 File Offset: 0x0008FE97
		public string DecToOct(long Dec)
		{
			return ChinesFunctions.DecToOct(Dec);
		}

		// Token: 0x06001678 RID: 5752 RVA: 0x00091C9F File Offset: 0x0008FE9F
		public long HexToDec(string value)
		{
			return ChinesFunctions.HexToDec(value);
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x00091CA7 File Offset: 0x0008FEA7
		public long OctToDec(string value)
		{
			return ChinesFunctions.OctToDec(value);
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x00091CAF File Offset: 0x0008FEAF
		public long BinToDec(string value)
		{
			return this.BinToDec(value);
		}

		// Token: 0x0600167B RID: 5755 RVA: 0x00091CB8 File Offset: 0x0008FEB8
		public string EncryptText(string Text, string Key, string IV)
		{
			return o__Oo__OOO0_.EncryptText(Text, Key, IV);
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x00091CC2 File Offset: 0x0008FEC2
		public string DecryptText(string Text, string Key, string IV)
		{
			return o__Oo__OOO0_.DecryptText(Text, Key, IV);
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x00091CCC File Offset: 0x0008FECC
		public string MD5Encrypt(string strToHash)
		{
			return o__Oo__OOO0_.MD5Encrypt(strToHash);
		}

		// Token: 0x0600167E RID: 5758 RVA: 0x00091CD4 File Offset: 0x0008FED4
		public string CRCCheckFile(string FileName)
		{
			return o__Oo__OOO0_.CRCCheckFile(FileName);
		}

		// Token: 0x0600167F RID: 5759 RVA: 0x00091CDC File Offset: 0x0008FEDC
		public string CRCCheckString(string strValue)
		{
			return o__Oo__OOO0_.CRCCheckString(strValue);
		}

		// Token: 0x06001680 RID: 5760 RVA: 0x00091CE4 File Offset: 0x0008FEE4
		public bool EncryptFile(string InFile, string OutFile, string PassWord)
		{
			return o__Oo__OOO0_.EncryptFile(InFile, OutFile, PassWord);
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x00091CEE File Offset: 0x0008FEEE
		public bool DecryptFile(string InFile, string OutFile, string PassWord)
		{
			return o__Oo__OOO0_.DecryptFile(InFile, OutFile, PassWord);
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001682 RID: 5762 RVA: 0x00091CF8 File Offset: 0x0008FEF8
		public HttpListenter HttpServer
		{
			get
			{
				return OO_00oOO.HttpServer;
			}
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x00091CFF File Offset: 0x0008FEFF
		public void PopMessage(string Message, string Caption = "提示", PopiconEnum Icon = PopiconEnum.Infomation, int Duration = -1)
		{
			OO_00oOO.PopMessage(Message, Caption, Icon, Duration);
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06001684 RID: 5764 RVA: 0x00091D0B File Offset: 0x0008FF0B
		public string DongleID
		{
			get
			{
				return OO_00oOO.DongleID;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001685 RID: 5765 RVA: 0x00091D12 File Offset: 0x0008FF12
		public string ProjectID
		{
			get
			{
				return OO_00oOO.ProjectID;
			}
		}

		// Token: 0x06001686 RID: 5766 RVA: 0x00091D19 File Offset: 0x0008FF19
		public void Sleep(int msec)
		{
			OO_00oOO.Sleep(msec);
		}

		// Token: 0x06001687 RID: 5767 RVA: 0x00091D21 File Offset: 0x0008FF21
		public int OSVersion()
		{
			return OO_00oOO.OSVersion();
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001688 RID: 5768 RVA: 0x00091D28 File Offset: 0x0008FF28
		// (set) Token: 0x06001689 RID: 5769 RVA: 0x00091D2F File Offset: 0x0008FF2F
		public string ControlTheme
		{
			get
			{
				return OO_00oOO.ControlTheme;
			}
			set
			{
				OO_00oOO.ControlTheme = value;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x0600168A RID: 5770 RVA: 0x00091D37 File Offset: 0x0008FF37
		// (set) Token: 0x0600168B RID: 5771 RVA: 0x00091D3E File Offset: 0x0008FF3E
		public string RibbonTheme
		{
			get
			{
				return OO_00oOO.RibbonTheme;
			}
			set
			{
				OO_00oOO.RibbonTheme = value;
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x0600168C RID: 5772 RVA: 0x00091D46 File Offset: 0x0008FF46
		// (set) Token: 0x0600168D RID: 5773 RVA: 0x00091D4D File Offset: 0x0008FF4D
		public string GridTheme
		{
			get
			{
				return OO_00oOO.GridTheme;
			}
			set
			{
				OO_00oOO.GridTheme = value;
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x0600168E RID: 5774 RVA: 0x00091D55 File Offset: 0x0008FF55
		public List<string> Themes
		{
			get
			{
				return OO_00oOO.Themes;
			}
		}

		// Token: 0x0600168F RID: 5775 RVA: 0x00091D5C File Offset: 0x0008FF5C
		public bool isUserColdeRunning()
		{
			return OO_00oOO.isUserColdeRunning();
		}

		// Token: 0x06001690 RID: 5776 RVA: 0x00091D64 File Offset: 0x0008FF64
		[EditorBrowsable(EditorBrowsableState.Never)]
		public GroupTableBuilder GroupTableBuilder(string TableName, params object[] args)
		{
			GroupTableBuilder result;
			try
			{
				int num = args.Length;
				if (num != 1)
				{
					if (num == 2)
					{
						object objectValue = RuntimeHelpers.GetObjectValue(args[0]);
						object objectValue2 = RuntimeHelpers.GetObjectValue(args[1]);
						if (objectValue is DataTable && objectValue2 is string)
						{
							DataTable a_ = (DataTable)objectValue;
							string a_2 = Conversions.ToString(objectValue2);
							return new GroupTableBuilder(TableName, a_, a_2);
						}
						if (objectValue is string && objectValue2 is string)
						{
							string a_3 = Conversions.ToString(objectValue);
							string a_4 = Conversions.ToString(objectValue2);
							return new GroupTableBuilder(TableName, a_3, a_4);
						}
					}
				}
				else
				{
					object objectValue3 = RuntimeHelpers.GetObjectValue(args[0]);
					if (objectValue3 is DataTable)
					{
						DataTable a_5 = (DataTable)objectValue3;
						return new GroupTableBuilder(TableName, a_5);
					}
					if (objectValue3 is string)
					{
						string a_6 = Conversions.ToString(objectValue3);
						return new GroupTableBuilder(TableName, a_6);
					}
				}
				throw new Exception("传入的参数组合不匹配GroupTableBuilder的任何构造函数，请检查参数类型和个数！");
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(string.Format("创建GroupTableBuilder失败：{0}", ex.Message), MsgBoxStyle.OkOnly, null);
				result = null;
			}
			return result;
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x00091E84 File Offset: 0x00090084
		[EditorBrowsable(EditorBrowsableState.Never)]
		public CrossTableBuilder CrossTableBuilder(string TableName, params object[] args)
		{
			int num = args.Length;
			if (num != 1)
			{
				if (num == 2)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(args[0]);
					object objectValue2 = RuntimeHelpers.GetObjectValue(args[1]);
					if (objectValue is DataTable && objectValue2 is string)
					{
						DataTable a_ = (DataTable)objectValue;
						string a_2 = Conversions.ToString(objectValue2);
						return new CrossTableBuilder(TableName, a_, a_2);
					}
					if (objectValue is string && objectValue2 is string)
					{
						string a_3 = Conversions.ToString(objectValue);
						string a_4 = Conversions.ToString(objectValue2);
						return new CrossTableBuilder(TableName, a_3, a_4);
					}
				}
			}
			else
			{
				object objectValue3 = RuntimeHelpers.GetObjectValue(args[0]);
				if (objectValue3 is DataTable)
				{
					DataTable a_5 = (DataTable)objectValue3;
					return new CrossTableBuilder(TableName, a_5);
				}
				if (objectValue3 is string)
				{
					string a_6 = Conversions.ToString(objectValue3);
					return new CrossTableBuilder(TableName, a_6);
				}
			}
			return null;
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x00091F60 File Offset: 0x00090160
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SQLCrossTableBuilder SQLCrossTableBuilder(string TableName, params object[] args)
		{
			int num = args.Length;
			if (num != 1)
			{
				if (num == 2)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(args[0]);
					object objectValue2 = RuntimeHelpers.GetObjectValue(args[1]);
					if (objectValue is string && objectValue2 is string)
					{
						string a_ = Conversions.ToString(objectValue);
						string a_2 = Conversions.ToString(objectValue2);
						return new SQLCrossTableBuilder(TableName, a_, a_2);
					}
				}
			}
			else
			{
				object objectValue3 = RuntimeHelpers.GetObjectValue(args[0]);
				if (objectValue3 is string)
				{
					string a_3 = Conversions.ToString(objectValue3);
					return new SQLCrossTableBuilder(TableName, a_3);
				}
			}
			return null;
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x00091FE8 File Offset: 0x000901E8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SQLGroupTableBuilder SQLGroupTableBuilder(string TableName, params object[] args)
		{
			int num = args.Length;
			if (num != 1)
			{
				if (num == 2)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(args[0]);
					object objectValue2 = RuntimeHelpers.GetObjectValue(args[1]);
					if (objectValue is string && objectValue2 is string)
					{
						string a_ = Conversions.ToString(objectValue);
						string a_2 = Conversions.ToString(objectValue2);
						return new SQLGroupTableBuilder(TableName, a_, a_2);
					}
				}
			}
			else
			{
				object objectValue3 = RuntimeHelpers.GetObjectValue(args[0]);
				if (objectValue3 is string)
				{
					string a_3 = Conversions.ToString(objectValue3);
					return new SQLGroupTableBuilder(TableName, a_3);
				}
			}
			return null;
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x0009206D File Offset: 0x0009026D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SQLJoinTableBuilder SQLJoinTableBuilder(string TableName, string BaseTable)
		{
			return new SQLJoinTableBuilder(TableName, BaseTable);
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x00092078 File Offset: 0x00090278
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SQLCommand SQLCommand(params object[] args)
		{
			SQLCommand result;
			if (args.Length == 0)
			{
				result = new SQLCommand();
			}
			else if (args.Length == 1)
			{
				result = new SQLCommand(Conversions.ToString(args[0]));
			}
			else if (args.Length == 2)
			{
				result = new SQLCommand(Conversions.ToString(args[0]), Conversions.ToString(args[1]));
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x000920C9 File Offset: 0x000902C9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DropTreeBuilder DropTreeBuilder()
		{
			return new DropTreeBuilder();
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x000920D0 File Offset: 0x000902D0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public QueryBuilder QueryBuilder(params object[] args)
		{
			QueryBuilder result;
			if (args.Length == 0)
			{
				result = new QueryBuilder();
			}
			else if (args.Length == 1)
			{
				result = new QueryBuilder(Conversions.ToString(args[0]));
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x00092104 File Offset: 0x00090304
		[EditorBrowsable(EditorBrowsableState.Never)]
		public OuterTableBuilder OuterTableBuilder(params object[] args)
		{
			OuterTableBuilder result;
			if (args.Length == 0)
			{
				result = new OuterTableBuilder();
			}
			else if (args.Length == 1)
			{
				result = new OuterTableBuilder(Conversions.ToString(args[0]));
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001699 RID: 5785 RVA: 0x00092138 File Offset: 0x00090338
		[EditorBrowsable(EditorBrowsableState.Never)]
		public InlineMRPBuilder InlineMRPBuilder(params object[] args)
		{
			InlineMRPBuilder result;
			if (args.Length == 0)
			{
				result = new InlineMRPBuilder();
			}
			else if (args.Length == 1)
			{
				result = new InlineMRPBuilder(Conversions.ToString(args[0]));
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x0009216C File Offset: 0x0009036C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public LayersMRPBuilder LayersMRPBuilder(params object[] args)
		{
			LayersMRPBuilder result;
			if (args.Length == 0)
			{
				result = new LayersMRPBuilder();
			}
			else if (args.Length == 1)
			{
				result = new LayersMRPBuilder(Conversions.ToString(args[0]));
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x0009219F File Offset: 0x0009039F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public InlineTreeSetting InlineTreeSetting()
		{
			return new InlineTreeSetting();
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x000921A6 File Offset: 0x000903A6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public LayerTreeSetting LayerTreeSetting()
		{
			return new LayerTreeSetting();
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x000921AD File Offset: 0x000903AD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public GroupTreeSetting GroupTreeSetting()
		{
			return new GroupTreeSetting();
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x000921B4 File Offset: 0x000903B4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Exporter Exporter()
		{
			return new Exporter();
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x000921BB File Offset: 0x000903BB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Importer Importer()
		{
			return new Importer();
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x000921C2 File Offset: 0x000903C2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Merger Merger()
		{
			return new Merger();
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x000921C9 File Offset: 0x000903C9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SaveFileDialogForjs SaveFileDialog()
		{
			return new SaveFileDialogForjs(this.o0oo0O._.);
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x000921D6 File Offset: 0x000903D6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public OpenFileDialogForjs OpenFileDialog()
		{
			return new OpenFileDialogForjs(this.o0oo0O._.);
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x000921E3 File Offset: 0x000903E3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public FolderBrowserDialogForjs FolderBrowserDialog()
		{
			return new FolderBrowserDialogForjs(this.o0oo0O._.);
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x000921F0 File Offset: 0x000903F0
		public ColorDialogJs ColorDialog()
		{
			return new ColorDialogJs(this.o0oo0O._.);
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x000921FD File Offset: 0x000903FD
		public FontDialogJs FontDialog()
		{
			return new FontDialogJs(this.o0oo0O._.);
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x0009220A File Offset: 0x0009040A
		public MessageBoxForJs MessageBox()
		{
			return new MessageBoxForJs(this.o0oo0O._.);
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x00092217 File Offset: 0x00090417
		public FileInfo FileInfo(string file)
		{
			return new FileInfo(file);
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x00092220 File Offset: 0x00090420
		public Font Font(params object[] args)
		{
			Font result;
			if (args.Length == 2)
			{
				result = new Font(Conversions.ToString(args[0]), (float)Conversions.ToInteger(args[1]));
			}
			else
			{
				result = new Font(Conversions.ToString(args[0]), (float)Conversions.ToInteger(args[1]), (FontStyle)Conversions.ToInteger(args[2]));
			}
			return result;
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x0009226C File Offset: 0x0009046C
		public DataTableBuilder DataTableBuilder(string TableName)
		{
			return new DataTableBuilder(TableName);
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x00092274 File Offset: 0x00090474
		public SubtotalGroup SubtotalGroup()
		{
			return new SubtotalGroup();
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x0009227B File Offset: 0x0009047B
		public ImageMap ImageMap()
		{
			return new ImageMap();
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x00092282 File Offset: 0x00090482
		public MultiDataMap MultiDataMap()
		{
			return new MultiDataMap();
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x00092289 File Offset: 0x00090489
		public Process Process()
		{
			return new Process();
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x00092290 File Offset: 0x00090490
		public TableDataMap TableDataMap()
		{
			return new TableDataMap();
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x00092297 File Offset: 0x00090497
		public DataMapJs DataMap()
		{
			return new DataMapJs();
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x000922A0 File Offset: 0x000904A0
		public FTPClient FTPClient(params object[] args)
		{
			FTPClient result;
			if (args.Length == 0)
			{
				result = new FTPClient();
			}
			else
			{
				if (args.Length >= 3)
				{
					string a_ = Conversions.ToString(args[0]);
					string a_2 = Conversions.ToString(args[1]);
					string a_3 = Conversions.ToString(args[2]);
					switch (args.Length)
					{
					case 3:
						return new FTPClient(a_, a_2, a_3, null);
					case 4:
					{
						Encoding encoding = Encoding.GetEncoding(Conversions.ToString(args[3]));
						return new FTPClient(a_, a_2, a_3, encoding);
					}
					case 5:
					case 6:
					{
						int a_4 = Conversions.ToInteger(args[3]);
						int a_5 = Conversions.ToInteger(args[4]);
						if (args.Length == 5)
						{
							return new FTPClient(a_, a_2, a_3, a_4, a_5, null);
						}
						Encoding encoding2 = Encoding.GetEncoding(Conversions.ToString(args[5]));
						return new FTPClient(a_, a_2, a_3, a_4, a_5, encoding2);
					}
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x00092376 File Offset: 0x00090576
		public InlineGroupTableBuilder InlineGroupTableBuilder(string TableName)
		{
			return new InlineGroupTableBuilder(TableName);
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x0009237E File Offset: 0x0009057E
		public LayersGroupTableBuilder LayersGroupTableBuilder(string TableName)
		{
			return new LayersGroupTableBuilder(TableName);
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x00092386 File Offset: 0x00090586
		public MailSender MailSender()
		{
			return new MailSender();
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x060016B4 RID: 5812 RVA: 0x0009238D File Offset: 0x0009058D
		public RibbonMenuJs RibbonMenu
		{
			get
			{
				if (this.o0oo0O._. == null)
				{
					this.o0oo0O._. = new RibbonMenuJs();
				}
				return this.o0oo0O._.;
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x060016B5 RID: 5813 RVA: 0x000923A8 File Offset: 0x000905A8
		public SendkeysJs SendKeys
		{
			get
			{
				if (this.o0oo0O._. == null)
				{
					this.o0oo0O._. = new SendkeysJs();
				}
				return this.o0oo0O._.;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x060016B6 RID: 5814 RVA: 0x000923C3 File Offset: 0x000905C3
		public ClipBoardJs ClipBoard
		{
			get
			{
				if (this.o0oo0O._. == null)
				{
					this.o0oo0O._. = new ClipBoardJs();
				}
				return this.o0oo0O._.;
			}
		}

		// Token: 0x04000912 RID: 2322
		private readonly List<Assembly> <<EMPTY_NAME>>;

		// Token: 0x04000913 RID: 2323
		private readonly List<string> <<EMPTY_NAME>>;

		// Token: 0x04000914 RID: 2324
		private readonly Dictionary<string, Type> <<EMPTY_NAME>>;

		// Token: 0x04000915 RID: 2325
		private WebViewer <<EMPTY_NAME>>;

		// Token: 0x04000916 RID: 2326
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000917 RID: 2327
		private Randjs <<EMPTY_NAME>>;

		// Token: 0x04000918 RID: 2328
		private PYJS <<EMPTY_NAME>>;

		// Token: 0x04000919 RID: 2329
		private AudioJs <<EMPTY_NAME>>;

		// Token: 0x0400091A RID: 2330
		private RibbonMenuJs <<EMPTY_NAME>>;

		// Token: 0x0400091B RID: 2331
		private SendkeysJs <<EMPTY_NAME>>;

		// Token: 0x0400091C RID: 2332
		private ClipBoardJs <<EMPTY_NAME>>;
	}
}
