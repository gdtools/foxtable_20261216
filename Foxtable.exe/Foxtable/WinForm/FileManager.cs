using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 文件管理器
	/// </summary>
	// Token: 0x02000520 RID: 1312
	[ComVisible(true)]
	public class FileManager : Control, O_OooOo0_
	{
		// Token: 0x060057D5 RID: 22485 RVA: 0x0025D674 File Offset: 0x0025B874
		internal FileManager(FileManager A_0) : base(A_0, ControlTypeEnum.FileManager)
		{
			this.O_._oO_o. = BooleanEnum.True;
			this.o_0_o._0oO. = BooleanEnum.False;
			this.O_._oO_o. = 21;
			this.ooO_O0.OOOoo_. = A_0;
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x1700143F RID: 5183
		// (get) Token: 0x060057D6 RID: 22486 RVA: 0x0025D69C File Offset: 0x0025B89C
		// (set) Token: 0x060057D7 RID: 22487 RVA: 0x0025D6A4 File Offset: 0x0025B8A4
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.ooO_O0.OOOoo_..DataBindings.Clear();
				this.ooO_O0.OOOoo_..FileString = null;
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.FileManager, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.ooO_O0.OOOoo_..DataBindings.Add("FileString", OO_00oOO.Vars.VariableTable, text);
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("FileString", value);
							if (binding != null)
							{
								this.ooO_O0.OOOoo_..DataBindings.Add(binding);
								if (this.ooO_O0.OOOoo_..DataBindings.Count > 0)
								{
									this.ooO_O0.OOOoo_..DataBindings[0].DataSourceUpdateMode = DataSourceUpdateMode.Never;
								}
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// 是否只读
		/// </summary>
		// Token: 0x17001440 RID: 5184
		// (get) Token: 0x060057D8 RID: 22488 RVA: 0x0025D7B3 File Offset: 0x0025B9B3
		// (set) Token: 0x060057D9 RID: 22489 RVA: 0x0025D7C0 File Offset: 0x0025B9C0
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.ooO_O0.OOOoo_..ReadOnly;
			}
			set
			{
				this.ooO_O0.OOOoo_..ReadOnly = value;
			}
		}

		/// <summary>
		/// 是否在FileManager的底端显示增加、删除、清除、打开等命令
		/// </summary>
		// Token: 0x17001441 RID: 5185
		// (get) Token: 0x060057DA RID: 22490 RVA: 0x0025D7CE File Offset: 0x0025B9CE
		// (set) Token: 0x060057DB RID: 22491 RVA: 0x0025D7E3 File Offset: 0x0025B9E3
		public bool CommandVisible
		{
			get
			{
				return !this.ooO_O0.OOOoo_..SplitContainer1.Panel2Collapsed;
			}
			set
			{
				this.ooO_O0.OOOoo_..SplitContainer1.Panel2Collapsed = !value;
			}
		}

		/// <summary>
		/// 是否允许用户单击打开命令调用第三方程序来打开文件
		/// </summary>
		// Token: 0x17001442 RID: 5186
		// (get) Token: 0x060057DC RID: 22492 RVA: 0x0025D7F9 File Offset: 0x0025B9F9
		// (set) Token: 0x060057DD RID: 22493 RVA: 0x0025D80B File Offset: 0x0025BA0B
		public bool OpenEnabled
		{
			get
			{
				return this.ooO_O0.OOOoo_..Open.Enabled;
			}
			set
			{
				this.ooO_O0.OOOoo_..Open.Enabled = value;
			}
		}

		/// <summary>
		/// 是否允许用户双击打开文件
		/// </summary>
		// Token: 0x17001443 RID: 5187
		// (get) Token: 0x060057DE RID: 22494 RVA: 0x0025D81E File Offset: 0x0025BA1E
		// (set) Token: 0x060057DF RID: 22495 RVA: 0x0025D82B File Offset: 0x0025BA2B
		public bool DoubleClickOpen
		{
			get
			{
				return this.ooO_O0.OOOoo_..DoubleClickOpen;
			}
			set
			{
				this.ooO_O0.OOOoo_..DoubleClickOpen = value;
			}
		}

		/// <summary>
		/// 返回或设置用户在FileManager中选择的文件
		/// </summary>
		// Token: 0x17001444 RID: 5188
		// (get) Token: 0x060057E0 RID: 22496 RVA: 0x0025D83C File Offset: 0x0025BA3C
		// (set) Token: 0x060057E1 RID: 22497 RVA: 0x0025D87C File Offset: 0x0025BA7C
		public string SelectedItem
		{
			get
			{
				string result;
				if (this.ooO_O0.OOOoo_..ListBox1.SelectedItem == null)
				{
					result = "";
				}
				else
				{
					result = this.ooO_O0.OOOoo_..ListBox1.SelectedItem.ToString();
				}
				return result;
			}
			set
			{
				int num = this.ooO_O0.OOOoo_..ListBox1.Items.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (Operators.CompareString(this.ooO_O0.OOOoo_..ListBox1.Items[i].ToString(), value, true) == 0)
					{
						this.ooO_O0.OOOoo_..ListBox1.SelectedIndex = i;
						return;
					}
				}
			}
		}

		/// <summary>
		/// 一个集合，用于批量设置或返回FileManager中的所有文件
		/// </summary>
		// Token: 0x17001445 RID: 5189
		// (get) Token: 0x060057E2 RID: 22498 RVA: 0x0025D8E4 File Offset: 0x0025BAE4
		// (set) Token: 0x060057E3 RID: 22499 RVA: 0x0025D940 File Offset: 0x0025BB40
		public List<string> Files
		{
			get
			{
				List<string> list = new List<string>();
				int num = this.ooO_O0.OOOoo_..ListBox1.Items.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					list.Add(this.ooO_O0.OOOoo_..ListBox1.Items[i].ToString());
				}
				return list;
			}
			set
			{
				string text = "";
				try
				{
					foreach (string str in value)
					{
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += "\r\n";
						}
						text += str;
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				this.ooO_O0.OOOoo_..FileString = text;
			}
		}

		/// <summary>
		/// 增加命令
		/// </summary>
		// Token: 0x17001446 RID: 5190
		// (get) Token: 0x060057E4 RID: 22500 RVA: 0x0025D9BC File Offset: 0x0025BBBC
		[o_00__("2285")]
		public Label AddCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..Add;
			}
		}

		/// <summary>
		/// 增加目录命令
		/// </summary>
		// Token: 0x17001447 RID: 5191
		// (get) Token: 0x060057E5 RID: 22501 RVA: 0x0025D9C9 File Offset: 0x0025BBC9
		[o_00__("2285")]
		public Label AddFolderCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..Folder;
			}
		}

		/// <summary>
		/// 清除命令
		/// </summary>
		// Token: 0x17001448 RID: 5192
		// (get) Token: 0x060057E6 RID: 22502 RVA: 0x0025D9D6 File Offset: 0x0025BBD6
		[o_00__("2285")]
		public Label ClearCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..Clear;
			}
		}

		/// <summary>
		/// 删除命令
		/// </summary>
		// Token: 0x17001449 RID: 5193
		// (get) Token: 0x060057E7 RID: 22503 RVA: 0x0025D9E3 File Offset: 0x0025BBE3
		[o_00__("2285")]
		public Label DeleteCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..Delete;
			}
		}

		/// <summary>
		/// 打开命令
		/// </summary>
		// Token: 0x1700144A RID: 5194
		// (get) Token: 0x060057E8 RID: 22504 RVA: 0x0025D9F0 File Offset: 0x0025BBF0
		[o_00__("2285")]
		public Label OpenCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..Open;
			}
		}

		/// <summary>
		/// 管理命令
		/// </summary>
		// Token: 0x1700144B RID: 5195
		// (get) Token: 0x060057E9 RID: 22505 RVA: 0x0025D9FD File Offset: 0x0025BBFD
		[o_00__("2285")]
		public Label ManagerCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..Manager;
			}
		}

		/// <summary>
		/// 另存命令
		/// </summary>
		// Token: 0x1700144C RID: 5196
		// (get) Token: 0x060057EA RID: 22506 RVA: 0x0025DA0A File Offset: 0x0025BC0A
		[o_00__("2285")]
		public Label SaveAsCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..SaveAs;
			}
		}

		/// <summary>
		/// 全屏命令
		/// </summary>
		// Token: 0x1700144D RID: 5197
		// (get) Token: 0x060057EB RID: 22507 RVA: 0x0025DA17 File Offset: 0x0025BC17
		public Label FullViewCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..FullView;
			}
		}

		/// <summary>
		/// 重连命令
		/// </summary>
		// Token: 0x1700144E RID: 5198
		// (get) Token: 0x060057EC RID: 22508 RVA: 0x0025DA24 File Offset: 0x0025BC24
		public Label ConnectCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..Connect;
			}
		}

		// Token: 0x060057ED RID: 22509 RVA: 0x0025DA31 File Offset: 0x0025BC31
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		/// <summary>
		/// 如果FileManager用于远程文件管理，那么可以用此属性返回或设置其对应的FTPClient。
		/// </summary>
		// Token: 0x1700144F RID: 5199
		// (get) Token: 0x060057EE RID: 22510 RVA: 0x0025DA3A File Offset: 0x0025BC3A
		// (set) Token: 0x060057EF RID: 22511 RVA: 0x0025DA47 File Offset: 0x0025BC47
		[o_00__("1898")]
		public FTPClient FTPClient
		{
			get
			{
				return this.ooO_O0.OOOoo_..FTPclient;
			}
			set
			{
				this.ooO_O0.OOOoo_..FTPclient = value;
			}
		}

		/// <summary>
		/// 是否自动更新文件
		/// </summary>
		// Token: 0x17001450 RID: 5200
		// (get) Token: 0x060057F0 RID: 22512 RVA: 0x0025DA55 File Offset: 0x0025BC55
		// (set) Token: 0x060057F1 RID: 22513 RVA: 0x0025DA62 File Offset: 0x0025BC62
		public bool AutoUpdate
		{
			get
			{
				return this.ooO_O0.OOOoo_..AutoUpdate;
			}
			set
			{
				this.ooO_O0.OOOoo_..AutoUpdate = value;
			}
		}

		// Token: 0x17001451 RID: 5201
		// (get) Token: 0x060057F2 RID: 22514 RVA: 0x0025DA70 File Offset: 0x0025BC70
		// (set) Token: 0x060057F3 RID: 22515 RVA: 0x0025DA78 File Offset: 0x0025BC78
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Remote
		{
			get
			{
				return this.O_._oO_o.;
			}
			set
			{
				this.O_._oO_o. = value;
			}
		}

		// Token: 0x17001452 RID: 5202
		// (get) Token: 0x060057F4 RID: 22516 RVA: 0x0025DA81 File Offset: 0x0025BC81
		// (set) Token: 0x060057F5 RID: 22517 RVA: 0x0025DA89 File Offset: 0x0025BC89
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Host
		{
			get
			{
				return this.O_._oO_o.;
			}
			set
			{
				this.O_._oO_o. = value;
			}
		}

		// Token: 0x17001453 RID: 5203
		// (get) Token: 0x060057F6 RID: 22518 RVA: 0x0025DA92 File Offset: 0x0025BC92
		// (set) Token: 0x060057F7 RID: 22519 RVA: 0x0025DA9A File Offset: 0x0025BC9A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Account
		{
			get
			{
				return this.oOoo_O_0.o_Oo.;
			}
			set
			{
				this.oOoo_O_0.o_Oo. = value;
			}
		}

		// Token: 0x17001454 RID: 5204
		// (get) Token: 0x060057F8 RID: 22520 RVA: 0x0025DAA3 File Offset: 0x0025BCA3
		// (set) Token: 0x060057F9 RID: 22521 RVA: 0x0025DAAB File Offset: 0x0025BCAB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Password
		{
			get
			{
				return this.oO__0._.;
			}
			set
			{
				this.oO__0._. = value;
			}
		}

		// Token: 0x17001455 RID: 5205
		// (get) Token: 0x060057FA RID: 22522 RVA: 0x0025DAB4 File Offset: 0x0025BCB4
		// (set) Token: 0x060057FB RID: 22523 RVA: 0x0025DABC File Offset: 0x0025BCBC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool UTF8
		{
			get
			{
				return this.Oo___.o.;
			}
			set
			{
				this.Oo___.o. = value;
			}
		}

		// Token: 0x17001456 RID: 5206
		// (get) Token: 0x060057FC RID: 22524 RVA: 0x0025DAC5 File Offset: 0x0025BCC5
		// (set) Token: 0x060057FD RID: 22525 RVA: 0x0025DACD File Offset: 0x0025BCCD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Port
		{
			get
			{
				return this.O_._oO_o.;
			}
			set
			{
				this.O_._oO_o. = value;
			}
		}

		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x060057FE RID: 22526 RVA: 0x0025DAD6 File Offset: 0x0025BCD6
		// (set) Token: 0x060057FF RID: 22527 RVA: 0x0025DADE File Offset: 0x0025BCDE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string RootDir
		{
			get
			{
				return this.O.00OO__0000oo.;
			}
			set
			{
				this.O.00OO__0000oo. = value;
			}
		}

		/// <summary>
		/// 增加文件
		/// </summary>
		/// <param name="FileName">要增加的文件</param>
		// Token: 0x06005800 RID: 22528 RVA: 0x0025DAE7 File Offset: 0x0025BCE7
		[o_00__("2697")]
		public void AddFile(string FileName)
		{
			this.ooO_O0.OOOoo_..o.o0Oo00o0.(FileName);
		}

		/// <summary>
		/// 删除文件
		/// </summary>
		/// <param name="Filename">要删除的文件</param>
		// Token: 0x06005801 RID: 22529 RVA: 0x0025DAF6 File Offset: 0x0025BCF6
		[o_00__("2698")]
		public void DeleteFile(string Filename)
		{
			this.ooO_O0.OOOoo_..o.o0Oo00o0.(Filename);
		}

		// Token: 0x17001458 RID: 5208
		// (get) Token: 0x06005802 RID: 22530 RVA: 0x0025DB04 File Offset: 0x0025BD04
		// (set) Token: 0x06005803 RID: 22531 RVA: 0x0025DB0C File Offset: 0x0025BD0C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string FolderName
		{
			get
			{
				return this.o0oOOo.Oo0Oo.;
			}
			set
			{
				this.o0oOOo.Oo0Oo. = value;
			}
		}

		// Token: 0x17001459 RID: 5209
		// (get) Token: 0x06005804 RID: 22532 RVA: 0x0025DB15 File Offset: 0x0025BD15
		// (set) Token: 0x06005805 RID: 22533 RVA: 0x0025DB1D File Offset: 0x0025BD1D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string SourceFolder
		{
			get
			{
				return this.oo.0__o.;
			}
			set
			{
				this.oo.0__o. = value;
			}
		}

		// Token: 0x1700145A RID: 5210
		// (get) Token: 0x06005806 RID: 22534 RVA: 0x0025DB26 File Offset: 0x0025BD26
		// (set) Token: 0x06005807 RID: 22535 RVA: 0x0025DB2E File Offset: 0x0025BD2E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public BooleanEnum AutoCopyAttachFile
		{
			get
			{
				return this.O_._oO_o.;
			}
			set
			{
				this.O_._oO_o. = value;
			}
		}

		// Token: 0x1700145B RID: 5211
		// (get) Token: 0x06005808 RID: 22536 RVA: 0x0025DB37 File Offset: 0x0025BD37
		// (set) Token: 0x06005809 RID: 22537 RVA: 0x0025DB3F File Offset: 0x0025BD3F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public BooleanEnum AutoDeleteAttachFile
		{
			get
			{
				return this.o_0_o._0oO.;
			}
			set
			{
				this.o_0_o._0oO. = value;
			}
		}

		// Token: 0x1700145C RID: 5212
		// (get) Token: 0x0600580A RID: 22538 RVA: 0x0025DB48 File Offset: 0x0025BD48
		// (set) Token: 0x0600580B RID: 22539 RVA: 0x0025DB50 File Offset: 0x0025BD50
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string FileFilter
		{
			get
			{
				return this.O0OO0.OO.;
			}
			set
			{
				this.O0OO0.OO. = value;
			}
		}

		// Token: 0x040022D6 RID: 8918
		private FileManager <<EMPTY_NAME>>;

		// Token: 0x040022D7 RID: 8919
		private bool <<EMPTY_NAME>>;

		// Token: 0x040022D8 RID: 8920
		private string <<EMPTY_NAME>>;

		// Token: 0x040022D9 RID: 8921
		private string <<EMPTY_NAME>>;

		// Token: 0x040022DA RID: 8922
		private string <<EMPTY_NAME>>;

		// Token: 0x040022DB RID: 8923
		private string <<EMPTY_NAME>>;

		// Token: 0x040022DC RID: 8924
		private bool <<EMPTY_NAME>>;

		// Token: 0x040022DD RID: 8925
		private string <<EMPTY_NAME>>;

		// Token: 0x040022DE RID: 8926
		private string <<EMPTY_NAME>>;

		// Token: 0x040022DF RID: 8927
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040022E0 RID: 8928
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040022E1 RID: 8929
		private string <<EMPTY_NAME>>;

		// Token: 0x040022E2 RID: 8930
		private int <<EMPTY_NAME>>;
	}
}
