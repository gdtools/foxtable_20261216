using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x0200050D RID: 1293
	[ComVisible(true)]
	public class FileManager : Control, O_OooOo0_
	{
		// Token: 0x060054EB RID: 21739 RVA: 0x002207BC File Offset: 0x0021E9BC
		internal FileManager(FileManager A_0) : base(A_0, ControlTypeEnum.FileManager)
		{
			this.O_._oO_o. = BooleanEnum.True;
			this.o_0_o._0oO. = BooleanEnum.False;
			this.O_._oO_o. = 21;
			this.ooO_O0.OOOoo_. = A_0;
		}

		// Token: 0x1700143A RID: 5178
		// (get) Token: 0x060054EC RID: 21740 RVA: 0x002207E4 File Offset: 0x0021E9E4
		// (set) Token: 0x060054ED RID: 21741 RVA: 0x002207EC File Offset: 0x0021E9EC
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

		// Token: 0x1700143B RID: 5179
		// (get) Token: 0x060054EE RID: 21742 RVA: 0x002208FB File Offset: 0x0021EAFB
		// (set) Token: 0x060054EF RID: 21743 RVA: 0x00220908 File Offset: 0x0021EB08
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

		// Token: 0x1700143C RID: 5180
		// (get) Token: 0x060054F0 RID: 21744 RVA: 0x00220916 File Offset: 0x0021EB16
		// (set) Token: 0x060054F1 RID: 21745 RVA: 0x0022092B File Offset: 0x0021EB2B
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

		// Token: 0x1700143D RID: 5181
		// (get) Token: 0x060054F2 RID: 21746 RVA: 0x00220941 File Offset: 0x0021EB41
		// (set) Token: 0x060054F3 RID: 21747 RVA: 0x00220953 File Offset: 0x0021EB53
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

		// Token: 0x1700143E RID: 5182
		// (get) Token: 0x060054F4 RID: 21748 RVA: 0x00220966 File Offset: 0x0021EB66
		// (set) Token: 0x060054F5 RID: 21749 RVA: 0x00220973 File Offset: 0x0021EB73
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

		// Token: 0x1700143F RID: 5183
		// (get) Token: 0x060054F6 RID: 21750 RVA: 0x00220984 File Offset: 0x0021EB84
		// (set) Token: 0x060054F7 RID: 21751 RVA: 0x002209C4 File Offset: 0x0021EBC4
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

		// Token: 0x17001440 RID: 5184
		// (get) Token: 0x060054F8 RID: 21752 RVA: 0x00220A2C File Offset: 0x0021EC2C
		// (set) Token: 0x060054F9 RID: 21753 RVA: 0x00220A88 File Offset: 0x0021EC88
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

		// Token: 0x17001441 RID: 5185
		// (get) Token: 0x060054FA RID: 21754 RVA: 0x00220B04 File Offset: 0x0021ED04
		[o_00__("2285")]
		public Label AddCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..Add;
			}
		}

		// Token: 0x17001442 RID: 5186
		// (get) Token: 0x060054FB RID: 21755 RVA: 0x00220B11 File Offset: 0x0021ED11
		[o_00__("2285")]
		public Label AddFolderCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..Folder;
			}
		}

		// Token: 0x17001443 RID: 5187
		// (get) Token: 0x060054FC RID: 21756 RVA: 0x00220B1E File Offset: 0x0021ED1E
		[o_00__("2285")]
		public Label ClearCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..Clear;
			}
		}

		// Token: 0x17001444 RID: 5188
		// (get) Token: 0x060054FD RID: 21757 RVA: 0x00220B2B File Offset: 0x0021ED2B
		[o_00__("2285")]
		public Label DeleteCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..Delete;
			}
		}

		// Token: 0x17001445 RID: 5189
		// (get) Token: 0x060054FE RID: 21758 RVA: 0x00220B38 File Offset: 0x0021ED38
		[o_00__("2285")]
		public Label OpenCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..Open;
			}
		}

		// Token: 0x17001446 RID: 5190
		// (get) Token: 0x060054FF RID: 21759 RVA: 0x00220B45 File Offset: 0x0021ED45
		[o_00__("2285")]
		public Label ManagerCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..Manager;
			}
		}

		// Token: 0x17001447 RID: 5191
		// (get) Token: 0x06005500 RID: 21760 RVA: 0x00220B52 File Offset: 0x0021ED52
		[o_00__("2285")]
		public Label SaveAsCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..SaveAs;
			}
		}

		// Token: 0x17001448 RID: 5192
		// (get) Token: 0x06005501 RID: 21761 RVA: 0x00220B5F File Offset: 0x0021ED5F
		public Label FullViewCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..FullView;
			}
		}

		// Token: 0x17001449 RID: 5193
		// (get) Token: 0x06005502 RID: 21762 RVA: 0x00220B6C File Offset: 0x0021ED6C
		public Label ConnectCommand
		{
			get
			{
				return this.ooO_O0.OOOoo_..Connect;
			}
		}

		// Token: 0x06005503 RID: 21763 RVA: 0x00220B79 File Offset: 0x0021ED79
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x1700144A RID: 5194
		// (get) Token: 0x06005504 RID: 21764 RVA: 0x00220B82 File Offset: 0x0021ED82
		// (set) Token: 0x06005505 RID: 21765 RVA: 0x00220B8F File Offset: 0x0021ED8F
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

		// Token: 0x1700144B RID: 5195
		// (get) Token: 0x06005506 RID: 21766 RVA: 0x00220B9D File Offset: 0x0021ED9D
		// (set) Token: 0x06005507 RID: 21767 RVA: 0x00220BAA File Offset: 0x0021EDAA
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

		// Token: 0x1700144C RID: 5196
		// (get) Token: 0x06005508 RID: 21768 RVA: 0x00220BB8 File Offset: 0x0021EDB8
		// (set) Token: 0x06005509 RID: 21769 RVA: 0x00220BC0 File Offset: 0x0021EDC0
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

		// Token: 0x1700144D RID: 5197
		// (get) Token: 0x0600550A RID: 21770 RVA: 0x00220BC9 File Offset: 0x0021EDC9
		// (set) Token: 0x0600550B RID: 21771 RVA: 0x00220BD1 File Offset: 0x0021EDD1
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

		// Token: 0x1700144E RID: 5198
		// (get) Token: 0x0600550C RID: 21772 RVA: 0x00220BDA File Offset: 0x0021EDDA
		// (set) Token: 0x0600550D RID: 21773 RVA: 0x00220BE2 File Offset: 0x0021EDE2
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

		// Token: 0x1700144F RID: 5199
		// (get) Token: 0x0600550E RID: 21774 RVA: 0x00220BEB File Offset: 0x0021EDEB
		// (set) Token: 0x0600550F RID: 21775 RVA: 0x00220BF3 File Offset: 0x0021EDF3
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

		// Token: 0x17001450 RID: 5200
		// (get) Token: 0x06005510 RID: 21776 RVA: 0x00220BFC File Offset: 0x0021EDFC
		// (set) Token: 0x06005511 RID: 21777 RVA: 0x00220C04 File Offset: 0x0021EE04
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

		// Token: 0x17001451 RID: 5201
		// (get) Token: 0x06005512 RID: 21778 RVA: 0x00220C0D File Offset: 0x0021EE0D
		// (set) Token: 0x06005513 RID: 21779 RVA: 0x00220C15 File Offset: 0x0021EE15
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

		// Token: 0x17001452 RID: 5202
		// (get) Token: 0x06005514 RID: 21780 RVA: 0x00220C1E File Offset: 0x0021EE1E
		// (set) Token: 0x06005515 RID: 21781 RVA: 0x00220C26 File Offset: 0x0021EE26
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

		// Token: 0x06005516 RID: 21782 RVA: 0x00220C2F File Offset: 0x0021EE2F
		[o_00__("2697")]
		public void AddFile(string FileName)
		{
			this.ooO_O0.OOOoo_..o.o0Oo00o0.(FileName);
		}

		// Token: 0x06005517 RID: 21783 RVA: 0x00220C3E File Offset: 0x0021EE3E
		[o_00__("2698")]
		public void DeleteFile(string Filename)
		{
			this.ooO_O0.OOOoo_..o.o0Oo00o0.(Filename);
		}

		// Token: 0x17001453 RID: 5203
		// (get) Token: 0x06005518 RID: 21784 RVA: 0x00220C4C File Offset: 0x0021EE4C
		// (set) Token: 0x06005519 RID: 21785 RVA: 0x00220C54 File Offset: 0x0021EE54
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

		// Token: 0x17001454 RID: 5204
		// (get) Token: 0x0600551A RID: 21786 RVA: 0x00220C5D File Offset: 0x0021EE5D
		// (set) Token: 0x0600551B RID: 21787 RVA: 0x00220C65 File Offset: 0x0021EE65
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

		// Token: 0x17001455 RID: 5205
		// (get) Token: 0x0600551C RID: 21788 RVA: 0x00220C6E File Offset: 0x0021EE6E
		// (set) Token: 0x0600551D RID: 21789 RVA: 0x00220C76 File Offset: 0x0021EE76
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

		// Token: 0x17001456 RID: 5206
		// (get) Token: 0x0600551E RID: 21790 RVA: 0x00220C7F File Offset: 0x0021EE7F
		// (set) Token: 0x0600551F RID: 21791 RVA: 0x00220C87 File Offset: 0x0021EE87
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

		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x06005520 RID: 21792 RVA: 0x00220C90 File Offset: 0x0021EE90
		// (set) Token: 0x06005521 RID: 21793 RVA: 0x00220C98 File Offset: 0x0021EE98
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

		// Token: 0x040021E4 RID: 8676
		private FileManager <<EMPTY_NAME>>;

		// Token: 0x040021E5 RID: 8677
		private bool <<EMPTY_NAME>>;

		// Token: 0x040021E6 RID: 8678
		private string <<EMPTY_NAME>>;

		// Token: 0x040021E7 RID: 8679
		private string <<EMPTY_NAME>>;

		// Token: 0x040021E8 RID: 8680
		private string <<EMPTY_NAME>>;

		// Token: 0x040021E9 RID: 8681
		private string <<EMPTY_NAME>>;

		// Token: 0x040021EA RID: 8682
		private bool <<EMPTY_NAME>>;

		// Token: 0x040021EB RID: 8683
		private string <<EMPTY_NAME>>;

		// Token: 0x040021EC RID: 8684
		private string <<EMPTY_NAME>>;

		// Token: 0x040021ED RID: 8685
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040021EE RID: 8686
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040021EF RID: 8687
		private string <<EMPTY_NAME>>;

		// Token: 0x040021F0 RID: 8688
		private int <<EMPTY_NAME>>;
	}
}
