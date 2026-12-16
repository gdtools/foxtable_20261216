using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 图片浏览器
	/// </summary>
	// Token: 0x02000533 RID: 1331
	[ComVisible(true)]
	public class PictureViewer : Control, O_OooOo0_
	{
		// Token: 0x060058DF RID: 22751 RVA: 0x0025FB19 File Offset: 0x0025DD19
		internal PictureViewer(PictureViewer A_0) : base(A_0, ControlTypeEnum.PictureViewer)
		{
			this.O_O.0_O. = BooleanEnum.True;
			this.O0_o_.__. = BooleanEnum.False;
			this.O_O.0_O. = 21;
			this.oO.000o_oOO. = A_0;
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x170014B3 RID: 5299
		// (get) Token: 0x060058E0 RID: 22752 RVA: 0x0025FB41 File Offset: 0x0025DD41
		// (set) Token: 0x060058E1 RID: 22753 RVA: 0x0025FB4C File Offset: 0x0025DD4C
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.oO.000o_oOO..DataBindings.Clear();
				this.oO.000o_oOO..ImageFiles = "";
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.PictureViewer, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.oO.000o_oOO..DataBindings.Add("ImageFiles", OO_00oOO.Vars.VariableTable, text);
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("ImageFiles", value);
							if (binding != null)
							{
								this.oO.000o_oOO..DataBindings.Add(binding);
								if (this.oO.000o_oOO..DataBindings.Count > 0)
								{
									this.oO.000o_oOO..DataBindings[0].DataSourceUpdateMode = DataSourceUpdateMode.Never;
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
		// Token: 0x170014B4 RID: 5300
		// (get) Token: 0x060058E2 RID: 22754 RVA: 0x0025FC5F File Offset: 0x0025DE5F
		// (set) Token: 0x060058E3 RID: 22755 RVA: 0x0025FC6C File Offset: 0x0025DE6C
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.oO.000o_oOO..ReadOnly;
			}
			set
			{
				this.oO.000o_oOO..ReadOnly = value;
			}
		}

		/// <summary>
		/// 是否在PictureViewer的底端显示增加、删除、清除、打开等命令
		/// </summary>
		// Token: 0x170014B5 RID: 5301
		// (get) Token: 0x060058E4 RID: 22756 RVA: 0x0025FC7A File Offset: 0x0025DE7A
		// (set) Token: 0x060058E5 RID: 22757 RVA: 0x0025FC8F File Offset: 0x0025DE8F
		public bool CommandVisible
		{
			get
			{
				return !this.oO.000o_oOO..SplitContainer.Panel2Collapsed;
			}
			set
			{
				this.oO.000o_oOO..SplitContainer.Panel2Collapsed = !value;
			}
		}

		/// <summary>
		/// 是否允许用户单击打开命令调用第三方程序来打开图片
		/// </summary>
		// Token: 0x170014B6 RID: 5302
		// (get) Token: 0x060058E6 RID: 22758 RVA: 0x0025FCA5 File Offset: 0x0025DEA5
		// (set) Token: 0x060058E7 RID: 22759 RVA: 0x0025FCB7 File Offset: 0x0025DEB7
		public bool OpenEnabled
		{
			get
			{
				return this.oO.000o_oOO..Open.Enabled;
			}
			set
			{
				this.oO.000o_oOO..Open.Enabled = value;
			}
		}

		/// <summary>
		/// 是否自动缩放图片
		/// </summary>
		// Token: 0x170014B7 RID: 5303
		// (get) Token: 0x060058E8 RID: 22760 RVA: 0x0025FCCA File Offset: 0x0025DECA
		// (set) Token: 0x060058E9 RID: 22761 RVA: 0x0025FCDA File Offset: 0x0025DEDA
		public bool AutoSize
		{
			get
			{
				return this.oO.000o_oOO..SizeMode == PictureBoxSizeMode.Zoom;
			}
			set
			{
				if (value)
				{
					this.oO.000o_oOO..SizeMode = PictureBoxSizeMode.Zoom;
					return;
				}
				this.oO.000o_oOO..SizeMode = PictureBoxSizeMode.AutoSize;
			}
		}

		/// <summary>
		/// 背景颜色
		/// </summary>
		// Token: 0x170014B8 RID: 5304
		// (get) Token: 0x060058EA RID: 22762 RVA: 0x0025FCF8 File Offset: 0x0025DEF8
		// (set) Token: 0x060058EB RID: 22763 RVA: 0x0025FD0A File Offset: 0x0025DF0A
		public override Color BackColor
		{
			get
			{
				return this.oO.000o_oOO..C1PictureBox1.BackColor;
			}
			set
			{
				this.oO.000o_oOO..C1PictureBox1.BackColor = value;
				this.oO.000o_oOO..Panel2.BackColor = value;
			}
		}

		/// <summary>
		/// 返回用户在PictureViewer中选择的图片文件
		/// </summary>
		// Token: 0x170014B9 RID: 5305
		// (get) Token: 0x060058EC RID: 22764 RVA: 0x0025FD2E File Offset: 0x0025DF2E
		public string SelectedItem
		{
			get
			{
				return this.oO.000o_oOO..SelectedItem;
			}
		}

		/// <summary>
		/// 增加命令
		/// </summary>
		// Token: 0x170014BA RID: 5306
		// (get) Token: 0x060058ED RID: 22765 RVA: 0x0025FD3B File Offset: 0x0025DF3B
		[o_00__("2286")]
		public Label AddCommand
		{
			get
			{
				return this.oO.000o_oOO..Add;
			}
		}

		/// <summary>
		/// 清除命令
		/// </summary>
		// Token: 0x170014BB RID: 5307
		// (get) Token: 0x060058EE RID: 22766 RVA: 0x0025FD48 File Offset: 0x0025DF48
		[o_00__("2286")]
		public Label ClearCommand
		{
			get
			{
				return this.oO.000o_oOO..Clear;
			}
		}

		/// <summary>
		/// 删除命令
		/// </summary>
		// Token: 0x170014BC RID: 5308
		// (get) Token: 0x060058EF RID: 22767 RVA: 0x0025FD55 File Offset: 0x0025DF55
		[o_00__("2286")]
		public Label DeleteCommand
		{
			get
			{
				return this.oO.000o_oOO..Delete;
			}
		}

		/// <summary>
		/// 打开命令
		/// </summary>
		// Token: 0x170014BD RID: 5309
		// (get) Token: 0x060058F0 RID: 22768 RVA: 0x0025FD62 File Offset: 0x0025DF62
		[o_00__("2286")]
		public Label OpenCommand
		{
			get
			{
				return this.oO.000o_oOO..Open;
			}
		}

		/// <summary>
		/// 全屏命令
		/// </summary>
		// Token: 0x170014BE RID: 5310
		// (get) Token: 0x060058F1 RID: 22769 RVA: 0x0025FD6F File Offset: 0x0025DF6F
		[o_00__("2286")]
		public Label FullViewCommand
		{
			get
			{
				return this.oO.000o_oOO..Full;
			}
		}

		/// <summary>
		/// 管理命令
		/// </summary>
		// Token: 0x170014BF RID: 5311
		// (get) Token: 0x060058F2 RID: 22770 RVA: 0x0025FD7C File Offset: 0x0025DF7C
		[o_00__("2286")]
		public Label ManagerCommand
		{
			get
			{
				return this.oO.000o_oOO..Manager;
			}
		}

		/// <summary>
		/// 另存命令
		/// </summary>
		// Token: 0x170014C0 RID: 5312
		// (get) Token: 0x060058F3 RID: 22771 RVA: 0x0025FD89 File Offset: 0x0025DF89
		[o_00__("2286")]
		public Label SaveAsCommand
		{
			get
			{
				return this.oO.000o_oOO..SaveAs;
			}
		}

		/// <summary>
		/// 缩放命令
		/// </summary>
		// Token: 0x170014C1 RID: 5313
		// (get) Token: 0x060058F4 RID: 22772 RVA: 0x0025FD96 File Offset: 0x0025DF96
		[o_00__("2286")]
		public Label StretchCommand
		{
			get
			{
				return this.oO.000o_oOO..Stretch;
			}
		}

		/// <summary>
		/// 重连命令
		/// </summary>
		// Token: 0x170014C2 RID: 5314
		// (get) Token: 0x060058F5 RID: 22773 RVA: 0x0025FDA3 File Offset: 0x0025DFA3
		[o_00__("2286")]
		public Label ConnectCommand
		{
			get
			{
				return this.oO.000o_oOO..lblConnect;
			}
		}

		/// <summary>
		/// 更新命令
		/// </summary>
		// Token: 0x170014C3 RID: 5315
		// (get) Token: 0x060058F6 RID: 22774 RVA: 0x0025FDB0 File Offset: 0x0025DFB0
		[o_00__("2286")]
		public Label UpdateCommand
		{
			get
			{
				return this.oO.000o_oOO..lblUpdate;
			}
		}

		// Token: 0x060058F7 RID: 22775 RVA: 0x0025FDBD File Offset: 0x0025DFBD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		/// <summary>
		/// 是否自动下载图片
		/// </summary>
		// Token: 0x170014C4 RID: 5316
		// (get) Token: 0x060058F8 RID: 22776 RVA: 0x0025FDC6 File Offset: 0x0025DFC6
		// (set) Token: 0x060058F9 RID: 22777 RVA: 0x0025FDD3 File Offset: 0x0025DFD3
		public bool AutoDownload
		{
			get
			{
				return this.oO.000o_oOO..AutoDownLoad;
			}
			set
			{
				this.oO.000o_oOO..AutoDownLoad = value;
			}
		}

		/// <summary>
		/// 是否自动更新图片
		/// </summary>
		// Token: 0x170014C5 RID: 5317
		// (get) Token: 0x060058FA RID: 22778 RVA: 0x0025FDE1 File Offset: 0x0025DFE1
		// (set) Token: 0x060058FB RID: 22779 RVA: 0x0025FDEE File Offset: 0x0025DFEE
		public bool AutoUpdate
		{
			get
			{
				return this.oO.000o_oOO..AutoUpdate;
			}
			set
			{
				this.oO.000o_oOO..AutoUpdate = value;
			}
		}

		/// <summary>
		/// 用于远程图片管理时，可用此属性设置FTPClient
		/// </summary>
		// Token: 0x170014C6 RID: 5318
		// (get) Token: 0x060058FC RID: 22780 RVA: 0x0025FDFC File Offset: 0x0025DFFC
		// (set) Token: 0x060058FD RID: 22781 RVA: 0x0025FE09 File Offset: 0x0025E009
		[o_00__("2696")]
		public FTPClient FTPClient
		{
			get
			{
				return this.oO.000o_oOO..FTPclient;
			}
			set
			{
				this.oO.000o_oOO..FTPclient = value;
			}
		}

		// Token: 0x170014C7 RID: 5319
		// (get) Token: 0x060058FE RID: 22782 RVA: 0x0025FE17 File Offset: 0x0025E017
		// (set) Token: 0x060058FF RID: 22783 RVA: 0x0025FE1F File Offset: 0x0025E01F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Remote
		{
			get
			{
				return this.O_O.0_O.;
			}
			set
			{
				this.O_O.0_O. = value;
			}
		}

		// Token: 0x170014C8 RID: 5320
		// (get) Token: 0x06005900 RID: 22784 RVA: 0x0025FE28 File Offset: 0x0025E028
		// (set) Token: 0x06005901 RID: 22785 RVA: 0x0025FE30 File Offset: 0x0025E030
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Host
		{
			get
			{
				return this.O_O.0_O.;
			}
			set
			{
				this.O_O.0_O. = value;
			}
		}

		// Token: 0x170014C9 RID: 5321
		// (get) Token: 0x06005902 RID: 22786 RVA: 0x0025FE39 File Offset: 0x0025E039
		// (set) Token: 0x06005903 RID: 22787 RVA: 0x0025FE41 File Offset: 0x0025E041
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Account
		{
			get
			{
				return this.O0_o_.__.;
			}
			set
			{
				this.O0_o_.__. = value;
			}
		}

		// Token: 0x170014CA RID: 5322
		// (get) Token: 0x06005904 RID: 22788 RVA: 0x0025FE4A File Offset: 0x0025E04A
		// (set) Token: 0x06005905 RID: 22789 RVA: 0x0025FE52 File Offset: 0x0025E052
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Password
		{
			get
			{
				return this.OO0_o.0O.;
			}
			set
			{
				this.OO0_o.0O. = value;
			}
		}

		// Token: 0x170014CB RID: 5323
		// (get) Token: 0x06005906 RID: 22790 RVA: 0x0025FE5B File Offset: 0x0025E05B
		// (set) Token: 0x06005907 RID: 22791 RVA: 0x0025FE63 File Offset: 0x0025E063
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool UTF8
		{
			get
			{
				return this.oOOo0.0O.;
			}
			set
			{
				this.oOOo0.0O. = value;
			}
		}

		// Token: 0x170014CC RID: 5324
		// (get) Token: 0x06005908 RID: 22792 RVA: 0x0025FE6C File Offset: 0x0025E06C
		// (set) Token: 0x06005909 RID: 22793 RVA: 0x0025FE74 File Offset: 0x0025E074
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Port
		{
			get
			{
				return this.O_O.0_O.;
			}
			set
			{
				this.O_O.0_O. = value;
			}
		}

		// Token: 0x170014CD RID: 5325
		// (get) Token: 0x0600590A RID: 22794 RVA: 0x0025FE7D File Offset: 0x0025E07D
		// (set) Token: 0x0600590B RID: 22795 RVA: 0x0025FE85 File Offset: 0x0025E085
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string RootDir
		{
			get
			{
				return this.o_0.00O0.;
			}
			set
			{
				this.o_0.00O0. = value;
			}
		}

		/// <summary>
		/// 向PictureViewer中添加图片
		/// </summary>
		/// <param name="FileName"> 要添加的图片文件名</param>
		// Token: 0x0600590C RID: 22796 RVA: 0x0025FE8E File Offset: 0x0025E08E
		[o_00__("2699")]
		public void AddFile(string FileName)
		{
			this.oO.000o_oOO..O___Oo_Oo.o0.(FileName);
		}

		/// <summary>
		/// 从PictureViewer中删除指定的图片文件
		/// </summary>
		/// <param name="FileName">要删除的图片文件名</param>
		// Token: 0x0600590D RID: 22797 RVA: 0x0025FE9D File Offset: 0x0025E09D
		[o_00__("2700")]
		public void DeleteFile(string FileName)
		{
			this.oO.000o_oOO..OO0o._00o_oOOo.(FileName);
		}

		// Token: 0x170014CE RID: 5326
		// (get) Token: 0x0600590E RID: 22798 RVA: 0x0025FEAB File Offset: 0x0025E0AB
		// (set) Token: 0x0600590F RID: 22799 RVA: 0x0025FEB3 File Offset: 0x0025E0B3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string FolderName
		{
			get
			{
				return this.O0o000o___.0.;
			}
			set
			{
				this.O0o000o___.0. = value;
			}
		}

		// Token: 0x170014CF RID: 5327
		// (get) Token: 0x06005910 RID: 22800 RVA: 0x0025FEBC File Offset: 0x0025E0BC
		// (set) Token: 0x06005911 RID: 22801 RVA: 0x0025FEC4 File Offset: 0x0025E0C4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string SourceFolder
		{
			get
			{
				return this.Oo.oOOo__.;
			}
			set
			{
				this.Oo.oOOo__. = value;
			}
		}

		// Token: 0x170014D0 RID: 5328
		// (get) Token: 0x06005912 RID: 22802 RVA: 0x0025FECD File Offset: 0x0025E0CD
		// (set) Token: 0x06005913 RID: 22803 RVA: 0x0025FED5 File Offset: 0x0025E0D5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public BooleanEnum AutoCopyAttachFile
		{
			get
			{
				return this.O_O.0_O.;
			}
			set
			{
				this.O_O.0_O. = value;
			}
		}

		// Token: 0x170014D1 RID: 5329
		// (get) Token: 0x06005914 RID: 22804 RVA: 0x0025FEDE File Offset: 0x0025E0DE
		// (set) Token: 0x06005915 RID: 22805 RVA: 0x0025FEE6 File Offset: 0x0025E0E6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public BooleanEnum AutoDeleteAttachFile
		{
			get
			{
				return this.O0_o_.__.;
			}
			set
			{
				this.O0_o_.__. = value;
			}
		}

		// Token: 0x170014D2 RID: 5330
		// (get) Token: 0x06005916 RID: 22806 RVA: 0x0025FEEF File Offset: 0x0025E0EF
		// (set) Token: 0x06005917 RID: 22807 RVA: 0x0025FEF7 File Offset: 0x0025E0F7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string FileFilter
		{
			get
			{
				return this.o_.___000oO0O.;
			}
			set
			{
				this.o_.___000oO0O. = value;
			}
		}

		// Token: 0x0400231C RID: 8988
		private PictureViewer <<EMPTY_NAME>>;

		// Token: 0x0400231D RID: 8989
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400231E RID: 8990
		private string <<EMPTY_NAME>>;

		// Token: 0x0400231F RID: 8991
		private string <<EMPTY_NAME>>;

		// Token: 0x04002320 RID: 8992
		private string <<EMPTY_NAME>>;

		// Token: 0x04002321 RID: 8993
		private string <<EMPTY_NAME>>;

		// Token: 0x04002322 RID: 8994
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002323 RID: 8995
		private string <<EMPTY_NAME>>;

		// Token: 0x04002324 RID: 8996
		private string <<EMPTY_NAME>>;

		// Token: 0x04002325 RID: 8997
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04002326 RID: 8998
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04002327 RID: 8999
		private string <<EMPTY_NAME>>;

		// Token: 0x04002328 RID: 9000
		private int <<EMPTY_NAME>>;
	}
}
